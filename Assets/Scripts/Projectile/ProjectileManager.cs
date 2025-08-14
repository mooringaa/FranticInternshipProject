using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileManager : MonoBehaviour
{
    private Rigidbody _rb;

    public List<Projectile> _projectiles;
    
    private EnemyManager _enemyManager;
    private ProjectileShooter _projectileShooter;
    private Projectile _projectile;
    private bool _isActive;
    
    
    public Enemy enemy;

    public event Action<Enemy> ProjectileCollidedWithEnemy;
    
    
    private void Start()
    {
        _projectile = GetComponent<Projectile>();
        _projectileShooter = GetComponent<ProjectileShooter>();

        enemy = GetComponent<Enemy>();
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
                _projectile.Deactive();

                ProjectileCollidedWithEnemy?.Invoke(collidedEnemy);

            }
    }
}
