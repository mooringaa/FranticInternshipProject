using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum MusicType
{
    /*00*/LinkinPark1, 
    /*01*/SoAD1,
    /*02*/KnifeParty1,
    /*03*/LambOfGod1,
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
    private bool _isPlaying = false;
    
    private void Awake()
    {
        if (_instance == null)
            _instance = this;
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void Start()
    {
        _audioSource = GetComponent<AudioSource>();
        _audioSource.loop = false;
        _audioSource.volume = 1f;

        StartCoroutine(PlayMusicSequentially());
    }
    
    private IEnumerator PlayMusicSequentially()
    {
        while (true)
        {
            if (!_audioSource.isPlaying && _isPlaying)
            {
                PlayTrack(_trackNum);
                _trackNum = (_trackNum + 1) % _musicList.Length;
            }
            yield return null;
        }
    }
    
    private void PlayTrack(int index)
    {
        if (index < 0 || index >= _musicList.Length) return;
        _audioSource.clip = _musicList[index];
        _audioSource.Play();
    }
    
    public static void PlayTrack(MusicType music)
    {
        if (_instance == null) return;

        int index = (int)music;
        if (index < 0 || index >= _instance._musicList.Length) return;

        _instance._trackNum = index;
        _instance._audioSource.clip = _instance._musicList[index];
        _instance._audioSource.Play();
        _instance._isPlaying = true;
    }

    // --- Public Controls ---
    public static void Play() => _instance._isPlaying = true;

    public static void Stop()
    {
        if (_instance == null) return;
        _instance._audioSource.Stop();
        _instance._isPlaying = false;
    }

    public static void NextTrack()
    {
        _instance._trackNum = (_instance._trackNum + 1) % _instance._musicList.Length;
        _instance.PlayTrack(_instance._trackNum);
        _instance._isPlaying = true;
    }

    public static void PreviousTrack()
    {
        _instance._trackNum = (_instance._trackNum - 1 + _instance._musicList.Length) % _instance._musicList.Length;
        _instance.PlayTrack(_instance._trackNum);
        _instance._isPlaying = true;
    }


    public static void SetVolume(float volume)
    {
        _instance._audioSource.volume = Mathf.Clamp01(volume);
    }
 
    //PlayTrack method should be SelectTrack but another method should select it.
    //Panel Menu UI will know MusicManager and user should be able to pass between tracks
    //and toggle the float volume
    
}
