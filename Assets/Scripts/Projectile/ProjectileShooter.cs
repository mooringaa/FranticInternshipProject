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
    public float projectileSpeed = 40;
    public float fireRate = 1f;
    
    private Coroutine _loop;
    private bool _active;
    
    private Enemy _enemy;
    
    
    public GameObject projectileParticlePrefab;
    private GameObject _activeParticleInstance;
    
    public Animator animator;
    
    void Awake()
    {
        if (!muzzle)
        {
            muzzle = transform;
        }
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
        float delay = 1f / Mathf.Max(0.01f, fireRate);
        while (_active)
        {
            var target = targetingSystem ? targetingSystem.CurrentTarget : null;
            if (target != null)
            {
                Fire(target.transform.position);
                SetPlayerShootAnimation();
                // TODO playerManager.playerRigidbody.MoveRotation(Quaternion.LookRotation(target.transform.rotation));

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

        // Spawn projectile
        var projectile = Instantiate(projectilePrefab, projectileSpawnPosition, Quaternion.LookRotation(direction));

        // Pass particle prefab reference into the projectile
        projectile.projectileParticlePrefab = projectileParticlePrefab;

        // Fire the projectile
        projectile.Fire(projectileSpeed, direction);
    }

    
    private void SetPlayerShootAnimation()
    {
        GameManager.Instance.levelManager.CurrentLevel.playerManager.animator.ResetTrigger("Idle");
        GameManager.Instance.levelManager.CurrentLevel.playerManager.animator.ResetTrigger("Walk");
        GameManager.Instance.levelManager.CurrentLevel.playerManager.animator.SetTrigger("Shoot");
    }


}