using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class HeartUIElement : MonoBehaviour
{
    public HeartState HeartState { private set; get; }

    public Image heartImageComponent;
    public Sprite emptyHeathSprite;
    public Sprite filledHeathSprite;

    public void ChangeState(HeartState heartState)
    {
        HeartState = heartState;
        UpdateView();
    }

    public void UpdateView()
    {
        switch (HeartState)
        {
            case HeartState.Empty:
                ShowEmptyState();
                break;
            case HeartState.Filled:
                ShowFilledState();
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    private void ShowEmptyState()
    {
        heartImageComponent.sprite = emptyHeathSprite;
    }

    private void ShowFilledState()
    {
        heartImageComponent.sprite = filledHeathSprite;
    }
}

public enum HeartState
{
    Empty,
    Filled
}