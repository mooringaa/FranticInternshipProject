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

    [SerializeField] private Color color;
    
    private int level = 0;
    
    private float currentAmount = 0;
    
    private Coroutine routine;


    void OnEnable()
    {
        InitColor();
        level = 0;
        currentAmount = 0;
        bar.fillAmount = currentAmount;
        UpdateLevel(level);
    }

    void InitColor()
    {
        circle_1.color = color;
        circle_2.color = color;
        circle_3.color = color;
        
        bar.color = color;
        bar_fill.color = color;
        
        text_1.color = color;
        text_2.color = color;
    }
    public void UpdateProgress(float amount, float duration = 0.1f)
    {
        if (routine != null)
        {
            StopCoroutine(routine);
        }
        float target = currentAmount + amount;
        routine = StartCoroutine(FillRoutine(target, duration));
    }

    private IEnumerator FillRoutine(float target, float duration)
    {
        float time = 0;
        float tempAmount = currentAmount;
        float diff =  target - tempAmount;
        currentAmount = target;

        while (time < duration)
        {
            time += Time.deltaTime;
            float percent = time / duration;
            bar_fill.fillAmount = tempAmount + diff * percent;
            yield return null;
        }

        if (currentAmount >= 1)
        {
            LevelUpBar();
        }
    }
    public void LevelUpBar()
    {
        UpdateLevel(level+1);
        UpdateProgress(currentAmount);
    }

    public void UpdateLevel(int level)
    {
        this.level = level;
        text_1.text = this.level.ToString();
        text_2.text = (this.level+1).ToString();
        Debug.Log($"Level Up"+level);

    }
}
