using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum PlayerType {RobotSoldier1, RobotSoldier2, RobotSoldier3}

[CreateAssetMenu(fileName = "Player", menuName = "ScriptableObjects/Player")]

public class PlayerSO : ScriptableObject
{
    public string playerName;
    public PlayerType playerType;
    public GameObject playerPrefab;
    
    public float playerColor;

    public float playerSpeed;

    public float playerHealth;
    public float playerMaxHealth;

    public int numberOfEnemyPrefabsToCreate;
}
