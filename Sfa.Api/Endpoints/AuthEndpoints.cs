using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Sfa.Api.Data;
using Sfa.Api.Models;
using Sfa.Api.Requests;
using Sfa.Api.Services;

namespace Sfa.Api.Endpoints;

public static class AuthEndpoints
{
  public static void MapAuthEndpoints(this WebApplication app)
  {
    var auth = app.MapGroup("/api/auth");

    // Log in
    auth.MapPost("/login", async (LoginRequest request, AppDbContext db,
        IPasswordHasher<User> hasher, TokenService tokens) =>
    {
      var email = request.Email.Trim().ToLowerInvariant();
      var user = await db.Users.SingleOrDefaultAsync(u => u.Email == email);
      if (user is null) return Results.Unauthorized();

      var result = hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
      if (result == PasswordVerificationResult.Failed) return Results.Unauthorized();

      return Results.Ok(new
      {
        token = tokens.CreateToken(user),
        user = new { user.Id, user.Name, user.Role }
      });
    });

    // Who am I?
    auth.MapGet("/me", (ClaimsPrincipal user) => new
    {
      name = user.FindFirstValue("name"),
      role = user.FindFirstValue("role")
    }).RequireAuthorization();
  }
}