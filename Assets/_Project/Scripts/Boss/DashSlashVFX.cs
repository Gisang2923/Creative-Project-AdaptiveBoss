using System.Collections;
using UnityEngine;

// A world-fixed visual. It has no collider and owns its cleanup after four frames.
public sealed class DashSlashVFX : MonoBehaviour
{
    private SpriteRenderer slashRenderer;

    public static bool Show(Vector3 worldPosition, Sprite[] frames,
        float framesPerSecond, Vector2 scale, bool faceLeft,
        Color tint, float alpha, Material material,
        PlayerDamageReceiver target)
    {
        if (frames == null || frames.Length < 4)
            return false;
        for (int i = 0; i < 4; i++)
            if (frames[i] == null)
                return false;

        GameObject visual = new GameObject("Dash Slash VFX");
        visual.transform.position = worldPosition;
        visual.transform.localScale = new Vector3(
            Mathf.Max(0.01f, Mathf.Abs(scale.x)),
            Mathf.Max(0.01f, Mathf.Abs(scale.y)), 1f);
        SpriteRenderer renderer = visual.AddComponent<SpriteRenderer>();
        renderer.sprite = frames[0];
        renderer.flipX = faceLeft;
        if (material != null)
            renderer.sharedMaterial = material;
        tint.a *= Mathf.Clamp01(alpha);
        renderer.color = tint;

        SpriteRenderer targetRenderer = target != null
            ? target.GetComponentInChildren<SpriteRenderer>() : null;
        if (targetRenderer != null)
        {
            renderer.sortingLayerID = targetRenderer.sortingLayerID;
            renderer.sortingOrder = targetRenderer.sortingOrder + 2;
        }

        DashSlashVFX playback = visual.AddComponent<DashSlashVFX>();
        playback.slashRenderer = renderer;
        playback.StartCoroutine(playback.PlayFrames(frames,
            Mathf.Max(1f, framesPerSecond)));
        return true;
    }

    private IEnumerator PlayFrames(Sprite[] frames, float fps)
    {
        float frameDuration = 1f / fps;
        for (int i = 0; i < 4; i++)
        {
            slashRenderer.sprite = frames[i];
            float elapsed = 0f;
            while (elapsed < frameDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
        }
        Destroy(gameObject);
    }
}
