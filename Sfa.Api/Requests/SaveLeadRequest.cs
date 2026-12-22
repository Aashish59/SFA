using System.ComponentModel.DataAnnotations;
using Sfa.Api.Models;

namespace Sfa.Api.Requests;

public class SaveLeadRequest
{
  [Required, StringLength(200)]
  public string Company { get; set; } = "";

  [Required, StringLength(100)]
  public string ContactName { get; set; } = "";

  [EmailAddress]
  public string? Email { get; set; }

  [Range(0, 1000000000)]
  public decimal Value { get; set; }

  public LeadStage Stage { get; set; } = LeadStage.New;
}