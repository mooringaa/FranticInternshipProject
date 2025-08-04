using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collect : GemManager
{
    
    
    private void OnCollisionEnter(Collision collision) //COLLISION WITH PLAYER
    {
        if (collision.gameObject.CompareTag("Gem"))
        {
            Destroy(collision.gameObject);
        }
    }
}
