using System.Threading;
using Cysharp.Threading.Tasks;

public interface IRequest<TResponse>
{
    UniTask<TResponse> ExecuteAsync(
        CancellationToken cancellationToken);
}