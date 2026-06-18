public interface IRequestQueue
{
    QueuedRequest<T> Enqueue<T>(IRequest<T> request);

    void Cancel(RequestHandle handle);
}