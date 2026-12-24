using Microsoft.EntityFrameworkCore;
using Sfa.Api.Models;
using Sfa.Api.Data;
using Sfa.Api.Requests;
using System.Security.Claims;


namespace Sfa.Api.Endpoints;

public static class LeadEndpoints
{
  public static void MapLeadEndpoints(this WebApplication app)
  {
    var leads = app.MapGroup("/api/leads").RequireAuthorization();
    // Show all leads
    leads.MapGet("/", async (string? search, LeadStage? stage, AppDbContext db, ClaimsPrincipal user) =>
    {
      var query = VisibleLeads(db, user);

      if (!string.IsNullOrEmpty(search))
      {
        var pattern = $"%{search.Trim()}%";
        query = query.Where(l =>
          EF.Functions.Like(l.Company, pattern) ||
          EF.Functions.Like(l.ContactName, pattern)
        );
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
      var lead = await VisibleLeads(db, user).SingleOrDefaultAsync(lead => lead.Id == id);
      if (lead is null) return Results.NotFound();
      return Results.Ok(lead);
    });

    // Save a new lead
    leads.MapPost("/", async (SaveLeadRequest request, AppDbContext db, ClaimsPrincipal user) =>
    {
      var lead = new Lead
      {
        Company = request.Company,
        ContactName = request.ContactName,
        Email = request.Email,
        Value = request.Value,
        Stage = request.Stage
      };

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
    leads.MapPut("/{id}", async (int id, SaveLeadRequest request, AppDbContext db, ClaimsPrincipal user) =>
    {
      var lead = await VisibleLeads(db, user).SingleOrDefaultAsync(lead => lead.Id == id);
      if (lead is null) return Results.NotFound();

      lead.Company = request.Company;
      lead.ContactName = request.ContactName;
      lead.Email = request.Email;
      lead.Value = request.Value;
      lead.Stage = request.Stage;

      await db.SaveChangesAsync();
      return Results.Ok(lead);
    });

    // Delete a lead
    leads.MapDelete("/{id}", async (int id, AppDbContext db, ClaimsPrincipal user) =>
    {
      var lead = await VisibleLeads(db, user).SingleOrDefaultAsync(lead => lead.Id == id);
      if (lead is null) return Results.NotFound();

      db.Leads.Remove(lead);
      await db.SaveChangesAsync();
      return Results.NoContent();
    }).RequireAuthorization(policy => policy.RequireRole("Manager", "Admin"));

  }

  private static int GetUserId(ClaimsPrincipal user)
  {
    return int.Parse(user.FindFirstValue("sub")!);
  }

  private static IQueryable<Lead> VisibleLeads(AppDbContext db, ClaimsPrincipal user)
  {
    if (user.IsInRole("Admin") || user.IsInRole("Manager"))
    {
      return db.Leads;
    }
    var userId = GetUserId(user);
    return db.Leads.Where(l => l.OwnerId == userId);
  }

}