using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WaveConfig", menuName = "Enemies/WaveConfig", order = 0)]
public class WaveConfig : ScriptableObject
{
    [Header("Wave Settings")]
    public string waveName = "New Wave";
    public float spawnInterval = 2f; // interval between spawns
    public int enemyCount = 10;      // total enemies to spawn in this wave

    [Header("Enemy Types")]
    public List<EnemyData> enemyTypes; // list of possible enemies to spawn
}