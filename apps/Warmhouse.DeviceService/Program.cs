using System.Data;
using Npgsql;
using Warmhouse.DeviceService.Repositories;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;

services.AddScoped<IDbConnection>(provider =>
    new NpgsqlConnection(configuration.GetConnectionString("DeviceDbConnection")));

services.AddScoped<ISensorsRepository, SensorsRepository>();

///////
var app = builder.Build();

app.MapGet("/api/v1/sensors/{id:int}", async (int id, ISensorsRepository repository) =>
{
    var sensor = await repository.GetSensorByIdAsync(id);

    if (sensor == null)
    {
        return Results.NotFound($"Sensor with id {id} not found");
    }

    return Results.Ok(sensor);
});

app.Run();