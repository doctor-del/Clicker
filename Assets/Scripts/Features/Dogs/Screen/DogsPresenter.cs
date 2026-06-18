using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

public class DogsPresenter : IScreenPresenter
{
    private readonly DogsView _view;
    private readonly IDogsApi _dogsApi;
    private readonly IRequestQueue _requestQueue;

    private RequestHandle _breedsHandle;
    private RequestHandle _breedInfoHandle;

    private List<DogBreedModel> _breeds;

    public DogsPresenter(DogsView view, IDogsApi dogsApi, IRequestQueue requestQueue)
    {
        _view = view;
        _dogsApi = dogsApi;
        _requestQueue = requestQueue;
        _view.BreedClicked += OnBreedClicked;
    }

    public void Open()
    {
        LoadBreedsAsync().Forget();
    }

    public void Close()
    {
        _requestQueue.Cancel(_breedsHandle);
        _requestQueue.Cancel(_breedInfoHandle);
        _view.ShowLoader(false);
        _view.Clear();
        _view.HidePopup();
    }

    private async UniTaskVoid LoadBreedsAsync()
    {
        try
        {
            _view.ShowLoader(true);

            var queuedRequest = _requestQueue.Enqueue(new GetBreedsRequest(_dogsApi));
            _breedsHandle = queuedRequest.Handle;
            _breeds = await queuedRequest.Task;

            _view.Clear();
            for (int i = 0; i < _breeds.Count; i++)
            {
                var breed = _breeds[i];
                _view.AddBreed(i + 1, breed.Id, breed.Name);
            }
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        finally
        {
            _view.ShowLoader(false);
        }
    }

    private void OnBreedClicked(string breedId)
    {
        _requestQueue.Cancel(_breedInfoHandle);
        LoadBreedAsync(breedId).Forget();
    }

    private async UniTaskVoid LoadBreedAsync(string breedId)
    {
        try
        {
            _view.ShowBreedLoader(breedId, true);

            var queuedRequest = _requestQueue.Enqueue(new GetBreedInfoRequest(_dogsApi, breedId));
            _breedInfoHandle = queuedRequest.Handle;
            var breed = await queuedRequest.Task;

            _view.ShowPopup(breed.Name, breed.Description);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        finally
        {
            _view.ShowBreedLoader(breedId, false);
        }
    }
}