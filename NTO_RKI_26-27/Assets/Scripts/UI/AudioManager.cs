using UnityEngine;
using System.Collections;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Звуковые эффекты (SFX)")]
    public Sound[] Sounds;

    [Header("Фоновая музыка (BGM)")]
    public Sound[] MusicTracks;

    private AudioSource _sfxSource;
    private AudioSource _musicSource;
    private Coroutine _musicTransitionCoroutine;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeAudio();
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    private void InitializeAudio()
    {
        _sfxSource = gameObject.AddComponent<AudioSource>();
        _musicSource = gameObject.AddComponent<AudioSource>();
        _musicSource.loop = true;
        _musicSource.playOnAwake = false;
    }

    public void PlaySFX(string soundName)
    {
        Sound s = System.Array.Find(Sounds, sound => sound.Name == soundName);
        if (s == null) return;

        _sfxSource.PlayOneShot(s.clip, s.Volume);
    }

    public void PlayMusic(string trackName)
    {
        float fadeDuration = 1.0f;
        Sound newTrack = System.Array.Find(MusicTracks, track => track.Name == trackName);
        if (newTrack == null) return;

        if (_musicSource.clip == newTrack.clip && _musicSource.isPlaying) return;

        if (_musicTransitionCoroutine != null)
            StopCoroutine(_musicTransitionCoroutine);

        _musicTransitionCoroutine = StartCoroutine(TransitionMusic(newTrack, fadeDuration));
    }

    private IEnumerator TransitionMusic(Sound newTrack, float fadeDuration)
    {
        if (_musicSource.isPlaying)
        {
            float startVolume = _musicSource.volume;
            for (float t = 0; t < fadeDuration; t += Time.deltaTime)
            {
                _musicSource.volume = Mathf.Lerp(startVolume, 0f, t / fadeDuration);
                yield return null;
            }
            _musicSource.volume = 0f;
            _musicSource.Stop();
        }

        _musicSource.clip = newTrack.clip;
        _musicSource.Play();

        float targetVolume = newTrack.Volume;
        for (float t = 0; t < fadeDuration; t += Time.deltaTime)
        {
            _musicSource.volume = Mathf.Lerp(0f, targetVolume, t / fadeDuration);
            yield return null;
        }
        _musicSource.volume = targetVolume;
    }

    public void StopMusic(float fadeDuration = 1.0f)
    {
        if (_musicTransitionCoroutine != null)
            StopCoroutine(_musicTransitionCoroutine);

        _musicTransitionCoroutine = StartCoroutine(FadeOutMusic(fadeDuration));
    }

    private IEnumerator FadeOutMusic(float fadeDuration)
    {
        if (_musicSource.isPlaying)
        {
            float startVolume = _musicSource.volume;
            for (float t = 0; t < fadeDuration; t += Time.deltaTime)
            {
                _musicSource.volume = Mathf.Lerp(startVolume, 0f, t / fadeDuration);
                yield return null;
            }
            _musicSource.volume = 0f;
            _musicSource.Stop();
        }
    }
}

[System.Serializable]
public class Sound
{
    public string Name;
    public bool Loop;
    public AudioClip clip;
    [Range(0f, 1f)]
    public float Volume;
}