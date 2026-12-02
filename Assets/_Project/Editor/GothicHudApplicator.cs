using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class GothicHudApplicator
{
    private const string ScenePath =
        "Assets/_Project/Scenes/BossBattle.unity";
    private const string AssetRoot =
        "Assets/_Project/Art/Sprites/UI/GothicHUD/" +
        "Assets/_Project/Art/Sprites/UI/GothicHUD/";

    [MenuItem("THE LAST OATH/Apply Gothic HUD To BossBattle")]
    private static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogError("Stop Play mode before applying the Gothic HUD.");
            return;
        }

        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            Debug.LogError("Open BossBattle before applying the Gothic HUD.");
            return;
        }

        GameObject playerHud = GameObject.Find("PlayerHUD");
        GameObject bossHud = GameObject.Find("BossHealthBar");
        if (playerHud == null || bossHud == null)
        {
            Debug.LogError("BossBattle HUD objects are missing.");
            return;
        }

        Transform content = playerHud.transform.Find("HUDContent");
        PlayerHUDView playerView =
            content != null ? content.GetComponent<PlayerHUDView>() : null;
        BossHealthBarUI bossView =
            bossHud.GetComponent<BossHealthBarUI>();
        if (playerView == null || bossView == null)
        {
            Debug.LogError("Existing HUD view components are missing.");
            return;
        }

        Sprite emblem = Load("Player/HUD_OathEmblem.png");
        Sprite playerFrame = Load("Player/HUD_HPFrame.png");
        Sprite playerFill = Load("Player/HUD_HPFill.png");
        Sprite healOn = Load("Player/HUD_HealSegment_On.png");
        Sprite healOff = Load("Player/HUD_HealSegment_Off.png");
        Sprite precisionEmpty = Load("Player/HUD_Precision_Empty.png");
        Sprite precisionOn = Load("Player/HUD_Precision_On.png");
        Sprite precisionMax = Load("Player/HUD_Precision_Max.png");
        Sprite precisionLocked = Load("Player/HUD_Precision_Locked.png");
        Sprite bossFrame = Load("Boss/HUD_BossHPFrame.png");
        Sprite bossFill = Load("Boss/HUD_BossHPFill.png");

        Sprite[] required =
        {
            emblem, playerFrame, playerFill, healOn, healOff,
            precisionEmpty, precisionOn, precisionMax,
            precisionLocked, bossFrame, bossFill
        };
        if (required.Any(sprite => sprite == null))
        {
            Debug.LogError("One or more Gothic HUD sprites failed to import.");
            return;
        }

        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Apply Gothic HUD");

        SerializedObject playerData = new SerializedObject(playerView);
        SetSpriteReference(playerData, "healOnSprite", healOn);
        SetSpriteReference(playerData, "healOffSprite", healOff);
        SetSpriteReference(playerData, "precisionEmptySprite", precisionEmpty);
        SetSpriteReference(playerData, "precisionOnSprite", precisionOn);
        SetSpriteReference(playerData, "precisionMaxSprite", precisionMax);
        SetSpriteReference(playerData, "precisionLockedSprite", precisionLocked);
        playerData.ApplyModifiedProperties();

        SetRect(
            content as RectTransform,
            new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(0f, 1f), new Vector2(20f, -14f),
            new Vector2(710f, 210f)
        );

        Transform emblemObject = content.Find("Emblem");
        SetRect(
            emblemObject as RectTransform,
            new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(0f, 1f), Vector2.zero,
            new Vector2(150f, 202f)
        );
        SetImage(emblemObject.GetComponent<Image>(), emblem, false);
        Image oldSwordMark =
            emblemObject.Find("SwordMark")?.GetComponent<Image>();
        if (oldSwordMark != null)
        {
            Undo.RecordObject(oldSwordMark, "Hide Old Sword Mark");
            oldSwordMark.enabled = false;
        }

        Transform playerTrack = content.Find("HPTrack");
        SetRect(
            playerTrack as RectTransform,
            new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(0f, 1f), new Vector2(139f, -33f),
            new Vector2(560f, 88f)
        );
        SetImage(playerTrack.GetComponent<Image>(), playerFrame, false);
        Transform playerFillObject = playerTrack.Find("HPFill");
        SetRect(
            playerFillObject as RectTransform,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f), Vector2.zero,
            new Vector2(495f, 39f)
        );
        SetImage(playerFillObject.GetComponent<Image>(), playerFill, true);

        for (int i = 0; i < 3; i++)
        {
            Transform slot = content.Find($"Heal_0{i + 1}");
            SetRect(
                slot as RectTransform,
                new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(159f + i * 88f, -102f),
                new Vector2(78f, 21f)
            );
            SetImage(slot.GetComponent<Image>(), healOn, false);
        }

        for (int i = 0; i < 5; i++)
        {
            Transform slot = content.Find($"Precision_0{i + 1}");
            SetRect(
                slot as RectTransform,
                new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(162f + i * 43f, -143f),
                new Vector2(37f, 38f)
            );
            Image oldSlotImage = slot.GetComponent<Image>();
            if (oldSlotImage != null)
            {
                Undo.RecordObject(oldSlotImage, "Hide Old Precision Slot");
                oldSlotImage.color = Color.clear;
            }
            Transform core = slot.Find("Core");
            SetRect(
                core as RectTransform,
                new Vector2(0f, 0f), new Vector2(1f, 1f),
                new Vector2(0.5f, 0.5f), Vector2.zero,
                Vector2.zero
            );
            SetImage(core.GetComponent<Image>(), precisionEmpty, false);
        }

        RectTransform bossRect = bossHud.GetComponent<RectTransform>();
        SetRect(
            bossRect,
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f), new Vector2(0f, 62f),
            new Vector2(1080f, 150f)
        );
        Transform bossTrack = bossHud.transform.Find("Track");
        SetRect(
            bossTrack as RectTransform,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0.5f, 0.5f), new Vector2(0f, -105f),
            new Vector2(1080f, 100f)
        );
        SetImage(bossTrack.GetComponent<Image>(), bossFrame, false);
        Transform bossFillObject = bossTrack.Find("Fill");
        SetRect(
            bossFillObject as RectTransform,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f), Vector2.zero,
            new Vector2(980f, 47f)
        );
        SetImage(bossFillObject.GetComponent<Image>(), bossFill, true);
        SetRect(
            bossHud.transform.Find("BossName") as RectTransform,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0.5f, 0.5f), new Vector2(0f, -45f),
            new Vector2(350f, 52f)
        );

        Undo.CollapseUndoOperations(undoGroup);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Gothic HUD applied to BossBattle.");
    }

    private static Sprite Load(string relativePath)
    {
        string path = AssetRoot + relativePath;
        Sprite sprite = AssetDatabase.LoadAllAssetsAtPath(path)
            .OfType<Sprite>().FirstOrDefault();
        if (sprite == null)
            Debug.LogError("Missing HUD sprite: " + path);
        return sprite;
    }

    private static void SetSpriteReference(
        SerializedObject target, string propertyName, Sprite sprite)
    {
        target.FindProperty(propertyName).objectReferenceValue = sprite;
    }

    private static void SetRect(
        RectTransform rect,
        Vector2 anchorMin, Vector2 anchorMax,
        Vector2 pivot, Vector2 position, Vector2 size)
    {
        Undo.RecordObject(rect, "Position Gothic HUD");
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        rect.localScale = Vector3.one;
    }

    private static void SetImage(
        Image image, Sprite sprite, bool filled)
    {
        Undo.RecordObject(image, "Set Gothic HUD Sprite");
        image.sprite = sprite;
        image.color = Color.white;
        image.type = filled ? Image.Type.Filled : Image.Type.Simple;
        image.preserveAspect = true;
        image.raycastTarget = false;
        if (filled)
        {
            image.fillMethod = Image.FillMethod.Horizontal;
            image.fillOrigin = (int)Image.OriginHorizontal.Left;
        }
    }
}
