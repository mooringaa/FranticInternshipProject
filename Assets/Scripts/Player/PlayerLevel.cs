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
    private PlayerHealth _playerHealth;
    private ProjectileShooter _projectileShooter;
    
    public static PlayerLevelManager playerLevelManager;
    [SerializeField] public int currentLevel = 0;

    public static int oldLevel;
    // Start is called before the first frame update
    void Start()
    {
        _projectileShooter = GetComponent<ProjectileShooter>();
        _playerHealth = GetComponent<PlayerHealth>();
        playerLevelManager = FindObjectOfType<PlayerLevelManager>();
        
        currentLevelUpThreshold = 30;
        currentLevel = 0;
        currentXP = 0;
        
    }



    // Update is called once per frame
    public void LevelUp()
    {
        currentLevelUpThreshold = (currentLevelUpThreshold*2);
        oldLevel = currentLevel;
        currentLevel++;
        playerLevelManager.CurrentLevel = currentLevel;
        levelUpThreshold += currentLevelUpThreshold + (currentLevelUpThreshold * 0.17f);
        _projectileShooter.spawnTime -= _projectileShooter.spawnTime*0.2f;
        _playerHealth.RenewHealth();
        // if (currentLevel >= 5)
        // {
        //     
        // }
    }
}
