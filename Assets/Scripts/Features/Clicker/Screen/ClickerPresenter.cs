using Cysharp.Threading.Tasks;
using System.Threading;

public class ClickerPresenter : IScreenPresenter
{
    private readonly ClickerView _view;
    private readonly ClickerConfig _config;

    private ClickerModel _model;

    private CancellationTokenSource _cts;

    public ClickerPresenter(ClickerView view, ClickerConfig config)
    {
        _view = view;
        _config = config;
        _model = new ClickerModel(_config.MaxEnergy);

        _view.Clicked += OnClick;
    }

    public void Open()
    {
        _cts = new CancellationTokenSource();
        UpdateView();
        AutoClickLoop(_cts.Token).Forget();
        EnergyLoop(_cts.Token).Forget();
    }

    public void Close()
    {
        _cts?.Cancel();
    }

    private void OnClick()
    {
        if (_model.TryClick(_config.CurrencyPerClick, _config.EnergyCostPerClick))
        {
            _view.PlayClickAnimation();
            _view.PlayParticles();
            _view.PlaySound();
            _view.SpawnCurrencyText(_config.CurrencyPerClick);
            UpdateView();
        }
    }

    private async UniTaskVoid AutoClickLoop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            await UniTask.Delay((int)(_config.AutoClickInterval * 1000), cancellationToken: token);
            OnClick();
        }
    }

    private async UniTaskVoid EnergyLoop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            await UniTask.Delay((int)(_config.EnergyRegenInterval * 1000), cancellationToken: token);
            _model.AddEnergy(_config.EnergyRegenAmount, _config.MaxEnergy);
            UpdateView();
        }
    }

    private void UpdateView()
    {
        _view.SetCurrency(_model.Currency);
        _view.SetEnergy(_model.Energy, _config.MaxEnergy, _model.Energy > 0);
        _view.SetButtonInteractable(_model.Energy >= _config.EnergyCostPerClick);
    }
}