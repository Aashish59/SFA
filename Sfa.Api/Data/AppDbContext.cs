using Microsoft.EntityFrameworkCore;
using Sfa.Api.Models;

namespace Sfa.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
  public DbSet<Lead> Leads => Set<Lead>();
  public DbSet<User> Users => Set<User>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {//EF Core runs this itself when it works out what your tables look like. override means "use my version instead of the built-in one
    modelBuilder.Entity<Lead>().Property(l => l.Stage).HasConversion<string>();
    modelBuilder.Entity<Lead>().Property(l => l.Value).HasConversion<double>();

    modelBuilder.Entity<User>().Property(u => u.Role).HasConversion<string>();
    modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
  }
}
