using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

// Plays different music tracks based on the player's score. It listens to the GameManager's OnScoreChanged event and crossfades between tracks when a new score threshold is reached.
public class MusicManager : MonoBehaviour
{
    // Represents a stage of music that plays when the player's score reaches a certain threshold.
    [Serializable]
    public class MusicStage
    {
        [Tooltip("Score needed to reach this stage. The first stage should be 0.")]
        public int scoreThreshold;

        [Tooltip("Track to play during this stage.")]
        public AudioClip clip;
    }

    [Tooltip("Stages in order, lowest score first.")]
    [SerializeField] private MusicStage[] stages;

    [Tooltip("The Music group from MainMixer.")]
    [SerializeField] private AudioMixerGroup musicGroup;

    [Tooltip("Seconds to fade from one track to the next.")]
    [SerializeField] private float fadeDuration = 2f;

    [Tooltip("Volume of the music once faded in.")]
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.5f;

    // Audio Sources for crossfading.
    private AudioSource sourceA;
    private AudioSource sourceB;
    private AudioSource activeSource;

    // The current stage of music based on the player's score. Starts at -1 so the first stage is always triggered.
    private int currentStage = -1;
    private Coroutine fadeRoutine;

    // Initializes the Audio Sources and sets the active source to sourceA.
    private void Awake()
    {
        sourceA = CreateSource();
        sourceB = CreateSource();
        activeSource = sourceA;
    }

    private void OnEnable()
    {
        GameManager.OnScoreChanged += HandleScoreChanged;
    }

    private void OnDisable()
    {
        GameManager.OnScoreChanged -= HandleScoreChanged;
    }

    // Creates a new AudioSource component on this GameObject, sets it up for music playback, and returns it.
    private AudioSource CreateSource()
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.loop = true;
        source.playOnAwake = false;
        source.volume = 0f;
        source.outputAudioMixerGroup = musicGroup;
        return source;
    }

    // Handles the OnScoreChanged event from the GameManager. It checks if the score has reached a new stage and crossfades to the corresponding music track if so.
    private void HandleScoreChanged(int score)
    {
        int newStage = GetStageForScore(score);

        // If the score has reached a new stage, update the current stage and crossfade to the new track.
        if (newStage > currentStage)
        {
            currentStage = newStage;
            CrossfadeTo(stages[newStage].clip);
        }
    }

    // Returns the index of the highest stage that the score qualifies for, or -1 if no stages are reached.
    private int GetStageForScore(int score)
    {
        int result = -1;

        for (int i = 0; i < stages.Length; i++)
        {
            if (score >= stages[i].scoreThreshold)
            {
                result = i;
            }
        }

        return result;
    }

    // Crossfades from the currently active AudioSource to the specified AudioClip over fadeDuration seconds.
    private void CrossfadeTo(AudioClip clip)
    {
        AudioSource nextSource = (activeSource == sourceA) ? sourceB : sourceA;

        nextSource.clip = clip;
        nextSource.volume = 0f;
        nextSource.Play();

        // If a fade is already in progress, stop it before starting a new one.
        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
        }

        fadeRoutine = StartCoroutine(Crossfade(activeSource, nextSource));
        activeSource = nextSource;
    }

    // Coroutine that gradually fades out the 'from' AudioSource while fading in the 'to' AudioSource over fadeDuration seconds.
    private IEnumerator Crossfade(AudioSource from, AudioSource to)
    {
        float startVolume = from.volume;
        float time = 0f;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            float progress = time / fadeDuration;

            from.volume = Mathf.Lerp(startVolume, 0f, progress);
            to.volume = Mathf.Lerp(0f, musicVolume, progress);

            yield return null; // wait one frame
        }

        from.Stop();
        from.volume = 0f;
        to.volume = musicVolume;
    }
}