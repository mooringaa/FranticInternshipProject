using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum CollectibleType {Gem, Coin}

[CreateAssetMenu(fileName = "Collectible", menuName = "ScriptableObjects/Collectible")]

public class CollectibleSO : ScriptableObject
{
    public string collectibleName;
    public CollectibleType collectibleType;
    public GameObject collectiblePrefab;
    
    public float collectibleScale;
    
    public float collectibleXp;
    public float collectibleColor;
    
    public float collectibleLifeTime;
}
