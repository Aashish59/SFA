namespace Sfa.Api.Models;

public class Lead
{
  public int Id { get; set; }
  public string Company { get; set; } = "";
  public string ContactName { get; set; } = "";
  public string? Email { get; set; }

  public decimal Value { get; set; }

  public LeadStage Stage { get; set; } = LeadStage.New;

  public int? OwnerId { get; set; }

  public int? TerritoryId { get; set; }

}