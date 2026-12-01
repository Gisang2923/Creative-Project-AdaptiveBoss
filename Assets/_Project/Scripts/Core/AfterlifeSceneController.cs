using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class AfterlifeSceneController : MonoBehaviour
{
    [Header("First Arrival")]
    [SerializeField, Min(0f)] private float arrivalFadeDuration = 0.6f;
    // Keep old serialized timing values so existing scene data is not discarded.
    [SerializeField, HideInInspector] private float monologueLineHold = 1.35f;
    [SerializeField, HideInInspector] private float monologuePause = 0.35f;

    private static readonly string[] FirstArrivalLines =
    {
        "으윽… 여긴 어디지?",
        "그자가 나타난 순간부터… 한 발짝도 움직일 수 없었어.",
        "대체 무슨 일이 있었던 거지…"
    };

    private GameProgression progression;
    private AfterlifeNPC npc;
    private AfterlifeDialogueController dialogueController;
    private PlayerMovement playerMovement;
    private PlayerInput playerInput;
    private Image fadeImage;
    private GameObject fadeCanvasRoot;
    private bool firstArrivalPlaying;
    private bool restorePlayerInput;
    private bool restoreMovementInput;

    private void Awake()
    {
        progression = GameProgression.Instance;
        if (progression == null || !progression.ShouldPlayFirstAfterlifeMonologue)
            return;

        firstArrivalPlaying = true;
        npc = FindFirstObjectByType<AfterlifeNPC>();
        dialogueController = FindFirstObjectByType<AfterlifeDialogueController>();
        playerMovement = FindFirstObjectByType<PlayerMovement>();
        playerInput = playerMovement != null
            ? playerMovement.GetComponent<PlayerInput>() : null;

        npc?.SetInteractionSuspended(true);
        restoreMovementInput = playerMovement != null && !playerMovement.InputLocked;
        playerMovement?.SetInputLocked(true);
        if (playerInput != null && playerInput.inputIsActive)
        {
            playerInput.DeactivateInput();
            restorePlayerInput = true;
        }

        CreateFadeOverlay();
    }

    private void Start()
    {
        if (firstArrivalPlaying)
            StartCoroutine(FirstArrivalRoutine());
    }

    private IEnumerator FirstArrivalRoutine()
    {
        if (fadeImage != null)
        {
            float elapsed = 0f;
            float duration = Mathf.Max(0.01f, arrivalFadeDuration);
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                fadeImage.color = new Color(0f, 0f, 0f,
                    1f - Mathf.SmoothStep(0f, 1f, elapsed / duration));
                yield return null;
            }
            Destroy(fadeCanvasRoot);
            fadeCanvasRoot = null;
        }

        if (dialogueController != null)
        {
            yield return dialogueController.PlayManualMonologue(
                "나", FirstArrivalLines);
            progression?.MarkFirstAfterlifeMonologueShown();
        }
        else
        {
            Debug.LogWarning("[Afterlife] First arrival dialogue UI is missing.");
        }

        FinishFirstArrival();
    }

    private void CreateFadeOverlay()
    {
        fadeCanvasRoot = new GameObject("FirstArrivalFade",
            typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        fadeCanvasRoot.layer = 5;
        Canvas canvas = fadeCanvasRoot.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true;
        canvas.sortingOrder = 500;

        CanvasScaler scaler = fadeCanvasRoot.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        GameObject black = new GameObject("Black", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(Image));
        black.layer = 5;
        black.transform.SetParent(fadeCanvasRoot.transform, false);
        RectTransform rect = (RectTransform)black.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        fadeImage = black.GetComponent<Image>();
        fadeImage.color = Color.black;
        fadeImage.raycastTarget = false;
    }

    private void FinishFirstArrival()
    {
        firstArrivalPlaying = false;
        dialogueController?.CloseManualMonologue();
        npc?.SetInteractionSuspended(false);
        if (restoreMovementInput)
            playerMovement?.SetInputLocked(false);
        if (restorePlayerInput && playerInput != null)
            playerInput.ActivateInput();
        restorePlayerInput = false;
    }

    private void OnDisable()
    {
        if (firstArrivalPlaying)
            FinishFirstArrival();
        if (fadeCanvasRoot != null)
            Destroy(fadeCanvasRoot);
    }

    public void ReturnToBattle()
    {
        GameFlowController.Instance?
            .ReturnToBattle();
    }
}
