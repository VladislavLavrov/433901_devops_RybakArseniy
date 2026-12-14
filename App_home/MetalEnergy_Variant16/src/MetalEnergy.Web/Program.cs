using MetalEnergy.Web.Data;
using MetalEnergy.Web.Models;
using MetalEnergy.Web.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("MetalEnergy")
    ?? "Server=localhost;Port=3306;Database=metalenergy;User=metalenergy;Password=metalenergy_change_me;";

builder.Services.AddDbContext<MetalEnergyDbContext>(options =>
    options.UseMySql(connectionString, new MariaDbServerVersion(new Version(11, 4, 5))));

var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/health", async (MetalEnergyDbContext db, CancellationToken cancellationToken) =>
{
    var connected = await db.Database.CanConnectAsync(cancellationToken);
    if (connected)
        return (IResult)Results.Ok(new { status = "ok", database = "connected" });

    return Results.Problem(title: "Database unavailable",
        detail: "Не удалось подключиться к MariaDB.",
        statusCode: StatusCodes.Status503ServiceUnavailable);
});

app.MapGet("/api/calculations", async (MetalEnergyDbContext db, CancellationToken cancellationToken) =>
{
    var calculations = await db.Calculations.AsNoTracking()
        .OrderByDescending(x => x.CreatedAt).Take(20).ToListAsync(cancellationToken);
    return Results.Ok(calculations);
});

app.MapGet("/api/calculations/{id:int}", async (
    int id, MetalEnergyDbContext db, CancellationToken cancellationToken) =>
{
    var calculation = await db.Calculations.AsNoTracking()
        .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    if (calculation is null) return (IResult)Results.NotFound();
    return Results.Ok(calculation);
});

app.MapPost("/api/calculations", async (
    CalculationRequest request, MetalEnergyDbContext db, CancellationToken cancellationToken) =>
{
    var errors = EnergyCalculator.Validate(request);
    if (errors.Count > 0) return (IResult)Results.ValidationProblem(errors);

    var calculation = EnergyCalculator.Calculate(request);
    db.Calculations.Add(calculation);
    await db.SaveChangesAsync(cancellationToken);
    return Results.Created($"/api/calculations/{calculation.Id}", calculation);
});

app.Run();

public partial class Program { }
