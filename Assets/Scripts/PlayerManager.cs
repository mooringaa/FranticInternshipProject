using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class PlayerManager : MonoBehaviour, IPausable
{
    [Header("****Player Attributes****")]
    public float movementSpeed = 20f;
    public int heartCount = 3;

    [Header("****References****")]
    public Rigidbody playerRigidbody;
    public InputManager inputManager;
    public ProjectileShooter projectileShooter;
    public PlayerLevel playerLevel;
    public PlayerHealth playerHealth;
    
    public bool IsPaused { get; set; }
    
    private bool _isActive;
    public Animator animator;
    
    public event Action<Enemy> CollidedWithEnemy;
    public event Action PlayerDied;

    public GameObject levelUpParticleEffectPrefab;
    private GameObject _activeParticleInstance;
    
    private float _speedBeforePause;
    
    private void Awake()
    {
        playerHealth = FindObjectOfType<PlayerHealth>();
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
        IsPaused = false;

        RegisterToPauseManager();
    }

    public void FinishGameplay()
    {
        _isActive = false;
    }
    
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            PauseManager.Pause();
        }
        
        if (Input.GetKeyDown(KeyCode.R))
        {
            PauseManager.Resume();
        }
        
        if(!_isActive)
            return;
        
        if(IsPaused)
            return;
        
        projectileShooter.UpdateTick();
    }
    
    private void FixedUpdate()
    {
        if (!_isActive)
            return;
        
        if(IsPaused)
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

    private void TakeDamage(Enemy enemyHittingPlayer)
    {
        if (!_isActive)
            return;
        
        if(IsPaused)
            return;

        GameManager.Instance.levelManager.CurrentLevel.enemyManager.OnEnemyCollidedWithPlayer(enemyHittingPlayer);
        
        SoundManager.PlaySound(SoundType.PlayerTakeDamage);
            
        // playerHealth.TakeDamage(GameManager.Instance.levelManager.CurrentLevel.enemyManager.enemies);
        
        if (playerHealth.playerCurrentHealth <= 0)
        {
            Die();
        }
        
    }

    private void PlayLevelUpEffect()
    { 
        SetPlayerIdleAnimation();

        PauseGameplay();
        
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
            if(collidedEnemy.IsDead)
                return;
            
            TakeDamage(collidedEnemy);
            CollidedWithEnemy?.Invoke(collidedEnemy);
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

        if (other.gameObject.TryGetComponent<Med>(out var collidedMed))
        {
            collidedMed.transform.DOScale(0,0.5f).OnComplete(() =>
            {
                playerHealth.CollectMed(collidedMed);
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

    public void PauseGameplay()
    {
        OnPause();
    }

    public void ResumeGameplay()
    {
        OnResume();
    }
    
    public void OnPause()
    {
        SetPlayerIdleAnimation();

        _speedBeforePause = animator.speed;
        
        IsPaused = true;

    }

    public void OnResume()
    {
        animator.speed = _speedBeforePause;
        IsPaused = false;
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