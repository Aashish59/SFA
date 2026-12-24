using Microsoft.EntityFrameworkCore;
using Sfa.Api.Data;
using Sfa.Api.Models;
using Sfa.Api.Requests;

namespace Sfa.Api.Endpoints;

public static class TerritoryEndpoints
{
  public static void MapTerritoryEndpoints(this WebApplication app)
  {
    var territories = app.MapGroup("/api/territories").RequireAuthorization();

    // Show all territories (any logged-in user)
    territories.MapGet("/", async (AppDbContext db) =>
        await db.Territories.OrderBy(t => t.Name).ToListAsync());

    // Create a territory (admins only)
    territories.MapPost("/", async (CreateTerritoryRequest request, AppDbContext db) =>
    {
      var name = request.Name.Trim();

      if (await db.Territories.AnyAsync(t => t.Name == name))
        return Results.Conflict("That territory already exists.");

      var territory = new Territory { Name = name };
      db.Territories.Add(territory);
      await db.SaveChangesAsync();
      return Results.Ok(territory);
    }).RequireAuthorization(policy => policy.RequireRole("Admin"));
  }
}