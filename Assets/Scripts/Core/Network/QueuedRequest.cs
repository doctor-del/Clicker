using Cysharp.Threading.Tasks;

public sealed class QueuedRequest<T>
{
    public RequestHandle Handle { get; }

    public UniTask<T> Task { get; }

    public QueuedRequest(
        RequestHandle handle,
        UniTask<T> task)
    {
        Handle = handle;
        Task = task;
    }
}