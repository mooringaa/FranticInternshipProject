using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealthManager _playerHealthManager;
    //private static PlayerLevel _playerLevel;
    public delegate void HealthChangedHandler(object source, float oldHealth, float newHealth);
    public event HealthChangedHandler OnHealthChanged;

    public static float maxHealth = 100f;
    [SerializeField] public static float currentHealth;

    public float damage;
    public float healing;
    public float CurrentHealth => currentHealth;
    
    [SerializeField] float testHealAmount = 5f;
    [SerializeField] float testDamageAmount = -5f;
    void Start()
    {
        currentHealth = maxHealth;
        _playerHealthManager = FindObjectOfType<PlayerHealthManager>();
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            Destroy(gameObject);
        }
        
    }
    
        
    
    

    public void ChangeHealth(float amount)
    {
        float oldHealth = currentHealth;
        currentHealth += amount;
        currentHealth = Mathf.Clamp(CurrentHealth, 0, maxHealth);
        
        OnHealthChanged?.Invoke(this, oldHealth, currentHealth);
        
    }

    public void RenewHealth()
    {
        currentHealth = maxHealth;
    }

    private void Update()
    {
        _playerHealthManager.Health = currentHealth;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage(2);
        }
    }
}
