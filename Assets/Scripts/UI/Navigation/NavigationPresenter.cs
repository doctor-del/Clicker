public class NavigationPresenter
{
    private readonly ClickerPresenter _clickerPresenter;
    private readonly WeatherPresenter _weatherPresenter;
    private readonly DogsPresenter _dogsPresenter;

    private readonly ScreenView _clickerScreen;
    private readonly ScreenView _weatherScreen;
    private readonly ScreenView _dogsScreen;

    private IScreenPresenter _currentPresenter;

    public NavigationPresenter(ClickerPresenter clickerPresenter, WeatherPresenter weatherPresenter, DogsPresenter dogsPresenter,
        ScreenView clickerScreen, ScreenView weatherScreen, ScreenView dogsScreen)
    {
        _clickerPresenter = clickerPresenter;
        _weatherPresenter = weatherPresenter;
        _dogsPresenter = dogsPresenter;

        _clickerScreen = clickerScreen;
        _weatherScreen = weatherScreen;
        _dogsScreen = dogsScreen;
    }

    public void OpenClicker()
    {
        SwitchTo(_clickerPresenter, _clickerScreen);
    }

    public void OpenWeather()
    {
        SwitchTo(_weatherPresenter, _weatherScreen);
    }

    public void OpenDogs()
    {
        SwitchTo(_dogsPresenter, _dogsScreen);
    }

    private void SwitchTo(IScreenPresenter presenter, ScreenView screen)
    {
        _currentPresenter?.Close();

        _clickerScreen.Hide();
        _weatherScreen.Hide();
        _dogsScreen.Hide();

        screen.Show();
        presenter.Open();

        _currentPresenter = presenter;
    }
}