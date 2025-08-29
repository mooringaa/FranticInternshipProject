using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : MonoBehaviour, IPausable
{
    [Header("****Joystick****")]
    public Joystick joystick;

    private IPausable _pausableImplementation;

    
    public bool IsPaused { get; set; }
    public void Initialize()
    {
        RegisterToPauseManager();
    }

    public void StartGameplay()
    {
        ResumeGameplay();
    }
    
    public void FinishGameplay()
    {
        PauseGameplay();
    }
    
    public void EndGameplayCompletely()
    {
        UnregisterToPauseManager();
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
        OnPause();
    }

    public void ResumeGameplay()
    {
        OnResume();
    }

    public void OnPause()
    {
        IsPaused = true;
        joystick.enabled = false;

        //Reset joystick
        joystick.OnPointerUp(null);
    }

    public void OnResume()
    {
        IsPaused = false;
        joystick.enabled = true;

    }

    public void RegisterToPauseManager()
    {
        PauseManager.AddPausable(this);
    }

    public void UnregisterToPauseManager()
    {
        PauseManager.RemovePausable(this);
    }


}