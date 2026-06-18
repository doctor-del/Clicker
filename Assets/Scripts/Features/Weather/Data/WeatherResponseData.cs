public class WeatherResponseData
{
    public WeatherPropertiesData properties;
}

public class WeatherPropertiesData
{
    public WeatherPeriodData[] periods;
}

public class WeatherPeriodData
{
    public string name;
    public int temperature;
    public string icon;
}