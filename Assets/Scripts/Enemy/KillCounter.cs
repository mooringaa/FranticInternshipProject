using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KillCounter : MonoBehaviour
{
    public static ScoreManager scoreManager;
    public static int killCounter = 0;

    void Start()
    {
        scoreManager = FindObjectOfType<ScoreManager>();
    }

    void OnCollisionEnter(Collision other) {

        if (other.gameObject.CompareTag("Enemy"))
        {
            Enemy enemy = other.gameObject.GetComponent<Enemy>();

            if (enemy != null)
            {
                enemy.Die(); //Handle gem drop and Destroy the collided object (enemy) in class Enemy
            }
            
            // Destroy(other.gameObject); //Enemy used to be destroyed in this class which then the project did not have the class "Enemy"
            Destroy(gameObject);
            killCounter++;
            scoreManager.Score += 1 ;;
        }
    }	
}
