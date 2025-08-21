using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuUI : UIPage
{
    public Button playButton;

    public event Action OnPlayButtonClicked;

    private void Awake()
    {
        SubscribeEvents();
    }

    private void SubscribeEvents()
    {
        playButton.onClick.AddListener(PlayButtonClicked);
    }

    private void PlayButtonClicked()
    {
        SoundManager.PlaySound(SoundType.ClickBigButton);
        OnPlayButtonClicked?.Invoke();
    }

    protected override void OnShow()
    {
    }

    protected override void OnHide()
    {
    }
}