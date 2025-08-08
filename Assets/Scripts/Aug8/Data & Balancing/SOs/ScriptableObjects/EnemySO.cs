using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EnemyType {Type1 , Type2 , Type3}

[CreateAssetMenu(fileName = "EnemySO", menuName = "ScriptableObjects/EnemySO")]
public class EnemySO : ScriptableObject
{
    public string enemyName;
    public EnemyType enemyType;
    public GameObject enemyPrefab;

    public float enemyScale;
    
    public float enemyHealth;
    
    public float enemyAttackDamage;
    public float enemyAttackCooldown;

    public float enemyWalkSpeed;
    
    public float enemySpawnRangeMin;
    public float enemySpawnRangeMax;
    public float enemySpawnInterval;
}

