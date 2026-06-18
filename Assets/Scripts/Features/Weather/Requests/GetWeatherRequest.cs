using System.Threading;
using Cysharp.Threading.Tasks;

public class GetWeatherRequest : IRequest<WeatherModel>
{
    private readonly IWeatherApi _weatherApi;

    public GetWeatherRequest(IWeatherApi weatherApi)
    {
        _weatherApi = weatherApi;
    }

    public UniTask<WeatherModel> ExecuteAsync(CancellationToken cancellationToken)
    {
        return _weatherApi.GetForecastAsync(cancellationToken);
    }
}