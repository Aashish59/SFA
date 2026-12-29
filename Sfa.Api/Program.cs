using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Sfa.Api.Data;
using Sfa.Api.Endpoints;
using Sfa.Api.Models;
using Sfa.Api.Services;
using Sfa.Api.Hubs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<TokenService>();

// Show enums as words, such as "New" instead of 0
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddValidation();

// Check the token on each request
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key is missing from user secrets.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
      options.MapInboundClaims = false;
      options.TokenValidationParameters = new TokenValidationParameters
      {
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        NameClaimType = "name",
        RoleClaimType = "role"
      };
      // SignalR sends the token in the address, not in a header
      options.Events = new JwtBearerEvents
      {
        OnMessageReceived = context =>
        {
          if (context.HttpContext.Request.Path.StartsWithSegments("/hubs"))
            context.Token = context.Request.Query["access_token"];
          return Task.CompletedTask;
        }
      };
    });
builder.Services.AddAuthorization();
builder.Services.AddSignalR();

var app = builder.Build();

// Create the first admin if there are no users yet
using (var scope = app.Services.CreateScope())
{
  var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
  var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
  await SeedData.CreateAdminAsync(db, hasher, app.Configuration["Admin:Password"]);
}

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => "My SFA app is running!");
app.MapAuthEndpoints();
app.MapLeadEndpoints();
app.MapUserEndPoints();
app.MapTerritoryEndpoints();
app.MapReportEndpoints();
app.MapHub<SfaHub>("/hubs/sfa");

app.Run();