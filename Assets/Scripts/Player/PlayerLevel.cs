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

    public float baseLevelUpThreshold;
    [SerializeField] public float currentLevelUpThreshold;
    [SerializeField] public float currentXP;
    
    [SerializeField] public int currentLevel = 0;

    private int _oldLevel;
    public float oldLevelUpThreshold;
    public AudioSource levelUpSound;

    public event Action<int> PlayerCurrentLevelChanged;
    public event Action<float> CurrentPlayerXpChanged;
    public event Action<float> CurrentLevelUpThresholdChanged;

    
    private void Start()
    {
        projectileShooter = GetComponent<ProjectileShooter>();
        playerManager = FindObjectOfType<PlayerManager>();

        currentLevel = 1;
        currentXP = 0;
        currentLevelUpThreshold = 100;
    }

    public void CollectGem(Gem gem)
    {

        Debug.Log("Gem collected!");
        SoundManager.PlaySound(SoundType.PlayerCollectGem);
        currentXP += gem.gemXpValue;
        CurrentPlayerXpChanged?.Invoke(currentXP);

        if (currentXP >= currentLevelUpThreshold)
        {
            LevelUp();
            levelUpSound.Play();
            if (currentLevel % 4 == 0)
            {
                projectileShooter.projectileSpeed += projectileShooter.projectileSpeed % 10;
                Debug.Log("Projectile Speed Increased by 10%: " + projectileShooter.projectileSpeed);
                playerManager.musicPlayer.NextTrack();
                
            }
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
        
        currentLevelUpThreshold += oldLevelUpThreshold + (currentLevelUpThreshold * 0.11f);
        CurrentLevelUpThresholdChanged?.Invoke(currentLevelUpThreshold);
    }
}