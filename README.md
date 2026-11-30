# Smarthome Backend API

## Tech Stack
- .NET 10.0 (Minimal API)
- Entity Framework Core
- Microsoft SQL Server 2022 (via Docker)
- Swagger / OpenAPI

## Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://docs.docker.com/desktop/setup/install/windows-install/)
- [just](https://github.com/casey/just) (recommended for running the scripts in the `justfile`)
- [Git](https://git-scm.com/)

Install `just` on Windows via PowerShell:
```powershell
winget install Casey.Just
```

## Getting Started

### 1. Clone the repository
```bash
git clone [https://github.com/Smartenvironment5/smarthome-backend](https://github.com/Smartenvironment5/smarthome-backend)
cd smarthome-backend
```

### 2. Set the Urban Sense API key
Store the API key locally using .NET User Secrets:
```bash
dotnet user-secrets set "UrbanSense:Key" "<your-api-key>" --project src/SmartHome.Api
```
> **Note:** Without a valid key, the API will still run normally, though `UrbanApiPoller` will log a `401 (Access Denied)` warning every few seconds.

### 3. Start Docker Desktop and the SQL Server database
1. Open **Docker Desktop** and wait until **Engine running** (green) appears in the bottom-left corner.
2. Start the database container:
   ```bash
   just db-up
   ```
   *(Use `just db-reset` if you need to tear down and rebuild the container and volume from scratch.)*
3. Verify with `docker ps` that `smarthome-db` has the status `Up ... (healthy)` on port `1433`.
4. Create the database in SQL Server:
   ```bash
   just db-update
   ```

### 4. Start the API
```bash
just run
```
- The API will now be listening on `http://localhost:5100`.
- Open the Swagger UI: [**http://localhost:5100/swagger/index.html**](http://localhost:5100/swagger/index.html)
- Test `GET /health/db` in Swagger to confirm the database returns `200 OK`.

## Connecting with the React Frontend

To allow requests from the local React frontend (`http://localhost:5173`), make sure CORS is enabled in `src/SmartHome.Api/Program.cs`:

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
```
And right after `var app = builder.Build();`:
```csharp
app.UseCors("Frontend");
```

## Useful `just` Commands

| Command | Description |
| :--- | :--- |
| `just db-up` | Starts the SQL Server Docker container in the background |
| `just db-reset` | Removes the container and volume and rebuilds the database cleanly |
| `just db-update` | Applies Entity Framework migrations and creates the database |
| `just run` | Builds and starts the Minimal API on `http://localhost:5100` |

## Troubleshooting

- **`failed to connect to the docker API ... dockerDesktopLinuxEngine`:** Docker Desktop is not running. Start Docker Desktop first and wait for the engine to initialize.
- **`smarthome-db` keeps restarting (`Restarting (1)`):** Make sure `docker-compose.yml` uses the SQL Server image (`mcr.microsoft.com/mssql/server:2022-latest`) and not `postgres`.
- **`yaml: found a tab character where an indentation space is expected`:** YAML files do not allow tab characters for indentation. Replace any tabs in `docker-compose.yml` with spaces.
- **`GET /health/db` returns status `500` (`Database not reachable`):** Run `just db-update` so the database is created inside SQL Server.