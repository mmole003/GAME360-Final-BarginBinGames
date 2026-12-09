
using UnityEngine;
using System.Collections;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [Header("Music Settings")]
    public AudioSource musicSource;
    public float replayDelay = 45f;

    private Coroutine musicRoutine;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (musicSource != null && musicSource.clip != null)
        {
            PlayMusic(musicSource.clip);
        }
    }

    public void PlayMusic(AudioClip musicClip)
    {
        if (musicClip == null || musicSource == null)
            return;

        if (musicRoutine != null)
            StopCoroutine(musicRoutine);

        musicSource.clip = musicClip;
        musicSource.loop = false;

        musicRoutine = StartCoroutine(PlayMusicWithDelay());
    }

    private IEnumerator PlayMusicWithDelay()
    {
        while (true)
        {
            musicSource.Play();

            // Wait until the music finishes.
            yield return new WaitWhile(() => musicSource.isPlaying);

            // Wait before playing it again.
            yield return new WaitForSeconds(replayDelay);
        }
    }

    public void StopMusic()
    {
        if (musicRoutine != null)
        {
            StopCoroutine(musicRoutine);
            musicRoutine = null;
        }

        musicSource.Stop();
    }

    public void SetVolume(float volume)
    {
        musicSource.volume = Mathf.Clamp01(volume);
    }
}
