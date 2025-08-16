using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerLevel : MonoBehaviour
{
    
    [Header("****References****")]
    public ProjectileShooter projectileShooter;
    public static PlayerManager playerManager;
    
    [Header("****PlayerLevel Attributes****")]

    public float baseLevelUpThreshold;
    [SerializeField] public float currentLevelUpThreshold;
    [SerializeField] public float currentXP;
    
    [SerializeField] public int currentLevel = 0;

    public int oldLevel;

    public event Action<int> PlayerCurrentLevelChanged;
    public event Action<float> CurrentPlayerXpChanged;
    public event Action<float> CurrentLevelUpThresholdChanged;
    
    private Gem _gem;

    
    private void Start()
    {
        projectileShooter = GetComponent<ProjectileShooter>();
        playerManager = FindObjectOfType<PlayerManager>();

        baseLevelUpThreshold = 40;
        currentLevel = 1;
        currentXP = 0;
        currentLevelUpThreshold = baseLevelUpThreshold;
    }

    public void CollectGem()
    {

        _gem = FindObjectOfType<Gem>();

        Debug.Log("Collected gem!");
        currentXP += _gem.gemXpValue;
        CurrentPlayerXpChanged?.Invoke(currentXP);
        
        if (currentXP >= currentLevelUpThreshold)
        {
            
            
            LevelUp();
            //levelUpSound.Play();
        }

        Destroy(_gem.gameObject);
    }

    public void LevelUp()
    {

        Debug.Log("You got the level up! Fire rate upgraded.");
        projectileShooter.fireRate -= 0.1f;
        oldLevel = currentLevel;

        currentLevel++;
        PlayerCurrentLevelChanged?.Invoke(currentLevel);
        playerManager.RenewHealth();
        
        currentLevelUpThreshold += currentLevelUpThreshold + (currentLevelUpThreshold * 0.17f);
        CurrentLevelUpThresholdChanged?.Invoke(currentLevelUpThreshold);
        
    }

}