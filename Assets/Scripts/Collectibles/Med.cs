using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Med : MonoBehaviour
{
    [Header("*Med Attributes*")] 
    public float medHpValue = 20f;
    
    private PlayerHealth _playerHealth;
    
    public void Awake()
    {
        _playerHealth = FindObjectOfType<PlayerHealth>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PlayerManager>(out var playerManager))
        {
            playerManager.playerHealth.Heal(this);
            Destroy(gameObject);
        }
    }
    public void Setup(Color color, float hpValue)
    {
        GetComponent<Renderer>().material.color = color;
        transform.localScale = Vector3.one;
        medHpValue = hpValue;
    }
}