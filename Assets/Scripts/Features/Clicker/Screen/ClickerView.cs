using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;
using DG.Tweening;
using Zenject;

public class ClickerView : MonoBehaviour
{
    [SerializeField] private TMP_Text _currencyText;
    [SerializeField] private TMP_Text _energyText;
    [SerializeField] private Button _clickButton;

    [SerializeField] private ParticleSystem _clickParticles;

    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _clickClip;

    public event Action Clicked;

    private FlyTextView.Pool _flyTextPool;

    [Inject]
    public void Construct(FlyTextView.Pool flyTextPool)
    {
        _flyTextPool = flyTextPool;
    }

    private void Awake()
    {
        _clickButton.onClick.AddListener(OnClick);
    }

    private void OnDestroy()
    {
        _clickButton.onClick.RemoveListener(OnClick);
    }

    private void OnClick()
    {
        Clicked?.Invoke();
    }

    public void SetCurrency(int value)
    {
        _currencyText.text = $"{value}";
    }

    public void SetEnergy(int value, int maxValue, bool isEnough)
    {
        _energyText.text = $"{value} / {maxValue}";
        _energyText.color = new Color(!isEnough ? 0.75f : 0, isEnough ? 0.75f : 0, 0);
    }

    public void SetButtonInteractable(bool interactable)
    {
        _clickButton.interactable = interactable;
    }

    public void PlayClickAnimation()
    {
        _clickButton.transform.DOPunchScale(Vector3.one * 0.15f, 0.2f, 8, 1f);
    }

    public void SpawnCurrencyText(int amount)
    {
        var flyText = _flyTextPool.Spawn();
        flyText.transform.position = _clickButton.transform.position;
        flyText.Play($"+{amount}");
    }

    public void PlayParticles()
    {
        _clickParticles.Play();
    }

    public void PlaySound()
    {
        _audioSource.PlayOneShot(_clickClip);
    }
}