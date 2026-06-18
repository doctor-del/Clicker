using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class ImageLoader
{
    private readonly Dictionary<string, Sprite> _cache = new();

    public async UniTask<Sprite> LoadSpriteAsync(string url, CancellationToken cancellationToken)
    {
        if (_cache.TryGetValue(url, out var sprite))
        {
            return sprite;
        } else
        {
            using var request = UnityWebRequestTexture.GetTexture(url);
            await request.SendWebRequest().WithCancellation(cancellationToken);
            if (request.result != UnityWebRequest.Result.Success)
            {
                throw new UnityWebRequestException(request);
            }
            var texture = DownloadHandlerTexture.GetContent(request);
            sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
            _cache.Add(url, sprite);
            return sprite;
        }
    }
}