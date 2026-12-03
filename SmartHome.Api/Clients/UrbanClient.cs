namespace SmartHome.Api.Clients;

public class UrbanClient
{
	private readonly HttpClient _client;

	public UrbanClient(HttpClient client, IConfiguration configuration)
	{
		_client = client;
		_client.BaseAddress = new Uri("https://urban-sense-api.azure-api.net/urban-sense/");
		_client.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", configuration["UrbanSense:Key"]);
	}

	public Task<UrbanData?> GetUrbanData(string endpoint)
	{
		return _client.GetFromJsonAsync<UrbanData>("devices/" + endpoint);
	}
		
	// {
	// "deviceId": "urban-sense-rijswijk-01",
	// "deviceName": "Meetpunt 01",
	// "msgCount": 42,
	// "timestamp": "2026-09-11T14:59:14.000Z",
	// "temperature": 22.04,
	// "temperatureUnit": "C",
	// "pressure": 1021.32,
	// "pressureUnit": "hPa",
	// "humidity": 67.36,
	// "humidityUnit": "percent"
	// }

	public record UrbanData(
		string DeviceId,
		string DeviceName,
		int MsgCount,
		DateTime Timestamp,
		double Temperature,
		string TemperatureUnit,
		double Pressure,
		string PressureUnit,
		double Humidity,
		String HumidityUnit);
}