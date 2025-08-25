using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class Enemy : MonoBehaviour
{
    [Header("****Enemy Attributes****")] public float speed = 5f;

    [Header("****References****")] public Rigidbody Rigidbody;
    private Transform _target;
    public EnemyType enemyType;

    public EnemyData enemyData;

    private bool _isActive;
    private float _currentHealth;
    public event Action<Enemy> Died;
    public event Action<Gem> GemSpawned;

    public void Initialize(Transform playerTransform, EnemyData data)
    {
        enemyData = data;
        _target = playerTransform;
        _currentHealth = enemyData.maxHealth;
        _isActive = true;
        
        speed = enemyData.speed;
        
        Rigidbody.isKinematic = false;
        Rigidbody.velocity = Vector3.zero;
    }

    private void FixedUpdate()
    {
        if (!_isActive)
            return;

        var direction = (_target.position - transform.position).normalized;
        var targetPosition = Rigidbody.position + direction * (speed * Time.deltaTime);

        Rigidbody.MovePosition(targetPosition);
        transform.LookAt(new Vector3(_target.position.x, transform.position.y, _target.position.z));
    }

    public void TakeDamage(float damage)
    {
        if (!_isActive) return; 
        _currentHealth -= damage;

        if (_currentHealth <= 0)
        {
            Die();
        }
    }
    
    public void Die()
    {
        if (!_isActive) return;
        _isActive = false;
        
        Rigidbody.velocity = Vector3.zero;
        Rigidbody.isKinematic = true;
        
        DropGem();
        Died?.Invoke(this);
        
        enabled = false;
    }

    public void DropGem()
    {
        if (GemFactory.Instance == null)
        {
            return;
        }

        var gem = GemFactory.Instance.GetGem();
        gem.transform.position = transform.position + Vector3.up * 1f;
        gem.transform.rotation = Quaternion.identity;

        Color color = enemyData.gemColor;
        float scale = enemyData.gemScale;
        float xp = enemyData.gemXp;
        
        gem.Setup(color, scale, xp);
        GemSpawned?.Invoke(gem);
    }

    public void FinishGameplay()
    {
        _isActive = false;
    }
}