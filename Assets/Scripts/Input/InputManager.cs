using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    public Joystick joystick;

    public void Initialize()
    {
    }

    public float GetHorizontalInput()
    {
        return joystick.Horizontal;
    }

    public float GetVerticalInput()
    {
        return joystick.Vertical;
    }
}