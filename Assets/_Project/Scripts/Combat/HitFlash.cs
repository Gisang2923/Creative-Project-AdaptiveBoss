using System.Collections;
using UnityEngine;

public class HitFlash : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float flashDuration = 0.08f;

    private MaterialPropertyBlock propertyBlock;
    private Coroutine flashRoutine;

    private static readonly int FlashAmount =
        Shader.PropertyToID("_FlashAmount");

    private void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        propertyBlock = new MaterialPropertyBlock();
    }

    // 기존 피격용
    public void Flash()
    {
        Flash(
            1f,
            flashDuration,
            false
        );
    }

    // 패링 등 강도 조절용
    public void Flash(
        float amount,
        float duration,
        bool useUnscaledTime)
    {
        if (spriteRenderer == null)
            return;

        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
        }

        SetFlashAmount(Mathf.Clamp01(amount));
        flashRoutine =
            StartCoroutine(
                FlashRoutine(
                    duration,
                    useUnscaledTime
                )
            );
    }

    private IEnumerator FlashRoutine(
        float duration,
        bool useUnscaledTime)
    {
        if (useUnscaledTime)
        {
            yield return
                new WaitForSecondsRealtime(
                    duration
                );
        }
        else
        {
            yield return
                new WaitForSeconds(
                    duration
                );
        }

        SetFlashAmount(0f);

        flashRoutine = null;
    }

    private void SetFlashAmount(float amount)
    {
        if (propertyBlock == null)
            propertyBlock = new MaterialPropertyBlock();
        spriteRenderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetFloat(FlashAmount, amount);
        spriteRenderer.SetPropertyBlock(propertyBlock);
    }

    private void OnDisable()
    {
        if (flashRoutine != null)
            StopCoroutine(flashRoutine);
        flashRoutine = null;
        if (spriteRenderer != null)
            SetFlashAmount(0f);
    }
}
