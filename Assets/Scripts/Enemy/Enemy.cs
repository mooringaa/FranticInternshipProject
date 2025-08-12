using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public enum EnemyType
    {
        Type1,
        Type2,
        Type3
    }

    public EnemyType enemyType;

    public EnemyFollow enemyFollow;

    [SerializeField] private GameObject gemPrefab;

    [SerializeField] private AudioSource enemyDeathSound;

    public event Action<Enemy> Died;

    public void Initialize(Transform playerTransform)
    {
        enemyFollow.SetTarget(playerTransform);
    }

    public void Die()
    {
        DropGem();
        enemyDeathSound.Play();

        Died?.Invoke(this);
    }

    private void DropGem()
    {
        Color gemColor = Color.yellow;
        float scale = 1f;
        float xp = 5f;

        switch (enemyType)
        {
            case EnemyType.Type1:
                gemColor = Color.yellow;
                scale = 0.34f;
                xp = 5f;
                break;
            case EnemyType.Type2:
                gemColor = Color.green;
                scale = 0.7f;
                xp = 20f;
                break;
            case EnemyType.Type3:
                gemColor = Color.red;
                scale = 1f;
                xp = 50f;
                break;
        }

        GameObject gem = Instantiate(gemPrefab, transform.position + Vector3.up * 1f, Quaternion.identity);
        gem.GetComponent<Gem>().Setup(gemColor, scale, xp);
    }

    public void Reset()
    {
        Debug.Log("Enemy clicked reset");
    }
}