using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Sfa.Api.Data;
using Sfa.Api.Endpoints;
using Sfa.Api.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
  options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services.ConfigureHttpJsonOptions(options =>
  options.SerializerOptions.Converters.Add(new JsonStringEnumConverter())
);
builder.Services.AddValidation();
var app = builder.Build();

app.MapGet("/", () => "My SFA app is running!");
app.MapLeadEndPoints();

app.Run();
