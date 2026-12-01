using System.Collections;
using UnityEngine;

public class ChargeTrailVFX : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer trailRenderer;

    [Header("Trail")]
    [SerializeField]
    private float trailHeight = 0.15f;

    [SerializeField]
    private float verticalOffset = 0.3f;

    [SerializeField]
    private float widthMultiplier = 1.8f;

    [Header("Act2 Palette")]
    [SerializeField]
    private Material silverTrailMaterial;

    [SerializeField]
    private Color silverTrailColor =
        new Color(0.88f, 0.92f, 1f, 0.9f);

    [Header("Small Path Sparks")]
    [SerializeField, Range(0, 16)]
    private int maxSparks = 10;

    [SerializeField]
    private Color act1SparkColor =
        new Color(0.16f, 0.16f, 0.18f, 0.55f);

    [SerializeField]
    private Color act2SparkColor =
        new Color(0.85f, 0.91f, 1f, 0.7f);

    public void Setup(
        Vector2 start,
        Vector2 end,
        float visibleDuration)
    {
        if (trailRenderer == null)
            return;

        float distance = Vector2.Distance(start, end);
        Vector2 center = (start + end) * 0.5f;

        transform.position =
            center + Vector2.up * verticalOffset;

        // Keep the existing distance-based length and sprite shape.
        float width = distance * widthMultiplier;
        trailRenderer.size =
            new Vector2(width, trailHeight);

        bool isAct2 =
            GameProgression.Instance != null &&
            GameProgression.Instance.CurrentPhase ==
                GamePhase.Act2Adaptive;

        if (isAct2 && silverTrailMaterial != null)
            trailRenderer.sharedMaterial = silverTrailMaterial;

        Color trailColor =
            isAct2 ? silverTrailColor : trailRenderer.color;

        trailRenderer.color = new Color(
            trailColor.r,
            trailColor.g,
            trailColor.b,
            0f
        );

        if (visibleDuration > 0f)
            StartCoroutine(FadeTrail(
                trailColor,
                visibleDuration
            ));

        EmitPathSparks(
            width,
            distance,
            isAct2 ? act2SparkColor : act1SparkColor
        );
    }

    private IEnumerator FadeTrail(
        Color color,
        float duration)
    {
        float originalAlpha = color.a;
        float elapsed = 0f;
        float fadeIn = Mathf.Min(0.05f, duration * 0.25f);
        float fadeOut = Mathf.Min(0.14f, duration * 0.5f);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float opacity = Mathf.Min(
                1f,
                elapsed / Mathf.Max(0.001f, fadeIn),
                (duration - elapsed) /
                    Mathf.Max(0.001f, fadeOut)
            );
            color.a = Mathf.Clamp01(opacity) *
                originalAlpha;
            trailRenderer.color = color;
            yield return null;
        }

        color.a = 0f;
        trailRenderer.color = color;
    }

    private void EmitPathSparks(
        float width,
        float distance,
        Color color)
    {
        int count = Mathf.Min(
            maxSparks,
            Mathf.RoundToInt(distance * 0.65f)
        );

        if (count <= 0)
            return;

        GameObject sparkObject =
            new GameObject("Charge Path Sparks");
        sparkObject.transform.SetParent(transform, false);

        ParticleSystem sparks =
            sparkObject.AddComponent<ParticleSystem>();
        sparks.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );
        var main = sparks.main;
        main.playOnAwake = false;
        main.loop = false;
        main.duration = 0.4f;
        main.startLifetime =
            new ParticleSystem.MinMaxCurve(0.18f, 0.34f);
        main.startSpeed = 0f;
        main.startSize =
            new ParticleSystem.MinMaxCurve(0.025f, 0.06f);
        main.maxParticles = maxSparks;

        var emission = sparks.emission;
        emission.enabled = false;

        var shape = sparks.shape;
        shape.enabled = false;

        Gradient fade = new Gradient();
        fade.SetKeys(
            new[]
            {
                new GradientColorKey(Color.white, 0f),
                new GradientColorKey(Color.white, 1f)
            },
            new[]
            {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        var colorOverLifetime = sparks.colorOverLifetime;
        colorOverLifetime.enabled = true;
        colorOverLifetime.color =
            new ParticleSystem.MinMaxGradient(fade);

        ParticleSystemRenderer sparkRenderer =
            sparkObject.GetComponent<ParticleSystemRenderer>();
        sparkRenderer.sharedMaterial =
            trailRenderer.sharedMaterial;
        sparkRenderer.renderMode =
            ParticleSystemRenderMode.Stretch;
        sparkRenderer.lengthScale = 2.2f;
        sparkRenderer.velocityScale = 0.1f;
        sparkRenderer.sortingLayerID =
            trailRenderer.sortingLayerID;
        sparkRenderer.sortingOrder =
            trailRenderer.sortingOrder + 1;

        sparks.Play();
        for (int i = 0; i < count; i++)
        {
            var spark = new ParticleSystem.EmitParams();
            spark.position = new Vector3(
                Random.Range(-width * 0.5f, width * 0.5f),
                Random.Range(-0.18f, 0.18f),
                0f
            );
            spark.velocity = new Vector3(
                Random.Range(-0.35f, 0.35f),
                Random.Range(0.15f, 0.55f),
                0f
            );
            spark.startColor = color;
            sparks.Emit(spark, 1);
        }
    }
}
