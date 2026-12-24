using System.ComponentModel.DataAnnotations;
using Sfa.Api.Models;

namespace Sfa.Api.Requests;

public class CreateUserRequest
{
  [Required, StringLength(100)]
  public string Name { get; set; } = "";

  [Required, EmailAddress]
  public string Email { get; set; } = "";

  [Required, MinLength(10)]
  public string Password { get; set; } = "";

  public Role Role { get; set; } = Role.Rep;
}