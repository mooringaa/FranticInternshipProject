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
