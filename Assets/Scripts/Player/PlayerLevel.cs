using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerLevel : MonoBehaviour
{
    public float baseLevelUpThreshold;
    [SerializeField] public float currentLevelUpThreshold;
    [SerializeField] public float currentXP;
    private ProjectileShooter _projectileShooter;
    private Gem _gem;

    public static PlayerLevelManager playerLevelManager;
    [SerializeField] public int currentLevel = 0;

    public static int oldLevel;

    public event Action<int> PlayerCurrentLevelChanged;
    public event Action<float> CurrentPlayerXpChanged;
    public event Action<float> CurrentLevelUpThresholdChanged;
    
    
    // Start is called before the first frame update
    private void Start()
    {
        _projectileShooter = GetComponent<ProjectileShooter>();
        playerLevelManager = FindObjectOfType<PlayerLevelManager>();

        baseLevelUpThreshold = 40;
        currentLevel = 1;
        currentXP = 0;
        currentLevelUpThreshold = 0;
    }

    public void CollectGem()
    {
        currentLevelUpThreshold = baseLevelUpThreshold;

        _gem = FindObjectOfType<Gem>();

        Debug.Log("Collected gem!");
        currentXP += _gem.gemXpValue;
        CurrentPlayerXpChanged?.Invoke(currentXP);
        
        // Debug.Log("CurrentPlayerXP"+_playerLevel.currentXP);
        // Debug.Log("XP GEM"+gemXpValue);
        // //gemCollectSound.Play();
        if (currentXP >= currentLevelUpThreshold)
        {
            Debug.Log("You got the level up!");
            LevelUp();
            //levelUpSound.Play();
        }

        Destroy(_gem.gameObject);
    }

    public void LevelUp()
    {
        // //var newHealth = RenewHealth();
        // var initialHp = GameManager.Instance.levelManager.CurrentLevel.playerManager.heartCount;
        // GameplayUI.playerHealthUI.Initialize(initialHp);

        currentLevelUpThreshold = (currentLevelUpThreshold * 2);
        oldLevel = currentLevel;
        currentLevel++;
        PlayerCurrentLevelChanged?.Invoke(currentLevel);
        
        //playerLevelManager.CurrentLevel = currentLevel;
        currentLevelUpThreshold += currentLevelUpThreshold + (currentLevelUpThreshold * 0.17f);
        CurrentLevelUpThresholdChanged?.Invoke(currentLevelUpThreshold);
        
        //_projectileShooter.spawnTime -= _projectileShooter.spawnTime * 0.2f;
    }
    
    // public int RenewHealth()
    // {
    //     return 3;
    // }
}