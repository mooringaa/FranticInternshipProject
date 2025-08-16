using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public abstract class UIPage : MonoBehaviour
{
    [Header("****Canvas Group****")]
    public CanvasGroup canvasGroup;

    public void Show()
    {
        ShowCanvas();
        OnShow();
    }

    public void Hide()
    {
        HideCanvas();
    }

    private void ShowCanvas()
    {
        gameObject.SetActive(true);
        canvasGroup.alpha = 1;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }

    private void HideCanvas()
    {
        gameObject.SetActive(false);
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    protected abstract void OnShow();
    protected abstract void OnHide();
}