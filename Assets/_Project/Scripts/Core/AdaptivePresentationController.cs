using System.Collections;
using UnityEngine;

public class AdaptivePresentationController
    : MonoBehaviour
{
    public static bool IsSpeechActive { get; private set; }
    [Header("References")]
    [SerializeField]
    private BossAdaptiveDecisionSource adaptiveSource;

    [SerializeField]
    private CameraBossFollow cameraFollow;

    [SerializeField]
    private Camera targetCamera;

    [SerializeField]
    private CharacterSpeechBubble bossBubble;


    [Header("Slow Motion")]
    [SerializeField, Range(0.05f, 1f)]
    private float slowTimeScale = 0.3f;


    [Header("Camera")]
    [SerializeField, Range(0f, 1f)]
    private float bossFocusWeight = 0.7f;

    [SerializeField]
    private float zoomAmount = 0.5f;

    [SerializeField]
    private float zoomInDuration = 0.20f;

    [SerializeField]
    private float holdDuration = 0.50f;

    [SerializeField]
    private float returnDuration = 0.25f;


    [Header("Habit Dialogue")]
    [SerializeField, TextArea]
    private string chaseDialogue =
        "따라올 줄 알았지.";

    [SerializeField, TextArea]
    private string chaseCommitDialogue =
        "너무 깊이 들어왔군.";

    [SerializeField, TextArea]
    private string retreatDialogue =
        "또 물러서는군.";

    [SerializeField, TextArea]
    private string attackDialogue =
        "성급하군.";

    [SerializeField, TextArea]
    private string counterDialogue =
        "기다리고 있었나.";

    [SerializeField, TextArea]
    private string postPunishDialogue =
        "이번엔 빈틈이 없네.";

    [Header("Timing Dialogue")]
    [SerializeField, TextArea] private string lateTimingDialogue = "너무 일렀군.";
    [SerializeField, TextArea] private string earlyTimingDialogue = "늦었네.";
    [SerializeField, TextArea] private string readaptedTimingDialogue = "이번에는 다르지.";

    [Header("Reaction Dialogue")]
    [SerializeField, TextArea] private string reactionAttackDialogue = "그 반격도 예상했네.";
    [SerializeField, TextArea] private string reactionApproachDialogue = "거기까지 읽었지.";
    [SerializeField, TextArea] private string reactionStayAwayDialogue = "멀어져도 소용없네.";

    [Header("Generic Dialogue")]
    [SerializeField, TextArea]
    private string genericDialogue =
        "예상대로군.";
    [SerializeField, TextArea] private string genericDialogue2 = "읽혔네.";
    [SerializeField, TextArea] private string genericDialogue3 = "역시.";


    private Coroutine presentationRoutine;
    private float presentationStartCameraSize;
    private bool cameraSizeCaptured;
    private float presentationStartTimeScale;
    private bool timeScaleCaptured;
    private bool backDodgeSpecialShown;
    private bool parrySpecialShown;
    private TimingAdaptMode lastHeavyTimingSuccess;
    private TimingAdaptMode lastChargeTimingSuccess;


    private void Awake()
    {
        if (targetCamera == null)
        {
            targetCamera =
                Camera.main;
        }

        bossBubble?.EnableAdaptiveBossLayout();
        bossBubble?.HideImmediate();
    }


    private void OnEnable()
    {
        if (adaptiveSource != null)
        {
            adaptiveSource
                .OnAdaptiveSuccessPresentationRequested
                += HandleAdaptiveSuccess;
        }
    }


    private void OnDisable()
    {
        if (adaptiveSource != null)
        {
            adaptiveSource
                .OnAdaptiveSuccessPresentationRequested
                -= HandleAdaptiveSuccess;
        }

        if (presentationRoutine != null)
        {
            StopCoroutine(presentationRoutine);
            presentationRoutine = null;
        }
        if (timeScaleCaptured)
            Time.timeScale = presentationStartTimeScale;
        timeScaleCaptured = false;
        if (cameraSizeCaptured && targetCamera != null)
            targetCamera.orthographicSize = presentationStartCameraSize;
        cameraSizeCaptured = false;
        IsSpeechActive = false;

        cameraFollow?
            .SetAdaptiveFocusWeight(0f);

        bossBubble?
            .Hide();
    }

    public void StopForFinale()
    {
        if (presentationRoutine != null)
        {
            StopCoroutine(presentationRoutine);
            presentationRoutine = null;
        }

        if (cameraSizeCaptured && targetCamera != null)
            targetCamera.orthographicSize =
                presentationStartCameraSize;

        cameraSizeCaptured = false;
        enabled = false;
    }


    private void HandleAdaptiveSuccess(
        AdaptiveSuccessContext context)
    {
        if (presentationRoutine != null)
            return;

        bool readapted = false;
        if (context.Timing != TimingAdaptMode.None)
        {
            TimingAdaptMode previous = context.TimingAttack == BossAttackType.HeavySlash
                ? lastHeavyTimingSuccess : lastChargeTimingSuccess;
            readapted = previous != TimingAdaptMode.None && previous != context.Timing;
            if (context.TimingAttack == BossAttackType.HeavySlash)
                lastHeavyTimingSuccess = context.Timing;
            else if (context.TimingAttack == BossAttackType.ChargeSlash)
                lastChargeTimingSuccess = context.Timing;
        }
        string dialogue = GetDialogue(context, readapted);

        presentationRoutine =
            StartCoroutine(
                PresentationRoutine(
                    dialogue, context
                )
            );
    }


    private IEnumerator PresentationRoutine(
        string dialogue, AdaptiveSuccessContext context)
    {
        // 기존 HitStop이 끝날 때까지 기다림
        while (Time.timeScale <= 0.01f)
        {
            yield return null;
        }


        float previousTimeScale =
            Time.timeScale;
        presentationStartTimeScale = previousTimeScale;
        timeScaleCaptured = true;

        float startCameraSize =
            targetCamera != null
                ? targetCamera.orthographicSize
                : 6f;

        presentationStartCameraSize = startCameraSize;
        cameraSizeCaptured = true;

        float targetCameraSize =
            Mathf.Max(
                0.1f,
                startCameraSize -
                zoomAmount
            );


        // =====================================
        // Boss Speech Bubble
        // =====================================

        if (bossBubble != null)
        {
            bossBubble.Show(dialogue);
            Debug.Log($"[Adaptive Dialogue] Habit={context.Habit} | " +
                $"Reaction={context.Reaction} | Timing={context.Timing} | " +
                $"Response={context.Response} | Dialogue=\"{dialogue}\"");
        }
        IsSpeechActive = true;


        // =====================================
        // Slow Motion
        // =====================================

        Time.timeScale =
            Mathf.Min(
                previousTimeScale,
                slowTimeScale
            );


        // =====================================
        // Zoom + Boss Focus
        // =====================================

        float elapsed = 0f;

        while (elapsed <
               zoomInDuration)
        {
            elapsed +=
                Time.unscaledDeltaTime;

            float t =
                Mathf.Clamp01(
                    elapsed /
                    zoomInDuration
                );

            t =
                Mathf.SmoothStep(
                    0f,
                    1f,
                    t
                );

            cameraFollow?
                .SetAdaptiveFocusWeight(
                    Mathf.Lerp(
                        0f,
                        bossFocusWeight,
                        t
                    )
                );

            if (targetCamera != null)
            {
                targetCamera
                    .orthographicSize =
                    Mathf.Lerp(
                        startCameraSize,
                        targetCameraSize,
                        t
                    );
            }

            yield return null;
        }


        // =====================================
        // Hold
        // =====================================

        elapsed = 0f;

        while (elapsed <
               holdDuration)
        {
            elapsed +=
                Time.unscaledDeltaTime;

            yield return null;
        }


        // =====================================
        // Return
        // =====================================

        elapsed = 0f;

        float returnStartSize =
            targetCamera != null
                ? targetCamera.orthographicSize
                : startCameraSize;

        while (elapsed <
               returnDuration)
        {
            elapsed +=
                Time.unscaledDeltaTime;

            float t =
                Mathf.Clamp01(
                    elapsed /
                    returnDuration
                );

            t =
                Mathf.SmoothStep(
                    0f,
                    1f,
                    t
                );

            cameraFollow?
                .SetAdaptiveFocusWeight(
                    Mathf.Lerp(
                        bossFocusWeight,
                        0f,
                        t
                    )
                );

            if (targetCamera != null)
            {
                targetCamera
                    .orthographicSize =
                    Mathf.Lerp(
                        returnStartSize,
                        startCameraSize,
                        t
                    );
            }

            yield return null;
        }


        cameraFollow?
            .SetAdaptiveFocusWeight(0f);

        if (targetCamera != null)
        {
            targetCamera
                .orthographicSize =
                startCameraSize;
        }


        bossBubble?
            .Hide();
        IsSpeechActive = false;


        Time.timeScale =
            previousTimeScale;

        timeScaleCaptured = false;
        cameraSizeCaptured = false;
        presentationRoutine = null;
    }


    private string GetDialogue(AdaptiveSuccessContext context, bool readapted)
    {
        if (context.Response == AdaptiveResponseAction.BackDodge &&
            !backDodgeSpecialShown)
        {
            backDodgeSpecialShown = true;
            return "너만 피할 수 있는 줄 알았나?";
        }
        if (context.Response == AdaptiveResponseAction.Parry && !parrySpecialShown)
        {
            parrySpecialShown = true;
            return "이 타이밍쯤이었나?";
        }
        switch (context.Reaction)
        {
            case AdaptiveReactionType.Attack: return reactionAttackDialogue;
            case AdaptiveReactionType.Approach: return reactionApproachDialogue;
            case AdaptiveReactionType.StayAway: return reactionStayAwayDialogue;
        }
        if (context.Timing != TimingAdaptMode.None)
            return readapted ? readaptedTimingDialogue :
                context.Timing == TimingAdaptMode.Late
                    ? lateTimingDialogue : earlyTimingDialogue;
        switch (context.Habit)
        {
            case AdaptiveHabitType.Chase:
                return chaseDialogue;

            case AdaptiveHabitType.ChaseCommit:
                return chaseCommitDialogue;

            case AdaptiveHabitType.Retreat:
                return retreatDialogue;

            case AdaptiveHabitType.Attack:
                return attackDialogue;

            case AdaptiveHabitType.Counter:
                return counterDialogue;

            case AdaptiveHabitType.PostPunishCommit:
                return postPunishDialogue;

            default:
                switch (Random.Range(0, 3))
                {
                    case 0: return genericDialogue;
                    case 1: return genericDialogue2;
                    default: return genericDialogue3;
                }
        }
    }
}
