using Microsoft.EntityFrameworkCore;
using Sfa.Api.Models;

namespace Sfa.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
  public DbSet<Lead> Leads => Set<Lead>();
  public DbSet<User> Users => Set<User>();

  public DbSet<LeadNote> LeadNotes => Set<LeadNote>();
  public DbSet<Territory> Territories => Set<Territory>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {//EF Core runs this itself when it works out what your tables look like. override means "use my version instead of the built-in one
    modelBuilder.Entity<Lead>().Property(l => l.Stage).HasConversion<string>();
    modelBuilder.Entity<Lead>().Property(l => l.Value).HasConversion<double>();

    modelBuilder.Entity<User>().Property(u => u.Role).HasConversion<string>();
    modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

    modelBuilder.Entity<Lead>()
    .HasOne<User>()
    .WithMany()
    .HasForeignKey(l => l.OwnerId);

    modelBuilder.Entity<Territory>().HasIndex(t => t.Name).IsUnique();

    modelBuilder.Entity<User>()
    .HasOne<Territory>()
    .WithMany()
    .HasForeignKey(u => u.TerritoryId);

    modelBuilder.Entity<Lead>()
    .HasOne<Territory>()
    .WithMany()
    .HasForeignKey(l => l.TerritoryId);

    modelBuilder.Entity<LeadNote>()
    .HasOne<Lead>()
    .WithMany()
    .HasForeignKey(n => n.LeadId);

    modelBuilder.Entity<LeadNote>()
        .HasOne<User>()
        .WithMany()
        .HasForeignKey(n => n.UserId);
  }
}
