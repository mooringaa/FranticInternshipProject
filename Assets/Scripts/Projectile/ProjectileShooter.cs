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
    
    private Coroutine _loop;
    private bool _active;
    private Enemy _enemy;
    
    public bool IsDead { get; private set; }

    void Awake()
    {
        if (!muzzle)
        {
            muzzle = transform;
        }

        projectileDamage = projectilePrefab.baseProjectileDamage;
    }

    public void StartShooting()
    {
        if (_active)
        {
            return;
        }
        _active =  true;
        _loop = StartCoroutine(FireLoop());
    }

    private IEnumerator FireLoop()
    {
        float delay = fireRate / Mathf.Max(0.01f, fireRate);
        while (_active)
        {
            var target = targetingSystem ? targetingSystem.CurrentTarget : null;
            if (target !=null && !target.IsDead)
            {
                Fire(target.transform.position);
                SetPlayerShootAnimation();

                var upperBodyAim = GameManager.Instance.levelManager.CurrentLevel.playerManager
                    .GetComponent<PlayerUpperBodyAim>();
                upperBodyAim.target = target.transform;
            }
            yield return new WaitForSeconds(fireRate);
        }
    }
    
    public void StopShooting()
    {
        _active  = false;
        if (_loop != null)
        {
            StopCoroutine(_loop);
        }
        _loop = null;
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