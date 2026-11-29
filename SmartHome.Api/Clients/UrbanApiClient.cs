namespace SmartHome.Api.Clients;

public class UrbanApiClient(HttpClient http)
{
	public Task<UrbanData?> GetLatestAsync(string deviceId, CancellationToken ct = default)
		=> http.GetFromJsonAsync<UrbanData>($"devices/{deviceId}/latest", ct);

	public Task<UrbanDeviceList?> GetDevicesAsync(CancellationToken ct = default)
		=> http.GetFromJsonAsync<UrbanDeviceList>("devices", ct);

	// Urban Sense accepteert maximaal 500 per request.
	public Task<UrbanTelemetry?> GetTelemetryAsync(string deviceId, int limit, CancellationToken ct = default)
		=> http.GetFromJsonAsync<UrbanTelemetry>($"devices/{deviceId}/telemetry?limit={limit}", ct);
}

public record UrbanDeviceList(List<UrbanDeviceRef> devices);

public record UrbanDeviceRef(string deviceId);

// measurements: nieuwste eerst, zoals Urban Sense ze teruggeeft.
public record UrbanTelemetry(string deviceId, string deviceName, List<UrbanMeasurement> measurements);

public record UrbanMeasurement(DateTime timestamp, int msgCount, double temperature, double pressure, double humidity);