using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.Networking;

public class ApiClient : IApiClient
{
    public async UniTask<string> GetAsync(string url, CancellationToken cancellationToken)
    {
        using var request = UnityWebRequest.Get(url);
        await request.SendWebRequest().WithCancellation(cancellationToken);

        if (request.result != UnityWebRequest.Result.Success)
        {
            throw new UnityWebRequestException(request);
        }
        return request.downloadHandler.text;
    }
}