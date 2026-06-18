public class BreedsResponseData
{
    public BreedData[] data;
}

public class BreedDetailsResponseData
{
    public BreedData Data;
}

public class BreedData
{
    public string id;
    public BreedAttributesData attributes;
}

public class BreedAttributesData
{
    public string name;
    public string description;
}