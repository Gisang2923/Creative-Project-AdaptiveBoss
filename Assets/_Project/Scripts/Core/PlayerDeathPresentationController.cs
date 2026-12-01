using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerDeathPresentationController
    : MonoBehaviour
{
    public static
        PlayerDeathPresentationController
        Instance
    {
        get;
        private set;
    }


    [Header("Canvas")]
    [SerializeField]
    private RectTransform canvasRect;


    [Header("Black")]
    [SerializeField]
    private CanvasGroup blackOverlay;


    [Header("Silhouette")]
    [SerializeField]
    private Image silhouetteImage;

    [SerializeField]
    private RectTransform silhouetteRect;

    [SerializeField]
    private CanvasGroup silhouetteGroup;


    [Header("Death Text")]
    [SerializeField]
    private TMP_Text deathText;

    [SerializeField]
    private CanvasGroup deathTextGroup;

    [Header("Retry Choice Text")]
    [SerializeField]
    private Vector2 retryTextAnchoredPosition = new Vector2(0f, -320f);

    [SerializeField, Min(1f)]
    private float retryTextFontSize = 38f;

    [SerializeField, Min(1f)]
    private float retryTextWidth = 900f;

    [SerializeField, Min(1f)]
    private float retryCharactersPerSecond = 45f;


    [Header("Timing")]
    [SerializeField]
    private float blackFadeDuration =
        0.15f;

    [SerializeField]
    private float silhouetteFadeDuration =
        0.08f;

    [SerializeField]
    private float moveDuration =
        0.35f;

    [SerializeField]
    private float stillDuration =
        0.20f;

    [SerializeField]
    private float textFadeDuration =
        0.20f;

    [SerializeField]
    private float finalHoldDuration =
        0.45f;

    [SerializeField, Min(0f)]
    private float retryConfirmationDuration = 1.2f;


    [Header("Silhouette")]
    [SerializeField]
    private float startScale =
        0.75f;

    [SerializeField]
    private float finalScale =
        1.55f;
    [Header("Silhouette Size")]
    [SerializeField]
    private float silhouetteHeight = 220f;

    private Camera targetCamera;

    private bool isPlaying;
    private TMP_Text retryText;


    private void Awake()
    {
        if (Instance != null &&
            Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        targetCamera =
            Camera.main;

        ResetPresentation();
    }


    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }


    public void Play(
        SpriteRenderer sourceRenderer)
    {
        if (isPlaying)
            return;

        if (sourceRenderer == null)
        {
            Debug.LogWarning(
                "[Death Presentation] " +
                "Source SpriteRenderer missing."
            );
            StartCoroutine(PresentationWithoutSpriteRoutine());
            return;
        }

        StartCoroutine(
            PresentationRoutine(
                sourceRenderer
            )
        );
    }


    private IEnumerator
        PresentationRoutine(
            SpriteRenderer sourceRenderer)
    {
        isPlaying = true;


        // =====================================
        // Copy current player sprite
        // =====================================

        Sprite currentSprite =
            sourceRenderer.sprite;

        if (currentSprite == null)
        {
            Debug.LogError(
                "[Death Presentation] " +
                "Player SpriteRenderer has no sprite."
            );
            yield return PresentationWithoutSpriteRoutine();
            yield break;
        }

        if (silhouetteImage != null)
        {
            silhouetteImage.sprite =
                currentSprite;

            silhouetteImage.type =
                Image.Type.Simple;

            silhouetteImage
                .preserveAspect = true;
        }

        if (silhouetteRect != null)
        {
            float spriteWidth =
                currentSprite.rect.width;

            float spriteHeight =
                currentSprite.rect.height;

            float aspect =
                spriteHeight > 0f
                    ? spriteWidth /
                    spriteHeight
                    : 1f;

            silhouetteRect.sizeDelta =
                new Vector2(
                    silhouetteHeight * aspect,
                    silhouetteHeight
                );
        }


        if (deathText != null)
        {
            deathText.text =
                "사망하였습니다.";
        }


        // =====================================
        // Convert Player World Position
        // → UI Position
        // =====================================

        Vector2 startPosition =
            Vector2.zero;

        if (targetCamera == null)
        {
            targetCamera =
                Camera.main;
        }

        if (targetCamera != null &&
            canvasRect != null)
        {
            Vector3 screenPosition =
                targetCamera
                    .WorldToScreenPoint(
                        sourceRenderer
                            .bounds
                            .center
                    );

            RectTransformUtility
                .ScreenPointToLocalPointInRectangle(
                    canvasRect,
                    screenPosition,
                    null,
                    out startPosition
                );
        }


        if (silhouetteRect != null)
        {
            silhouetteRect
                .anchoredPosition =
                startPosition;

            silhouetteRect
                .localScale =
                Vector3.one *
                startScale;
        }


        // 플레이어가 바라보던 방향 유지
        if (silhouetteRect != null)
        {
            float direction =
                Mathf.Sign(
                    sourceRenderer
                        .transform
                        .lossyScale
                        .x
                );

            if (direction == 0f)
                direction = 1f;

            Vector3 scale =
                silhouetteRect.localScale;

            scale.x =
                Mathf.Abs(scale.x) *
                direction;

            silhouetteRect.localScale =
                scale;
        }


        // =====================================
        // Black Fade
        // =====================================

        yield return FadeCanvasGroup(
            blackOverlay,
            0f,
            1f,
            blackFadeDuration
        );


        // 실제 월드 캐릭터는 이제 숨김
        sourceRenderer.enabled = false;


        // =====================================
        // White Silhouette Appears
        // =====================================

        yield return FadeCanvasGroup(
            silhouetteGroup,
            0f,
            1f,
            silhouetteFadeDuration
        );


        // =====================================
        // Move to Center + Zoom
        // =====================================

        Vector2 fromPosition =
            silhouetteRect != null
                ? silhouetteRect
                    .anchoredPosition
                : Vector2.zero;

        Vector3 fromScale =
            silhouetteRect != null
                ? silhouetteRect
                    .localScale
                : Vector3.one;


        float scaleDirection =
            Mathf.Sign(
                fromScale.x
            );

        if (scaleDirection == 0f)
            scaleDirection = 1f;


        Vector3 targetScale =
            new Vector3(
                finalScale *
                scaleDirection,
                finalScale,
                1f
            );
        Vector2 targetPosition =
            new Vector2(
                0f,
                -80f
            );

        float elapsed = 0f;

        while (elapsed <
               moveDuration)
        {
            elapsed +=
                Time.unscaledDeltaTime;

            float t =
                Mathf.Clamp01(
                    elapsed /
                    moveDuration
                );

            t =
                Mathf.SmoothStep(
                    0f,
                    1f,
                    t
                );

            if (silhouetteRect != null)
            {
                silhouetteRect.anchoredPosition =
                    Vector2.Lerp(
                        fromPosition,
                        targetPosition,
                        t
                    );

                silhouetteRect
                    .localScale =
                    Vector3.Lerp(
                        fromScale,
                        targetScale,
                        t
                    );
            }

            yield return null;
        }


        // =====================================
        // Silence
        // =====================================

        yield return WaitRealtime(
            stillDuration
        );


        // =====================================
        // DEATH
        // =====================================

        yield return FadeCanvasGroup(
            deathTextGroup,
            0f,
            1f,
            textFadeDuration
        );


        yield return WaitRealtime(
            finalHoldDuration
        );


        yield return AwaitRetryChoice();
    }

    private IEnumerator PresentationWithoutSpriteRoutine()
    {
        isPlaying = true;
        if (deathText != null)
            deathText.text = "사망하였습니다.";

        yield return FadeCanvasGroup(
            blackOverlay, 0f, 1f, blackFadeDuration);
        yield return FadeCanvasGroup(
            deathTextGroup, 0f, 1f, textFadeDuration);
        yield return WaitRealtime(finalHoldDuration);
        yield return AwaitRetryChoice();
    }

    private IEnumerator AwaitRetryChoice()
    {
        EnsureRetryText();
        yield return TypeRetryText(
            "다시 나아가겠습니까?\n[E] 다시 나아간다", true);

        // The key that opened this prompt cannot also confirm it.
        yield return null;
        while (Keyboard.current == null ||
               !Keyboard.current.eKey.wasPressedThisFrame)
            yield return null;

        yield return TypeRetryText(
            "당신은 다시 나아갈 의지를 다졌다.", false);

        yield return WaitRealtime(retryConfirmationDuration);
        Time.timeScale = 1f;
        GameFlowController.Instance?
            .CompletePlayerDeathPresentation();
    }

    private IEnumerator TypeRetryText(string message, bool canSkip)
    {
        if (retryText == null)
            yield break;

        // Keep the two intended lines in place while revealing characters.
        retryText.maxVisibleCharacters = 0;
        retryText.text = message;
        retryText.ForceMeshUpdate();

        int characterCount = retryText.textInfo.characterCount;
        float charactersToShow = 0f;
        while (retryText.maxVisibleCharacters < characterCount)
        {
            if (canSkip && Keyboard.current != null &&
                Keyboard.current.eKey.wasPressedThisFrame)
                break;

            charactersToShow += Time.unscaledDeltaTime *
                Mathf.Max(1f, retryCharactersPerSecond);
            retryText.maxVisibleCharacters =
                Mathf.Min(characterCount, Mathf.FloorToInt(charactersToShow));
            yield return null;
        }

        retryText.maxVisibleCharacters = int.MaxValue;
    }

    private void EnsureRetryText()
    {
        if (retryText != null || deathText == null)
            return;

        retryText = Instantiate(deathText, deathText.transform.parent);
        retryText.name = "RetryChoiceText";
        retryText.text = string.Empty;
        retryText.color = Color.white;
        retryText.fontSize = retryTextFontSize;
        retryText.enableWordWrapping = false;
        retryText.overflowMode = TextOverflowModes.Overflow;
        retryText.useMaxVisibleDescender = false;
        retryText.alignment = TextAlignmentOptions.Center;
        retryText.raycastTarget = false;

        RectTransform rect = retryText.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = retryTextAnchoredPosition;
        rect.sizeDelta = new Vector2(retryTextWidth, 120f);

        CanvasGroup group = retryText.GetComponent<CanvasGroup>();
        if (group != null)
        {
            group.alpha = 1f;
            group.interactable = false;
            group.blocksRaycasts = false;
        }
    }


    private IEnumerator FadeCanvasGroup(
        CanvasGroup group,
        float from,
        float to,
        float duration)
    {
        if (group == null)
            yield break;

        if (duration <= 0f)
        {
            group.alpha = to;
            yield break;
        }

        group.alpha = from;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed +=
                Time.unscaledDeltaTime;

            float t =
                Mathf.Clamp01(
                    elapsed /
                    duration
                );

            group.alpha =
                Mathf.Lerp(
                    from,
                    to,
                    t
                );

            yield return null;
        }

        group.alpha = to;
    }


    private IEnumerator WaitRealtime(
        float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed +=
                Time.unscaledDeltaTime;

            yield return null;
        }
    }


    private void ResetPresentation()
    {
        if (blackOverlay != null)
            blackOverlay.alpha = 0f;

        if (silhouetteGroup != null)
            silhouetteGroup.alpha = 0f;

        if (deathTextGroup != null)
            deathTextGroup.alpha = 0f;
    }
}
