using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public class Projectile : MonoBehaviour
{


    private Rigidbody _rb;

    private float _currentLifetime;
    private float _totalLifetime = 1;
    private bool _isActive;
    private static int order = 0;
    public Enemy enemy;

    // public event Action<Enemy> ProjectileCollidedWithEnemy;
    public void Initialize()
    {
    }
    
    private void Start()
    {
        
        enemy = GetComponent<Enemy>();
        _rb = GetComponent<Rigidbody>();
    }
    
    public void Fire(float speed, Vector3 direction)
    {
        _rb = GetComponent<Rigidbody>();
        _rb.velocity = direction * speed;

        _currentLifetime = 0;
        _isActive = true;
        
        gameObject.name = $"Projectile_{order}";
        order++;
    }

    public void Deactive()
    {
        _isActive = false;
        _currentLifetime = 0;

        Destroy(gameObject);
    }

    private void Update()
    {
        if (!_isActive)
            return;

        _currentLifetime += Time.deltaTime;
        if (_currentLifetime >= _totalLifetime)
            Deactive();
    }

    
    // public void OnCollisionEnter(Collision other)
    // {
    //     if (enemy != null)
    //         if (other.gameObject.TryGetComponent<Enemy>(out var collidedEnemy))
    //         {
    //             Deactive();
    //
    //             ProjectileCollidedWithEnemy?.Invoke(collidedEnemy);
    //
    //         }
    // }

    
}