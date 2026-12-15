using DG.Tweening;
using UnityEngine;

public class TitleBreathe : MonoBehaviour
{
    [SerializeField] private float scaleMultiplier = 1.05f;
    [SerializeField] private float duration = 1.8f;

    private void Start()
    {
        transform
            .DOScale(transform.localScale * scaleMultiplier, duration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true);
    }

    private void OnDestroy()
    {
        transform.DOKill();
    }
}
