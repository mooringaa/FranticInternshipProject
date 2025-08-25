using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class Enemy : MonoBehaviour
{
    [Header("****Enemy Attributes****")] public float speed = 5f;

    [Header("****References****")] public Rigidbody Rigidbody;
    private Transform _target;
    public EnemyType enemyType;

    public EnemyData enemyData;

    [SerializeField] private Renderer enemyRenderer;
    private Color originalColor;
    
    private bool _isActive;
    private float _currentHealth;
    public event Action<Enemy> Died;
    public event Action<Gem> GemSpawned;
    [SerializeField] private FloatingDamageText damageTextPrefab;


    private void Awake()
    {
        if (enemyRenderer == null)
            enemyRenderer = GetComponentInChildren<Renderer>();

        originalColor = enemyRenderer.material.color;
    }
    
    public void Initialize(Transform playerTransform, EnemyData data)
    {
        enemyData = data;
        _target = playerTransform;
        _currentHealth = enemyData.maxHealth;
        _isActive = true;
        
        speed = enemyData.speed;
        
        Rigidbody.isKinematic = false;
        Rigidbody.velocity = Vector3.zero;
    }

    private void FixedUpdate()
    {
        if (!_isActive)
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
                // Orijinal emission rengini sakla
                Color originalEmission = mat.GetColor("_EmissionColor");

                // Emission aktif olsun
                mat.EnableKeyword("_EMISSION");

                // Beyaza flash at
                mat.DOColor(Color.white, "_EmissionColor", 0.05f).OnComplete(() =>
                {
                    // Orijinal emission'a geri dön
                    mat.DOColor(originalEmission, "_EmissionColor", 0.1f);
                });
            }
        }
    }

    public void TakeDamage(float damage)
    {
        FlashOnHit();

        
        if (!_isActive) return; 
        _currentHealth -= damage;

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
        textObj.Initialize(damage, Color.red);
    }
    
    public void Die()
    {
        if (!_isActive) return;
        _isActive = false;
        
        Rigidbody.velocity = Vector3.zero;
        Rigidbody.isKinematic = true;
        
        DropGem();
        Died?.Invoke(this);
        
        enabled = false;
    }

    public void DropGem()
    {
        if (GemFactory.Instance == null)
        {
            return;
        }

        var gem = GemFactory.Instance.GetGem();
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
    }
}