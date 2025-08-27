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
    public LevelUpUI levelUpUI;
    public Projectile projectile;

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

    public event Action<float> ProjectileSpeedChanged;
    public event Action<float> ProjectileDamageChanged;
    
    private void Start()
    {
        projectileShooter = GetComponent<ProjectileShooter>();
        playerManager = FindObjectOfType<PlayerManager>();
        levelUpUI = FindObjectOfType<LevelUpUI>();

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
        }

        Destroy(gem.gameObject);
    }

    public void LevelUp()
    {
        Debug.Log("You got the level up! Fire rate upgraded.");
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
        
        GameManager.Instance.levelManager.CurrentLevel.playerManager.enabled = false;
        GameManager.Instance.levelManager.CurrentLevel.enemyManager.enabled = false;

        levelUpUI.Show();
        var upgrades = GetRandomUpgrades(3);
        FindObjectOfType<LevelUpUI>().Show(upgrades, ApplyUpgrade);

    }
    private List<UpgradeType> GetRandomUpgrades(int count)
    {
        var all = new List<UpgradeType>
        {
            UpgradeType.ProjectileSpeed,
            UpgradeType.FireRate,
            UpgradeType.PlayerSpeed,
            UpgradeType.ProjectileDamage
        };

        var result = new List<UpgradeType>();
        for (int i = 0; i < count; i++)
        {
            int index = UnityEngine.Random.Range(0, all.Count);
            result.Add(all[index]);
            all.RemoveAt(index); 
        }
        return result;
    }

    private void ApplyUpgrade(UpgradeType upgrade)
    {
        switch (upgrade)
        {
            case UpgradeType.ProjectileSpeed:
                projectileShooter.projectileSpeed += 10f;
                ProjectileSpeedChanged?.Invoke(10f);
                break;

            case UpgradeType.FireRate:
                projectileShooter.fireRate = Mathf.Max(0.1f, projectileShooter.fireRate - 0.07f);
                break;

            case UpgradeType.PlayerSpeed:
                playerManager.movementSpeed += 3f;
                break;

            case UpgradeType.ProjectileDamage:
                projectileShooter.projectileDamage += 10f;
                ProjectileDamageChanged?.Invoke(10f);
                break;
        }
    }
}