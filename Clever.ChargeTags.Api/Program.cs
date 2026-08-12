using Clever.ChargeTags.Api;
using Clever.ChargeTags.Domain;
using Clever.ChargeTags.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddSingleton(TimeProvider.System);

var connectionString = builder.Configuration.GetConnectionString("ChargeTags") ?? "Data Source=charge-tags.db";
builder.Services.AddSingleton<IChargeTagRepository>(_ =>
{
    var repository = new SqliteChargeTagRepository(connectionString);
    repository.EnsureCreatedAsync().GetAwaiter().GetResult();
    return repository;
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapChargeTagEndpoints();

app.Run();

// Gør Program synlig for integrationstests (WebApplicationFactory<Program>).
public partial class Program;
