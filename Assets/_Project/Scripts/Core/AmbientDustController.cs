using System;
using UnityEngine;

/// <summary>
/// Scene-local, presentation-only dust for the BossBattle arena.
/// The two child Particle Systems are configured once when the scene starts.
/// </summary>
[DisallowMultipleComponent]
public sealed class AmbientDustController : MonoBehaviour
{
    [Serializable]
    private struct DustLayerSettings
    {
        public Color act1Color;
        public Color act2Color;
        [Min(0.005f)] public float particleSize;
        [Min(0f)] public float emissionRate;
        [Min(0f)] public float driftSpeed;
        [Range(0f, 1f)] public float opacity;
        [Min(0.1f)] public float lifetime;
        [Min(0f)] public float noiseStrength;
    }

    [Header("Scene Children")]
    [SerializeField] private Transform backgroundDust;
    [SerializeField] private Transform foregroundDust;

    [Header("World-Space Spawn Area")]
    [SerializeField] private Vector2 worldSpawnArea = new Vector2(40f, 16f);
    [SerializeField, Min(1f)] private float act2DensityMultiplier = 1.2f;

    [Header("Background Dust")]
    [SerializeField] private DustLayerSettings background = new DustLayerSettings
    {
        act1Color = new Color(0.53f, 0.48f, 0.43f),
        act2Color = new Color(0.68f, 0.7f, 0.72f),
        particleSize = 0.045f,
        emissionRate = 8f,
        driftSpeed = 0.06f,
        opacity = 0.12f,
        lifetime = 8f,
        noiseStrength = 0.06f
    };

    [Header("Foreground Dust")]
    [SerializeField] private DustLayerSettings foreground = new DustLayerSettings
    {
        act1Color = new Color(0.62f, 0.58f, 0.53f),
        act2Color = new Color(0.76f, 0.78f, 0.8f),
        particleSize = 0.085f,
        emissionRate = 2f,
        driftSpeed = 0.09f,
        opacity = 0.09f,
        lifetime = 7f,
        noiseStrength = 0.08f
    };

    private ParticleSystem backgroundSystem;
    private ParticleSystem foregroundSystem;
    private GameProgression progression;
    private Texture2D particleTexture;
    private Material particleMaterial;

    private void Start()
    {
        if (backgroundDust == null || foregroundDust == null)
        {
            Debug.LogWarning("[AmbientDust] Scene children are not assigned.", this);
            return;
        }

        Shader shader = Shader.Find("Sprites/Default");
        if (shader == null)
        {
            Debug.LogWarning("[AmbientDust] Alpha-blended sprite shader is unavailable.", this);
            return;
        }

        particleTexture = CreateSoftParticleTexture();
        particleMaterial = new Material(shader)
        {
            name = "AmbientDustAlpha (Runtime)",
            mainTexture = particleTexture
        };

        backgroundSystem = ConfigureSystem(backgroundDust, background, -15);
        foregroundSystem = ConfigureSystem(foregroundDust, foreground, 5);

        progression = GameProgression.Instance;
        if (progression != null)
            progression.OnPhaseChanged += ApplyPhase;

        ApplyPhase(progression != null ? progression.CurrentPhase : GamePhase.Act1);
        backgroundSystem.Play();
        foregroundSystem.Play();
    }

    private ParticleSystem ConfigureSystem(
        Transform holder, DustLayerSettings settings, int sortingOrder)
    {
        ParticleSystem system = holder.GetComponent<ParticleSystem>();
        if (system == null)
            system = holder.gameObject.AddComponent<ParticleSystem>();

        system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = system.main;
        main.playOnAwake = false;
        main.loop = true;
        main.prewarm = true;
        main.duration = Mathf.Max(8f, settings.lifetime * 1.3f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.useUnscaledTime = false;
        main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
        main.startLifetime = new ParticleSystem.MinMaxCurve(
            settings.lifetime * 0.8f, settings.lifetime * 1.2f);
        main.startSize = new ParticleSystem.MinMaxCurve(
            settings.particleSize * 0.6f, settings.particleSize * 1.3f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(
            settings.driftSpeed * 0.4f, settings.driftSpeed);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, 2f * Mathf.PI);
        main.maxParticles = Mathf.Max(32,
            Mathf.CeilToInt(settings.emissionRate * settings.lifetime * 2f));

        var shape = system.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(
            Mathf.Max(1f, worldSpawnArea.x),
            Mathf.Max(1f, worldSpawnArea.y), 0.01f);
        shape.randomDirectionAmount = 1f;

        var emission = system.emission;
        emission.enabled = true;
        emission.rateOverTime = settings.emissionRate;

        var colorOverLifetime = system.colorOverLifetime;
        colorOverLifetime.enabled = true;
        var fade = new Gradient();
        fade.SetKeys(
            new[]
            {
                new GradientColorKey(Color.white, 0f),
                new GradientColorKey(Color.white, 1f)
            },
            new[]
            {
                new GradientAlphaKey(0f, 0f),
                new GradientAlphaKey(1f, 0.2f),
                new GradientAlphaKey(1f, 0.7f),
                new GradientAlphaKey(0f, 1f)
            });
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(fade);

        var noise = system.noise;
        noise.enabled = settings.noiseStrength > 0f;
        noise.strength = settings.noiseStrength;
        noise.frequency = 0.25f;
        noise.scrollSpeed = 0.08f;
        noise.quality = ParticleSystemNoiseQuality.Low;

        var collision = system.collision;
        collision.enabled = false;
        var trigger = system.trigger;
        trigger.enabled = false;

        ParticleSystemRenderer renderer = holder.GetComponent<ParticleSystemRenderer>();
        if (renderer == null)
            renderer = holder.gameObject.AddComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = particleMaterial;
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.sortingLayerName = "Default";
        renderer.sortingOrder = sortingOrder;
        return system;
    }

    private void ApplyPhase(GamePhase phase)
    {
        bool ashWorld = phase == GamePhase.Act2Adaptive || phase == GamePhase.Completed;
        ApplyLayer(backgroundSystem, background, ashWorld);
        ApplyLayer(foregroundSystem, foreground, ashWorld);
    }

    private void ApplyLayer(
        ParticleSystem system, DustLayerSettings settings, bool ashWorld)
    {
        if (system == null)
            return;

        Color color = ashWorld ? settings.act2Color : settings.act1Color;
        color.a = settings.opacity;
        var main = system.main;
        main.startColor = color;

        var emission = system.emission;
        emission.rateOverTime = settings.emissionRate *
            (ashWorld ? act2DensityMultiplier : 1f);
    }

    private static Texture2D CreateSoftParticleTexture()
    {
        const int size = 32;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = "AmbientDustSoftCircle (Runtime)",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };
        var pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f) / size * 2f - 1f;
                float dy = (y + 0.5f) / size * 2f - 1f;
                float radius = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = Mathf.SmoothStep(0f, 1f,
                    Mathf.Clamp01((1f - radius) / 0.65f));
                pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
            }
        }
        texture.SetPixels(pixels);
        texture.Apply(false, true);
        return texture;
    }

    private void OnDestroy()
    {
        if (progression != null)
            progression.OnPhaseChanged -= ApplyPhase;
        if (particleMaterial != null)
            Destroy(particleMaterial);
        if (particleTexture != null)
            Destroy(particleTexture);
    }
}
