using System.Threading;

public sealed class RequestHandle
{
    internal CancellationTokenSource TokenSource { get; } = new();

    internal bool IsCancelled;

    public void Cancel()
    {
        if (IsCancelled)
        {
            return;
        }

        IsCancelled = true;
        TokenSource.Cancel();
    }
}