using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class Enemy : MonoBehaviour, IPausable
{
    [Header("****Enemy Attributes****")] public float speed = 5f;

    [Header("****References****")] public Rigidbody Rigidbody;
    private Transform _target;
    public EnemyType enemyType;

    public EnemyData enemyData;
    [SerializeField] private Renderer enemyRenderer;
    private Animator _animator;
    
    private Color originalColor;
    
    public bool IsPaused { get; set; }
    private bool _isActive;
    private float _currentHealth;
    private float _maxHealth;
    private float _speed;
    public event Action<Enemy> Died;
    public event Action<Gem> GemSpawned;
    [SerializeField] private FloatingDamageText damageTextPrefab;

    private float _animatorSpeedBeforePause;

    public bool IsDead { get; private set; }

    private void Awake()
    {
        if (enemyRenderer == null)
            enemyRenderer = GetComponentInChildren<Renderer>();

        originalColor = enemyRenderer.material.color;
        _animator = GetComponentInChildren<Animator>();
        
        _maxHealth = enemyData.maxHealth;
        _speed = enemyData.speed;
    }
    
    public void Initialize(Transform playerTransform, EnemyData data)
    {
        IsPaused = false;
        
        enemyData = data;
        _target = playerTransform;
        _currentHealth = enemyData.maxHealth;
        _isActive = true;
        
        speed = enemyData.speed;
        
        Rigidbody.isKinematic = false;
        Rigidbody.velocity = Vector3.zero;
        
        RegisterToPauseManager();
    }

    private void FixedUpdate()
    {
        if (!_isActive)
            return;
        
        if(IsPaused)
            return;

        var direction = (_target.position - transform.position).normalized;
        var targetPosition = Rigidbody.position + direction * (speed * Time.deltaTime);

        Rigidbody.MovePosition(targetPosition);
        transform.LookAt(new Vector3(_target.position.x, transform.position.y, _target.position.z));
    }
    public void FlashOnHit()
    {
        foreach (var mat in enemyRenderer.materials)
        {
            if (mat.HasProperty("_EmissionColor"))
            {
                Color originalEmission = mat.GetColor("_EmissionColor");

                mat.EnableKeyword("_EMISSION");

                mat.DOColor(Color.white, "_EmissionColor", 0.05f).OnComplete(() =>
                {
                    mat.DOColor(originalEmission, "_EmissionColor", 0.1f);
                });
            }
        }
    }

    public void TakeDamage(float damage)
    {
        if (!_isActive) return;

        FlashOnHit();
        _currentHealth -= damage;
        gameObject.transform.DOScale(1.4f, 0.02f).OnComplete(() =>
        {
          gameObject.transform.DOScale(1f, 0.02f);  
        });

        ShowDamageText(damage);

        if (_currentHealth <= 0)
        {
            Die();
        }
    }
    
    private void ShowDamageText(float damage)
    {
        if (damageTextPrefab == null) return;

        var textObj = Instantiate(damageTextPrefab, transform.position + Vector3.up * 2f, Quaternion.identity);

        textObj.transform.rotation = Quaternion.LookRotation(Camera.main.transform.forward);

        textObj.Initialize(damage, Color.red);
    }
    
    public void Die()
    {
        if (!_isActive) return;
        _isActive = false;
        
        Died?.Invoke(this);
        
        UnregisterToPauseManager();
        
        IsDead = true;
        
        Rigidbody.velocity = Vector3.zero;
        Rigidbody.isKinematic = true;
        
        var enemyCollider = GetComponent<Collider>();
        if (enemyCollider) enemyCollider.enabled = false;
        
        DropGem();
        
        _animator.SetTrigger("Die");
                
        DOVirtual.DelayedCall(1f, () =>
        {
            foreach (var mat in enemyRenderer.materials)
            {
                if (mat.HasProperty("_Color"))
                {
                    Color startColor = mat.color;
                    Color targetColor = startColor;
                    targetColor.a = 0f;

                    mat.DOColor(targetColor, 1f).OnComplete(() =>
                    {
                        Destroy(gameObject);    
                    });
                }
            }
        });
    }

    private void DropGem()
    {
        if (GemFactory.Instance == null)
        {
            return;
        }

        var gem = GemFactory.Instance.GetGem(GemFactory.Instance.transform);

        gem.transform.position = transform.position + Vector3.up * 1f;
        gem.transform.rotation = Quaternion.identity;

        Color color = enemyData.gemColor;
        float scale = enemyData.gemScale;
        float xp = enemyData.gemXp;
        
        gem.Setup(color, scale, xp);
        GemSpawned?.Invoke(gem);
    }

    public void FinishGameplay()
    {
        _isActive = false;
        GemFactory.Instance = null;

    }

    public void OnPause()
    {
        IsPaused = true;
        _animatorSpeedBeforePause = _animator.speed;
        _animator.speed = 0;
    }

    public void OnResume()
    {
        IsPaused  = false;

        _animator.speed = _animatorSpeedBeforePause;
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