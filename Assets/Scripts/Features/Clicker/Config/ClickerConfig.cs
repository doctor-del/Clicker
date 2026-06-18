using UnityEngine;

[CreateAssetMenu(fileName = "ClickerConfig", menuName = "Configs/Clicker Config")]
public class ClickerConfig : ScriptableObject
{
    [Header("Currency")]
    public int CurrencyPerClick = 1;

    [Header("Energy")]
    public int EnergyCostPerClick = 1;
    public int MaxEnergy = 1000;

    [Header("Auto Click")]
    public int AutoClickAmount = 1;
    public float AutoClickInterval = 3f;

    [Header("Energy Regen")]
    public int EnergyRegenAmount = 10;
    public float EnergyRegenInterval = 10f;
}