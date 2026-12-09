using System.Collections;
using UnityEngine;

public class BossAdaptiveAfterimage
    : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private SpriteRenderer sourceRenderer;

    [SerializeField]
    private GameObject ghostPrefab;


    [Header("Trail")]
    [SerializeField]
    private float spawnInterval =
        0.055f;

    [SerializeField]
    private float ghostLifeTime =
        0.22f;

    [SerializeField, Range(0f, 1f)]
    private float ghostAlpha =
        0.45f;

    [SerializeField]
    private int sortingOrderOffset =
        -1;


    [Header("Color")]
    [SerializeField]
    private Color ghostColor =
        new Color(
            0.75f,
            0.85f,
            1f,
            1f
        );


    private Coroutine trailRoutine;
    public Vector3 SourceWorldPosition => sourceRenderer != null
        ? sourceRenderer.transform.position : transform.position;


    public void StartTrail()
    {
        StopTrail();

        // 시작 위치에도 바로 하나 생성
        CreateGhost();

        trailRoutine =
            StartCoroutine(
                TrailRoutine()
            );
    }


    public void StopTrail()
    {
        if (trailRoutine == null)
            return;

        StopCoroutine(
            trailRoutine
        );

        trailRoutine = null;
    }


    private IEnumerator TrailRoutine()
    {
        while (true)
        {
            yield return
                new WaitForSeconds(
                    spawnInterval
                );

            CreateGhost();
        }
    }


    private void CreateGhost()
    {
        if (sourceRenderer == null ||
            sourceRenderer.sprite == null ||
            ghostPrefab == null)
        {
            return;
        }


        GameObject ghost =
            Instantiate(
                ghostPrefab,
                sourceRenderer
                    .transform
                    .position,
                sourceRenderer
                    .transform
                    .rotation
            );


        // FacingRoot의 좌우 반전까지 복사
        ghost.transform.localScale =
            sourceRenderer
                .transform
                .lossyScale;


        AfterimageGhost ghostScript =
            ghost.GetComponent<
                AfterimageGhost
            >();


        if (ghostScript == null)
        {
            Destroy(ghost);
            return;
        }


        Color finalColor =
            ghostColor;

        finalColor.a =
            ghostAlpha;


        ghostScript.Setup(
            sourceRenderer.sprite,
            finalColor,
            ghostLifeTime,
            sourceRenderer.sortingLayerID,
            sourceRenderer.sortingOrder +
                sortingOrderOffset
        );
    }

    // ChargeSlash samples world positions supplied by BossAction. This does
    // not start or stop the time-based BackDodge trail coroutine.
    public void SpawnDashGhost(Vector3 worldPosition, Color color,
        float alpha, float lifetime, bool useSilhouetteColor)
    {
        if (sourceRenderer == null || sourceRenderer.sprite == null ||
            ghostPrefab == null)
            return;

        GameObject ghost = Instantiate(ghostPrefab, worldPosition,
            sourceRenderer.transform.rotation);
        ghost.transform.localScale = sourceRenderer.transform.lossyScale;
        AfterimageGhost fade = ghost.GetComponent<AfterimageGhost>();
        SpriteRenderer renderer = ghost.GetComponent<SpriteRenderer>();
        if (fade == null || renderer == null)
        {
            Destroy(ghost);
            return;
        }

        // Act 1's silhouette material hides the human sprite details.
        // Act 2 uses the normal boss material with the silver tint.
        renderer.sharedMaterial = sourceRenderer.sharedMaterial;
        renderer.flipX = sourceRenderer.flipX;
        renderer.flipY = sourceRenderer.flipY;
        if (useSilhouetteColor)
        {
            // BossSilhouette ignores SpriteRenderer RGB; override only this
            // ghost's material color without changing the boss material.
            var block = new MaterialPropertyBlock();
            renderer.GetPropertyBlock(block);
            block.SetColor("_Color", color);
            renderer.SetPropertyBlock(block);
        }
        color.a = Mathf.Clamp01(alpha);
        fade.Setup(sourceRenderer.sprite, color,
            Mathf.Max(0.01f, lifetime), sourceRenderer.sortingLayerID,
            sourceRenderer.sortingOrder - 1, true);
    }


    private void OnDisable()
    {
        StopTrail();
    }
}
