using DG.Tweening;
using TMPro;
using UnityEngine;
using Zenject;

public class FlyTextView : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;

    private Sequence _sequence;

    private Pool _pool;

    [Inject]
    public void Constract(Pool pool)
    {
        _pool = pool;
    }

    public void Play(string value)
    {
        _text.text = value;
        transform.localScale = Vector3.one;
        var rect = (RectTransform)transform;
        var startPosition = rect.anchoredPosition;

        _sequence?.Kill();
        _sequence = DOTween.Sequence();
        _sequence.Append(((RectTransform)transform).DOAnchorPosY(startPosition.y + 160f, 1.25f));
        _sequence.Join(transform.DOScale(1.2f, 0.2f));
        _sequence.OnComplete(() =>
        {
            _sequence = null;
            _pool.Despawn(this);
        });
    }

    public class Pool : MonoMemoryPool<FlyTextView>
    {
        protected override void OnSpawned(FlyTextView item)
        {
            item.gameObject.SetActive(true);
        }

        protected override void OnDespawned(FlyTextView item)
        {
            item.gameObject.SetActive(false);
        }
    }
}