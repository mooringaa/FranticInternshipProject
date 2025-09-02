using UnityEngine;


[CreateAssetMenu(fileName = "EnemyData", menuName = "Enemies/EnemyData", order = 0)]
public class EnemyData : ScriptableObject
{
    [Header("General Settings")]
    public string enemyName;
    public EnemyType enemyType;
    public float maxHealth = 50f;
    public float speed = 5f;
    public float enemyDamage = 20f;
    
    [Header("Spawn Settings")]
    public float spawnInterval = 2f;
    public float spawnRadiusMin = 40f;
    public float spawnRadiusMax = 60f;
    
    [Header("Gem Drop Settings")]
    public Color gemColor = Color.yellow;
    public float gemScale = 1f;
    public float gemXp = 5f;

    [Header("Visuals & Prefab")]
    public GameObject prefab;
}

public enum EnemyType
{
    Type1,
    Type2,
    Type3,
    Type4
}