using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Controls one slot reel.
// Handles fast spinning, suspense slowdown, final symbol selection, and tick sound.
public class ReelController : MonoBehaviour
{
    [Header("UI Reference")]
    [SerializeField] private Image symbolImage;

    [Header("Spin Speed Settings")]
    [SerializeField] private float fastDelay = 0.045f;
    [SerializeField] private float mediumDelay = 0.11f;
    [SerializeField] private float slowDelay = 0.42f;
    [SerializeField] private float suspenseDelay = 0.75f;

    [Header("Sound Settings")]
    [SerializeField] private bool enableSpinSound = true;
    [SerializeField] private float soundVolume = 0.22f;

    public SlotSymbol CurrentSymbol { get; private set; }

    private AudioSource audioSource;
    private AudioClip tickClip;

    private void Awake()
    {
        SetupAudio();
    }

    public IEnumerator Spin(SlotSymbol[] availableSymbols, float spinDuration)
    {
        float timer = 0f;

        while (timer < spinDuration)
        {
            int randomIndex = Random.Range(0, availableSymbols.Length);
            SetSymbol(availableSymbols[randomIndex]);

            float progress = Mathf.Clamp01(timer / spinDuration);
            float delay = GetDelayByProgress(progress);

            PlayTickSound(progress);

            timer += delay;
            yield return new WaitForSeconds(delay);
        }

        // Suspense ending: reel moves very slowly for a few final steps.
        // This makes the player feel like the reel may stop on the current symbol,
        // then it moves again to the next one.
        int suspenseSteps = spinDuration >= 10f ? 6 : 2;

        for (int i = 0; i < suspenseSteps; i++)
        {
            int randomIndex = Random.Range(0, availableSymbols.Length);
            SetSymbol(availableSymbols[randomIndex]);

            float stepProgress = i / (float)Mathf.Max(1, suspenseSteps - 1);
            float finalDelay = Mathf.Lerp(0.55f, suspenseDelay, stepProgress);

            PlayTickSound(0.85f + stepProgress * 0.15f);

            yield return new WaitForSeconds(finalDelay);
        }

        // Final result symbol.
        int finalIndex = Random.Range(0, availableSymbols.Length);
        SetSymbol(availableSymbols[finalIndex]);

        PlayTickSound(1f);
    }

    private float GetDelayByProgress(float progress)
    {
        // 0% - 45%: very fast spinning
        if (progress < 0.45f)
        {
            return fastDelay;
        }

        // 45% - 75%: starts slowing down
        if (progress < 0.75f)
        {
            float localProgress = Mathf.InverseLerp(0.45f, 0.75f, progress);
            return Mathf.Lerp(fastDelay, mediumDelay, localProgress);
        }

        // 75% - 92%: clearly slow
        if (progress < 0.92f)
        {
            float localProgress = Mathf.InverseLerp(0.75f, 0.92f, progress);
            return Mathf.Lerp(mediumDelay, slowDelay, localProgress);
        }

        // 92% - 100%: suspense slow movement
        float suspenseProgress = Mathf.InverseLerp(0.92f, 1f, progress);
        return Mathf.Lerp(slowDelay, suspenseDelay, suspenseProgress);
    }

    private void SetSymbol(SlotSymbol newSymbol)
    {
        CurrentSymbol = newSymbol;
        symbolImage.sprite = newSymbol.symbolSprite;
        symbolImage.preserveAspect = true;
    }

    private void SetupAudio()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.volume = soundVolume;

        tickClip = CreateTickClip();
    }

    private void PlayTickSound(float progress)
    {
        if (!enableSpinSound || audioSource == null || tickClip == null)
            return;

        // Pitch decreases as the reel slows down.
        audioSource.pitch = Mathf.Lerp(1.45f, 0.45f, progress);
        audioSource.PlayOneShot(tickClip, soundVolume);
    }

    private AudioClip CreateTickClip()
    {
        int sampleRate = 44100;
        float duration = 0.04f;
        int sampleCount = Mathf.CeilToInt(sampleRate * duration);

        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)sampleRate;

            float frequency = 850f;
            float fade = 1f - (i / (float)sampleCount);

            samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * fade * 0.45f;
        }

        AudioClip clip = AudioClip.Create("Procedural_Reel_Tick", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);

        return clip;
    }
}