using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerLevel : MonoBehaviour
{
    
    [SerializeField] public float levelUpThreshold;
    [SerializeField] public float currentLevelUpThreshold;
    [SerializeField] public float currentXP;
    
    private ProjectileShooter _projectileShooter;
    
    //public static PlayerLevelManager playerLevelManager;
    [SerializeField] public static int currentLevel = 0;
    // Start is called before the first frame update
    void Start()
    {
        _projectileShooter = GetComponent<ProjectileShooter>();
        
        //playerLevelManager = FindObjectOfType<PlayerLevelManager>();
        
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
        _projectileShooter.spawnTime -= _projectileShooter.spawnTime*0.1f;
        
        // if (currentLevel >= 5)
        // {
        //     
        // }
    }
}
