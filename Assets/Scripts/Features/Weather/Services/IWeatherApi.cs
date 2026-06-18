using System.Threading;
using Cysharp.Threading.Tasks;

public interface IWeatherApi
{
    UniTask<WeatherModel> GetForecastAsync(
        CancellationToken cancellationToken);
}