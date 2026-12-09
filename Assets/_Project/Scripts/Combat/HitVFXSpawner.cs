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

    private Material particleMaterial;

    public void Play(Vector2 hitDirection)
    {
        if (!hitVfxEnabled)
            return;

        if (hitParticlesEnabled)
            PlayParticles(hitDirection);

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

        Vector3 origin = spawnPoint != null
            ? spawnPoint.position : transform.position;
        origin += (Vector3)particlePositionOffset;
        GameObject burst = new GameObject("Hit Fragments");
        burst.transform.position = origin;
        ParticleSystem particles = burst.AddComponent<ParticleSystem>();
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = particles.main;
        main.playOnAwake = false;
        main.loop = false;
        main.duration = Mathf.Max(0.01f,
            Mathf.Max(particleLifetime.x, particleLifetime.y));
        main.stopAction = ParticleSystemStopAction.Destroy;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.gravityModifier = 0.1f;
        main.startSpeed = 0f;
        main.maxParticles = Mathf.Max(1, particleCount);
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
        renderer.lengthScale = particleLength;
        renderer.sharedMaterial = particleMaterial;
        renderer.sortingOrder = 21;

        Vector2 direction = hitDirection.sqrMagnitude > 0.001f
            ? hitDirection.normalized : Vector2.right;
        float baseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        particles.Play();
        for (int i = 0; i < particleCount; i++)
        {
            float angle = (baseAngle + Random.Range(-spreadAngle * 0.5f,
                spreadAngle * 0.5f)) * Mathf.Deg2Rad;
            float speed = Random.Range(Mathf.Min(particleSpeed.x, particleSpeed.y),
                Mathf.Max(particleSpeed.x, particleSpeed.y));
            var particle = new ParticleSystem.EmitParams
            {
                velocity = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * speed,
                startLifetime = Random.Range(Mathf.Min(particleLifetime.x, particleLifetime.y),
                    Mathf.Max(particleLifetime.x, particleLifetime.y)),
                startSize = Random.Range(Mathf.Min(particleSize.x, particleSize.y),
                    Mathf.Max(particleSize.x, particleSize.y)),
                startColor = particleColor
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
