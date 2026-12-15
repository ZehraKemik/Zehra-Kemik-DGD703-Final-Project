using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonPunch : MonoBehaviour
{
    [SerializeField] private float punchStrength = 0.2f;
    [SerializeField] private float duration = 0.25f;

    private Button button;
    private Vector3 startScale;

    private void Awake()
    {
        button = GetComponent<Button>();
        startScale = transform.localScale;
        button.onClick.AddListener(Punch);
    }

    private void OnDestroy()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(Punch);
        }
        transform.DOKill();
    }

    private void Punch()
    {
        transform.DOKill();
        transform.localScale = startScale;
        transform.DOPunchScale(Vector3.one * punchStrength, duration, 8, 0.8f).SetUpdate(true);
    }
}
