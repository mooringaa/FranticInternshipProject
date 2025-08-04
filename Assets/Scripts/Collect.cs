using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collect : PlayerLevel
{

    [SerializeField] private float gemXP = 5f;    
    private void OnCollisionEnter(Collision collision) //COLLISION WITH PLAYER
    {
        if (collision.gameObject.CompareTag("Gem"))
        {
            currentXP += gemXP;
            if (currentXP >= currentLevelUpThreshold)
            {
                gemXP += gemXP * 0.24f;
                LevelUp();
            }
            Destroy(collision.gameObject);
        }
    }
}
