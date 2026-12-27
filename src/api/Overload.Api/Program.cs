using Microsoft.EntityFrameworkCore;
using Overload.Api.Coach;
using Overload.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// Database: the connection string comes from configuration
// (appsettings.{Environment}.json, user secrets or environment variables).
builder.Services.AddDbContext<OverloadDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Overload")));

builder.Services.AddCoach();

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

// Exposes the implicit Program class to the integration test project (WebApplicationFactory<Program>).
public partial class Program;
