using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum MusicType
{
    /*00*/LinkinPark1, 
    /*01*/SoAD1,
    /*02*/LambOfGod1,
    /*03*/
    /*04*/
    /*05*/
}

[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    [SerializeField] private AudioClip[] _musicList;
    private static MusicManager _instance;
    private AudioSource _audioSource;
    private int _trackNum;
    
    private void Awake()
    {
        _instance = this;
    }

    private void Start()
    {
        _audioSource = GetComponent<AudioSource>();
    }
    public static void PlayTrack(MusicType music, float volume = 1)
    {
        _instance._audioSource.PlayOneShot(_instance._musicList[(int)music], volume);
    }
    
 
    //PlayTrack method should be SelectTrack but another method should select it.
    //Panel Menu UI will know MusicManager and user should be able to pass between tracks
    //and toggle the float volume
    
}
