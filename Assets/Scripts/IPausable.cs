using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IPausable
{
    public bool IsPaused { set; get; }
    public void OnPause();
    public void OnResume();

    public void RegisterToPauseManager();
    public void UnregisterToPauseManager();
}
