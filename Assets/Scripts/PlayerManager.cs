using System;
using System.Collections.Generic;
using DG.Tweening;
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
    public MusicPlayer musicPlayer;
    
    private int maxDistance = 50; 
    private bool _isActive;
    private Animator _animator;
    
    public event Action<int> PlayerTookDamage;
    public event Action<int> PlayerRenewedHealth;
    public event Action<Enemy> CollidedWithEnemy;
    public event Action PlayerDied;
    
    
    private void Awake()
    {
        playerLevel = FindObjectOfType<PlayerLevel>();
        _animator =  GetComponent<Animator>();
        
        NullChecking();
        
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
        SetPlayerWalkAnimation();
        playerRigidbody.MovePosition(transform.position + input * (movementSpeed * Time.fixedDeltaTime));

        if (input.sqrMagnitude > 0.00001f)
        {
            playerRigidbody.MoveRotation(Quaternion.LookRotation(input)); //rotation with JUST input nothing else
        }
        else
        {
            ResetPlayerWalkAnimation();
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
        heartCount++;
        PlayerRenewedHealth?.Invoke(heartCount);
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
        if (other.gameObject.TryGetComponent<Gem>(out var collidedGem))
        {
            collidedGem.transform.DOScale(0, 0.05f).OnComplete(() =>
            {
                playerLevel.CollectGem(collidedGem);
            });

        }
    }
    
    private void NullChecking()
    {
        if (_animator == null)
        {
            Debug.LogError("_animator is null. Assign the animation.");
        }
    }
    
    private void SetPlayerWalkAnimation()
    {
        _animator.ResetTrigger("Stay");
        _animator.SetTrigger("Walk");
    }
    
    private void ResetPlayerWalkAnimation()
    {
        
        _animator.ResetTrigger("Walk");
        _animator.SetTrigger("Stay");

    }
}