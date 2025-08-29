using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public class PlayerLevel : MonoBehaviour //, IPausable
{
    
    [Header("****References****")]
    public ProjectileShooter projectileShooter;
    private static PlayerManager _playerManager;
    public LevelUpUI levelUpUI;

    [Header("****PlayerLevel Attributes****")]
    [SerializeField] public float currentLevelUpThreshold;
    [SerializeField] public float currentLevelXp;
    
    [SerializeField] public int currentLevel = 0;
    
    public event Action<int> PlayerCurrentLevelChanged;
    public event Action<float, float, bool> CurrentPlayerXpChanged;
    public event Action<float> ProjectileSpeedChanged;
    public event Action<float> ProjectileDamageChanged;
    
    private void Start()
    {
        projectileShooter = GetComponent<ProjectileShooter>();
        _playerManager = FindObjectOfType<PlayerManager>();
        levelUpUI = FindObjectOfType<LevelUpUI>();

        currentLevel = 1;
        currentLevelXp = 0;
        currentLevelUpThreshold = 100;
    }
    
    public void CollectGem(Gem gem)
    {
        Debug.Log("Gem collected!");
        SoundManager.PlaySound(SoundType.PlayerCollectGem);

        var gainedExp = gem.gemXpValue;
        var isLevelUp = false;
        
        // Gonna level up
        if (currentLevelXp + gainedExp >= currentLevelUpThreshold)
        {
            isLevelUp = true;
            
            var remainigExp = currentLevelXp + gainedExp - currentLevelUpThreshold;
            
            currentLevelXp = remainigExp;
            
            SoundManager.PlaySound(SoundType.PlayerLevelUp);
        
            currentLevel++;
            
            PlayerCurrentLevelChanged?.Invoke(currentLevel);
            _playerManager.RenewHealth();

            if (currentLevel < 5)
            {
                currentLevelUpThreshold += currentLevelUpThreshold * 1.5f;
            }
        
            else
            {
                currentLevelUpThreshold += currentLevelUpThreshold * 1.2f;
            }
        
            
            GameManager.Instance.PauseGameplay();
        
            GameManager.Instance.levelManager.CurrentLevel.playerManager.OnPause();
            levelUpUI.Show();
            var upgrades = GetRandomUpgrades(3);
            FindObjectOfType<LevelUpUI>().Show(upgrades, ApplyUpgrade);
        }
        
        // Gonna stay at the same level
        else
        {
            currentLevelXp += gainedExp;
        }

        var progress = currentLevelXp / currentLevelUpThreshold;
        
        CurrentPlayerXpChanged?.Invoke(progress, gainedExp, isLevelUp);
        
        Destroy(gem.gameObject);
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
                _playerManager.movementSpeed += 3f;
                break;

            case UpgradeType.ProjectileDamage:
                projectileShooter.projectileDamage += 10f;
                ProjectileDamageChanged?.Invoke(10f);
                break;
        }
        
    }

    // public bool IsPaused { get; set; }
    //
    // public void OnPause()
    // {
    //     _playerManager.OnPause();
    // }
    //
    // public void OnResume()
    // {
    //     _playerManager.OnResume();
    // }
    //
    // public void RegisterToPauseManager()
    // {
    //     _playerManager.RegisterToPauseManager();
    // }
    //
    // public void UnregisterToPauseManager()
    // {
    //     _playerManager.UnregisterToPauseManager();
    // }
}