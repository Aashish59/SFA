using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Sfa.Api.Data;
using Sfa.Api.Models;

namespace Sfa.Api.Endpoints;

public static class ReportEndpoints
{
  public static void MapReportEndpoints(this WebApplication app)
  {
    app.MapGet("/api/reports/summary", async (AppDbContext db, ClaimsPrincipal user) =>
    {
      // Get the leads this user can see
      var leads = await LeadEndpoints.VisibleLeads(db, user).ToListAsync();

      // Split them into won, lost and open
      var won = leads.Where(l => l.Stage == LeadStage.Won).ToList();
      var lost = leads.Where(l => l.Stage == LeadStage.Lost).ToList();
      var open = leads.Where(l =>
        l.Stage != LeadStage.Won && l.Stage != LeadStage.Lost).ToList();

      // Win rate: won leads out of all finished leads
      var finished = won.Count + lost.Count;
      var winRate = finished == 0 ? 0 : Math.Round(100.0 * won.Count / finished, 1);

      // Number of leads in each stage
      var stages = Enum.GetValues<LeadStage>()
        .Select(stage => new
        {
          Stage = stage,
          Count = leads.Count(l => l.Stage == stage)
        });

      // Names of all users, found by their id
      var names = await db.Users
        .Select(u => new { u.Id, u.Name })
        .ToDictionaryAsync(u => u.Id, u => u.Name);

      // Results for each rep, best first
      var reps = leads
        .Where(l => l.OwnerId != null)
        .GroupBy(l => l.OwnerId!.Value)
        .Select(group => new
        {
          Name = names[group.Key],
          Leads = group.Count(),
          Won = group.Count(l => l.Stage == LeadStage.Won),
          WonValue = group.Where(l => l.Stage == LeadStage.Won).Sum(l => l.Value)
        })
        .OrderByDescending(r => r.WonValue);

      return Results.Ok(new
      {
        OpenLeads = open.Count,
        PipelineValue = open.Sum(l => l.Value),
        WonValue = won.Sum(l => l.Value),
        WinRate = winRate,
        Stages = stages,
        Reps = reps
      });
    }).RequireAuthorization();
  }
}