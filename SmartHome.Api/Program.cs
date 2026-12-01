using Azure;

using Microsoft.EntityFrameworkCore;

using SmartHome.Api;
using SmartHome.Api.Clients;
using SmartHome.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
	options.UseNpgsql(builder.Configuration.GetConnectionString("smarthome")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient<UrbanApiClient>(c =>
{
	c.BaseAddress = new Uri("https://urban-sense-api.azure-api.net/urban-sense/");
	c.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", builder.Configuration["UrbanSense:Key"]);
});

builder.Services.AddSingleton<UrbanApiPoller>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<UrbanApiPoller>());

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("Frontend");

ILoggerFactory loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    
    using var scope = app.Services.CreateScope();
    //scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
    
    // Dev only db check endpoint
    app.MapGet("/health/db", async (AppDbContext db) =>
	    await db.Database.CanConnectAsync()
		    ? Results.Ok("Database reachable")
		    : Results.Problem("Database not reachable"));
    
	app.MapGet("/test", (UrbanApiPoller poller) => poller.Latest.Values);
}

app.MapGet("/", () => "Hello World!");

// Laatste meting van alle meetpunten.
app.MapGet("/devices/latest", (UrbanApiPoller poller) => poller.Latest.Values);

// Historische metingen van één meetpunt (nieuwste eerst).
app.MapGet("/devices/{deviceId}/telemetry", (string deviceId, UrbanApiPoller poller) =>
	poller.Telemetry.TryGetValue(deviceId, out var history) ? Results.Ok(history) : Results.NotFound());


app.Run();