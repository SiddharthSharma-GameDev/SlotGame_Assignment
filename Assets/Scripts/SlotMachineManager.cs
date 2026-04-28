using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Main controller for the slot machine game.
// Handles button input, reel spinning, RNG outcomes, win logic, credits, payouts,
// bonus rewards, result sounds, and out-of-credits popup flow.
public class SlotMachineManager : MonoBehaviour
{
    [Header("Reel References")]
    [SerializeField] private ReelController[] reels;

    [Header("Available Slot Symbols")]
    [SerializeField] private SlotSymbol[] availableSymbols;

    [Header("UI References")]
    [SerializeField] private Button spinButton;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private TMP_Text scoreText;

    [Header("Out Of Credits Popup")]
    [SerializeField] private GameObject popupPanel;
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;

    [Header("Game Economy")]
    [SerializeField] private int startingCredits = 1000;
    [SerializeField] private int spinCost = 50;
    [SerializeField] private int bonusReward = 25;

    [Header("Result Sound Settings")]
    [SerializeField] private bool enableResultSounds = true;
    [SerializeField] private float resultSoundVolume = 0.35f;

    private int currentCredits;
    private int lastWin;
    private bool isSpinning;

    private AudioSource audioSource;
    private AudioClip winClip;
    private AudioClip bonusClip;
    private AudioClip loseClip;

    private void Awake()
    {
        SetupResultAudio();
    }

    private void Start()
    {
        currentCredits = startingCredits;
        lastWin = 0;
        isSpinning = false;

        if (popupPanel != null)
            popupPanel.SetActive(false);

        UpdateScoreText();
        resultText.text = "Press Spin To Start";

        spinButton.onClick.AddListener(StartSpin);

        if (yesButton != null)
            yesButton.onClick.AddListener(RestartGame);

        if (noButton != null)
            noButton.onClick.AddListener(ClosePopup);
    }

    private void StartSpin()
    {
        if (isSpinning)
            return;

        if (currentCredits < spinCost)
        {
            resultText.text = "Not enough credits!";
            ShowOutOfCreditsPopup();
            PlayLoseSound();
            return;
        }

        StartCoroutine(SpinRoutine());
    }

    private IEnumerator SpinRoutine()
    {
        isSpinning = true;
        spinButton.interactable = false;

        currentCredits -= spinCost;
        lastWin = 0;

        UpdateScoreText();
        resultText.text = "Spinning...";

        Coroutine reel1 = StartCoroutine(reels[0].Spin(availableSymbols, 3f));
        Coroutine reel2 = StartCoroutine(reels[1].Spin(availableSymbols, 6f));
        Coroutine reel3 = StartCoroutine(reels[2].Spin(availableSymbols, 12f));

        yield return reel1;
        yield return reel2;
        yield return reel3;

        CheckWinningLogic();

        spinButton.interactable = true;
        isSpinning = false;
    }

    private void CheckWinningLogic()
    {
        SlotSymbol firstSymbol = reels[0].CurrentSymbol;
        SlotSymbol secondSymbol = reels[1].CurrentSymbol;
        SlotSymbol thirdSymbol = reels[2].CurrentSymbol;

        bool isJackpot =
            firstSymbol.symbolName == secondSymbol.symbolName &&
            secondSymbol.symbolName == thirdSymbol.symbolName;

        if (isJackpot)
        {
            lastWin = firstSymbol.payout;
            currentCredits += lastWin;
            resultText.text = "WIN! " + firstSymbol.symbolName + " pays " + lastWin;
            PlayWinSound();
        }
        else if (firstSymbol.symbolName == "Bonus" ||
                 secondSymbol.symbolName == "Bonus" ||
                 thirdSymbol.symbolName == "Bonus")
        {
            lastWin = bonusReward;
            currentCredits += lastWin;
            resultText.text = "Bonus Symbol! +" + bonusReward + " Credits";
            PlayBonusSound();
        }
        else
        {
            lastWin = 0;
            resultText.text = "No Win. Try Again!";
            PlayLoseSound();
        }

        UpdateScoreText();
    }

    private void ShowOutOfCreditsPopup()
    {
        if (popupPanel != null)
            popupPanel.SetActive(true);
    }

    private void ClosePopup()
    {
        if (popupPanel != null)
            popupPanel.SetActive(false);
    }

    private void RestartGame()
    {
        currentCredits = startingCredits;
        lastWin = 0;

        UpdateScoreText();
        resultText.text = "Credits Reset. Press Spin!";

        ClosePopup();
    }

    private void UpdateScoreText()
    {
        scoreText.text = "Credits: " + currentCredits + " | Last Win: " + lastWin;
    }

    private void SetupResultAudio()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.volume = resultSoundVolume;

        winClip = CreateToneClip("Win_Result_Sound", new float[] { 523f, 659f, 784f, 1046f }, 0.12f);
        bonusClip = CreateToneClip("Bonus_Result_Sound", new float[] { 440f, 660f, 880f }, 0.10f);
        loseClip = CreateToneClip("Lose_Result_Sound", new float[] { 220f, 180f }, 0.18f);
    }

    private void PlayWinSound()
    {
        PlayResultSound(winClip);
    }

    private void PlayBonusSound()
    {
        PlayResultSound(bonusClip);
    }

    private void PlayLoseSound()
    {
        PlayResultSound(loseClip);
    }

    private void PlayResultSound(AudioClip clip)
    {
        if (!enableResultSounds || audioSource == null || clip == null)
            return;

        audioSource.pitch = 1f;
        audioSource.PlayOneShot(clip, resultSoundVolume);
    }

    private AudioClip CreateToneClip(string clipName, float[] frequencies, float noteDuration)
    {
        int sampleRate = 44100;
        int samplesPerNote = Mathf.CeilToInt(sampleRate * noteDuration);
        int totalSamples = samplesPerNote * frequencies.Length;

        float[] samples = new float[totalSamples];

        for (int note = 0; note < frequencies.Length; note++)
        {
            float frequency = frequencies[note];

            for (int i = 0; i < samplesPerNote; i++)
            {
                int sampleIndex = note * samplesPerNote + i;
                float t = i / (float)sampleRate;

                float fadeOut = 1f - (i / (float)samplesPerNote);
                float fadeIn = Mathf.Clamp01(i / (samplesPerNote * 0.1f));
                float envelope = fadeIn * fadeOut;

                samples[sampleIndex] =
                    Mathf.Sin(2f * Mathf.PI * frequency * t) * envelope * 0.45f;
            }
        }

        AudioClip clip = AudioClip.Create(clipName, totalSamples, 1, sampleRate, false);
        clip.SetData(samples, 0);

        return clip;
    }
}