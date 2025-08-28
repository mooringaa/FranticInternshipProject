using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    [Header("****Joystick****")]
    public Joystick joystick;

    public void Initialize()
    {
    }

    public void StartGameplay()
    {
        joystick.enabled = true;
    }

    public void FinishGameplay()
    {
        joystick.enabled = false;
    }
    
    public void EndGameplayCompletely()
    {
        joystick.enabled = false;
    }

    public float GetHorizontalInput()
    {
        return joystick.Horizontal;
    }

    public float GetVerticalInput()
    {
        return joystick.Vertical;
    }

    public void PauseGameplay()
    {
        
    }
}