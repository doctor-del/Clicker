using System.Collections.Generic;
using Cysharp.Threading.Tasks;

public class RequestQueueService : IRequestQueue
{
    private readonly List<IQueuedRequest> _pendingRequests = new();

    private bool _isProcessing;

    public QueuedRequest<T> Enqueue<T>(IRequest<T> request)
    {
        var handle = new RequestHandle();
        var completionSource = new UniTaskCompletionSource<T>();
        var item = new QueuedRequestItem<T>(request, handle, completionSource);

        _pendingRequests.Add(item);
        ProcessQueue().Forget();
        return new QueuedRequest<T>(handle, completionSource.Task);
    }

    public void Cancel(RequestHandle handle)
    {
        if (handle == null)
        {
            return;
        }

        handle.Cancel();
        var request = _pendingRequests.Find(x => x.Handle == handle);
        if (request != null)
        {
            request.Cancel();
            _pendingRequests.Remove(request);
        }
    }

    private async UniTaskVoid ProcessQueue()
    {
        if (_isProcessing)
            return;

        _isProcessing = true;
        while (_pendingRequests.Count > 0)
        {
            var request = _pendingRequests[0];
            _pendingRequests.RemoveAt(0);
            if (request.Handle.IsCancelled)
            {
                continue;
            }
            await request.ExecuteAsync();
        }
        _isProcessing = false;
    }
}