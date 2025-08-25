using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;


public class Projectile : MonoBehaviour
{
    private Rigidbody _rb;

    private float _currentLifetime;
    private float _totalLifetime = 0.81f;
    private bool _isActive;
    private static int order = 0;
    private float _projectileDamage;
    public GameObject projectileParticlePrefab; // Assign from ProjectileShooter

    
    // public event Action<Enemy> ProjectileCollidedWithEnemy;
    public void Initialize()
    {
        _isActive = true;

    }
    
    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }
    
    public void Fire(float speed, Vector3 direction)
    {
        _rb = GetComponent<Rigidbody>();
        _rb.velocity = direction * speed;

        _currentLifetime = 0;
        _isActive = true;
        
        // GameObject effect = Instantiate(projectileParticlePrefab, transform.position, Quaternion.identity, transform);
        //
        // effect.transform.localPosition = new Vector3(0, 0, -0.2f);
        
        gameObject.name = $"Projectile_{order}";
        order++;
        SoundManager.PlaySound(SoundType.ProjectileShoot, 0.3f); 
        //PlayProjectileEffect();
    }
    

    public void Deactive()
    {
        _isActive = false;
        _currentLifetime = 0;

        TrailRenderer trail = GetComponent<TrailRenderer>();
        if (trail != null)
        {
            trail.transform.SetParent(null); // detach so it can finish
            trail.autodestruct = true;
        }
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
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent<Enemy>(out var collidedEnemy))
        {
            Debug.Log("ProjectileCollidedWithEnemy");

            collidedEnemy.transform.DOScale(1.05f,0.01f).OnComplete(() =>
            {
                Deactive();
                collidedEnemy.transform.DOScale(1.05f, 0.01f).OnComplete(() =>
                {
                    collidedEnemy.transform.DOScale(0, 0.075f).OnComplete(() =>
                    {
                        collidedEnemy.TakeDamage(_projectileDamage);
                    });
                });
            });


        }
    }
}