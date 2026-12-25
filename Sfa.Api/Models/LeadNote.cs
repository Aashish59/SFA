namespace Sfa.Api.Models;

public class LeadNote
{
  public int Id { get; set; }
  public int LeadId { get; set; }
  public int UserId { get; set; }
  public string Text { get; set; } = "";
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}