using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("Audio Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float masterVolume = 0.5f;
    [SerializeField] private float alertCooldown = 1.5f;

    private AudioSource audioSource;
    private AudioClip keycardClip;
    private AudioClip unlockClip;
    private AudioClip alertClip;
    private AudioClip investigateClip;
    private AudioClip victoryClip;
    private AudioClip gameOverClip;

    private float lastAlertTime = -10f;
    private float lastInvestigateTime = -10f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; // 2D sound so it is always clearly audible

        GenerateSoundClips();
    }

    private void Start()
    {
        // Subscribe to GameManager events to keep audio decoupled from gameplay logic
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnKeycardsChanged += HandleKeycardsChanged;
            GameManager.Instance.OnExtractionUnlocked += PlayUnlockSound;
            GameManager.Instance.OnVictory += PlayVictorySound;
            GameManager.Instance.OnGameOver += HandleGameOver;
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnKeycardsChanged -= HandleKeycardsChanged;
            GameManager.Instance.OnExtractionUnlocked -= PlayUnlockSound;
            GameManager.Instance.OnVictory -= PlayVictorySound;
            GameManager.Instance.OnGameOver -= HandleGameOver;
        }
    }

    private void GenerateSoundClips()
    {
        keycardClip = CreateSequenceClip("SFX_Keycard", new float[] { 660f, 990f }, 0.09f);
        unlockClip = CreateSequenceClip("SFX_Unlock", new float[] { 523.25f, 659.25f, 1046.5f }, 0.11f);
        alertClip = CreateSequenceClip("SFX_Alert", new float[] { 880f, 1174.66f }, 0.11f);
        investigateClip = CreateSequenceClip("SFX_Investigate", new float[] { 440f, 369.99f }, 0.09f);
        victoryClip = CreateSequenceClip("SFX_Victory", new float[] { 523.25f, 659.25f, 783.99f, 1046.5f }, 0.13f);
        gameOverClip = CreateSequenceClip("SFX_GameOver", new float[] { 392f, 329.63f, 220f }, 0.16f);
    }

    // Generates a clean procedural AudioClip from an array of frequencies (Hz)
    private AudioClip CreateSequenceClip(string clipName, float[] frequencies, float noteDuration)
    {
        int sampleRate = 44100;
        int samplesPerNote = Mathf.RoundToInt(sampleRate * noteDuration);
        int totalSamples = samplesPerNote * frequencies.Length;
        float[] samples = new float[totalSamples];

        for (int n = 0; n < frequencies.Length; n++)
        {
            float freq = frequencies[n];
            int offset = n * samplesPerNote;

            for (int i = 0; i < samplesPerNote; i++)
            {
                float t = (float)i / sampleRate;
                float normalized = (float)i / samplesPerNote;

                // Quick fade-in and smooth fade-out per note to avoid audio clicks
                float fadeIn = Mathf.Clamp01(normalized / 0.08f);
                float fadeOut = 1f - normalized;
                float envelope = fadeIn * fadeOut;

                samples[offset + i] = Mathf.Sin(2f * Mathf.PI * freq * t) * envelope;
            }
        }

        AudioClip clip = AudioClip.Create(clipName, totalSamples, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private void HandleKeycardsChanged(int collected, int total)
    {
        // Ignore the initial 0/4 update on Start, and let PlayUnlockSound handle the final keycard
        if (collected > 0 && collected < total)
        {
            PlayClip(keycardClip);
        }
    }

    private void HandleGameOver(string reason)
    {
        PlayClip(gameOverClip);
    }

    public void PlayUnlockSound()
    {
        PlayClip(unlockClip);
    }

    public void PlayVictorySound()
    {
        PlayClip(victoryClip);
    }

    public void PlayAlertSound()
    {
        if (Time.time - lastAlertTime < alertCooldown) return;
        lastAlertTime = Time.time;
        PlayClip(alertClip);
    }

    public void PlayInvestigateSound()
    {
        if (Time.time - lastInvestigateTime < alertCooldown) return;
        lastInvestigateTime = Time.time;
        PlayClip(investigateClip);
    }

    private void PlayClip(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip, masterVolume);
        }
    }
}