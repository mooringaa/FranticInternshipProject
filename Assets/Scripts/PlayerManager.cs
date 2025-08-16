using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [Header("****Player Attributes****")]
    public float movementSpeed = 20f;
    public int heartCount = 3;

    [Header("****References****")]
    public Rigidbody playerRigidbody;
    public InputManager inputManager;
    public ProjectileShooter projectileShooter;
    public PlayerLevel playerLevel;
    
    [Header("****Audio****")]
    public AudioSource takeDamageSound;
    
    
    private int maxDistance = 50; 
    private bool _isActive;
    
    
    public event Action<int> PlayerTookDamage;
    public event Action<int> PlayerRenewedHealth;
    public event Action<Enemy> CollidedWithEnemy;
    public event Action PlayerDied;


    private void Awake()
    {
        playerLevel = FindObjectOfType<PlayerLevel>();
        if (!inputManager)
        {
            inputManager = GameManager.Instance.inputManager;
        } 
    }
    
    public void Initialize()
    {
    }

    public void StartGameplay()
    {
        _isActive = true;
        if (!projectileShooter)
        {
            projectileShooter = GetComponent<ProjectileShooter>();
            if (!projectileShooter)
            {
                Debug.LogError("No projectile shooter assigned to player");
            }
        }
        projectileShooter.StartShooting();
    }

    public void FinishGameplay()
    {
        _isActive = false;
        if (projectileShooter)
        {
            projectileShooter.StopShooting();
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
        var horizontalInput = GameManager.Instance.inputManager.GetHorizontalInput();
        var verticalInput = GameManager.Instance.inputManager.GetVerticalInput();

        var input = new Vector3(horizontalInput, 0, verticalInput);
        playerRigidbody.MovePosition(transform.position + input * (movementSpeed * Time.fixedDeltaTime));

        if (input.sqrMagnitude > 0.00001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(input, Vector3.up);
            playerRigidbody.MoveRotation(targetRotation); //rotation with JUST input nothing else
        }
        // else if (projectileShooter.targetingSystem.CurrentTarget != null)
        // {
        //     Vector3 direction = projectileShooter.targetingSystem.CurrentTarget.transform.position - transform.position;
        //
        //     if (input.sqrMagnitude > 0.0001)
        //     {
        //         Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
        //         playerRigidbody.MoveRotation(targetRotation);
        //     }
        // }
        else
        {
            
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
        }
    }
}