using UnityEngine;
using UnityEngine.Audio;


public class AudioManager : MonoBehaviour
{
    // Singleton instance of the AudioManager. This allows other scripts to easily access it without needing a direct reference.
    public static AudioManager Instance { get; private set; }

    [Header("Mixer")]
    [Tooltip("The SFX group from MainMixer.")]
    [SerializeField] private AudioMixerGroup sfxGroup;

    [Header("Event Sounds")]
    [SerializeField] private AudioClip drainSound;
    [SerializeField] private AudioClip gameOverSound;

    [Header("Settings")]
    [Tooltip("How many sounds can play at the same time.")]
    [SerializeField] private int voices = 8;

    [Tooltip("Random pitch range so repeated sounds don't sound robotic.")]
    [SerializeField] private float minPitch = 0.9f;
    [SerializeField] private float maxPitch = 1.1f;

    // Pool of Audio Sources for playing sound effects. The nextVoice index keeps track of which Audio Source to use next, looping back to the start when it reaches the end.
    private AudioSource[] pool;
    private int nextVoice;

    // Initializes the AudioManager singleton instance and sets up the pool of Audio Sources for playing sound effects. If another instance already exists, this one is destroyed to enforce the singleton pattern.
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        pool = new AudioSource[voices];
        for (int i = 0; i < voices; i++)
        {
            pool[i] = gameObject.AddComponent<AudioSource>();
            pool[i].playOnAwake = false;
            pool[i].outputAudioMixerGroup = sfxGroup;
        }


    }

    // Applies saved volume settings to the SFX group when the game starts. This ensures that the player's preferred volume level is respected across sessions.
    private void Start()
    {
        if (sfxGroup != null)
        {
            VolumeSettings.ApplySaved(sfxGroup.audioMixer);
        }
    }

    // Cleans up the singleton instance when this AudioManager is destroyed. If this instance is the current singleton, it sets the Instance to null.
    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void OnEnable()
    {
        Drain.OnBallDrained += PlayDrainSound;
        GameManager.OnGameOver += PlayGameOverSound;
    }

    private void OnDisable()
    {
        Drain.OnBallDrained -= PlayDrainSound;
        GameManager.OnGameOver -= PlayGameOverSound;
    }

    // Static method to play a sound effect. It checks if the AudioManager instance exists and calls the instance method to play the sound effect on the next available voice.
    public static void Play(AudioClip clip, float volume = 1f)
    {
        if (Instance != null)
        {
            Instance.PlaySFX(clip, volume);
        }
    }

    // Plays a sound effect using the next available Audio Source in the pool. It sets the clip, volume, and random pitch, then plays the sound. If the clip is null, it does nothing.
    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;

        AudioSource source = pool[nextVoice];
        nextVoice = (nextVoice + 1) % pool.Length; // loop back to 0 after the last voice

        source.clip = clip;
        source.volume = volume;
        source.pitch = Random.Range(minPitch, maxPitch);
        source.Play();
    }

    private void PlayDrainSound(Rigidbody2D drainedBall)
    {
        PlaySFX(drainSound);
    }

    // Plays the game over sound effect when the game ends. This method is called in response to the OnGameOver event from the GameManager.
    private void PlayGameOverSound(int finalScore)
    {
        PlaySFX(gameOverSound);
    }
}