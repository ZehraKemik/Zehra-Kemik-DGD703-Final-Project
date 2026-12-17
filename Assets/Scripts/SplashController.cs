using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SplashController : MonoBehaviour
{
    [SerializeField] private CanvasGroup screenGroup;
    [SerializeField] private CanvasGroup logoGroup;
    [SerializeField] private RectTransform logo;
    [SerializeField] private RectTransform loadingBar;
    [SerializeField] private Image loadingFill;
    [SerializeField] private string nextScene = "MainMenu";
    [SerializeField] private float loadDuration = 3f;

    private void Start()
    {
        screenGroup.alpha = 1f;
        logoGroup.alpha = 0f;
        logo.localScale = Vector3.zero;
        loadingFill.fillAmount = 0f;
        // Playtest fix: bar colours now match the green palette (was orange on cream).
        loadingFill.color = new Color32(0xA8, 0xD5, 0xA2, 0xFF);
        Image track = loadingBar.GetComponent<Image>();
        if (track != null) track.color = new Color32(0x1F, 0x40, 0x36, 0xFF);

        DOTween.Sequence()
            .SetUpdate(true)
            .Append(logoGroup.DOFade(1f, 0.8f))
            .Join(logo.DOScale(1f, 0.8f).SetEase(Ease.OutBack))
            .Append(loadingFill.DOFillAmount(1f, loadDuration).SetEase(Ease.Linear))
            .Append(loadingBar.DOPunchScale(new Vector3(0.08f, 0.5f, 0f), 0.4f, 8, 0.8f))
            .Join(logo.DOPunchScale(Vector3.one * 0.15f, 0.4f, 8, 0.8f))
            .AppendInterval(0.2f)
            .Append(screenGroup.DOFade(0f, 0.5f))
            .OnComplete(LoadNextScene);
    }

    private void OnDestroy()
    {
        DOTween.Kill(logoGroup);
        DOTween.Kill(logo);
        DOTween.Kill(loadingFill);
        DOTween.Kill(loadingBar);
        DOTween.Kill(screenGroup);
    }

    private void LoadNextScene()
    {
        SceneManager.LoadScene(nextScene);
    }
}
