using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerLevel : MonoBehaviour
{
    [SerializeField] private int currentLevel;
    [SerializeField] public float levelUpThreshold;
    [SerializeField] public float currentLevelUpThreshold;
    [SerializeField] public float currentXP;
    
    // Start is called before the first frame update
    void Start()
    {
        currentLevelUpThreshold = 30;
        currentLevel = 0;
        currentXP = 0;
    }



    // Update is called once per frame
    public void LevelUp()
    {
        currentLevelUpThreshold = levelUpThreshold;
        currentLevel++;
        levelUpThreshold += currentLevelUpThreshold + (currentLevelUpThreshold * 0.17f);
    }
}
