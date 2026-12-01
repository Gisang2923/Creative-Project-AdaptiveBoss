using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

[DefaultExecutionOrder(-100)]
public class BossBattleIntroController : MonoBehaviour
{
    [Header("Boss")]
    [SerializeField]
    private BossSFX bossSFX;

    [SerializeField]
    private BossController bossController;

    [SerializeField]
    private BossAnimator bossAnimator;

    [SerializeField]
    private Animator animator;

    [SerializeField]
    private GameObject bossHurtbox;
    [SerializeField]
    private BossAction bossAction;

    [SerializeField]
    private BossAttackSelector attackSelector;
    [SerializeField]
    private CharacterSpeechBubble bossBubble;

    [SerializeField]
    private SpriteRenderer bossVisualRenderer;

    [Header("Player")]
    [SerializeField]
    private PlayerInput playerInput;

    [SerializeField]
    private PlayerMovement playerMovement;

    private PlayerAnimator playerAnimator;

    [SerializeField]
    private CharacterSpeechBubble playerBubble;

    [Header("Combat HUD")]
    [SerializeField] private PlayerHUDView playerHud;
    [SerializeField] private BossHealthBarUI bossHealthBar;
    private CanvasGroup playerHudGroup;
    private CanvasGroup bossHudGroup;
    private Health playerHealth;
    private Health bossHealth;

    [Header("Fear")]
    [SerializeField]
    private Volume fearVolume;

    [SerializeField]
    private float fearFadeDuration = 0.15f;

    [SerializeField, Range(-4f, 0f)]
    private float fearPostExposure = -2.2f;

    [SerializeField]
    private float[] fearWeightsByStage =
    {
        1.00f, 0.80f, 0.60f, 0.30f, 0.00f
    };

    [Header("World Binding Vision")]
    [SerializeField, Range(0f, 1f)] private float stage1VisionRadius = 0.20f;
    [SerializeField, Range(0f, 1f)] private float stage2VisionRadius = 0.38f;
    [SerializeField, Range(0f, 1f)] private float stage1VisionSoftness = 0.55f;
    [SerializeField, Range(0f, 1f)] private float stage2VisionSoftness = 0.65f;
    [SerializeField, Range(0f, 1f)] private float visionOutsideDarkness = 0.92f;
    [SerializeField, Min(0.01f)] private float visionEntryDuration = 0.5f;

    [Header("Injury Vignette")]
    [SerializeField] private Color injuryVignetteColor =
        new Color(0.35f, 0.02f, 0.04f, 1f);
    [SerializeField, Range(0f, 1f)] private float injuryClearRadius = 0.4f;
    [SerializeField, Range(0.01f, 1f)] private float injuryEdgeSoftness = 0.55f;
    [SerializeField, Range(0f, 1f)] private float stage3InjuryStrength = 0.55f;
    [SerializeField, Range(0f, 1f)] private float lowHealthThreshold = 0.3f;
    [SerializeField, Range(0f, 1f)] private float criticalHealthThreshold = 0.15f;
    [SerializeField, Range(0f, 1f)] private float lowHealthStrength = 0.45f;
    [SerializeField, Range(0f, 1f)] private float criticalHealthStrength = 0.68f;
    [SerializeField, Min(0f)] private float criticalPulseSpeed = 1.2f;
    [SerializeField, Range(0f, 0.2f)] private float criticalPulseAmount = 0.04f;
    [SerializeField, Min(0.01f)] private float injuryRecoveryFadeDuration = 0.25f;

    [Header("Heal Vignette")]
    [SerializeField] private Color healVignetteColor =
        new Color(0.03f, 0.45f, 0.12f, 1f);
    [SerializeField, Range(0f, 1f)] private float healVignetteStrength = 0.55f;
    [SerializeField, Min(0f)] private float healVignetteFadeInDuration = 0.08f;
    [SerializeField, Min(0f)] private float healVignetteHoldDuration = 0.15f;
    [SerializeField, Min(0f)] private float healVignetteFadeOutDuration = 0.7f;


    [Header("Normal Intro")]
    [SerializeField]
    private float initialHoldDuration = 1f;

    [SerializeField]
    private float readyDuration = 2.11f;

    [Header("Act2 First Intro")]
    [SerializeField]
    private float act2IntroHoldDuration = 0.6f;

    [SerializeField]
    private float act2BossLineDuration = 1.4f;

    [SerializeField, TextArea]
    private string act2BossLine =
        "또 왔군.";
    [Header("First Encounter")]
    [SerializeField]
    private float firstLineDuration = 1.5f;

    [SerializeField]
    private float beforeReadyDelay = 0.4f;

    [SerializeField]
    private float afterFearDelay = 0.2f;

    [SerializeField]
    private float breathLineDuration = 2.2f;

    [SerializeField]
    private float cannotBreatheLineDuration = 1.8f;
    [SerializeField]
    private float beforeExecutionDelay = 0.3f;

    [Header("First Encounter Opening")]
    [SerializeField, Min(0f)] private float sceneRevealDuration = 0.8f;
    [SerializeField, Min(0f)] private float lonePlayerDuration = 2.5f;
    [SerializeField, Min(0f)] private float bossRevealDuration = 3.5f;
    [SerializeField, Min(0f)] private float bossRevealHoldDuration = 0.8f;
    [SerializeField, Min(1f)] private float openingCharactersPerSecond = 26f;
    [SerializeField, Range(0f, 1f)] private float bossDarknessSpreadStrength = 0.45f;
    [SerializeField, Min(0.01f)] private float bossDarknessSpreadSoftness = 0.22f;
    [SerializeField, Min(0.01f)] private float normalBindingSpreadDuration = 1.1f;

    

    private bool introStarted;
    private bool fearTriggered;
    private bool normalBindingApplied;
    private WorldBindingVision bindingVision;
    private AfterlifeWillMessage battleStatusMessage;
    private Coroutine normalFearFade;
    private GameObject prologueRoot;
    private Image prologueBlack;
    private Image captionBackdrop;
    private TextMeshProUGUI prologueText;
    private GameObject darknessRoot;
    private Material darknessMaterial;
    private static readonly int DarknessCenterId = Shader.PropertyToID("_Center");
    private static readonly int DarknessAspectId = Shader.PropertyToID("_Aspect");
    private static readonly int DarknessRadiusId = Shader.PropertyToID("_Radius");
    private static readonly int DarknessSoftnessId = Shader.PropertyToID("_Softness");
    private static readonly int DarknessStrengthId = Shader.PropertyToID("_Strength");
    private Color bossOriginalColor;
    private bool firstEncounterPrepared;


    private void Awake()
    {
        if (playerHud == null)
            playerHud = FindFirstObjectByType<PlayerHUDView>();
        if (bossHealthBar == null)
            bossHealthBar = FindFirstObjectByType<BossHealthBarUI>();

        if (playerHud != null)
        {
            playerHudGroup = playerHud.GetComponent<CanvasGroup>();
            if (playerHudGroup == null)
                playerHudGroup = playerHud.gameObject.AddComponent<CanvasGroup>();
        }
        if (bossHealthBar != null)
            bossHudGroup = bossHealthBar.GetComponent<CanvasGroup>();

        HideCombatHud();

        playerHealth = playerMovement != null
            ? playerMovement.GetComponent<Health>() : null;
        bossHealth = bossController != null
            ? bossController.GetComponent<Health>() : null;
        if (playerHealth != null)
            playerHealth.OnDied += HideCombatHud;
        if (bossHealth != null)
            bossHealth.OnDied += HideCombatHud;

        if (animator != null)
        {
            animator.enabled = false;
        }

        if (bossHurtbox != null)
        {
            bossHurtbox.SetActive(false);
        }

        if (fearVolume != null)
        {
            // The runtime profile preserves the shared FirstEncounter asset.
            if (fearVolume.profile != null &&
                fearVolume.profile.TryGet(out ColorAdjustments colorAdjustments))
                colorAdjustments.postExposure.Override(fearPostExposure);

            fearVolume.weight = 0f;
        }

        if (playerMovement != null)
        {
            playerAnimator =
                playerMovement.GetComponent<PlayerAnimator>();
        }

        if (bossSFX == null &&
            bossController != null)
        {
            bossSFX =
                bossController
                    .GetComponent<BossSFX>();
        }

        GameProgression progression = GameProgression.Instance != null
            ? GameProgression.Instance : FindFirstObjectByType<GameProgression>();
        if (progression != null && progression.IsFirstEncounter)
            PrepareFirstEncounterPresentation();
    }


    private void Start()
    {
        StartIntro();
    }

    private void OnDisable()
    {
        playerAnimator?.ResumePresentationAnimation();
        bindingVision?.HideImmediately();
        if (bossVisualRenderer != null && firstEncounterPrepared)
            bossVisualRenderer.color = bossOriginalColor;
        if (prologueRoot != null)
            Destroy(prologueRoot);
        ClearBossDarknessSpread();
        if (normalFearFade != null)
            StopCoroutine(normalFearFade);
        if (fearVolume != null)
            fearVolume.weight = 0f;
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
            playerHealth.OnDied -= HideCombatHud;
        if (bossHealth != null)
            bossHealth.OnDied -= HideCombatHud;
        if (bindingVision != null)
            Destroy(bindingVision.transform.parent.gameObject);
    }

    public void HideCombatHud()
    {
        SetCombatHudVisible(false);
    }

    private void ShowCombatHud()
    {
        SetCombatHudVisible(true);
    }

    private void SetCombatHudVisible(bool visible)
    {
        if (playerHudGroup != null)
        {
            playerHudGroup.alpha = visible ? 1f : 0f;
            playerHudGroup.blocksRaycasts = false;
            playerHudGroup.interactable = false;
        }
        if (bossHudGroup != null)
        {
            bossHudGroup.alpha = visible ? 1f : 0f;
            bossHudGroup.blocksRaycasts = false;
            bossHudGroup.interactable = false;
        }
    }


    public void StartIntro()
    {
        if (introStarted)
            return;

        introStarted = true;

        bool firstEncounter =
            GameProgression.Instance != null &&
            GameProgression.Instance.IsFirstEncounter;

        if (firstEncounter)
        {
            LockPlayer();
            FaceBoss();
            StartCoroutine(
                FirstEncounterRoutine()
            );

            return;
        }

        GameProgression progression = GameProgression.Instance;
        if (progression != null &&
            (progression.CurrentPhase == GamePhase.Act2Adaptive ||
             (progression.CurrentPhase == GamePhase.Act1 &&
              progression.FearRecoveryStage >=
                  GameProgression.MaxFearRecoveryStage)))
        {
            EnsureBindingVision()?.Begin(
                progression.FearRecoveryStage, progression.CurrentPhase);
        }

        StartCoroutine(
            NormalIntroRoutine()
        );
    }


    // =====================================
    // Normal Battle
    // =====================================

    private IEnumerator NormalIntroRoutine()
    {
        GameProgression progression =
            GameProgression.Instance;

        // =====================================
        // Act2 First Encounter Check
        // =====================================

        bool isFirstAct2Intro =
            progression != null &&
            progression.TryConsumeAct2Intro();


        if (isFirstAct2Intro)
        {
            LockPlayer();

            Debug.Log(
                "[ACT2 INTRO] First Adaptive Encounter"
            );
        }


        // =====================================
        // Initial Hold
        // =====================================

        yield return new WaitForSeconds(
            initialHoldDuration
        );


        // =====================================
        // Act2 First Intro
        // =====================================

        if (isFirstAct2Intro)
        {
            yield return new WaitForSeconds(
                act2IntroHoldDuration
            );


            if (bossBubble != null)
            {
                yield return bossBubble
                    .ShowForSeconds(
                        act2BossLine,
                        act2BossLineDuration
                    );
            }


            yield return new WaitForSeconds(
                0.2f
            );
        }


        // =====================================
        // Boss Ready
        // =====================================

        PlayReady();


        yield return new WaitForSeconds(
            readyDuration
        );

        // The Ready animation event is authoritative; retain a fallback if
        // that event is missing from a variant of the animation.
        if (!normalBindingApplied &&
            progression != null &&
            progression.CurrentPhase == GamePhase.Act1)
        {
            ApplyNormalBinding();
        }


        // =====================================
        // Battle Start
        // =====================================

        if (bossHurtbox != null)
        {
            bossHurtbox.SetActive(true);
        }


        if (isFirstAct2Intro)
        {
            UnlockPlayer();
        }


        bossController?
            .StartBattle();

        ShowCombatHud();


        Debug.Log(
            "[INTRO] Normal Battle Start"
        );
    }
    private void ApplyFearRecoveryWeight()
    {
        if (fearVolume == null)
            return;

        GameProgression progression =
            GameProgression.Instance;

        if (progression == null ||
            progression.CurrentPhase != GamePhase.Act1)
        {
            fearVolume.weight = 0f;
            return;
        }

        int stage = Mathf.Clamp(
            progression.FearRecoveryStage,
            0,
            GameProgression.MaxFearRecoveryStage
        );

        if (fearWeightsByStage == null ||
            fearWeightsByStage.Length <= stage)
        {
            Debug.LogWarning(
                "[Fear] Stage weight is not configured."
            );
            fearVolume.weight = stage ==
                GameProgression.MaxFearRecoveryStage ? 0f : 1f;
            return;
        }

        float targetWeight = Mathf.Clamp01(fearWeightsByStage[stage]);
        if (targetWeight > 0f)
            normalFearFade = StartCoroutine(
                FadeNormalFearVolume(targetWeight));
        else
            fearVolume.weight = targetWeight;
    }

    private IEnumerator FadeNormalFearVolume(float targetWeight)
    {
        CreateBossDarknessSpread();
        float startWeight = fearVolume.weight;
        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, normalBindingSpreadDuration);
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float reveal = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            fearVolume.weight = Mathf.Lerp(
                startWeight, targetWeight, reveal);
            UpdateBossDarknessSpread(reveal, targetWeight);
            yield return null;
        }

        fearVolume.weight = targetWeight;
        ClearBossDarknessSpread();
        normalFearFade = null;
    }

    private void FaceBoss()
    {
        if (playerMovement == null ||
            bossController == null)
        {
            return;
        }

        playerMovement.ForceFacing(
            bossController.transform.position.x -
            playerMovement.transform.position.x
        );
    }

    // =====================================
    // First Encounter
    // =====================================

    private void PrepareFirstEncounterPresentation()
    {
        if (firstEncounterPrepared)
            return;

        if (bossVisualRenderer == null && bossController != null)
            bossVisualRenderer = bossController.GetComponentInChildren<SpriteRenderer>(true);

        if (bossVisualRenderer != null)
        {
            bossOriginalColor = bossVisualRenderer.color;
            Color hidden = bossOriginalColor;
            hidden.a = 0f;
            bossVisualRenderer.color = hidden;
        }
        else
        {
            Debug.LogWarning("[FIRST ENCOUNTER] Boss Visual SpriteRenderer is missing.");
        }

        CreatePrologueCanvas();
        firstEncounterPrepared = true;
    }

    private void CreatePrologueCanvas()
    {
        prologueRoot = new GameObject("FirstEncounterPrologue",
            typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        prologueRoot.layer = 5;
        Canvas canvas = prologueRoot.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true;
        canvas.sortingOrder = 500;
        CanvasScaler scaler = prologueRoot.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        GameObject black = new GameObject("Black", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(Image));
        black.layer = 5;
        black.transform.SetParent(prologueRoot.transform, false);
        RectTransform blackRect = (RectTransform)black.transform;
        blackRect.anchorMin = Vector2.zero;
        blackRect.anchorMax = Vector2.one;
        blackRect.offsetMin = Vector2.zero;
        blackRect.offsetMax = Vector2.zero;
        prologueBlack = black.GetComponent<Image>();
        prologueBlack.color = Color.black;
        prologueBlack.raycastTarget = false;

        GameObject backdrop = new GameObject("GatewayCaptionBackdrop",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        backdrop.layer = 5;
        backdrop.transform.SetParent(prologueRoot.transform, false);
        RectTransform backdropRect = (RectTransform)backdrop.transform;
        backdropRect.anchorMin = new Vector2(0.5f, 0.5f);
        backdropRect.anchorMax = backdropRect.anchorMin;
        backdropRect.anchoredPosition = new Vector2(0f, 125f);
        backdropRect.sizeDelta = new Vector2(760f, 130f);
        captionBackdrop = backdrop.GetComponent<Image>();
        captionBackdrop.color = new Color(0f, 0f, 0f, 0f);
        captionBackdrop.raycastTarget = false;
        backdrop.SetActive(false);

        GameObject textObject = new GameObject("OpeningText", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObject.layer = 5;
        textObject.transform.SetParent(prologueRoot.transform, false);
        RectTransform textRect = (RectTransform)textObject.transform;
        textRect.anchorMin = new Vector2(0.5f, 0.5f);
        textRect.anchorMax = textRect.anchorMin;
        textRect.sizeDelta = new Vector2(1650f, 500f);
        prologueText = textObject.GetComponent<TextMeshProUGUI>();
        prologueText.font = playerBubble != null && playerBubble.DialogueText != null
            ? playerBubble.DialogueText.font : TMP_Settings.defaultFontAsset;
        prologueText.fontSize = 48f;
        prologueText.enableAutoSizing = false;
        prologueText.alignment = TextAlignmentOptions.Center;
        prologueText.color = new Color(0.92f, 0.92f, 0.92f, 0f);
        prologueText.raycastTarget = false;
    }

    private IEnumerator ShowOpeningText(
        string line, float fadeIn, float hold, float fadeOut,
        float fontSize = 48f, bool gatewayCaption = false)
    {
        if (prologueText == null)
            yield break;

        prologueText.fontSize = fontSize;
        ((RectTransform)prologueText.transform).anchoredPosition =
            gatewayCaption ? new Vector2(0f, 125f) : Vector2.zero;
        if (captionBackdrop != null)
            captionBackdrop.gameObject.SetActive(gatewayCaption);
        prologueText.text = line;
        prologueText.maxVisibleCharacters = 0;
        SetOpeningAlpha(0f);
        prologueText.ForceMeshUpdate();
        yield return TypeOpeningText(fadeIn);
        yield return new WaitForSecondsRealtime(Mathf.Max(0f, hold));
        yield return FadeOpeningText(1f, 0f, fadeOut);
        prologueText.text = string.Empty;
        if (captionBackdrop != null)
            captionBackdrop.gameObject.SetActive(false);
    }

    private IEnumerator TypeOpeningText(float fadeIn)
    {
        int characterCount = prologueText.textInfo.characterCount;
        float speed = Mathf.Max(1f, openingCharactersPerSecond);
        float duration = Mathf.Max(0.01f,
            Mathf.Max(fadeIn, characterCount / speed));
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            prologueText.maxVisibleCharacters = Mathf.Min(characterCount,
                Mathf.FloorToInt(elapsed * speed));
            SetOpeningAlpha(Mathf.SmoothStep(0f, 1f,
                elapsed / Mathf.Max(0.01f, Mathf.Min(fadeIn, 0.4f))));
            yield return null;
        }

        prologueText.maxVisibleCharacters = int.MaxValue;
        SetOpeningAlpha(1f);
    }

    private void SetOpeningAlpha(float alpha)
    {
        Color textColor = prologueText.color;
        textColor.a = alpha;
        prologueText.color = textColor;
        if (captionBackdrop != null && captionBackdrop.gameObject.activeSelf)
            captionBackdrop.color = new Color(0f, 0f, 0f, 0.44f * alpha);
    }

    private IEnumerator FadeOpeningText(float from, float to, float duration)
    {
        float elapsed = 0f;
        duration = Mathf.Max(0.01f, duration);
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            SetOpeningAlpha(Mathf.Lerp(from, to,
                Mathf.SmoothStep(0f, 1f, elapsed / duration)));
            yield return null;
        }

        SetOpeningAlpha(to);
    }

    private IEnumerator FadeOpeningBlack(float duration)
    {
        if (prologueBlack == null)
            yield break;

        float elapsed = 0f;
        duration = Mathf.Max(0.01f, duration);
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            prologueBlack.color = new Color(0f, 0f, 0f,
                1f - Mathf.SmoothStep(0f, 1f, elapsed / duration));
            yield return null;
        }

        prologueBlack.color = new Color(0f, 0f, 0f, 0f);
    }

    private void CreateBossDarknessSpread()
    {
        if (darknessRoot != null)
            return;
        if (bossVisualRenderer == null && bossController != null)
            bossVisualRenderer = bossController.GetComponentInChildren<SpriteRenderer>(true);
        if (bossVisualRenderer == null)
        {
            Debug.LogWarning("[Fear] Boss Visual SpriteRenderer is missing.");
            return;
        }

        Shader shader = Resources.Load<Shader>("WorldBindingVignette");
        if (shader == null || !shader.isSupported)
        {
            Debug.LogWarning("[Fear] Darkness spread shader is unavailable.");
            return;
        }

        darknessRoot = new GameObject("BossDarknessSpread",
            typeof(RectTransform), typeof(Canvas));
        darknessRoot.layer = 5;
        Canvas canvas = darknessRoot.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true;
        canvas.sortingOrder = -101;

        GameObject graphic = new GameObject("Darkness",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        graphic.layer = 5;
        graphic.transform.SetParent(darknessRoot.transform, false);
        RectTransform rect = (RectTransform)graphic.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        Image image = graphic.GetComponent<Image>();
        image.color = Color.white;
        image.raycastTarget = false;

        darknessMaterial = new Material(shader);
        darknessMaterial.SetFloat("_Invert", 1f);
        darknessMaterial.SetColor("_VignetteColor", Color.black);
        darknessMaterial.SetFloat(DarknessSoftnessId, bossDarknessSpreadSoftness);
        darknessMaterial.SetFloat(DarknessStrengthId, 0f);
        image.material = darknessMaterial;
    }

    private void UpdateBossDarknessSpread(float reveal, float strengthScale = 1f)
    {
        if (darknessMaterial == null)
            return;

        Camera camera = Camera.main;
        Vector2 center = new Vector2(0.5f, 0.5f);
        if (camera != null && bossVisualRenderer != null)
        {
            Vector3 screen = camera.WorldToScreenPoint(
                bossVisualRenderer.bounds.center);
            if (screen.z > 0f && Screen.width > 0 && Screen.height > 0)
                center = new Vector2(screen.x / Screen.width,
                    screen.y / Screen.height);
        }

        float aspect = Screen.height > 0
            ? (float)Screen.width / Screen.height : 1f;
        float dx = Mathf.Max(center.x, 1f - center.x) * aspect;
        float dy = Mathf.Max(center.y, 1f - center.y);
        float outerRadius = Mathf.Sqrt(dx * dx + dy * dy) +
            bossDarknessSpreadSoftness;
        float fadeIn = Mathf.SmoothStep(0f, 1f,
            Mathf.Clamp01(reveal / 0.15f));
        float fadeOut = 1f - Mathf.SmoothStep(0f, 1f,
            Mathf.Clamp01((reveal - 0.65f) / 0.35f));

        darknessMaterial.SetVector(DarknessCenterId,
            new Vector4(center.x, center.y, 0f, 0f));
        darknessMaterial.SetFloat(DarknessAspectId, aspect);
        darknessMaterial.SetFloat(DarknessRadiusId,
            Mathf.Lerp(0f, outerRadius, reveal));
        darknessMaterial.SetFloat(DarknessStrengthId,
            bossDarknessSpreadStrength * strengthScale * fadeIn * fadeOut);
    }

    private void ClearBossDarknessSpread()
    {
        if (darknessRoot != null)
        {
            Destroy(darknessRoot);
            darknessRoot = null;
        }
        if (darknessMaterial != null)
        {
            Destroy(darknessMaterial);
            darknessMaterial = null;
        }
    }

    private IEnumerator RevealBossAndFear()
    {
        CreateBossDarknessSpread();
        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, bossRevealDuration);
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float reveal = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            if (bossVisualRenderer != null)
            {
                Color color = bossOriginalColor;
                color.a *= reveal;
                bossVisualRenderer.color = color;
            }
            if (fearVolume != null)
                fearVolume.weight = reveal;
            UpdateBossDarknessSpread(reveal);
            yield return null;
        }

        if (bossVisualRenderer != null)
            bossVisualRenderer.color = bossOriginalColor;
        if (fearVolume != null)
            fearVolume.weight = 1f;
        ClearBossDarknessSpread();
    }

    private IEnumerator FirstEncounterRoutine()
    {
        if (!firstEncounterPrepared)
            PrepareFirstEncounterPresentation();

        yield return ShowOpeningText(
            "운명은 따르는 자를 이끌고,\n거스르는 자를 끌고 간다.\n\n<size=55%>— 세네카, 『도덕 서간』 제107편</size>",
            1.1f, 2f, 0.8f);
        yield return ShowOpeningText(
            "세상에는 거스를 수 없는 흐름이 있었다.\n\n그 끝에 닿은 자조차, 끝내 벗어나지 못했다.",
            1f, 2f, 0.8f);
        yield return new WaitForSecondsRealtime(1.5f);
        yield return ShowOpeningText("그럼에도,", 0.8f, 0.9f, 0.6f);
        yield return ShowOpeningText(
            "누군가는 끝을 향해 나아간다.", 1.3f, 2.3f, 1f, 72f);

        yield return FadeOpeningBlack(sceneRevealDuration);
        yield return ShowOpeningText(
            "「최후의 관문」", 0.5f,
            Mathf.Max(0f, lonePlayerDuration - 1f), 0.5f, 54f, true);
        if (prologueRoot != null)
        {
            Destroy(prologueRoot);
            prologueRoot = null;
        }

        yield return RevealBossAndFear();
        yield return new WaitForSecondsRealtime(bossRevealHoldDuration);
        PlayReady();
        yield return new WaitForSeconds(readyDuration);
        if (!fearTriggered)
        {
            Debug.LogWarning("[FIRST ENCOUNTER] Fear Animation Event missing.");
            TriggerFearMoment();
        }
        yield return new WaitForSeconds(beforeExecutionDelay);


        // =====================================
        // Execution
        // =====================================

        BossAttack executionAttack =
            attackSelector?
                .GetAttackByType(
                    BossAttackType.ChargeSlash
                );

        playerAnimator?.ResumePresentationAnimation();

        if (executionAttack == null)
        {
            Debug.LogError(
                "[FIRST ENCOUNTER] " +
                "ChargeSlash attack not found."
            );

            yield break;
        }

        Debug.Log(
            "[FIRST ENCOUNTER] Execute ChargeSlash"
        );

        bossAction?
            .ExecuteAttack(
                executionAttack
            );
    }


    private void PlayReady()
    {
        if (animator != null)
        {
            animator.enabled = true;
            animator.speed = 1f;
        }

        bossSFX?.PlayStart();

        bossAnimator?
            .PlayReady();
    }


    // =====================================
    // Ready Animation Event
    // =====================================

    public void TriggerFearMoment()
    {
        GameProgression progression = GameProgression.Instance;
        if (progression == null)
            return;

        if (!progression.IsFirstEncounter)
        {
            if (progression.CurrentPhase == GamePhase.Act1)
                ApplyNormalBinding();
            return;
        }

        if (fearTriggered)
            return;

        fearTriggered = true;
        playerAnimator?.FreezePresentationAnimation();

        Debug.Log(
            "[FIRST ENCOUNTER] Fear"
        );

        // The opening reveal normally completed this fade before Ready.
        if (fearVolume != null && fearVolume.weight < 1f)
        {
            StartCoroutine(
                FadeFearVolume()
            );
        }
    }

    private void ApplyNormalBinding()
    {
        if (normalBindingApplied)
            return;

        GameProgression progression = GameProgression.Instance;
        if (progression == null || progression.CurrentPhase != GamePhase.Act1)
            return;

        normalBindingApplied = true;
        ApplyFearRecoveryWeight();

        int stage = progression.FearRecoveryStage;
        EnsureBindingVision()?.Begin(stage, progression.CurrentPhase);

        string status = null;
        switch (stage)
        {
            case 1:
                status = "세계의 구속\n본래의 능력이 제한되고 있습니다.\n공격 불가 · 최대 체력 제한 · 시야 제한";
                break;
            case 2:
                status = "세계의 구속\n공격 능력이 회복되었습니다.\n최대 체력 제한 · 시야 제한";
                break;
            case 3:
                status = "세계의 구속\n시야를 가리던 어둠이 대부분 걷혔습니다.\n최대 체력 제한";
                break;
            case 4:
                status = "세계의 구속 해제\n본래의 능력이 모두 회복되었습니다.\n모든 구속 효과 해제";
                break;
        }

        if (status != null)
            GetBattleStatusMessage()?.TryShowText(stage, status);
    }

    private WorldBindingVision EnsureBindingVision()
    {
        if (bindingVision != null)
            return bindingVision;
        if (playerMovement == null)
            return null;

        Health playerHealth = playerMovement.GetComponent<Health>();
        if (playerHealth == null)
        {
            Debug.LogError("[World Binding] Player Health is missing.");
            return null;
        }

        bindingVision = WorldBindingVision.Create();
        if (bindingVision == null)
            return null;

        WorldBindingVision.Settings settings =
            new WorldBindingVision.Settings
            {
                Stage1Radius = stage1VisionRadius,
                Stage2Radius = stage2VisionRadius,
                Stage1Softness = stage1VisionSoftness,
                Stage2Softness = stage2VisionSoftness,
                BindingStrength = visionOutsideDarkness,
                EntryDuration = visionEntryDuration,
                InjuryColor = injuryVignetteColor,
                InjuryRadius = injuryClearRadius,
                InjurySoftness = injuryEdgeSoftness,
                Stage3Strength = stage3InjuryStrength,
                LowHealthThreshold = lowHealthThreshold,
                CriticalHealthThreshold = criticalHealthThreshold,
                LowHealthStrength = lowHealthStrength,
                CriticalHealthStrength = criticalHealthStrength,
                PulseSpeed = criticalPulseSpeed,
                PulseAmount = criticalPulseAmount,
                RecoveryFadeDuration = injuryRecoveryFadeDuration,
                HealColor = healVignetteColor,
                HealStrength = healVignetteStrength,
                HealFadeInDuration = healVignetteFadeInDuration,
                HealHoldDuration = healVignetteHoldDuration,
                HealFadeOutDuration = healVignetteFadeOutDuration
            };

        bindingVision.Initialize(
            GameProgression.Instance,
            playerHealth,
            playerMovement.transform,
            Camera.main,
            settings);
        return bindingVision;
    }

    public void ShowBindingDefeatFeedback()
    {
        if (GameProgression.Instance == null ||
            GameProgression.Instance.CurrentPhase != GamePhase.Act1)
            return;

        GetBattleStatusMessage()?.TryShowText(100,
            "세계의 구속\n종결 앞에서 몸이 다시 멈춥니다.", 1.5f);
    }

    private AfterlifeWillMessage GetBattleStatusMessage()
    {
        if (battleStatusMessage == null && playerBubble != null)
            battleStatusMessage = AfterlifeWillMessage.GetOrCreate(
                playerBubble.DialogueText);
        return battleStatusMessage;
    }


    private IEnumerator FadeFearVolume()
    {
        float startWeight =
            fearVolume.weight;

        float elapsed = 0f;

        while (elapsed <
               fearFadeDuration)
        {
            elapsed +=
                Time.unscaledDeltaTime;

            float t =
                Mathf.Clamp01(
                    elapsed /
                    fearFadeDuration
                );

            fearVolume.weight =
                Mathf.Lerp(
                    startWeight,
                    1f,
                    t
                );

            yield return null;
        }

        fearVolume.weight = 1f;
    }


    private void LockPlayer()
    {
        playerMovement?
            .SetInputLocked(true);

        playerInput?
            .DeactivateInput();

        Debug.Log(
            "[FIRST ENCOUNTER] " +
            "Player Input Locked"
        );
    }
    private void UnlockPlayer()
    {
        playerMovement?
            .SetInputLocked(false);

        playerInput?
            .ActivateInput();

        Debug.Log(
            "[INTRO] Player Input Unlocked"
        );
    }
}
