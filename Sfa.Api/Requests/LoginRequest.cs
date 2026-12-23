using System.ComponentModel.DataAnnotations;

namespace Sfa.Api.Requests;

public class LoginRequest
{
  [Required]
  public string Email { get; set; } = "";

  [Required]
  public string Password { get; set; } = "";
}