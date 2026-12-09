using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>Optional scene-local lighting for sprites using the Renderer2D lit material.</summary>
[DisallowMultipleComponent]
public sealed class BossBattleEnvironmentLighting : MonoBehaviour
{
    [SerializeField] private bool environmentLightingEnabled = true;
    [SerializeField] private Light2D globalLight;
    [SerializeField] private Transform player;
    [SerializeField, Range(0f, 1f)] private float globalIntensity = 0.55f;
    [SerializeField, Min(0f)] private float playerLightIntensity = 0.8f;
    [SerializeField, Min(0f)] private float innerRadius = 1f;
    [SerializeField, Min(0.01f)] private float outerRadius = 4.5f;
    [SerializeField, Range(0f, 1f)] private float falloffStrength = 0.6f;
    [SerializeField] private Color playerLightColor = new Color(0.871f, 0.847f, 0.788f);
    [Header("Act2 Unlit World")]
    [SerializeField] private SpriteRenderer[] act2WorldRenderers;
    [SerializeField, Range(0f, 1f)] private float act2UnlitBrightness = 0.75f;

    private float originalGlobalIntensity;
    private Light2D playerLight;
    private MaterialPropertyBlock propertyBlock;
    private bool act2TintApplied;
    private bool suppressedByScreenLighting;
    private static readonly int TintId = Shader.PropertyToID("_Tint");

    private void Awake()
    {
        if (globalLight == null)
            globalLight = GetComponent<Light2D>();
        if (globalLight != null)
            originalGlobalIntensity = globalLight.intensity;
        propertyBlock = new MaterialPropertyBlock();
    }

    private void LateUpdate()
    {
        if (!environmentLightingEnabled || suppressedByScreenLighting || player == null || globalLight == null)
        {
            RestoreLighting();
            return;
        }

        globalLight.intensity = globalIntensity;
        if (playerLight == null)
        {
            var lightObject = new GameObject("Player Environment Light 2D");
            lightObject.transform.SetParent(transform, false);
            playerLight = lightObject.AddComponent<Light2D>();
            playerLight.lightType = Light2D.LightType.Point;
        }

        playerLight.transform.position = player.position;
        playerLight.intensity = playerLightIntensity;
        playerLight.color = playerLightColor;
        playerLight.pointLightInnerRadius = Mathf.Min(innerRadius, outerRadius);
        playerLight.pointLightOuterRadius = Mathf.Max(outerRadius, 0.01f);
        playerLight.falloffIntensity = falloffStrength;
        GamePhase phase = GameProgression.Instance != null
            ? GameProgression.Instance.CurrentPhase : GamePhase.FirstEncounter;
        bool act2 = phase == GamePhase.Act2Adaptive || phase == GamePhase.Completed;
        if (act2)
            ApplyAct2Tint();
        else if (act2TintApplied)
            RestoreAct2Tint();
    }

    private void OnDisable() => RestoreLighting();
    private void OnDestroy() => RestoreLighting();

    public void SetScreenLightingActive(bool active)
    {
        if (suppressedByScreenLighting == active)
            return;
        suppressedByScreenLighting = active;
        if (active)
            RestoreLighting();
    }

    private void RestoreLighting()
    {
        if (globalLight != null)
            globalLight.intensity = originalGlobalIntensity;
        if (playerLight != null)
        {
            Destroy(playerLight.gameObject);
            playerLight = null;
        }
        RestoreAct2Tint();
    }

    private void ApplyAct2Tint()
    {
        if (act2WorldRenderers == null)
            return;
        foreach (SpriteRenderer renderer in act2WorldRenderers)
        {
            if (renderer == null || renderer.sharedMaterial == null ||
                !renderer.sharedMaterial.HasProperty(TintId))
                continue;
            renderer.GetPropertyBlock(propertyBlock);
            Color original = renderer.sharedMaterial.GetColor(TintId);
            propertyBlock.SetColor(TintId, new Color(
                original.r * act2UnlitBrightness,
                original.g * act2UnlitBrightness,
                original.b * act2UnlitBrightness, original.a));
            renderer.SetPropertyBlock(propertyBlock);
        }
        act2TintApplied = true;
    }

    private void RestoreAct2Tint()
    {
        if (!act2TintApplied || act2WorldRenderers == null)
            return;
        foreach (SpriteRenderer renderer in act2WorldRenderers)
        {
            if (renderer == null || renderer.sharedMaterial == null ||
                !renderer.sharedMaterial.HasProperty(TintId))
                continue;
            renderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetColor(TintId, renderer.sharedMaterial.GetColor(TintId));
            renderer.SetPropertyBlock(propertyBlock);
        }
        act2TintApplied = false;
    }
}
