public class ClickerModel
{
    public int Currency { get; private set; }

    public int Energy { get; private set; }

    public ClickerModel(int startEnergy)
    {
        Energy = startEnergy;
    }

    public bool TryClick(int currencyReward, int energyCost)
    {
        if (Energy < energyCost)
        {
            return false;
        }

        Energy -= energyCost;
        Currency += currencyReward;
        return true;
    }

    public void AddCurrency(int amount)
    {
        Currency += amount;
    }

    public void AddEnergy(int amount, int maxEnergy)
    {
        Energy += amount;
        if (Energy > maxEnergy)
        {
            Energy = maxEnergy;
        }
    }
}