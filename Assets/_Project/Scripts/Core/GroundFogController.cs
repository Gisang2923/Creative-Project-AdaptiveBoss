using UnityEngine;

/// <summary>Scene-local, presentation-only fog strip above the BossBattle ground.</summary>
[DisallowMultipleComponent]
public sealed class GroundFogController : MonoBehaviour
{
    [SerializeField] private bool fogEnabled = true;
    [SerializeField] private Material fogMaterial;
    [SerializeField, Min(0.1f)] private float fogHeight = 1.8f;
    [SerializeField, Range(0f, 1f)] private float fogOpacity = 0.22f;
    [SerializeField] private Color act1FogColor = new Color(0.4f, 0.38f, 0.35f);
    [SerializeField] private Color act2FogColor = new Color(0.7f, 0.72f, 0.73f);
    [SerializeField, Min(1f)] private float act2DensityMultiplier = 1.15f;
    [SerializeField] private float flowSpeed = 0.025f;
    [SerializeField, Min(0.1f)] private float noiseScale = 9f;
    [SerializeField, Range(0.01f, 1f)] private float edgeSoftness = 0.65f;
    [SerializeField, Min(1f)] private float fogWidth = 42f;

    private static readonly int ColorId = Shader.PropertyToID("_FogColor");
    private static readonly int OpacityId = Shader.PropertyToID("_Opacity");
    private static readonly int SpeedId = Shader.PropertyToID("_FlowSpeed");
    private static readonly int ScaleId = Shader.PropertyToID("_NoiseScale");
    private static readonly int SoftnessId = Shader.PropertyToID("_EdgeSoftness");
    private GameObject fogVisual;
    private Mesh fogMesh;
    private Material runtimeMaterial;

    private void OnEnable()
    {
        if (!Application.isPlaying)
            return;
        if (fogMaterial == null || fogMaterial.shader == null ||
            !fogMaterial.shader.isSupported)
        {
            Debug.LogWarning("[Ground Fog] Fog material or shader is unavailable.", this);
            return;
        }

        runtimeMaterial = new Material(fogMaterial);
        fogVisual = new GameObject("GroundFogVisual", typeof(MeshFilter), typeof(MeshRenderer));
        fogVisual.transform.SetParent(transform, false);
        fogMesh = new Mesh { name = "Ground Fog Quad" };
        fogMesh.vertices = new[] {
            new Vector3(-0.5f, 0f), new Vector3(0.5f, 0f),
            new Vector3(-0.5f, 1f), new Vector3(0.5f, 1f) };
        fogMesh.uv = new[] { Vector2.zero, Vector2.right, Vector2.up, Vector2.one };
        fogMesh.triangles = new[] { 0, 2, 1, 1, 2, 3 };
        fogMesh.RecalculateBounds();
        fogVisual.GetComponent<MeshFilter>().sharedMesh = fogMesh;
        MeshRenderer renderer = fogVisual.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = runtimeMaterial;
        renderer.sortingLayerName = "Default";
        renderer.sortingOrder = -5;
        Refresh();
    }

    private void Update() => Refresh();

    private void Refresh()
    {
        if (fogVisual == null || runtimeMaterial == null)
            return;
        fogVisual.SetActive(fogEnabled);
        if (!fogEnabled)
            return;

        fogVisual.transform.localScale = new Vector3(fogWidth, fogHeight, 1f);
        GamePhase phase = GameProgression.Instance != null
            ? GameProgression.Instance.CurrentPhase : GamePhase.FirstEncounter;
        bool act2 = phase == GamePhase.Act2Adaptive || phase == GamePhase.Completed;
        runtimeMaterial.SetColor(ColorId, act2 ? act2FogColor : act1FogColor);
        runtimeMaterial.SetFloat(OpacityId, fogOpacity * (act2 ? act2DensityMultiplier : 1f));
        runtimeMaterial.SetFloat(SpeedId, flowSpeed);
        runtimeMaterial.SetFloat(ScaleId, noiseScale);
        runtimeMaterial.SetFloat(SoftnessId, edgeSoftness);
    }

    private void OnDisable()
    {
        if (fogVisual != null) Destroy(fogVisual);
        if (fogMesh != null) Destroy(fogMesh);
        if (runtimeMaterial != null) Destroy(runtimeMaterial);
        fogVisual = null;
        fogMesh = null;
        runtimeMaterial = null;
    }
}
