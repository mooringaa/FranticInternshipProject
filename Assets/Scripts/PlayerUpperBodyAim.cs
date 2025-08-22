using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerUpperBodyAim : MonoBehaviour
{
    public Animator animator;
    public Transform target; // Assign projectile target here (enemy or aim point)

    void OnAnimatorIK(int layerIndex)
    {
        if (target == null) return;

        // Enable IK on upper body (layer 1 in your case)
        animator.SetLookAtWeight(1.0f, 0.5f, 1.0f); 
        animator.SetLookAtPosition(target.position);
    }
}
