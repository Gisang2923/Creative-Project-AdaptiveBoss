using UnityEngine;

public class CameraBossFollow : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private Transform boss;

    [SerializeField]
    private Transform player;

    [SerializeField]
    private Camera targetCamera;

    [SerializeField]
    private SpriteRenderer backgroundRenderer;

    [Header("Composition")]
    [SerializeField, Range(0.3f, 0.5f)]
    private float bossScreenPosition = 0.4f;

    [Header("Follow")]
    [SerializeField]
    private float followSmoothTime = 0.35f;

    [SerializeField]
    private float deadZone = 0.25f;

    [Header("Camera Bounds")]
    [SerializeField]
    private float minX = -6f;

    [SerializeField]
    private float maxX = 6f;

    [SerializeField, Min(0f)]
    private float backgroundEdgePadding = 0.5f;

    private float velocityX;

    private float fixedY;
    private float fixedZ;

    private float adaptiveFocusWeight;

    public void SetAdaptiveFocusWeight(
        float weight)
    {
        adaptiveFocusWeight =
            Mathf.Clamp01(weight);
    }
    private void Awake()
    {
        fixedY =
            transform.position.y;

        fixedZ =
            transform.position.z;

        if (targetCamera == null)
        {
            targetCamera =
                Camera.main;
        }
    }

    private void LateUpdate()
    {
        if (boss == null ||
            player == null ||
            targetCamera == null)
        {
            return;
        }

        float cameraWidth =
            targetCamera.orthographicSize *
            2f *
            targetCamera.aspect;

        // Boss가 Player 왼쪽에 있으면
        // 화면 왼쪽에서 40%
        //
        // Boss가 Player 오른쪽에 있으면
        // 화면 왼쪽에서 60%
        float viewportPosition =
            boss.position.x <
            player.position.x
                ? bossScreenPosition
                : 1f -
                  bossScreenPosition;

        // 화면 중심(0.5)에서
        // Boss가 얼마나 벗어나야 하는지 계산
        float bossOffset =
            (
                viewportPosition -
                0.5f
            ) *
            cameraWidth;

        float targetX =
            boss.position.x -
            bossOffset;

        if (adaptiveFocusWeight > 0f)
        {
            targetX =
                Mathf.Lerp(
                    targetX,
                    boss.position.x,
                    adaptiveFocusWeight
                );
        }

        float cameraOffsetX =
            targetCamera.transform.position.x -
            transform.position.x;

        float lowerX = minX;
        float upperX = maxX;

        if (backgroundRenderer != null)
        {
            Bounds background = backgroundRenderer.bounds;
            float halfViewWidth = cameraWidth * 0.5f;

            lowerX = Mathf.Max(
                lowerX,
                background.min.x + halfViewWidth +
                    backgroundEdgePadding - cameraOffsetX
            );
            upperX = Mathf.Min(
                upperX,
                background.max.x - halfViewWidth -
                    backgroundEdgePadding - cameraOffsetX
            );
        }

        // The viewport can be wider than the background at unusual
        // aspect ratios. Keep the camera centered in that case.
        if (lowerX > upperX)
        {
            lowerX = upperX =
                backgroundRenderer != null
                    ? backgroundRenderer.bounds.center.x - cameraOffsetX
                    : (minX + maxX) * 0.5f;
        }

        targetX = Mathf.Clamp(targetX, lowerX, upperX);

        float currentX = Mathf.Clamp(
            transform.position.x,
            lowerX,
            upperX
        );

        float difference =
            targetX -
            currentX;

        float currentDeadZone =
            adaptiveFocusWeight > 0.01f
                ? 0f
                : deadZone;

        if (Mathf.Abs(difference) <
            currentDeadZone)
        {
            if (!Mathf.Approximately(
                    transform.position.x,
                    currentX))
            {
                transform.position = new Vector3(
                    currentX, fixedY, fixedZ
                );
                velocityX = 0f;
            }
            return;
        }

        float currentSmoothTime =
            Mathf.Lerp(
                followSmoothTime,
                0.10f,
                adaptiveFocusWeight
            );

        float newX =
            Mathf.SmoothDamp(
                currentX,
                targetX,
                ref velocityX,
                currentSmoothTime,
                Mathf.Infinity,
                Time.unscaledDeltaTime
            );

        newX = Mathf.Clamp(newX, lowerX, upperX);

        transform.position =
            new Vector3(
                newX,
                fixedY,
                fixedZ
            );
    }
}
