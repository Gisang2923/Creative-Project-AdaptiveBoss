using UnityEngine;

/// <summary>Visual-only ground projection for one BossBattle character.</summary>
[DisallowMultipleComponent]
public sealed class ContactShadowController : MonoBehaviour
{
    [SerializeField] private bool shadowEnabled = true;
    [SerializeField] private Transform target;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField, Min(0.01f)] private float shadowWidth = 1.3f;
    [SerializeField, Min(0.01f)] private float shadowHeight = 0.25f;
    [SerializeField, Range(0f, 1f)] private float shadowOpacity = 0.35f;
    [SerializeField] private Color shadowColor = Color.black;
    [SerializeField, Range(0.01f, 1f)] private float edgeSoftness = 0.6f;
    [SerializeField] private float groundOffset = 0.03f;
    [SerializeField, Range(0f, 1f)] private float airborneOpacityMultiplier = 0.35f;
    [SerializeField, Range(0f, 1f)] private float airborneScaleMultiplier = 0.65f;
    [SerializeField, Min(0.1f)] private float fullAirborneHeight = 3f;

    private static readonly int ColorId = Shader.PropertyToID("_ShadowColor");
    private static readonly int OpacityId = Shader.PropertyToID("_Opacity");
    private static readonly int SoftnessId = Shader.PropertyToID("_EdgeSoftness");
    private GameObject visual;
    private Mesh mesh;
    private Material material;
    private Collider2D bodyCollider;
    private float currentOpacity;
    private float currentScale = 1f;

    private void OnEnable()
    {
        if (!Application.isPlaying || target == null)
            return;
        Shader shader = Resources.Load<Shader>("ContactShadow");
        if (shader == null || !shader.isSupported)
        {
            Debug.LogWarning("[Contact Shadow] Shader unavailable.", this);
            return;
        }
        bodyCollider = target.GetComponent<Collider2D>();
        material = new Material(shader);
        visual = new GameObject("ContactShadowVisual", typeof(MeshFilter), typeof(MeshRenderer));
        visual.transform.SetParent(transform, false);
        mesh = new Mesh { name = "Contact Shadow Quad" };
        mesh.vertices = new[] { new Vector3(-0.5f, -0.5f), new Vector3(0.5f, -0.5f),
            new Vector3(-0.5f, 0.5f), new Vector3(0.5f, 0.5f) };
        mesh.uv = new[] { Vector2.zero, Vector2.right, Vector2.up, Vector2.one };
        mesh.triangles = new[] { 0, 2, 1, 1, 2, 3 };
        mesh.RecalculateBounds();
        visual.GetComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer renderer = visual.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.sortingLayerName = "Default";
        renderer.sortingOrder = -4;
        currentOpacity = shadowOpacity;
    }

    private void LateUpdate()
    {
        if (visual == null || target == null)
            return;
        if (!shadowEnabled)
        {
            visual.SetActive(false);
            return;
        }
        Vector2 origin = (Vector2)target.position + Vector2.up * 0.2f;
        RaycastHit2D ground = Physics2D.Raycast(origin, Vector2.down, 30f, groundLayer);
        if (ground.collider == null || ground.normal.y < 0.5f)
        {
            visual.SetActive(false);
            return;
        }
        visual.SetActive(true);
        float feetY = bodyCollider != null ? bodyCollider.bounds.min.y : target.position.y;
        float airborne = Mathf.Clamp01(Mathf.Max(0f, feetY - ground.point.y) /
            Mathf.Max(0.1f, fullAirborneHeight));
        float blend = 1f - Mathf.Exp(-12f * Time.deltaTime);
        currentOpacity = Mathf.Lerp(currentOpacity,
            shadowOpacity * Mathf.Lerp(1f, airborneOpacityMultiplier, airborne), blend);
        currentScale = Mathf.Lerp(currentScale,
            Mathf.Lerp(1f, airborneScaleMultiplier, airborne), blend);
        visual.transform.position = new Vector3(target.position.x,
            ground.point.y + groundOffset, 0f);
        visual.transform.localScale = new Vector3(shadowWidth * currentScale,
            shadowHeight * currentScale, 1f);
        material.SetColor(ColorId, shadowColor);
        material.SetFloat(OpacityId, currentOpacity);
        material.SetFloat(SoftnessId, edgeSoftness);
    }

    private void OnDisable()
    {
        if (visual != null) Destroy(visual);
        if (mesh != null) Destroy(mesh);
        if (material != null) Destroy(material);
        visual = null;
        mesh = null;
        material = null;
    }
}
