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
    public PlayerManager playerManager;
    
    [Header("****Shooting****")]
    public float projectileSpeed = 3;
    public float fireRate = 1f;
    public AudioSource gunShot;
    
    private Coroutine _loop;
    private bool _active;
    
    private Enemy _enemy;
    
    void Awake()
    {
        playerManager = GetComponent<PlayerManager>();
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

        // transform.forward = Vector3.Lerp(transform.forward, direction, 1f);

        var projectile = Instantiate(projectilePrefab, projectileSpawnPosition, Quaternion.LookRotation(direction));
        projectile.Fire(projectileSpeed, direction);
    }
}