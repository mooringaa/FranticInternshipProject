using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    //public MeshRenderer _playerMr; ******
    //private static PlayerLevel _playerLevel;
    public delegate void HealthChangedHandler(object source, float oldHealth, float newHealth);
    public event HealthChangedHandler OnHealthChanged;

    public ChangeHearts _changeHearts;
    
    public float maxHealth = 100f;
    [SerializeField] public float currentHealth;

    public float damage;
    public float healing;
    public float CurrentHealth => currentHealth;
    
    [SerializeField] TextMeshProUGUI textHealthUI;
    
    public AudioSource takeDamageSound;

    
    void Start()
    {
        RenewHealth();
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        takeDamageSound.Play();
        
        if (currentHealth <= 0)
        {
            Die();
            UpdateHealth(0);
           return;
        }
        
        UpdateHealth(currentHealth);
    }

    private void Die()
    {
        //Debug.Log("Player should die.");
        //_playerMr.enabled = false; ******
        //Application.Quit(); GAME OVER SCREEN
        
        
        // _changeHearts.ChangeImages(1);
        
        SceneManager.LoadScene("GameOverScene");
    }

    public void RenewHealth()
    {
        UpdateHealth(maxHealth);
    }

    private void UpdateHealth(float newHealth)
    {
        var oldHealth = currentHealth;
        currentHealth = newHealth;
        UpdateHealthUI();
        OnHealthChanged?.Invoke(this, oldHealth, currentHealth);
    }

    private void UpdateHealthUI()
    {
        textHealthUI.text = $"Health: {currentHealth}";
        if (currentHealth >= 70)
        {
            textHealthUI.color = Color.green;
        }
        else if (currentHealth < 70 && currentHealth >= 40)
        {
            textHealthUI.color = Color.yellow;
        }
        else
        {
            textHealthUI.color = Color.red;
        }
    }
    
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            if (collision.gameObject.TryGetComponent<EnemyFollow>(out var collidedEnemyFollow))
            {
                TakeDamage(collidedEnemyFollow.attackDamage);
            }
           
        }
    }
}
