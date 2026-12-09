using UnityEngine;

public class HitVFXSpawner : MonoBehaviour
{
    [Header("Hit VFX")]
    [SerializeField] private bool hitVfxEnabled = true;
    [SerializeField]
    private GameObject[] hitVfxPrefabs;

    [SerializeField]
    private Transform spawnPoint;

    [Header("Hit Particles")]
    [SerializeField] private bool hitParticlesEnabled;
    [SerializeField, Range(1, 32)] private int particleCount = 8;
    [SerializeField] private Vector2 particleLifetime = new Vector2(0.08f, 0.18f);
    [SerializeField] private Vector2 particleSpeed = new Vector2(2.5f, 4.5f);
    [SerializeField] private Vector2 particleSize = new Vector2(0.025f, 0.06f);
    [SerializeField] private Color particleColor = new Color(0.8627f, 0.898f, 0.9412f, 1f);
    [SerializeField, Range(0f, 180f)] private float spreadAngle = 65f;
    [SerializeField, Min(0f)] private float particleLength = 2f;
    [SerializeField] private Vector2 particlePositionOffset;

    [Header("Charge Slash Particles")]
    [SerializeField] private bool slashParticlesEnabled = true;
    [SerializeField, Range(2, 64)] private int slashParticleCount = 24;
    [SerializeField] private Vector2 slashParticleLifetime = new Vector2(0.30f, 0.50f);
    [SerializeField] private Vector2 slashParticleSpeed = new Vector2(5f, 8f);
    [SerializeField] private Vector2 slashParticleSize = new Vector2(0.06f, 0.12f);
    [SerializeField] private Color slashParticleColor = new Color(0.7098f, 0.1725f, 0.1961f, 1f);
    [SerializeField, Range(0f, 180f)] private float slashSpreadAngle = 35f;
    [SerializeField, Min(0f)] private float slashParticleLength = 3f;
    [SerializeField] private Vector2 slashParticlePositionOffset;
    [SerializeField, Range(0f, 180f)] private float slashAngle = 55f;
    [SerializeField] private float slashGravityModifier = 0.8f;

    [SerializeField] private float particleGravityModifier = 0.1f;

    private Material particleMaterial;

    public void Play(Vector2 hitDirection)
    {
        if (hitParticlesEnabled)
            PlayParticles(hitDirection);

        if (!hitVfxEnabled)
            return;

        if (hitVfxPrefabs == null || hitVfxPrefabs.Length == 0)
            return;

        int index =
            Random.Range(
                0,
                hitVfxPrefabs.Length
            );

        GameObject prefab =
            hitVfxPrefabs[index];

        if (prefab == null)
            return;

        Vector3 position =
            spawnPoint != null
                ? spawnPoint.position
                : transform.position;

        GameObject vfx =
            Instantiate(
                prefab,
                position,
                Quaternion.identity
            );


        // 공격 방향에 따라 좌우 반전
        float direction =
            Mathf.Sign(
                hitDirection.x
            );

        if (direction == 0f)
            direction = 1f;

        Vector3 scale =
            vfx.transform.localScale;

        scale.x =
            Mathf.Abs(scale.x) *
            direction;

        vfx.transform.localScale =
            scale;
    }

    private void PlayParticles(Vector2 hitDirection)
    {
        Vector3 origin = spawnPoint != null
            ? spawnPoint.position : transform.position;
        origin += (Vector3)particlePositionOffset;
        Vector2 direction = hitDirection.sqrMagnitude > 0.001f
            ? hitDirection.normalized : Vector2.right;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        EmitBurst(origin, particleCount, particleLifetime, particleSpeed,
            particleSize, particleColor, spreadAngle, particleLength,
            particleGravityModifier, angle, false, false);
    }

    public void PlaySlashParticles(Vector3 slashPosition, bool faceLeft)
    {
        if (!slashParticlesEnabled)
            return;

        // The sprite cuts from lower left to upper right. Mirror its
        // perpendicular spray with the sprite when the dash faces left.
        float cutAngle = faceLeft ? 180f - slashAngle : slashAngle;
        EmitBurst(slashPosition + (Vector3)slashParticlePositionOffset,
            slashParticleCount, slashParticleLifetime, slashParticleSpeed,
            slashParticleSize, slashParticleColor, slashSpreadAngle,
            slashParticleLength, slashGravityModifier,
            cutAngle + 90f, true, true);
    }

    private void EmitBurst(Vector3 origin, int count, Vector2 lifetime,
        Vector2 speedRange, Vector2 sizeRange, Color color, float spread,
        float length, float gravity, float angle, bool split, bool unscaled)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null)
            shader = Shader.Find("Sprites/Default");
        if (shader == null)
            return;

        if (particleMaterial == null)
        {
            particleMaterial = new Material(shader);
            particleMaterial.mainTexture = Texture2D.whiteTexture;
            if (particleMaterial.HasProperty("_BaseMap"))
                particleMaterial.SetTexture("_BaseMap", Texture2D.whiteTexture);
        }

        GameObject burst = new GameObject("Hit Fragments");
        burst.transform.position = origin;
        ParticleSystem particles = burst.AddComponent<ParticleSystem>();
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = particles.main;
        main.playOnAwake = false;
        main.loop = false;
        main.duration = Mathf.Max(0.01f,
            Mathf.Max(lifetime.x, lifetime.y));
        main.stopAction = ParticleSystemStopAction.Destroy;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.useUnscaledTime = unscaled;
        main.gravityModifier = gravity;
        main.startSpeed = 0f;
        main.maxParticles = Mathf.Max(1, count);
        var emission = particles.emission;
        emission.enabled = false;
        var shape = particles.shape;
        shape.enabled = false;
        var colorOverLifetime = particles.colorOverLifetime;
        colorOverLifetime.enabled = true;
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(
            new Gradient
            {
                colorKeys = new[] {
                    new GradientColorKey(Color.white, 0f),
                    new GradientColorKey(Color.white, 1f) },
                alphaKeys = new[] {
                    new GradientAlphaKey(1f, 0f),
                    new GradientAlphaKey(0f, 1f) }
            });
        var renderer = burst.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Stretch;
        renderer.lengthScale = length;
        renderer.sharedMaterial = particleMaterial;
        renderer.sortingOrder = 21;

        particles.Play();
        for (int i = 0; i < count; i++)
        {
            float directionAngle = angle + (split && i >= count / 2 ? 180f : 0f);
            float radians = (directionAngle + Random.Range(-spread * 0.5f,
                spread * 0.5f)) * Mathf.Deg2Rad;
            float speed = Random.Range(Mathf.Min(speedRange.x, speedRange.y),
                Mathf.Max(speedRange.x, speedRange.y));
            var particle = new ParticleSystem.EmitParams
            {
                velocity = new Vector3(Mathf.Cos(radians), Mathf.Sin(radians)) * speed,
                startLifetime = Random.Range(Mathf.Min(lifetime.x, lifetime.y),
                    Mathf.Max(lifetime.x, lifetime.y)),
                startSize = Random.Range(Mathf.Min(sizeRange.x, sizeRange.y),
                    Mathf.Max(sizeRange.x, sizeRange.y)),
                startColor = color
            };
            particles.Emit(particle, 1);
        }
    }

    private void OnDestroy()
    {
        if (particleMaterial != null)
            Destroy(particleMaterial);
    }
}
