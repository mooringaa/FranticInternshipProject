using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class ProjectileShooter : MonoBehaviour {
    
    [Header("****References****")]
    public TargetingSystem targetingSystem;
    public Transform muzzle;
    public Projectile projectilePrefab;
    
    [Header("****Shooting****")]
    public float projectileSpeed = 50;
    public float fireRate = 0.5f;
    public float projectileDamage;
    
    private bool _active;
    private Enemy _enemy;
    
    private float _fireCooldown;
    
    void Awake()
    {
        if (!muzzle)
        {
            muzzle = transform;
        }

        projectileDamage = projectilePrefab.baseProjectileDamage;
    }

    public void UpdateTick()
    {
        targetingSystem.UpdateTick();
        
        _fireCooldown -= Time.deltaTime;

        var target = targetingSystem ? targetingSystem.CurrentTarget : null;
        if (target != null && !target.IsDead)
        {
            if (_fireCooldown <= 0f)
            {
                Fire(target.transform.position);
                
                SetPlayerShootAnimation();

                var upperBodyAim = GameManager.Instance.levelManager.CurrentLevel.playerManager
                    .GetComponent<PlayerUpperBodyAim>();
                upperBodyAim.target = target.transform;

                _fireCooldown = fireRate; // reset cooldown
            }
        }
    }

    void Fire(Vector3 targetPosition)
    {
        Vector3 projectileSpawnPosition = muzzle.position + Vector3.up * 1f;
        Vector3 direction = (targetPosition - projectileSpawnPosition).normalized;
        
        var projectile = Instantiate(projectilePrefab, projectileSpawnPosition, Quaternion.LookRotation(direction));
        projectile.Initialize(projectileDamage);
        projectile.Fire(projectileSpeed, direction);
    }

    
    private void SetPlayerShootAnimation()
    {
        GameManager.Instance.levelManager.CurrentLevel.playerManager.animator.ResetTrigger("Idle");
        GameManager.Instance.levelManager.CurrentLevel.playerManager.animator.ResetTrigger("Walk");
        GameManager.Instance.levelManager.CurrentLevel.playerManager.animator.SetTrigger("Shoot");
    }


}