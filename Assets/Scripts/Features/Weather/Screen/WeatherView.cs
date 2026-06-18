using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WeatherView : MonoBehaviour
{
    [SerializeField]
    private TMP_Text _weatherText;

    [SerializeField]
    private Image _weatherIcon;

    public void SetTemperature(string dayName, int temperature)
    {
        _weatherText.text = $"{dayName} - {temperature}F";
    }

    public void SetIcon(Sprite sprite)
    {
        _weatherIcon.sprite = sprite;
    }

    public void ShowLoading()
    {
        _weatherText.text = "Loading...";
    }
}