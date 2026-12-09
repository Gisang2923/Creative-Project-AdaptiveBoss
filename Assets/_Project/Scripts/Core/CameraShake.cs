using UnityEngine;

public enum CameraShakeType { Omni, Horizontal, Vertical, Directional }

public class CameraShake : MonoBehaviour
{
    [SerializeField, Min(0f)] private float globalStrengthMultiplier = 1f;
    public static CameraShake Instance { get; private set; }

    private Vector3 appliedOffset;
    private float remaining;
    private float duration;
    private float strength;
    private CameraShakeType type;
    private Vector2 direction;

    private void Awake() => Instance = this;

    public void Shake(float shakeDuration, float shakeStrength) =>
        Shake(shakeDuration, shakeStrength, CameraShakeType.Omni, Vector2.right);

    public void ShakeVertical(float shakeDuration, float shakeStrength) =>
        Shake(shakeDuration, shakeStrength, CameraShakeType.Vertical, Vector2.up);

    public void Shake(float shakeDuration, float shakeStrength,
        CameraShakeType shakeType, Vector2 hitDirection)
    {
        if (shakeDuration <= 0f || shakeStrength <= 0f)
            return;
        float currentImpact = duration > 0f
            ? strength * (remaining / duration) : 0f;
        // A weaker overlapping hit cannot cancel the stronger impact.
        if (remaining > 0f && shakeStrength < currentImpact)
            return;
        duration = shakeDuration;
        remaining = shakeDuration;
        strength = shakeStrength;
        type = shakeType;
        direction = hitDirection.sqrMagnitude > 0.0001f
            ? hitDirection.normalized : Vector2.right;
    }

    private void LateUpdate()
    {
        // Remove only our last offset; follow and presentation can keep moving.
        Vector3 basePosition = transform.localPosition - appliedOffset;
        appliedOffset = Vector3.zero;
        if (remaining > 0f)
        {
            remaining = Mathf.Max(0f, remaining - Time.unscaledDeltaTime);
            float progress = 1f - remaining / duration;
            float amplitude = strength * (1f - progress) * globalStrengthMultiplier;
            Vector2 sample;
            switch (type)
            {
                case CameraShakeType.Horizontal:
                    sample = new Vector2(Random.Range(-1f, 1f), 0f);
                    break;
                case CameraShakeType.Vertical:
                    sample = new Vector2(0f, Random.Range(-1f, 1f));
                    break;
                case CameraShakeType.Directional:
                    sample = direction * Mathf.Cos(progress * 30f);
                    break;
                default:
                    sample = Random.insideUnitCircle;
                    break;
            }
            appliedOffset = (Vector3)(sample * amplitude);
        }
        transform.localPosition = basePosition + appliedOffset;
    }

    private void OnDisable()
    {
        transform.localPosition -= appliedOffset;
        appliedOffset = Vector3.zero;
        remaining = 0f;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
