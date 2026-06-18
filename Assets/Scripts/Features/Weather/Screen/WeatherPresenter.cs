using Cysharp.Threading.Tasks;
using System;
using System.Threading;

public class WeatherPresenter : IScreenPresenter
{
    private readonly WeatherView _view;
    private readonly IRequestQueue _requestQueue;
    private readonly IWeatherApi _weatherApi;
    private readonly ImageLoader _imageLoader;

    private CancellationTokenSource _refreshCts;
    private QueuedRequest<WeatherModel> _currentRequest;

    public WeatherPresenter(WeatherView view, IRequestQueue requestQueue, IWeatherApi weatherApi, ImageLoader imageLoader)
    {
        _view = view;
        _requestQueue = requestQueue;
        _weatherApi = weatherApi;
        _imageLoader = imageLoader;
    }

    public void Open()
    {
        _refreshCts = new CancellationTokenSource();
        RefreshLoop(_refreshCts.Token).Forget();
    }

    public void Close()
    {
        _refreshCts?.Cancel();
        if (_currentRequest != null)
        {
            _requestQueue.Cancel(_currentRequest.Handle);
        }
    }

    private async UniTaskVoid RefreshLoop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            await RefreshWeather();
            await UniTask.Delay(5000, cancellationToken: token);
        }
    }

    private async UniTask RefreshWeather()
    {
        _view.ShowLoading();
        _currentRequest = _requestQueue.Enqueue(new GetWeatherRequest(_weatherApi));

        try
        {
            var weather = await _currentRequest.Task;
            _view.SetTemperature(weather.DayName, weather.Temperature);
            var sprite = await _imageLoader.LoadSpriteAsync(weather.IconUrl, CancellationToken.None);
            _view.SetIcon(sprite);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
    }
}