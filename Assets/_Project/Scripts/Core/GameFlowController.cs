using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameFlowController : MonoBehaviour
{
    public static GameFlowController Instance
    {
        get;
        private set;
    }

    [Header("Scene Names")]
    [SerializeField]
    private string battleSceneName =
        "BossBattle";

    [SerializeField]
    private string afterlifeSceneName =
        "AfterLife";

    [Header("Transition Delay")]
    [SerializeField]
    private float playerDeathDelay =
        1.5f;

    [SerializeField]
    private float bossDeathDelay =
        2.0f;

    private bool transitionStarted;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    public void CancelPendingTransitionForDebug()
    {
        StopAllCoroutines();
        transitionStarted = false;
    }
#endif

    private void Awake()
    {
        if (Instance != null &&
            Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(
            gameObject
        );
    }

    // =====================================
    // Player Defeat
    // =====================================

    public void HandlePlayerDefeat()
    {
        if (transitionStarted)
            return;

        StartCoroutine(
            PlayerDefeatRoutine()
        );
    }

    private IEnumerator
        PlayerDefeatRoutine()
    {
        transitionStarted = true;

        Debug.Log(
            "[Game Flow] Player Defeat"
        );

        // Fallback when the death presentation component is absent.
        yield return new WaitForSecondsRealtime(
            playerDeathDelay
        );

        Debug.LogWarning("[Game Flow] Death presentation is missing. Press E to retry.");
        while (Keyboard.current == null ||
               !Keyboard.current.eKey.wasPressedThisFrame)
            yield return null;

        Time.timeScale = 1f;
        LoadAfterlife();
    }
    public void CompletePlayerDeathPresentation()
    {
        if (transitionStarted)
            return;

        transitionStarted = true;

        Debug.Log(
            "[Game Flow] " +
            "Death Presentation Complete"
        );

        LoadAfterlife();
    }
    // =====================================
    // Boss Defeat
    // =====================================

    public void HandleBossDefeat()
    {
        if (transitionStarted)
            return;

        StartCoroutine(
            BossDefeatRoutine()
        );
    }

    private IEnumerator
        BossDefeatRoutine()
    {
        transitionStarted = true;

        Debug.Log(
            "[Game Flow] Boss Defeat"
        );

        yield return new WaitForSeconds(
            bossDeathDelay
        );

        LoadAfterlife();
    }

    // =====================================
    // Scene Transition
    // =====================================

    private void LoadAfterlife()
    {
        Debug.Log(
            "[Game Flow] Load Afterlife"
        );

        SceneManager.LoadScene(
            afterlifeSceneName
        );

        transitionStarted = false;
    }

    public void ReturnToBattle()
    {
        if (transitionStarted)
            return;

        StartCoroutine(
            ReturnToBattleRoutine()
        );
    }

    private IEnumerator
        ReturnToBattleRoutine()
    {
        transitionStarted = true;

        Debug.Log(
            "[Game Flow] Return To Battle"
        );

        yield return null;

        SceneManager.LoadScene(
            battleSceneName
        );

        transitionStarted = false;
    }
    public void CompleteAct1ClearPresentation()
    {
        if (transitionStarted)
            return;

        transitionStarted = true;

        Debug.Log(
            "[Game Flow] " +
            "Act1 Clear → Main Screen"
        );

        // 실제로는 정상 귀환에 실패하여
        // AfterLife로 이동한다.
        LoadAfterlife();
    }
}
