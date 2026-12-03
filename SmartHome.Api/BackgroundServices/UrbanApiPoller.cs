using System.Diagnostics;

using Microsoft.AspNetCore.Mvc;

using SmartHome.Api.Clients;

namespace SmartHome.Api;

public class UrbanApiPoller(ILogger<UrbanApiPoller> logger, UrbanClient client) : BackgroundService
{
	public UrbanClient.UrbanData? Latest { get; private set; }

	protected override async Task ExecuteAsync(CancellationToken ct)
	{
		using var timer = new PeriodicTimer(TimeSpan.FromSeconds(30));
		do
		{
			try
			{
				Latest = await client.GetUrbanData("urban-sense-rijswijk-01/latest");
				if (Latest != null) logger.LogInformation("Latest: {Data}", Latest);
			}
			catch (Exception ex) when (ex is not OperationCanceledException)
			{
				logger.LogWarning(ex, "Polling external API failed");
			}
		}
		while (await timer.WaitForNextTickAsync(ct));
	}

	private void UpdateDevices()
	{
		
	}
}
