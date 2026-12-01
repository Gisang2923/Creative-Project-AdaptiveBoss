using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class AfterlifeDialogueController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField]
    private GameObject dialoguePanel;

    [SerializeField]
    private TMP_Text speakerText;

    [SerializeField]
    private TMP_Text dialogueText;

    [Header("Typing")]
    [SerializeField]
    private float charactersPerSecond = 45f;

    private string[] currentLines;
    private int currentLineIndex;

    private Coroutine typingCoroutine;

    private bool isTyping;
    private bool isOpen;
    private bool manualMonologue;
    private TextMeshProUGUI continuePrompt;

    private int openedFrame;

    public bool IsOpen => isOpen;
    public TMP_Text DialogueText => dialogueText;

    public event Action OnDialogueEnded;

    private void Awake()
    {
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (!isOpen || manualMonologue)
            return;

        if (Time.frameCount <= openedFrame)
            return;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            Advance();
        }
    }

    public void StartDialogue(
        string speakerName,
        string[] lines)
    {
        if (isOpen)
            return;

        if (lines == null ||
            lines.Length == 0)
        {
            return;
        }

        isOpen = true;

        openedFrame =
            Time.frameCount;

        currentLines =
            lines;

        currentLineIndex = 0;

        if (speakerText != null)
        {
            speakerText.text =
                speakerName;
        }

        dialoguePanel?
            .SetActive(true);

        ShowCurrentLine();
    }

    public IEnumerator PlayManualMonologue(string speakerName, string[] lines)
    {
        if (isOpen || lines == null || lines.Length == 0 || dialogueText == null)
            yield break;

        isOpen = true;
        manualMonologue = true;
        if (speakerText != null)
            speakerText.text = speakerName;
        dialoguePanel?.SetActive(true);
        CreateContinuePrompt();

        for (int i = 0; i < lines.Length; i++)
        {
            if (continuePrompt != null)
                continuePrompt.gameObject.SetActive(false);
            dialogueText.text = lines[i];
            dialogueText.maxVisibleCharacters = 0;
            dialogueText.ForceMeshUpdate();
            int characterCount = dialogueText.textInfo.characterCount;
            float visibleCharacters = 0f;
            while (dialogueText.maxVisibleCharacters < characterCount)
            {
                if (Keyboard.current != null &&
                    Keyboard.current.eKey.wasPressedThisFrame)
                    break;

                visibleCharacters += Time.unscaledDeltaTime *
                    Mathf.Max(1f, charactersPerSecond);
                dialogueText.maxVisibleCharacters = Mathf.Min(
                    characterCount, Mathf.FloorToInt(visibleCharacters));
                yield return null;
            }

            dialogueText.maxVisibleCharacters = int.MaxValue;
            if (continuePrompt != null)
                continuePrompt.gameObject.SetActive(true);

            // One key press reveals a line; a later press advances it.
            yield return null;
            while (Keyboard.current == null ||
                   !Keyboard.current.eKey.wasPressedThisFrame)
                yield return null;
        }

        CloseManualMonologue();
    }

    private void CreateContinuePrompt()
    {
        if (dialoguePanel == null || continuePrompt != null)
            return;

        GameObject prompt = new GameObject("FirstArrivalContinuePrompt",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        prompt.layer = 5;
        prompt.transform.SetParent(dialoguePanel.transform, false);
        RectTransform rect = (RectTransform)prompt.transform;
        rect.anchorMin = new Vector2(1f, 0f);
        rect.anchorMax = rect.anchorMin;
        rect.pivot = new Vector2(1f, 0f);
        rect.anchoredPosition = new Vector2(-56f, 26f);
        rect.sizeDelta = new Vector2(240f, 44f);
        continuePrompt = prompt.GetComponent<TextMeshProUGUI>();
        continuePrompt.font = dialogueText.font;
        continuePrompt.fontSize = 25f;
        continuePrompt.alignment = TextAlignmentOptions.Right;
        continuePrompt.color = new Color(0.85f, 0.85f, 0.85f, 0.9f);
        continuePrompt.raycastTarget = false;
        continuePrompt.text = "Press E";
        prompt.SetActive(false);
    }

    public void CloseManualMonologue()
    {
        if (!manualMonologue)
            return;

        manualMonologue = false;
        isOpen = false;
        if (dialogueText != null)
        {
            dialogueText.text = string.Empty;
            dialogueText.maxVisibleCharacters = int.MaxValue;
        }
        if (continuePrompt != null)
            Destroy(continuePrompt.gameObject);
        continuePrompt = null;
        dialoguePanel?.SetActive(false);
    }

    private void Advance()
    {
        // 출력 중 E:
        // 현재 문장 즉시 완성
        if (isTyping)
        {
            CompleteCurrentLine();
            return;
        }

        // 출력 완료 후 E:
        // 다음 문장
        currentLineIndex++;

        if (currentLineIndex >=
            currentLines.Length)
        {
            EndDialogue();
            return;
        }

        ShowCurrentLine();
    }

    private void ShowCurrentLine()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(
                typingCoroutine
            );
        }

        typingCoroutine =
            StartCoroutine(
                TypeLine(
                    currentLines[
                        currentLineIndex
                    ]
                )
            );
    }

    private IEnumerator TypeLine(
        string line)
    {
        isTyping = true;

        dialogueText.text = "";

        float delay =
            1f /
            Mathf.Max(
                1f,
                charactersPerSecond
            );

        foreach (char character in line)
        {
            dialogueText.text +=
                character;

            yield return
                new WaitForSeconds(delay);
        }

        isTyping = false;

        typingCoroutine = null;
    }

    private void CompleteCurrentLine()
    {
        if (!isTyping)
            return;

        if (typingCoroutine != null)
        {
            StopCoroutine(
                typingCoroutine
            );

            typingCoroutine = null;
        }

        dialogueText.text =
            currentLines[
                currentLineIndex
            ];

        isTyping = false;
    }

    private void EndDialogue()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(
                typingCoroutine
            );

            typingCoroutine = null;
        }

        isTyping = false;
        isOpen = false;

        dialoguePanel?
            .SetActive(false);

        OnDialogueEnded?
            .Invoke();

        Debug.Log(
            "[Afterlife Dialogue] End"
        );
    }
}
