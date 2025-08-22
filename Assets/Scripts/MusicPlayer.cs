using System.Collections.Generic;
using UnityEngine;

public enum MusicType{

    /*00*/LinkinPark1,
    /*01*/LambOfGod1,
    /*02*/SoAD1,
}
[RequireComponent(typeof(AudioSource))]
public class MusicPlayer : MonoBehaviour
{
    [Header("Playlist Settings")]
    public List<AudioClip> playlist;
    private AudioSource _audioSource;
    private int _currentTrack = 0;
    
    private void Start()
    {
        _audioSource = GetComponent<AudioSource>();
        PlayTrack(_currentTrack);
    }

    private void LateUpdate()
    {
        // If the song has finished, move to the next one
        if (!_audioSource.isPlaying && _audioSource.time == 0f)
        {
            NextTrack();
        }
    }

    private void PlayTrack(int index)
    {
        if (playlist.Count == 0) return;

        _audioSource.clip = playlist[index];
        if (_audioSource.clip.name.Contains("Laid"))
        {
            _audioSource.volume = 0.32f;
        }
        else if (_audioSource.clip.name.Contains("Chop"))
        {
            _audioSource.volume = 0.4f;
        }
        else if (_audioSource.clip.name.Contains("Linkin"))
        {
            _audioSource.volume = 1f;
        }
        
        _audioSource.Play();
    }

    public void NextTrack()
    {
        _currentTrack++;

        // If you want looping playlist:
        if (_currentTrack >= playlist.Count)
            _currentTrack = 0;

        PlayTrack(_currentTrack);
    }
    
    
}