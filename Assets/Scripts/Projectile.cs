using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Projectile : MonoBehaviour {

    private Rigidbody _rb;
    
    void Update()
    {
        InvokeRepeating("Fire", 2.0f, 0.3f);
    }
    private void Awake() {
        
    }

    public void Fire(float speed, Vector3 direction) {
        _rb = GetComponent<Rigidbody>();
        _rb.velocity = direction * speed;
        
    }

    
}