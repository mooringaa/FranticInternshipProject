using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ProgressBar : MonoBehaviour
{
    private Collect _collect;
    private PlayerLevel _playerLevel;
    
    [SerializeField] TextMeshProUGUI text_1;
    [SerializeField] TextMeshProUGUI text_2;
    
    [SerializeField]
    Image circle_1;
    [SerializeField]
    Image circle_2;
    [SerializeField]
    Image circle_3;
    
    [SerializeField] Image bar;
    [SerializeField] private Image bar_fill;

    private Coroutine routine;


    public void UpdateProgress(float amount, float duration = 0.1f)
    {
        if (routine != null)
        {
            StopCoroutine(routine);
        }
    }

    public void LevelUpBar()
    {
        UpdateLevel();
    }

    public void UpdateLevel()
    {
        text_1.text = _playerLevel.currentLevel.ToString();
    }
}
