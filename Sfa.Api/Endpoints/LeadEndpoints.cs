using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Sfa.Api.Data;
using Sfa.Api.Models;
using Sfa.Api.Requests;
using Microsoft.AspNetCore.SignalR;
using Sfa.Api.Hubs;

namespace Sfa.Api.Endpoints;

public static class LeadEndpoints
{
  public static void MapLeadEndpoints(this WebApplication app)
  {
    var leads = app.MapGroup("/api/leads").RequireAuthorization();

    // After any change, tell every connected browser
    leads.AddEndpointFilter(async (context, next) =>
    {
      var result = await next(context);

      if (!HttpMethods.IsGet(context.HttpContext.Request.Method))
      {
        var hub = context.HttpContext.RequestServices
          .GetRequiredService<IHubContext<SfaHub>>();
        await hub.Clients.All.SendAsync("leadsChanged");
      }

      return result;
    });

    // Show leads, with optional search and stage filter
    leads.MapGet("/", async (string? search, LeadStage? stage,
      AppDbContext db, ClaimsPrincipal user) =>
    {
      var query = VisibleLeads(db, user);

      if (!string.IsNullOrWhiteSpace(search))
      {
        var pattern = $"%{search.Trim()}%";
        query = query.Where(l =>
          EF.Functions.Like(l.Company, pattern) ||
          EF.Functions.Like(l.ContactName, pattern));
      }

      if (stage is not null)
      {
        query = query.Where(l => l.Stage == stage);
      }

      return await query.OrderByDescending(l => l.Id).ToListAsync();
    });

    // Show one lead
    leads.MapGet("/{id}", async (int id, AppDbContext db, ClaimsPrincipal user) =>
    {
      var lead = await VisibleLeads(db, user).SingleOrDefaultAsync(l => l.Id == id);
      if (lead is null) return Results.NotFound();
      return Results.Ok(lead);
    });

    // Save a new lead
    leads.MapPost("/", async (SaveLeadRequest request, AppDbContext db,
      ClaimsPrincipal user) =>
    {
      var lead = new Lead
      {
        Company = request.Company,
        ContactName = request.ContactName,
        Email = request.Email,
        Value = request.Value,
        Stage = request.Stage
      };

      // A rep owns the leads they create, in their own territory
      if (user.IsInRole("Rep"))
      {
        var userId = GetUserId(user);
        var rep = await db.Users.FindAsync(userId);

        lead.OwnerId = userId;
        lead.TerritoryId = rep?.TerritoryId;
      }

      db.Leads.Add(lead);
      await db.SaveChangesAsync();
      return Results.Created($"/api/leads/{lead.Id}", lead);
    });

    // Edit a lead
    leads.MapPut("/{id}", async (int id, SaveLeadRequest request, AppDbContext db,
      ClaimsPrincipal user) =>
    {
      var lead = await VisibleLeads(db, user).SingleOrDefaultAsync(l => l.Id == id);
      if (lead is null) return Results.NotFound();

      lead.Company = request.Company;
      lead.ContactName = request.ContactName;
      lead.Email = request.Email;
      lead.Value = request.Value;
      lead.Stage = request.Stage;

      await db.SaveChangesAsync();
      return Results.Ok(lead);
    });

    // Delete a lead (managers and admins only)
    leads.MapDelete("/{id}", async (int id, AppDbContext db, ClaimsPrincipal user) =>
    {
      var lead = await VisibleLeads(db, user).SingleOrDefaultAsync(l => l.Id == id);
      if (lead is null) return Results.NotFound();

      db.Leads.Remove(lead);
      await db.SaveChangesAsync();
      return Results.NoContent();
    }).RequireAuthorization(policy => policy.RequireRole("Manager", "Admin"));

    // Give a lead to a rep (managers and admins only)
    leads.MapPut("/{id}/owner", async (int id, AssignLeadRequest request,
      AppDbContext db, ClaimsPrincipal user) =>
    {
      var lead = await VisibleLeads(db, user).SingleOrDefaultAsync(l => l.Id == id);
      if (lead is null) return Results.NotFound();

      var rep = await db.Users.SingleOrDefaultAsync(u =>
        u.Id == request.OwnerId && u.Role == Role.Rep);
      if (rep is null) return Results.BadRequest("That user is not a rep.");

      lead.OwnerId = rep.Id;
      lead.TerritoryId = rep.TerritoryId;

      await db.SaveChangesAsync();
      return Results.Ok(lead);
    }).RequireAuthorization(policy => policy.RequireRole("Manager", "Admin"));

    // Show a lead's notes, newest first
    leads.MapGet("/{id}/notes", async (int id, AppDbContext db, ClaimsPrincipal user) =>
    {
      var canSee = await VisibleLeads(db, user).AnyAsync(l => l.Id == id);
      if (!canSee) return Results.NotFound();

      var notes = await db.LeadNotes
        .Where(n => n.LeadId == id)
        .OrderByDescending(n => n.Id)
        .Select(n => new
        {
          n.Id,
          n.Text,
          n.CreatedAt,
          Author = db.Users.Where(u => u.Id == n.UserId).Select(u => u.Name).FirstOrDefault()
        })
        .ToListAsync();

      return Results.Ok(notes);
    });

    // Add a note to a lead
    leads.MapPost("/{id}/notes", async (int id, AddNoteRequest request,
      AppDbContext db, ClaimsPrincipal user) =>
    {
      var canSee = await VisibleLeads(db, user).AnyAsync(l => l.Id == id);
      if (!canSee) return Results.NotFound();

      var note = new LeadNote
      {
        LeadId = id,
        UserId = GetUserId(user),
        Text = request.Text.Trim()
      };

      db.LeadNotes.Add(note);
      await db.SaveChangesAsync();
      return Results.Ok(note);
    });
  }

  // Reads the user's id from their token
  private static int GetUserId(ClaimsPrincipal user)
  {
    return int.Parse(user.FindFirstValue("sub")!);
  }

  // Decides which leads this user is allowed to see
  public static IQueryable<Lead> VisibleLeads(AppDbContext db, ClaimsPrincipal user)
  {
    if (user.IsInRole("Admin") || user.IsInRole("Manager"))
    {
      return db.Leads;
    }

    var userId = GetUserId(user);
    return db.Leads.Where(l => l.OwnerId == userId);
  }
}