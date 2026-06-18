using System.Threading;
using Cysharp.Threading.Tasks;

public class GetBreedInfoRequest : IRequest<DogBreedModel>
{
    private readonly IDogsApi _dogsApi;
    private readonly string _breedId;

    public GetBreedInfoRequest(IDogsApi dogsApi, string breedId)
    {
        _dogsApi = dogsApi;
        _breedId = breedId;
    }

    public UniTask<DogBreedModel> ExecuteAsync(CancellationToken cancellationToken)
    {
        return _dogsApi.GetBreedAsync(_breedId, cancellationToken);
    }
}