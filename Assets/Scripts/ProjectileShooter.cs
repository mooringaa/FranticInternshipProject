using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class ProjectileShooter : MonoBehaviour {
    [SerializeField] private float projectileSpeed;
    [SerializeField] private Projectile projectilePrefab;

    private void Start()
    {
        InvokeRepeating("Fire", 2.0f, 0.3f);
    }

    private void Update()
    {
        if (Input.GetMouseButton(0))
        {
            var position = transform.position + transform.forward; 
            var rotation = transform.rotation; 
            var projectile = Instantiate(projectilePrefab, position, rotation); 
            Delay();
            projectile.Fire(projectileSpeed, transform.forward);
        }
    }

    private void Delay()
    {
        InvokeRepeating("Fire", 2.0f, 1f);
    }
}