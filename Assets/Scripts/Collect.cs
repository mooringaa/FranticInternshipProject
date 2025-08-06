using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collect : PlayerLevel
{

    [SerializeField] private float gemXP = 5f;    
    private void OnTriggerEnter(Collider other)//COLLISION WITH PLAYER
    {
        Debug.Log("Triggered with: " + other.name);
        if (other.gameObject.CompareTag("Gem"))
        {
            currentXP += gemXP;
            if (currentXP >= currentLevelUpThreshold)
            {
                gemXP += gemXP * 0.24f;
                LevelUp();
            }
            Destroy(other.gameObject);
        }
    }
}
