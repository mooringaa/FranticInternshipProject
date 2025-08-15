using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public Rigidbody playerRigidbody;
    private ProjectileShooter _projectileShooter;
    public List<Enemy> enemies;
    public PlayerLevel playerLevel;
    
    public float movementSpeed = 20;

    public GameObject myTarget;
    private int maxDistance = 50; 

    private bool _isActive;

    public event Action<int> PlayerTookDamage;
    public event Action<int> PlayerRenewedHealth;
    public AudioSource takeDamageSound;

    public int heartCount = 3;

    public event Action<Enemy> CollidedWithEnemy;
    public event Action PlayerDied;


    private void Awake()
    {
        playerLevel = FindObjectOfType<PlayerLevel>();
        
    }
    public void Initialize()
    {
        //projectileManager.Initialize();

    }

    public void StartGameplay()
    {
        _isActive = true;
    }

    public void FinishGameplay()
    {
        _isActive = false;
    }

    private void Update()
    {
        if (!_isActive)
            return;

        //_projectileShooter.CustomUpdate();

        foreach (var enemy in enemies)
        {
            var distance = Vector3.Distance(enemy.transform.position, transform.position);
            if (enemy.gameObject == null)
            {
                return;
            }
            if (distance <= maxDistance)
            {
                myTarget = enemy.gameObject;
                _projectileShooter.SpawnBullet();
            }
        }
    }

    private void FixedUpdate()
    {
        if (!_isActive)
            return;

        Move();
    }

    private void Move()
    {
        // Listen input and move player

        var horizontalInput = GameManager.Instance.inputManager.GetHorizontalInput();
        var verticalInput = GameManager.Instance.inputManager.GetVerticalInput();

        var input = new Vector3(horizontalInput, 0, verticalInput);
        playerRigidbody.MovePosition(transform.position + input * (Time.fixedDeltaTime * movementSpeed));
        
        if (input != Vector3.zero)
        {
            transform.forward = input;
        }
    }

    private void TakeDamage()
    {
        if (!_isActive)
            return;
        
        takeDamageSound.Play();

        heartCount--;
        PlayerTookDamage?.Invoke(heartCount);

        if (heartCount <= 0)
        {
            Die();
        }
    }

    public void RenewHealth()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            heartCount++;
            PlayerRenewedHealth?.Invoke(heartCount);
        }
        heartCount++;
        PlayerRenewedHealth?.Invoke(heartCount);
        //CurrentPlayerLevelChanged 
    }

    private void Die()
    {

        PlayerDied?.Invoke();
    }

    public void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.TryGetComponent<Enemy>(out var collidedEnemy))
        {
            CollidedWithEnemy?.Invoke(collidedEnemy);

            TakeDamage();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Gem"))
        {
            playerLevel.CollectGem();
            // if (playerLevel.currentXP > playerLevel.currentLevelUpThreshold)
            // {
            //     RenewHealth();
            // }
        }
    }


}