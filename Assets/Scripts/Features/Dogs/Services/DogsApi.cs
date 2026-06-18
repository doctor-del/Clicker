using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;

public class DogsApi : IDogsApi
{
    private const string BaseUrl = "https://dogapi.dog/api/v2";

    private readonly IApiClient _apiClient;

    public DogsApi(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async UniTask<List<DogBreedModel>> GetBreedsAsync(CancellationToken token)
    {
        try
        {
            var json = await _apiClient.GetAsync($"{BaseUrl}/breeds", token);
            var data = JsonConvert.DeserializeObject<BreedsResponseData>(json);
            return data.data.Take(10).Select(Map).ToList();
        }
        catch (OperationCanceledException)
        {
            throw;
        }
    }

    public async UniTask<DogBreedModel> GetBreedAsync(string breedId, CancellationToken token)
    {
        try
        {
            var json = await _apiClient.GetAsync($"{BaseUrl}/breeds/{breedId}", token);
            var data = JsonConvert.DeserializeObject<BreedDetailsResponseData>(json);
            return Map(data.Data);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
    }

    private DogBreedModel Map(BreedData data)
    {
        return new DogBreedModel
        {
            Id = data.id,
            Name = data.attributes.name,
            Description = data.attributes.description
        };
    }
}