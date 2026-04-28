using UnityEngine;
using UnityEngine.EventSystems;

// Plays a heavy lever-like sound when the lever is touched/clicked.
// This is only for sound feedback, not animation.
public class LeverTouchSound : MonoBehaviour, IPointerDownHandler
{
    [Header("Sound Settings")]
    [SerializeField] private float soundVolume = 0.55f;

    private AudioSource audioSource;
    private AudioClip leverClip;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.volume = soundVolume;

        leverClip = CreateLeverPullClip();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        PlayLeverSound();
    }

    private void PlayLeverSound()
    {
        if (audioSource == null || leverClip == null)
            return;

        audioSource.pitch = 1f;
        audioSource.PlayOneShot(leverClip, soundVolume);
    }

    private AudioClip CreateLeverPullClip()
    {
        int sampleRate = 44100;
        float duration = 0.65f;
        int sampleCount = Mathf.CeilToInt(sampleRate * duration);

        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)sampleRate;
            float progress = i / (float)sampleCount;

            // Low mechanical pull sound: starts deep, then slightly rises.
            float frequency = Mathf.Lerp(90f, 180f, progress);

            // Adds a rough mechanical feel.
            float baseTone = Mathf.Sin(2f * Mathf.PI * frequency * t);
            float roughTone = Mathf.Sin(2f * Mathf.PI * frequency * 2.3f * t) * 0.35f;
            float noise = Random.Range(-0.15f, 0.15f);

            // Smooth fade in and fade out.
            float fadeIn = Mathf.Clamp01(progress / 0.08f);
            float fadeOut = 1f - Mathf.Clamp01((progress - 0.75f) / 0.25f);
            float envelope = fadeIn * fadeOut;

            samples[i] = (baseTone + roughTone + noise) * envelope * 0.35f;
        }

        AudioClip clip = AudioClip.Create("Procedural_Lever_Pull_Sound", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);

        return clip;
    }
}