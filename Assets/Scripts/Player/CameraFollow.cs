using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("****References****")]
    public Transform target;
    
    [Header("****CameraAttributes****")]
    public float smoothSpeed = 0.175f;
    public Vector3 offset;
    

    // Update is called once per frame
    void LateUpdate()
    {
        if (transform != null)
        {
            Vector3 desiredPosition = target.position + offset;
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
            transform.position = smoothedPosition;
        
            transform.LookAt(target);
        }
        else
        {
            Application.Quit();
        }
    }
}
