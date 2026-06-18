using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

public class GetBreedsRequest : IRequest<List<DogBreedModel>>
{
    private readonly IDogsApi _dogsApi;

    public GetBreedsRequest(IDogsApi dogsApi)
    {
        _dogsApi = dogsApi;
    }

    public UniTask<List<DogBreedModel>> ExecuteAsync(CancellationToken cancellationToken)
    {
        return _dogsApi.GetBreedsAsync(cancellationToken);
    }
}