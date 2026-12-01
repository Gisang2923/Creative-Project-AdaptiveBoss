using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Act1ClearPresentationController : MonoBehaviour
{
    public static Act1ClearPresentationController Instance { get; private set; }

    [Header("Clear UI")]
    [SerializeField] private GameObject clearPanel;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private Button confirmButton;

    [Header("Player")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private CharacterSpeechBubble playerBubble;

    [Header("Boss Reveal")]
    [SerializeField] private BossIdentityPresentationController bossIdentity;

    [Header("Camera")]
    [SerializeField] private CameraBossFollow cameraFollow;
    [SerializeField] private Camera targetCamera;
    [SerializeField, Range(0f, 1f)] private float bossFocusWeight = 0.9f;
    [SerializeField] private float zoomAmount = 1f;
    [SerializeField, Min(0f)] private float zoomInDuration = 1.35f;
    [SerializeField, Min(0f)] private float bossRevealHoldDuration = 1f;

    [Header("Fake Clear")]
    [SerializeField] private string clearTitle = "클리어했습니다.";
    [SerializeField, TextArea] private string clearMessage = "잠시 후 자동으로 이 세계를 벗어납니다...";
    [SerializeField, Min(0f)] private float beforeClearDelay = 0f;
    [SerializeField, Min(0f)] private float fadeToBlackDuration = 0.65f;
    [SerializeField, Min(0f)] private float clearTitleDuration = 1f;
    [SerializeField, Min(0f)] private float departureMessageDuration = 2f;
    [SerializeField, Min(0f)] private float glitchDuration = 0.4f;
    [SerializeField, Min(0f)] private float errorMessageDuration = 4f;
    [SerializeField] private AudioClip glitchSound;

    private const string ErrorMessage = "오류: 정상적인 종료에 실패했습니다.";
    private bool isPlaying;
    private bool transitionRequested;
    private bool restoreMovementInput;
    private bool restorePlayerInput;
    private float originalCameraSize;
    private Vector2 originalMessagePosition;
    private Image clearBackground;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        if (targetCamera == null)
            targetCamera = Camera.main;
        if (clearPanel != null)
            clearBackground = clearPanel.GetComponent<Image>();
        if (messageText != null)
            originalMessagePosition = messageText.rectTransform.anchoredPosition;
        clearPanel?.SetActive(false);
        confirmButton?.gameObject.SetActive(false);
        playerBubble?.HideImmediate();
    }

    private void OnDisable()
    {
        if (isPlaying && !transitionRequested)
            RestoreInterruptedPresentation();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void Play()
    {
        if (isPlaying)
            return;
        isPlaying = true;
        FindFirstObjectByType<BossBattleIntroController>()?.HideCombatHud();
        StartCoroutine(PresentationRoutine());
    }

    private IEnumerator PresentationRoutine()
    {
        restoreMovementInput = playerMovement != null && !playerMovement.InputLocked;
        restorePlayerInput = playerInput != null && playerInput.inputIsActive;
        playerMovement?.SetInputLocked(true);
        playerInput?.DeactivateInput();
        playerBubble?.HideImmediate();
        bossIdentity?.ApplyNormal();

        originalCameraSize = targetCamera != null ? targetCamera.orthographicSize : 6f;
        float targetSize = Mathf.Max(0.1f, originalCameraSize - zoomAmount);
        float elapsed = 0f;
        float zoomDuration = Mathf.Max(0.01f, zoomInDuration);
        while (elapsed < zoomDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / zoomDuration));
            cameraFollow?.SetAdaptiveFocusWeight(Mathf.Lerp(0f, bossFocusWeight, t));
            if (targetCamera != null)
                targetCamera.orthographicSize = Mathf.Lerp(originalCameraSize, targetSize, t);
            yield return null;
        }
        cameraFollow?.SetAdaptiveFocusWeight(bossFocusWeight);
        if (targetCamera != null)
            targetCamera.orthographicSize = targetSize;

        yield return WaitRealtime(bossRevealHoldDuration);
        yield return WaitRealtime(beforeClearDelay);

        if (titleText != null) titleText.text = string.Empty;
        if (messageText != null) messageText.text = string.Empty;
        confirmButton?.gameObject.SetActive(false);
        clearPanel?.SetActive(true);

        if (clearBackground != null)
        {
            elapsed = 0f;
            float fadeDuration = Mathf.Max(0.01f, fadeToBlackDuration);
            while (elapsed < fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                clearBackground.color = new Color(0f, 0f, 0f,
                    Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / fadeDuration)));
                yield return null;
            }
            clearBackground.color = Color.black;
        }
        else
        {
            Debug.LogWarning("[Act1 Clear] ClearPanel black Image is missing.");
        }

        if (titleText != null) titleText.text = clearTitle;
        yield return WaitRealtime(clearTitleDuration);
        if (titleText != null) titleText.text = string.Empty;
        if (messageText != null) messageText.text = clearMessage;
        yield return WaitRealtime(departureMessageDuration);

        PlayGlitchSound();
        yield return GlitchRoutine();
        if (messageText != null) messageText.text = ErrorMessage;
        yield return WaitRealtime(errorMessageDuration);

        if (transitionRequested)
            yield break;
        GameFlowController flow = GameFlowController.Instance;
        if (flow == null)
        {
            Debug.LogError("[Act1 Clear] GameFlowController is missing.");
            RestoreInterruptedPresentation();
            yield break;
        }
        transitionRequested = true;
        flow.CompleteAct1ClearPresentation();
    }

    private IEnumerator GlitchRoutine()
    {
        if (messageText == null)
        {
            yield return WaitRealtime(glitchDuration);
            yield break;
        }

        RectTransform rect = messageText.rectTransform;
        Vector2 originalPosition = rect.anchoredPosition;
        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, glitchDuration);
        int frame = 0;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            frame++;
            messageText.enabled = frame % 4 != 0;
            rect.anchoredPosition = originalPosition + new Vector2(
                frame % 2 == 0 ? 3f : -3f, frame % 3 == 0 ? 1f : -1f);
            if (clearBackground != null)
                clearBackground.color = frame % 3 == 0
                    ? new Color(0.035f, 0.032f, 0.035f, 1f) : Color.black;
            yield return null;
        }
        messageText.enabled = true;
        rect.anchoredPosition = originalPosition;
        if (clearBackground != null)
            clearBackground.color = Color.black;
    }

    private void PlayGlitchSound()
    {
        AudioSource source = GetComponent<AudioSource>();
        if (source == null)
            source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.volume = 0.12f;
        if (glitchSound != null)
        {
            source.PlayOneShot(glitchSound);
            return;
        }

        const int sampleRate = 8000;
        float[] samples = new float[sampleRate / 8];
        for (int i = 0; i < samples.Length; i++)
            samples[i] = (Mathf.Sin(i * 0.31f) + Mathf.Sin(i * 1.73f)) *
                (1f - (float)i / samples.Length) * 0.2f;
        AudioClip clip = AudioClip.Create("FakeClearGlitch", samples.Length, 1, sampleRate, false);
        clip.SetData(samples, 0);
        source.PlayOneShot(clip);
        Destroy(clip, 1f);
    }

    private void RestoreInterruptedPresentation()
    {
        cameraFollow?.SetAdaptiveFocusWeight(0f);
        if (targetCamera != null)
            targetCamera.orthographicSize = originalCameraSize;
        if (restoreMovementInput)
            playerMovement?.SetInputLocked(false);
        if (restorePlayerInput && playerInput != null)
            playerInput.ActivateInput();
        if (messageText != null)
        {
            messageText.enabled = true;
            messageText.rectTransform.anchoredPosition = originalMessagePosition;
        }
        clearPanel?.SetActive(false);
        isPlaying = false;
    }

    private static IEnumerator WaitRealtime(float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
    }
}
