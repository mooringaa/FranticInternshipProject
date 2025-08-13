using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gem : MonoBehaviour
{
    public float xpValue;

    public float gemXpValue = 5f;
    //[SerializeField] private AudioSource gemCollectSound;
    //[SerializeField] private AudioSource levelUpSound;
    private PlayerLevelManager _playerLevelManager;
    private PlayerLevel _playerLevel;
    private PlayerManager _playerManager;

    private void Awake()
    {
        _playerLevel = FindObjectOfType<PlayerLevel>();
    }
    
    public void Setup(Color color, float scale, float xp)
    {
        GetComponent<Renderer>().material.color = color;
        transform.localScale = Vector3.one  * scale;
        gemXpValue = xp;
    }
    //
    // private void OnTriggerEnter(Collider other)
    // {
    //     //Debug.Log("Triggered with: " + other.name); 
    //     if (other.CompareTag("Player"))
    //     {
    //         Debug.Log("Collected gem!"); 
    //         _playerLevel.LevelUp();
    //         _playerLevel.currentXP += gemXpValue;
    //         // Debug.Log("CurrentPlayerXP"+_playerLevel.currentXP);
    //         // Debug.Log("XP GEM"+gemXpValue);
    //         // //gemCollectSound.Play();
    //
    //         if (_playerLevel.currentXP >= _playerLevel.currentLevelUpThreshold)
    //         {
    //             
    //             _playerLevel.LevelUp();
    //             //levelUpSound.Play();
    //         }
    //         
    //         Destroy(gameObject);
    //     }
    // }
}
