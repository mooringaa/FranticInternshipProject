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
    public AudioSource gunShot;
    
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
                gunShot.Play();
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
        projectile.Fire(projectileSpeed, direction);

        // Spawn particle effect as child of the projectile
         if (projectileParticlePrefab != null)
         {
             GameObject effect = Instantiate(projectileParticlePrefab, projectile.transform.position, Quaternion.identity, projectile.transform);
        
             // Optional: reset local position and rotation
             effect.transform.localPosition = Vector3.zero;
             effect.transform.localRotation = Quaternion.identity;
        
             // Optional: destroy effect after its lifetime (so it doesn't linger)
             ParticleSystem ps = effect.GetComponent<ParticleSystem>();
             if (ps != null)
             {
                 Destroy(effect, ps.main.duration + ps.main.startLifetime.constantMax);
             }
        }
    }
    
    private void SetPlayerShootAnimation()
    {
        GameManager.Instance.levelManager.CurrentLevel.playerManager.animator.ResetTrigger("Idle");
        GameManager.Instance.levelManager.CurrentLevel.playerManager.animator.ResetTrigger("Walk");
        GameManager.Instance.levelManager.CurrentLevel.playerManager.animator.SetTrigger("Shoot");
    }


}