using Cysharp.Threading.Tasks;

internal interface IQueuedRequest
{
    RequestHandle Handle { get; }

    UniTask ExecuteAsync();

    void Cancel();
}