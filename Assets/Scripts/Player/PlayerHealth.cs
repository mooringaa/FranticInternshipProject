using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public float playerMaxHealth = 100f;
    public float playerCurrentHealth;
    
    public PlayerManager playerManager;
    
    public event Action<float> PlayerHealthChanged;
    
    private void Start()
    {
        playerManager = FindObjectOfType<PlayerManager>();
        playerCurrentHealth = playerMaxHealth;
    }

    public void Initialize()
    {
        
    }
    public void CollectMed(Med med)
    {
        Heal(med);
        Destroy(med.gameObject);
    }
    
    public void Heal(Med med)
    {
        // Debug.Log("Med collected!");
        // SoundManager.PlaySound(SoundType.PlayerCollectMed);

        playerCurrentHealth += med.medHpValue;
        PlayerHealthChanged?.Invoke(playerCurrentHealth);
    }

    public void TakeDamage(float damage)
    {
        playerCurrentHealth -= damage;
        playerCurrentHealth = Mathf.Clamp(playerCurrentHealth, 0, playerMaxHealth);
        PlayerHealthChanged?.Invoke(playerCurrentHealth);
    }

    
}