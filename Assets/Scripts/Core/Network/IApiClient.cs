using System.Threading;
using Cysharp.Threading.Tasks;

public interface IApiClient
{
    UniTask<string> GetAsync(
        string url,
        CancellationToken cancellationToken);
}