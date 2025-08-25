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
    
    private bool _isActive;
    public Animator animator;
    
    public event Action<int> PlayerTookDamage;
    public event Action<int> PlayerRenewedHealth;
    public event Action<Enemy> CollidedWithEnemy;
    public event Action PlayerDied;

    public GameObject levelUpParticleEffectPrefab;
    private GameObject _activeParticleInstance;
    
    
    private void Awake()
    {
        playerLevel = FindObjectOfType<PlayerLevel>();
        animator =  GetComponent<Animator>();
        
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
        playerRigidbody.MovePosition(transform.position + input * (movementSpeed * Time.fixedDeltaTime));

        if (input.sqrMagnitude > 0.00001f)
        {
            playerRigidbody.MoveRotation(Quaternion.LookRotation(input)); //rotation with JUST input nothing else
            SetPlayerWalkAnimation();
        }
        else
        {
            SetPlayerIdleAnimation();
        }
    }

    private void TakeDamage()
    {
        if (!_isActive)
            return;
        
        SetPlayerTakeDamageAnimation();
        SoundManager.PlaySound(SoundType.PlayerTakeDamage);
        heartCount--;
        PlayerTookDamage?.Invoke(heartCount);

        if (heartCount <= 0)
        {
            Die();
        }
    }

    public void RenewHealth()
    {
        PlayLevelUpEffect();
        SoundManager.PlaySound(SoundType.PlayerHeal);
        
        heartCount++;
        PlayerRenewedHealth?.Invoke(heartCount);
    }

    public void PlayLevelUpEffect()
    {
        if (levelUpParticleEffectPrefab == null) return;

        // Destroy previous effect if still active
        if (_activeParticleInstance != null)
        {
            Destroy(_activeParticleInstance);
            _activeParticleInstance = null;
        }

        _activeParticleInstance = Instantiate(levelUpParticleEffectPrefab, transform.position, Quaternion.identity, transform);
        _activeParticleInstance.transform.localPosition = new Vector3(0, 1f, 0);
        _activeParticleInstance.transform.localScale = new Vector3(0.27f, 0.27f, 0.27f);

        CanvasGroup canvasGroup = _activeParticleInstance.GetComponent<CanvasGroup>();
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1;
            canvasGroup.DOFade(1, 0.5f).OnComplete(() =>
            {
                canvasGroup.DOFade(0, 0.5f).SetDelay(1.5f).OnComplete(() =>
                {
                    canvasGroup.transform.DOScale(0.1f, 0.3f).OnComplete(() =>
                    {
                        Destroy(_activeParticleInstance);
                        _activeParticleInstance = null;
                    });
                });
            });
        }

        SetPlayerLevelUpAnimation();
    }

    private void Die()
    {
        SoundManager.PlaySound(SoundType.PlayerDeath);
        PlayerDied?.Invoke();
    }

    public void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.TryGetComponent<Enemy>(out var collidedEnemy))
        {
            collidedEnemy.transform.DOScale(0, 0.02f).OnComplete(() =>
            {
                CollidedWithEnemy?.Invoke(collidedEnemy);
                TakeDamage();
            });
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
        if (animator == null)
        {
            Debug.LogError("_animator is null. Assign the animation.");
        }
    }
    
    private void SetPlayerWalkAnimation()
    {
        animator.SetTrigger("Walk");
    }
    
    private void SetPlayerIdleAnimation()
    {
        animator.SetTrigger("Idle");
    }

    private void SetPlayerTakeDamageAnimation()
    {
        animator.SetTrigger("TakeDamage");
    }

    private void SetPlayerLevelUpAnimation()
    {
        animator.SetTrigger("LevelUp");
    }
}