using UnityEngine;
using Zenject;

public class MainSceneInstaller : MonoInstaller
{
    [SerializeField] private WeatherView _weatherView;
    [SerializeField] private DogsView _dogsView;

    [SerializeField] private ClickerView _clickerView;
    [SerializeField] private ClickerConfig _clickerConfig;

    [SerializeField] private FlyTextView _flyTextPrefab;
    [SerializeField] private Transform _flyTextRoot;

    public override void InstallBindings()
    {
        Container.Bind<IRequestQueue>()
            .To<RequestQueueService>()
            .AsSingle();

        Container.Bind<IApiClient>()
            .To<ApiClient>()
            .AsSingle();

        Container.Bind<IWeatherApi>()
            .To<WeatherApi>()
            .AsSingle();

        Container.Bind<ImageLoader>()
            .AsSingle();

        Container.Bind<ClickerPresenter>()
            .AsSingle();

        Container.Bind<WeatherPresenter>()
            .AsSingle();

        Container.Bind<WeatherView>()
            .FromInstance(_weatherView)
            .AsSingle();

        Container.Bind<DogsPresenter>()
            .AsSingle();

        Container.Bind<DogsView>()
            .FromInstance(_dogsView)
            .AsSingle();

        Container.Bind<IDogsApi>()
            .To<DogsApi>()
            .AsSingle();

        Container.BindInstance(_clickerView);

        Container.BindInstance(_clickerConfig);

        Container.BindMemoryPool<FlyTextView, FlyTextView.Pool>()
            .WithInitialSize(10)
            .FromComponentInNewPrefab(_flyTextPrefab)
            .UnderTransform(_flyTextRoot);
    }
}