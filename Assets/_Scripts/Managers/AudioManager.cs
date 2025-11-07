using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class Sound
{
    public string name;
    public AudioClip clip;
    [Range(0f, 1f)] public float volume = 1f;
    [Range(0.1f, 3f)] public float pitch = 1f;
    public bool loop = false;

    [HideInInspector] public AudioSource source;
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Music")]
    [SerializeField] private Sound[] musicTracks;

    [Header("Sound Effects")]
    [SerializeField] private Sound[] soundEffects;

    [Header("Settings")]
    [SerializeField] private float masterVolume = 1f;
    [SerializeField] private float musicVolume = 0.7f;
    [SerializeField] private float sfxVolume = 1f;

    private Dictionary<string, Sound> musicDict = new Dictionary<string, Sound>();
    private Dictionary<string, Sound> sfxDict = new Dictionary<string, Sound>();

    private Sound currentMusic;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeAudio();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeAudio()
    {
        // Initialize music
        foreach (Sound sound in musicTracks)
        {
            sound.source = gameObject.AddComponent<AudioSource>();
            sound.source.clip = sound.clip;
            sound.source.volume = sound.volume * musicVolume * masterVolume;
            sound.source.pitch = sound.pitch;
            sound.source.loop = sound.loop;

            musicDict[sound.name] = sound;
        }

        // Initialize SFX
        foreach (Sound sound in soundEffects)
        {
            sound.source = gameObject.AddComponent<AudioSource>();
            sound.source.clip = sound.clip;
            sound.source.volume = sound.volume * sfxVolume * masterVolume;
            sound.source.pitch = sound.pitch;
            sound.source.loop = sound.loop;

            sfxDict[sound.name] = sound;
        }
    }

    public void PlayMusic(string name)
    {
        if (!musicDict.ContainsKey(name))
        {
            Debug.LogWarning($"Music '{name}' not found!");
            return;
        }

        // Stop current music
        if (currentMusic != null && currentMusic.source.isPlaying)
        {
            currentMusic.source.Stop();
        }

        currentMusic = musicDict[name];
        currentMusic.source.Play();
    }

    public void StopMusic()
    {
        if (currentMusic != null)
        {
            currentMusic.source.Stop();
        }
    }

    public void PlaySFX(string name)
    {
        if (!sfxDict.ContainsKey(name))
        {
            Debug.LogWarning($"SFX '{name}' not found!");
            return;
        }

        sfxDict[name].source.PlayOneShot(sfxDict[name].clip);
    }

    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        UpdateAllVolumes();
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        UpdateAllVolumes();
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        UpdateAllVolumes();
    }

    private void UpdateAllVolumes()
    {
        foreach (var sound in musicDict.Values)
        {
            sound.source.volume = sound.volume * musicVolume * masterVolume;
        }

        foreach (var sound in sfxDict.Values)
        {
            sound.source.volume = sound.volume * sfxVolume * masterVolume;
        }
    }
}
