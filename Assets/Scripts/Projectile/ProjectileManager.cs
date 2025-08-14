using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileManager : MonoBehaviour
{
    private Rigidbody _rb;

    public List<Projectile> _projectiles;
    
    private EnemyManager _enemyManager;
    private Projectile _projectile;
    private Projectile _projectileShooter;
    private bool _isActive;
    
    
    private Enemy enemy;

    public event Action<Enemy> ProjectileCollidedWithEnemy;
    
    
    private void Start()
    {
        _projectile = GetComponent<Projectile>();
        _projectileShooter = GetComponent<Projectile>();

        _rb = GetComponent<Rigidbody>();
    }
    public void Initialize()
    {
    }

    public void StartGameplay()
    {
        ActivateProjectileShooter();
        
    }

    public void FinishGameplay()
    {
        DeactivateProjectileShooter();
    }

    public void ActivateProjectileShooter()
    {
        _isActive = true;
//        _projectileShooter.Initialize();

        
    }

    public void DeactivateProjectileShooter()
    {
        _isActive = false;
    }
    
    public void OnCollisionEnter(Collision other)
    {
        if (enemy != null)
            if (other.gameObject.TryGetComponent<Enemy>(out var collidedEnemy))
            {
                Destroy(_projectile.gameObject);

                ProjectileCollidedWithEnemy?.Invoke(collidedEnemy);

            }
    }
}
