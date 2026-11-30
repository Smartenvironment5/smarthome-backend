using System.Net;

using Azure;

using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using SmartHome.Api;
using SmartHome.Api.Clients;
using SmartHome.Api.Data;
using SmartHome.Api.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
	options.UseNpgsql(builder.Configuration.GetConnectionString("smarthome")));

builder.Services.AddCors();
builder.Services.AddAuthorization(options =>
{
	// Can add policies  here, commented out since 1 to 1 role-policy is useless
	
	// options.AddPolicy("AdminOnly", policy => policy.RequireRole(AppRoles.Admin));
	// options.AddPolicy("ParentOnly", policy => policy.RequireRole(AppRoles.Parent));
});
builder.Services
	.AddIdentityApiEndpoints<User>()
	.AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient<UrbanApiClient>(c =>
{
	c.BaseAddress = new Uri("https://urban-sense-api.azure-api.net/urban-sense/");
	c.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", builder.Configuration["UrbanSense:Key"]);
});

builder.Services.AddSingleton<UrbanApiPoller>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<UrbanApiPoller>());

var app = builder.Build();

// Create the app roles in aspnet identity
var roleManager = app.Services.GetRequiredService<RoleManager<IdentityRole>>();
await RoleSeeder.SeedRolesAsync(roleManager);

ILoggerFactory loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    app.UseCors("Spa");
    
    using var scope = app.Services.CreateScope();
    //scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
    
    // Dev only db check endpoint
    app.MapGet("/health/db", async (AppDbContext db) =>
	    await db.Database.CanConnectAsync()
		    ? Results.Ok("Database reachable")
		    : Results.Problem("Database not reachable"));
    
	app.MapGet("/test", (UrbanApiPoller poller) => poller.Latest);
}

app.MapGet("/", () => "Hello World!");

app.MapGet("/admin", () => "Admin dashboard!!")
	.RequireAuthorization();


app.Run();