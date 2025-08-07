using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyFollow : MonoBehaviour
{
    public float speed = 3f;
    [SerializeField] public float attackDamage = 10f;
    [SerializeField] private float attackCooldown = 0.5f;
    private float attackTimer;
    
    public Transform target;
    public Animator animator;
    
    PlayerHealth playerHealth;

    private void Start()
    {
        playerHealth = FindObjectOfType<PlayerHealth>();
    }

    public void SetTarget(Transform t)
    {
        target = t;
    }
    private void Update()
    {
        if (target == null)
        {
            Debug.Log($"{name}: No target assigned.");
            return;
        }
        else
        {
            float step = speed * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, target.position, step);
            transform.LookAt(new Vector3(target.position.x, transform.position.y, target.position.z));
        
            attackTimer += Time.deltaTime;
        }
        
    }

    public void OnCollisionStay(Collision other)
    {
        if (other.gameObject.tag == "Player")
        {
            playerHealth.TakeDamage(attackDamage);

            if (attackTimer >= attackCooldown)
            {
                attackTimer = 0f;
                //animator?.SetTrigger("attacking");
                
                //damage logic with health script
                playerHealth.TakeDamage(attackDamage);
            }
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            target = other.transform;
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            target = null;
        }
    }
}
