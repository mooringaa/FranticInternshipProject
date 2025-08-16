using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("****Enemy Attributes****")]
    public float speed = 5f;

    [Header("****References****")]
    public Rigidbody Rigidbody;
    public Transform target;
    public EnemyType enemyType;
    
    [Header("****Fields****")]
    [SerializeField] private GameObject gemPrefab;
    [SerializeField] private AudioSource enemyDeathSound;

    private bool _isActive;

    public event Action<Enemy> Died;

    public void Initialize(Transform playerTransform)
    {
        SetTarget(playerTransform);

        _isActive = true;
    }

    private void SetTarget(Transform t)
    {
        target = t;
    }

    private void FixedUpdate()
    {
        if (!_isActive)
            return;

        var direction = (target.position - transform.position).normalized;
        var targetPosition = Rigidbody.position + direction * (speed * Time.deltaTime);

        Rigidbody.MovePosition(targetPosition);
        transform.LookAt(new Vector3(target.position.x, transform.position.y, target.position.z));
    }

    public void Die()
    {
        // _isActive = false;
        DropGem();

        // enemyDeathSound.Play();
        Died?.Invoke(this);
    }

    public void DropGem()
    {
        Color gemColor = Color.yellow;
        float scale = 1f;
        float xp = 5f;

        switch (enemyType)
        {
            case EnemyType.Type1:
                gemColor = Color.yellow;
                scale = 0.34f;
                xp = 8f;
                break;
            case EnemyType.Type2:
                gemColor = Color.green;
                scale = 0.7f;
                xp = 20f;
                break;
            case EnemyType.Type3:
                gemColor = Color.red;
                scale = 1f;
                xp = 40f;
                break;
        }
        GameObject gem = Instantiate(gemPrefab, transform.position + Vector3.up * 1f, Quaternion.identity);
        gem.GetComponent<Gem>().Setup(gemColor, scale, xp);
    }

    public void OnCollisionEnter(Collision other)
    {
       
            // if (other.gameObject.TryGetComponent<P>(out var collidedEnemy))
            // {
            //     Debug.Log("ProjectileCollidedWithEnemy");
            //     Destroy(_projectile.gameObject);
            //     ProjectileCollidedWithEnemy?.Invoke(collidedEnemy);
            //
            // }
    }
    public enum EnemyType
    {
        Type1,
        Type2,
        Type3
    }
    
    public void FinishGameplay()
    {
        _isActive = false;
    }
}