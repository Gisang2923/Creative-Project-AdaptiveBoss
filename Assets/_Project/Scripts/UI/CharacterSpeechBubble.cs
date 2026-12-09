using System.Collections;
using TMPro;
using UnityEngine;

public class CharacterSpeechBubble : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private RectTransform bubbleRoot;

    [SerializeField]
    private CanvasGroup canvasGroup;

    [SerializeField]
    private TMP_Text dialogueText;

    [SerializeField]
    private Transform target;

    [SerializeField]
    private Camera targetCamera;

    public TMP_Text DialogueText => dialogueText;


    [Header("Position")]
    [SerializeField]
    private Vector3 worldOffset =
        new Vector3(0f, 2.2f, 0f);

    private bool adaptiveBossLayout;
    private int lastScreenWidth;
    private int lastScreenHeight;

    public void EnableAdaptiveBossLayout()
    {
        adaptiveBossLayout = true;
        if (dialogueText == null)
            return;

        dialogueText.textWrappingMode = TextWrappingModes.NoWrap;
        dialogueText.overflowMode = TextOverflowModes.Ellipsis;
        dialogueText.alignment = TextAlignmentOptions.Center;
        UpdateAdaptiveBossWidth();
    }

    private void UpdateAdaptiveBossWidth()
    {
        if (!adaptiveBossLayout || bubbleRoot == null || dialogueText == null)
            return;

        const float horizontalPadding = 30f;
        const float screenMargin = 8f;
        Canvas canvas = bubbleRoot.GetComponentInParent<Canvas>();
        float scale = canvas != null ? canvas.scaleFactor : 1f;
        float availableWidth = Mathf.Max(0f, Screen.width - screenMargin * 2f) /
            Mathf.Max(scale, 0.001f);
        float preferredWidth = dialogueText.GetPreferredValues(
            dialogueText.text, Mathf.Infinity, Mathf.Infinity).x;

        bubbleRoot.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
            Mathf.Min(preferredWidth + horizontalPadding, availableWidth));
        lastScreenWidth = Screen.width;
        lastScreenHeight = Screen.height;
    }


    private void Awake()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        HideImmediate();
    }


    private void LateUpdate()
    {
        if (target == null)
            return;

        if (targetCamera == null)
        {
            targetCamera = Camera.main;

            if (targetCamera == null)
                return;
        }

        if (bubbleRoot == null)
            return;

        if (adaptiveBossLayout &&
            (lastScreenWidth != Screen.width || lastScreenHeight != Screen.height))
            UpdateAdaptiveBossWidth();

        Vector3 worldPosition =
            target.position +
            worldOffset;

        Vector3 screenPosition =
            targetCamera.WorldToScreenPoint(
                worldPosition
            );

        if (adaptiveBossLayout)
        {
            Canvas canvas = bubbleRoot.GetComponentInParent<Canvas>();
            float scale = canvas != null ? canvas.scaleFactor : 1f;
            float halfWidth = bubbleRoot.rect.width * scale * 0.5f;
            float halfHeight = bubbleRoot.rect.height * scale * 0.5f;
            const float screenMargin = 8f;
            float minX = halfWidth + screenMargin;
            float maxX = Screen.width - minX;
            float minY = halfHeight + screenMargin;
            float maxY = Screen.height - minY;
            screenPosition.x = minX <= maxX
                ? Mathf.Clamp(screenPosition.x, minX, maxX)
                : Screen.width * 0.5f;
            screenPosition.y = minY <= maxY
                ? Mathf.Clamp(screenPosition.y, minY, maxY)
                : Screen.height * 0.5f;
        }

        bubbleRoot.position =
            screenPosition;
    }


    public void SetTarget(
        Transform newTarget)
    {
        target = newTarget;
    }


    public void Show(
        string line)
    {
        if (dialogueText != null)
        {
            dialogueText.text = adaptiveBossLayout
                ? (line ?? string.Empty).Replace('\r', ' ').Replace('\n', ' ')
                : line;
            if (adaptiveBossLayout)
                UpdateAdaptiveBossWidth();
        }

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
        }
    }


    public void Hide()
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
        }
    }


    public void HideImmediate()
    {
        if (dialogueText != null)
        {
            dialogueText.text = "";
        }

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
    }


    public IEnumerator ShowForSeconds(
        string line,
        float duration)
    {
        Show(line);

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed +=
                Time.unscaledDeltaTime;

            yield return null;
        }

        Hide();
    }
}
