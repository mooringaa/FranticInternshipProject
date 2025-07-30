using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JoystickController : MonoBehaviour
{
    
    public Joystick joystick;

    public Rigidbody rb;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 input = new Vector3(joystick.Horizontal, 0, joystick.Vertical);
        rb.MovePosition((Vector3)transform.position + 10 * Time.deltaTime * input);

        if (input != Vector3.zero)
        {
            transform.forward = input;
        }
    }
}
