using Microsoft.EntityFrameworkCore;
using Sfa.Api.Models;
using Sfa.Api.Data;
using Sfa.Api.Requests;


namespace Sfa.Api.Endpoints;

public static class LeadEndpoints
{
  public static void MapLeadEndPoints(this WebApplication app)
  {
    var leads = app.MapGroup("/api/leads");
    // Show all leads
    leads.MapGet("/", async (string? search, LeadStage? stage, AppDbContext db) =>
    {
      IQueryable<Lead> query = db.Leads;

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
    leads.MapGet("/{id}", async (int id, AppDbContext db) =>
    {
      var lead = await db.Leads.FindAsync(id);
      if (lead is null) return Results.NotFound();
      return Results.Ok(lead);
    });

    // Save a new lead
    leads.MapPost("/", async (SaveLeadRequest request, AppDbContext db) =>
    {
      var lead = new Lead
      {
        Company = request.Company,
        ContactName = request.ContactName,
        Email = request.Email,
        Value = request.Value,
        Stage = request.Stage
      };
      db.Leads.Add(lead);
      await db.SaveChangesAsync();
      return Results.Created($"/api/leads/{lead.Id}", lead);
    });


    // Edit a lead
    leads.MapPut("/{id}", async (int id, SaveLeadRequest request, AppDbContext db) =>
    {
      var lead = await db.Leads.FindAsync(id);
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
    leads.MapDelete("/{id}", async (int id, AppDbContext db) =>
    {
      var lead = await db.Leads.FindAsync(id);
      if (lead is null) return Results.NotFound();

      db.Leads.Remove(lead);
      await db.SaveChangesAsync();
      return Results.NoContent();
    });

  }

}