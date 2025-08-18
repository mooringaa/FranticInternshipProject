// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
//
// public class GemManager : MonoBehaviour
// {
//     private List<Gem> _gems;
//     private PlayerManager _playerManager;
//
//     public void Initialize(PlayerManager playerManager)
//     {
//         _playerManager = playerManager;
//     }
//
//     public void StartGameplay()
//     {
//         _gems?.Clear();
//         _gems = new List<Gem>();
//     }
//
//     public void FinishGameplay()
//     {
//         for (int i = _gems.Count - 1; i >= 0; i--)
//         {
//             Destroy(_gems[i].gameObject);
//             Destroy(_gems[i]);
//             _gems.RemoveAt(i);
//         }
//     }
//
//     public void ActivateGems()
//     {
//         
//     }
//
//     public void DeactivateGems()
//     {
//         
//     }
//
//     public void OnGemDropped()
//     {
//         
//     }
//
//     public void OnGemCollected()
//     {
//         
//     }
//     
//     
// }
//
