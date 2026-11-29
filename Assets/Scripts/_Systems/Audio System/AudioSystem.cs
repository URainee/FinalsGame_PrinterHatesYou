using UnityEngine;
using System;

public enum SoundType
{
    SFX,
    UI,
    MUSIC,
}

public class AudioSystem : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource _sfxAudioSource;
    [SerializeField] private AudioSource _loopAudioSource;
    [SerializeField] private AudioSource _musicAudioSource;
    public AudioSource SFXAudioSource { get { return _sfxAudioSource; } set { _sfxAudioSource = value; } } 
    public AudioSource LoopAudioSource { get { return _loopAudioSource; } set { _loopAudioSource = value; } }
    public AudioSource MusicAudioSource { get { return _musicAudioSource; } set { _musicAudioSource = value; } }

    [SerializeField] private SoundList[] _soundList;
    public static AudioSystem Instance { get; private set; }

    public SoundList[] SoundList { get { return _soundList; } }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(this.gameObject);
    }

    private void Start()
    {
        _sfxAudioSource.loop = false;
        
        // Instance.AudioSource.loop = false;
    }

    public void PlaySound(SoundType sound, int soundIndex, float volume = 1) 
    {
        //Remove static identifier

        //soundIndex plays the specific audio sound from the list?

        AudioClip[] clips = Instance.SoundList[(int)sound].Sounds;
        AudioClip clip = clips[soundIndex];
        _sfxAudioSource.PlayOneShot(clip, volume);
        //Instance.AudioSource.PlayOneShot(clip, volume);
    }

    public void PlayLoopSound(SoundType sound, int soundIndex, float volume = 1)
    {
        if (_loopAudioSource != null)
        {
            _loopAudioSource.Stop();

            _loopAudioSource.loop = true;

            AudioClip[] clips = _soundList[(int)sound].Sounds;
            AudioClip clip = clips[soundIndex];

            _loopAudioSource.clip = clip;

            _loopAudioSource.Play();
        }
    }

    public void KillLoopSound(SoundType sound, int soundIndex, float volume = 1)
    {
        if (_loopAudioSource != null && _loopAudioSource.loop == true)
        {
            _loopAudioSource.Stop();

            _loopAudioSource.loop = false;
        }
    }

    public void PlayMusic(SoundType sound, int soundIndex, float volume = 1)
    {
        if (_musicAudioSource != null)
        {
            _musicAudioSource.Stop();

            _musicAudioSource.loop = true;

            AudioClip[] clips = _soundList[(int)sound].Sounds;
            AudioClip clip = clips[soundIndex];

            _musicAudioSource.clip = clip;

            _musicAudioSource.Play();
        }
    }

    public void KillMusic()
    {
        if ( _musicAudioSource != null && _musicAudioSource.loop == true)
        {
            _musicAudioSource.Stop();

            _musicAudioSource.loop = false;
        }
    }
}

[Serializable]
public struct SoundList
{
    [SerializeField] public string Name;
    [SerializeField] private AudioClip[] _sounds;

    public AudioClip[] Sounds { get { return _sounds; } }
}
