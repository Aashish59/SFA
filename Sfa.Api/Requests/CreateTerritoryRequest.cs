using System.ComponentModel.DataAnnotations;

namespace Sfa.Api.Requests;

public class CreateTerritoryRequest
{
  [Required, StringLength(100)]
  public string Name { get; set; } = "";
}