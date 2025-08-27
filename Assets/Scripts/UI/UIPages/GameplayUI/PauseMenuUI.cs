using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PauseMenuUI : UIPage
{
    
    public Button continueButton;
    public Button restartButton;
    public Toggle godModeToggle;
    public Slider soundVolumeSlider;
    public Slider musicVolumeSlider;

    public Button nextTrackButton;
    public Button previousTrackButton;

    public event Action OnContinueButtonClicked;
    public event Action OnRestartButtonClicked;

    private void Awake()
    {
        SubscribeEvents();
    }

    private void SubscribeEvents()
    {
        continueButton.onClick.AddListener(ContinueButtonClicked);
        restartButton.onClick.AddListener(RestartButtonClicked);

        nextTrackButton.onClick.AddListener(() => MusicManager.NextTrack());
        previousTrackButton.onClick.AddListener(() => MusicManager.PreviousTrack());

        musicVolumeSlider.onValueChanged.AddListener((v) => MusicManager.SetVolume(v));
        musicVolumeSlider.value = 1f;
        
        musicVolumeSlider.onValueChanged.AddListener((v) => MusicManager.SetVolume(v));
        musicVolumeSlider.value = 1f;

        soundVolumeSlider.onValueChanged.AddListener((v) => SoundManager.SetVolume(v));
        soundVolumeSlider.value = 1f;
    }

    private void ContinueButtonClicked()
    {
        SoundManager.PlaySound(SoundType.ClickButton);
        OnContinueButtonClicked?.Invoke();
    }

    private void RestartButtonClicked()
    {
        SoundManager.PlaySound(SoundType.ClickButton);
        OnRestartButtonClicked?.Invoke();
    }

    protected override void OnShow()
    {
    }

    protected override void OnHide()
    {
    }
    
    private void UnsubscribeEvents()
    {
        continueButton.onClick.RemoveListener(ContinueButtonClicked);
        restartButton.onClick.RemoveListener(RestartButtonClicked);

        nextTrackButton.onClick.RemoveAllListeners();
        previousTrackButton.onClick.RemoveAllListeners();
        musicVolumeSlider.onValueChanged.RemoveAllListeners();
        
        soundVolumeSlider.onValueChanged.RemoveAllListeners();
    }

    private void Show()
    {
        gameObject.SetActive(true);
        canvasGroup.alpha = 1;
        canvasGroup.blocksRaycasts = true;
        canvasGroup.interactable = true;
    }
    
    
    private void Hide()
    {
        gameObject.SetActive(false);
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }
}
