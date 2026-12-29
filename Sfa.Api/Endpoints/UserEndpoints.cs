using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Sfa.Api.Data;
using Sfa.Api.Models;
using Sfa.Api.Requests;

namespace Sfa.Api.Endpoints;

public static class UserEndpoints
{
  public static void MapUserEndPoints(this WebApplication app)
  {
    var users = app.MapGroup("/api/users")
      .RequireAuthorization(policy => policy.RequireRole("Admin"));

    users.MapGet("/", async (AppDbContext db) =>
      await db.Users
        .OrderBy(u => u.Name)
        .Select(u => new { u.Id, u.Name, u.Email, u.Role, u.TerritoryId })
        .ToListAsync());

    users.MapPost("/", async (CreateUserRequest request, AppDbContext db, IPasswordHasher<User> hasher) =>
    {
      var email = request.Email.Trim().ToLowerInvariant();

      if (await db.Users.AnyAsync(u => u.Email == email))
        return Results.Conflict("That email is already in use");

      var user = new User
      {
        Name = request.Name.Trim(),
        Email = email,
        Role = request.Role
      };
      user.PasswordHash = hasher.HashPassword(user, request.Password);

      db.Users.Add(user);
      await db.SaveChangesAsync();

      return Results.Created($"/api/users/{user.Id}",
      new { user.Id, user.Name, user.Email, user.Role }
      );
    });

    // Put a user in a territory
    users.MapPut("/{id}/territory", async (int id, SetTerritoryRequest request,
        AppDbContext db) =>
    {
      var user = await db.Users.FindAsync(id);
      if (user is null) return Results.NotFound();

      var exists = await db.Territories.AnyAsync(t => t.Id == request.TerritoryId);
      if (!exists) return Results.BadRequest("That territory does not exist.");

      user.TerritoryId = request.TerritoryId;
      await db.SaveChangesAsync();
      return Results.NoContent();
    });
    users.MapGet("/{id}", async (int id, AppDbContext db) =>
   {
     var user = await db.Users.FindAsync(id);
     if (user is null) return Results.NotFound();
     return Results.Ok(new { user.Id, user.Name, user.Email, user.Role });
   });


    // Show all reps, for assigning leads (managers and admins)
    app.MapGet("/api/reps", async (AppDbContext db) =>
        await db.Users
            .Where(u => u.Role == Role.Rep)
            .OrderBy(u => u.Name)
            .Select(u => new { u.Id, u.Name })
            .ToListAsync())
        .RequireAuthorization(policy => policy.RequireRole("Manager", "Admin"));

  }

}