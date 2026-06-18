using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

public interface IDogsApi
{
    UniTask<List<DogBreedModel>> GetBreedsAsync(CancellationToken token);

    UniTask<DogBreedModel> GetBreedAsync(string breedId, CancellationToken token);
}