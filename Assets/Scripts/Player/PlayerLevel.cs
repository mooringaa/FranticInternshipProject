using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerLevel : MonoBehaviour
{
    public float levelUpThreshold;
    [SerializeField] public float currentLevelUpThreshold;
    [SerializeField] public float currentXP;
    private ProjectileShooter _projectileShooter;
    private Gem _gem;

    public static PlayerLevelManager playerLevelManager;
    [SerializeField] public int currentLevel = 0;

    public static int oldLevel;

    // Start is called before the first frame update
    private void Start()
    {
        _projectileShooter = GetComponent<ProjectileShooter>();
        playerLevelManager = FindObjectOfType<PlayerLevelManager>();

        currentLevelUpThreshold = 20;
        currentLevel = 0;
        currentXP = 0;
    }

    public void CollectGem()
    {
        _gem = FindObjectOfType<Gem>();

        Debug.Log("Collected gem!");
        currentXP += _gem.gemXpValue;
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
        currentLevelUpThreshold = (currentLevelUpThreshold * 2);
        oldLevel = currentLevel;
        currentLevel++;
        //playerLevelManager.CurrentLevel = currentLevel;
        levelUpThreshold += currentLevelUpThreshold + (currentLevelUpThreshold * 0.17f);
        //_projectileShooter.spawnTime -= _projectileShooter.spawnTime * 0.2f;
    }
}