using System;
using Cysharp.Threading.Tasks;

internal sealed class QueuedRequestItem<T> : IQueuedRequest
{
    private readonly IRequest<T> _request;

    private readonly UniTaskCompletionSource<T> _completionSource;

    public RequestHandle Handle { get; }

    public QueuedRequestItem(
        IRequest<T> request,
        RequestHandle handle,
        UniTaskCompletionSource<T> completionSource)
    {
        _request = request;
        Handle = handle;
        _completionSource = completionSource;
    }

    public async UniTask ExecuteAsync()
    {
        if (Handle.IsCancelled)
        {
            _completionSource.TrySetCanceled();
            return;
        }

        try
        {
            var result = await _request.ExecuteAsync(Handle.TokenSource.Token);
            _completionSource.TrySetResult(result);
        }
        catch (OperationCanceledException)
        {
            _completionSource.TrySetCanceled();
        }
        catch (Exception ex)
        {
            _completionSource.TrySetException(ex);
        }
    }

    public void Cancel()
    {
        Handle.Cancel();
        _completionSource.TrySetCanceled();
    }
}