using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class SettingsPanel : MonoBehaviour
{
    private const string VolumeKey = "Settings.Volume";
    private const string MusicKey = "Settings.Music";
    private const string QualityKey = "Settings.Quality";

    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RectTransform window;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private Dropdown qualityDropdown;
    [SerializeField] private AudioSource musicSource;

    private void Awake()
    {
        float volume = PlayerPrefs.GetFloat(VolumeKey, 1f);
        volumeSlider.minValue = 0f;
        volumeSlider.maxValue = 1f;
        volumeSlider.SetValueWithoutNotify(volume);
        AudioListener.volume = volume;

        bool musicOn = PlayerPrefs.GetInt(MusicKey, 1) == 1;
        musicToggle.SetIsOnWithoutNotify(musicOn);
        ApplyMusic(musicOn);

        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(new List<string>(QualitySettings.names));
        int quality = Mathf.Clamp(PlayerPrefs.GetInt(QualityKey, QualitySettings.GetQualityLevel()), 0, QualitySettings.names.Length - 1);
        qualityDropdown.SetValueWithoutNotify(quality);
        QualitySettings.SetQualityLevel(quality, true);

        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        musicToggle.onValueChanged.AddListener(OnMusicChanged);
        qualityDropdown.onValueChanged.AddListener(OnQualityChanged);

        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    private void OnDestroy()
    {
        DOTween.Kill(canvasGroup);
        DOTween.Kill(window);
    }

    public void Open()
    {
        DOTween.Kill(canvasGroup);
        DOTween.Kill(window);
        canvasGroup.blocksRaycasts = true;
        canvasGroup.interactable = true;
        window.localScale = Vector3.one * 0.7f;
        canvasGroup.DOFade(1f, 0.25f).SetUpdate(true);
        window.DOScale(1f, 0.4f).SetEase(Ease.OutBack).SetUpdate(true);
    }

    public void Close()
    {
        DOTween.Kill(canvasGroup);
        DOTween.Kill(window);
        canvasGroup.interactable = false;
        window.DOScale(0.85f, 0.15f).SetEase(Ease.InQuad).SetUpdate(true);
        canvasGroup.DOFade(0f, 0.15f).SetUpdate(true).OnComplete(() => canvasGroup.blocksRaycasts = false);
    }

    private void OnVolumeChanged(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat(VolumeKey, value);
    }

    private void OnMusicChanged(bool isOn)
    {
        ApplyMusic(isOn);
        PlayerPrefs.SetInt(MusicKey, isOn ? 1 : 0);
    }

    private void OnQualityChanged(int index)
    {
        QualitySettings.SetQualityLevel(index, true);
        PlayerPrefs.SetInt(QualityKey, index);
    }

    private void ApplyMusic(bool isOn)
    {
        if (musicSource != null)
        {
            musicSource.mute = !isOn;
        }
    }
}
