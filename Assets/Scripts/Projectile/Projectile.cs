using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;


public class Projectile : MonoBehaviour, IPausable
{
    public float baseProjectileDamage = 45;
    private float _currentDamage; //runtime damage

    private Rigidbody _rb;
    private float _currentLifetime;
    private float _totalLifetime = 0.81f;
    private bool _isActive;
    private static int order = 0;
    
    private Vector3 _velocityBeforePause;
    
    public void Initialize(float damage)
    {
        _isActive = true;
        _currentDamage = damage;
        
        RegisterToPauseManager();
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
  
        gameObject.name = $"Projectile_{order}";
        order++;
        SoundManager.PlaySound(SoundType.ProjectileShoot); 
    }
    

    public void Deactive()
    {
        _isActive = false;
        _currentLifetime = 0;

        TrailRenderer trail = GetComponent<TrailRenderer>();
        if (trail != null)
        {
            trail.transform.SetParent(null);
            trail.autodestruct = true;
        }
        
        UnregisterToPauseManager();
        Destroy(gameObject);
    }

    private void Update()
    {
        if (!_isActive)
            return;
        
        if(IsPaused)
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
            Deactive();
            collidedEnemy.TakeDamage(_currentDamage);
        }
    }

    public bool IsPaused { get; set; }
    public void OnPause()
    {
        IsPaused = true;

        _velocityBeforePause = _rb.velocity;
        _rb.velocity = Vector3.zero;
    }

    public void OnResume()
    {
        IsPaused = false;
        
        _rb.velocity = _velocityBeforePause;
    }

    public void RegisterToPauseManager()
    {
        PauseManager.AddPausable(this);
    }

    public void UnregisterToPauseManager()
    {
        PauseManager.RemovePausable(this);
    }
}