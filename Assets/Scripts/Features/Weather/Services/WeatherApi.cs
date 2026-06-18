using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;

public class WeatherApi : IWeatherApi
{
    private const string Url = "https://api.weather.gov/gridpoints/TOP/32,81/forecast";

    private readonly IApiClient _apiClient;

    public WeatherApi(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async UniTask<WeatherModel> GetForecastAsync(CancellationToken cancellationToken)
    {
        try
        {
            var json = await _apiClient.GetAsync(Url, cancellationToken);
            var data = JsonConvert.DeserializeObject<WeatherResponseData>(json);
            var today = data.properties.periods[0];

            return new WeatherModel
            {
                DayName = today.name,
                Temperature = today.temperature,
                IconUrl = today.icon
            };
        }
        catch (OperationCanceledException)
        {
            throw;
        }
    }
}