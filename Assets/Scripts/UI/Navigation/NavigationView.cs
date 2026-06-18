using System;
using UnityEngine;
using UnityEngine.UI;

public class NavigationView : MonoBehaviour
{
    [SerializeField]
    private Button _clickerButton;

    [SerializeField]
    private Button _weatherButton;

    [SerializeField]
    private Button _dogsButton;

    public event Action ClickerClicked;
    public event Action WeatherClicked;
    public event Action DogsClicked;

    private void Awake()
    {
        _clickerButton.onClick.AddListener(() => ClickerClicked?.Invoke());

        _weatherButton.onClick.AddListener(() => WeatherClicked?.Invoke());

        _dogsButton.onClick.AddListener(() => DogsClicked?.Invoke());
    }
}