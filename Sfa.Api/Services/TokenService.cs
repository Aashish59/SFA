using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Sfa.Api.Models;

namespace Sfa.Api.Services;

public class TokenService(IConfiguration config)
{
  public string CreateToken(User user)
  {
    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:key"]!));

    var details = new SecurityTokenDescriptor
    {
      Issuer = config["JWT:Issuer"],
      Audience = config["JWT:Audience"],
      Expires = DateTime.UtcNow.AddHours(8),
      SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
      Subject = new ClaimsIdentity(new Claim[]
      {
        new("sub",user.Id.ToString()),
        new("name", user.Name),
        new("role", user.Role.ToString())
      })
    };
    return new JsonWebTokenHandler().CreateToken(details);
  }
}