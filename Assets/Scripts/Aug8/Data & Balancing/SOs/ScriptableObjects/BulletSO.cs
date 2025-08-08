using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BulletType {Small, Medium, Big, Explosive}

[CreateAssetMenu(fileName = "BulletSO", menuName = "ScriptableObjects/BulletSO")]

public class BulletSO : ScriptableObject
{
    public string bulletName;
    public BulletType bulletType;
    public GameObject bulletPrefab;

    public float bulletScale;
    
    public float bulletDamage;
    public float bulletSpeed;
    
    public float bulletLifeTime;
}
