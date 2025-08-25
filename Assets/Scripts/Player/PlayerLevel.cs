using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public class PlayerLevel : MonoBehaviour
{
    
    [Header("****References****")]
    public ProjectileShooter projectileShooter;
    public static PlayerManager playerManager;

    [Header("****PlayerLevel Attributes****")]
    public float gainedXp;
    public float baseLevelUpThreshold;
    [SerializeField] public float currentLevelUpThreshold;
    [SerializeField] public float currentXp;
    
    [SerializeField] public int currentLevel = 0;

    private int _oldLevel;
    public float oldLevelUpThreshold;

    public event Action<int> PlayerCurrentLevelChanged;
    public event Action<float> CurrentPlayerXpChanged;
    public event Action<float> CurrentLevelUpThresholdChanged;

    
    private void Start()
    {
        projectileShooter = GetComponent<ProjectileShooter>();
        playerManager = FindObjectOfType<PlayerManager>();

        currentLevel = 1;
        currentXp = 0;
        currentLevelUpThreshold = 100;
    }

    public void CollectGem(Gem gem)
    {

        Debug.Log("Gem collected!");
        SoundManager.PlaySound(SoundType.PlayerCollectGem);
        var oldTotalXp = currentXp;
        currentXp += gem.gemXpValue;
        gainedXp = currentXp - oldTotalXp;
        
        CurrentPlayerXpChanged?.Invoke(currentXp);

        if (currentXp >= currentLevelUpThreshold)
        {
            LevelUp();
            if (currentLevel % 4 == 0)
            {
                projectileShooter.projectileSpeed += projectileShooter.projectileSpeed % 10;
                Debug.Log("Projectile Speed Increased by 10%: " + projectileShooter.projectileSpeed);
            }

            // if (currentLevel % 2 == 0)
            // {
            //      //TODO Increase projectile damage by calling_projectileDamage from projectile. 
                    //TODO projectile shooter has to know projectile (projectile prefab)
                    //TODO projectile class has damage get set
                    //TODO projectile shooter class has base damage and bonus damage.
            // }
        }

        

        Destroy(gem.gameObject);
    }

    public void LevelUp()
    {
        Debug.Log("You got the level up! Fire rate upgraded.");
        projectileShooter.fireRate -= 0.07f;
        oldLevelUpThreshold = currentLevelUpThreshold;
        _oldLevel = currentLevel;
        bool success = true; 
        SoundManager.PlaySound(SoundType.PlayerLevelUp);
        
        currentLevel++;
        PlayerCurrentLevelChanged?.Invoke(currentLevel);
        playerManager.RenewHealth();

        if (currentLevel < 5)
        {
            currentLevelUpThreshold += oldLevelUpThreshold + (currentLevelUpThreshold * 0.11f);
        }
        else
        {
            currentLevelUpThreshold += oldLevelUpThreshold + (currentLevelUpThreshold * 0.06f);;
        }
        CurrentLevelUpThresholdChanged?.Invoke(currentLevelUpThreshold);
    }
}