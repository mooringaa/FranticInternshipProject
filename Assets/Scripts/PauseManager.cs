using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class PauseManager
{
   private static List<IPausable> _pausables = new();

   [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
   public static void Reseting()
   {
      _pausables?.Clear();
      _pausables = new List<IPausable>();
   }
   
   public static void AddPausable(IPausable pausable)
   {
      _pausables.Add(pausable);
   }

   public static void RemovePausable(IPausable pausable)
   {
      _pausables.Remove(pausable);
   }

   public static void Pause()
   {
      foreach (IPausable pausable in _pausables)
      {
         pausable.OnPause();
      }
   }

   public static void Resume()
   {
      foreach (IPausable pausable in _pausables)
      {
         pausable.OnResume();
      }
   }
}
