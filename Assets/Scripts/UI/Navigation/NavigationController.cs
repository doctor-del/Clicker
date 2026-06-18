using UnityEngine;
using Zenject;

public class NavigationController : MonoBehaviour
{
    [SerializeField]
    private NavigationView _navigationView;

    [SerializeField]
    private ScreenView _clickerScreen;

    [SerializeField]
    private ScreenView _weatherScreen;

    [SerializeField]
    private ScreenView _dogsScreen;

    [Inject]
    private ClickerPresenter _clickerPresenter;

    [Inject]
    private WeatherPresenter _weatherPresenter;

    [Inject]
    private DogsPresenter _dogsPresenter;

    private NavigationPresenter _presenter;

    private void Awake()
    {
        _presenter = new NavigationPresenter(_clickerPresenter, _weatherPresenter, _dogsPresenter,
            _clickerScreen, _weatherScreen, _dogsScreen);

        _navigationView.ClickerClicked += _presenter.OpenClicker;
        _navigationView.WeatherClicked += _presenter.OpenWeather;
        _navigationView.DogsClicked += _presenter.OpenDogs;
    }

    private void Start()
    {
        _presenter.OpenClicker();
    }
}