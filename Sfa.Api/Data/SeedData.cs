using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Sfa.Api.Models;

namespace Sfa.Api.Data;

public static class SeedData
{
  public static async Task CreateAdminAsync(
    AppDbContext db, IPasswordHasher<User> hasher, string? password)
  {
    if (await db.Users.AnyAsync()) return;

    if (string.IsNullOrWhiteSpace(password))
    {
      Console.WriteLine("No admin created: Admin Password is not set");
      return;
    }
    var admin = new User
    {
      Name = "Admin",
      Email = "admin@sfa.net",
      Role = Role.Admin
    };
    admin.PasswordHash = hasher.HashPassword(admin, password);
    db.Users.Add(admin);
    await db.SaveChangesAsync();
    Console.WriteLine("Admin user created");

  }



}