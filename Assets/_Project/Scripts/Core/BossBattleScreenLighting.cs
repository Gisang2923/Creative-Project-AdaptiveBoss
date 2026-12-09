using UnityEngine;
using UnityEngine.UI;

/// <summary>Screen-space darkness for lit and unlit BossBattle sprites alike.</summary>
[DisallowMultipleComponent]
public sealed class BossBattleScreenLighting : MonoBehaviour
{
    [SerializeField] private bool screenLightingEnabled = true;
    [SerializeField] private Transform player;
    [SerializeField] private Camera battleCamera;
    [SerializeField] private BossBattleEnvironmentLighting light2DController;
    [SerializeField, Range(0f, 1f)] private float overallDarkness = 0.45f;
    [SerializeField, Range(0f, 1f)] private float playerDarkness = 0.05f;
    [SerializeField, Min(0f)] private float brightRadius = 0.25f;
    [SerializeField, Min(0.001f)] private float edgeSoftness = 0.75f;
    [SerializeField] private Color darknessColor = Color.black;

    private static readonly int CenterId = Shader.PropertyToID("_Center");
    private static readonly int AspectId = Shader.PropertyToID("_Aspect");
    private static readonly int RadiusId = Shader.PropertyToID("_Radius");
    private static readonly int SoftnessId = Shader.PropertyToID("_Softness");
    private static readonly int OuterId = Shader.PropertyToID("_OuterStrength");
    private static readonly int InnerId = Shader.PropertyToID("_InnerStrength");
    private static readonly int ColorId = Shader.PropertyToID("_DarkColor");

    private GameObject canvasRoot;
    private Material runtimeMaterial;

    private void OnEnable()
    {
        if (!Application.isPlaying)
            return;
        Shader shader = Resources.Load<Shader>("EnvironmentScreenDarkness");
        if (shader == null || !shader.isSupported)
        {
            Debug.LogWarning("[Screen Lighting] Darkness shader unavailable.", this);
            return;
        }

        runtimeMaterial = new Material(shader);
        canvasRoot = new GameObject("EnvironmentScreenLighting", typeof(RectTransform), typeof(Canvas));
        canvasRoot.layer = 5;
        Canvas canvas = canvasRoot.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true;
        canvas.sortingOrder = -102; // Below boss darkness (-101), binding (-100), and HUD.

        GameObject graphic = new GameObject("Darkness", typeof(RectTransform), typeof(CanvasRenderer));
        graphic.layer = 5;
        graphic.transform.SetParent(canvasRoot.transform, false);
        RectTransform rect = (RectTransform)graphic.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        RawImage image = graphic.AddComponent<RawImage>();
        image.texture = Texture2D.whiteTexture;
        image.material = runtimeMaterial;
        image.raycastTarget = false;
        Canvas.willRenderCanvases += RefreshMaterial;
    }

    private void LateUpdate()
    {
        if (canvasRoot == null)
            return;
        bool active = screenLightingEnabled && player != null;
        canvasRoot.SetActive(active);
        light2DController?.SetScreenLightingActive(active);
        if (!active)
            return;

        RefreshMaterial();
    }

    private void RefreshMaterial()
    {
        if (runtimeMaterial == null || !screenLightingEnabled || player == null)
            return;

        if (battleCamera == null)
            battleCamera = Camera.main;
        if (battleCamera == null)
            return;
        Vector3 center = battleCamera.WorldToViewportPoint(player.position);
        runtimeMaterial.SetVector(CenterId, new Vector4(center.x, center.y, 0f, 0f));
        runtimeMaterial.SetFloat(AspectId, (float)Screen.width / Mathf.Max(1, Screen.height));
        runtimeMaterial.SetFloat(RadiusId, brightRadius);
        runtimeMaterial.SetFloat(SoftnessId, edgeSoftness);
        runtimeMaterial.SetFloat(OuterId, overallDarkness);
        runtimeMaterial.SetFloat(InnerId, Mathf.Min(playerDarkness, overallDarkness));
        runtimeMaterial.SetColor(ColorId, darknessColor);
    }

    private void OnDisable()
    {
        Canvas.willRenderCanvases -= RefreshMaterial;
        light2DController?.SetScreenLightingActive(false);
        if (canvasRoot != null)
            Destroy(canvasRoot);
        if (runtimeMaterial != null)
            Destroy(runtimeMaterial);
        canvasRoot = null;
        runtimeMaterial = null;
    }
}
