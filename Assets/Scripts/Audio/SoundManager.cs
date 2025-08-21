using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SoundType
{
    [Header("Enemy Sounds")]
    /*00*/EnemyDeath, 
    /*01*/EnemyTakeDamage,
    [Header("Player Sounds")]
    /*02*/PlayerTakeDamage,
    /*03*/PlayerLevelUp,
    /*04*/PlayerCollectGem,
    /*05*/PlayerHeal,
    /*06*/PlayerDeath, 
    /*07*/ProjectileShoot,
    [Header("UI Button Sounds")]
    /*08*/ClickButton,
    /*09*/ClickBigButton,
    /*10*/ClickButton2,
    /*11*/ClickButton3,
    /*12*/GameOver,
}
[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioClip[] _soundList;
    private static SoundManager _instance;
    private AudioSource _audioSource;
    
    private void Awake()
    {
        _instance = this;
    }

    private void Start()
    {
        _audioSource = GetComponent<AudioSource>();
    }
    
    public static void PlaySound(SoundType sound, float volume = 1)
    {
        _instance._audioSource.PlayOneShot(_instance._soundList[(int)sound], volume);
    }
}