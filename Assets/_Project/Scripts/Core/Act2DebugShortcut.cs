#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public sealed class Act2DebugShortcut : MonoBehaviour
{
    private const string BattleSceneName = "BossBattle";
    private static Act2DebugShortcut instance;
    private static bool pendingSetup;

    private bool transitionStarted;
    private int lastTriggerFrame = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Install()
    {
        if (instance != null)
            return;

        pendingSetup = false;
        new GameObject(nameof(Act2DebugShortcut)).AddComponent<Act2DebugShortcut>();
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null ||
            transitionStarted ||
            lastTriggerFrame == Time.frameCount ||
            (!keyboard.digit0Key.wasPressedThisFrame &&
             !keyboard.numpad0Key.wasPressedThisFrame))
        {
            return;
        }

        transitionStarted = true;
        lastTriggerFrame = Time.frameCount;

        try
        {
            GameFlowController flow = GameFlowController.Instance;
            if (flow != null)
                flow.CancelPendingTransitionForDebug();

            HitStopManager hitStop = HitStopManager.Instance;
            if (hitStop != null)
                hitStop.RestoreNormalSpeedAfterCurrentStop();
            Time.timeScale = 1f;

            GameProgression progression = GameProgression.Instance;
            if (progression != null)
                progression.PrepareAct2DebugBattle();
            else
                pendingSetup = true;

            SceneManager.LoadScene(BattleSceneName, LoadSceneMode.Single);
        }
        catch (Exception exception)
        {
            pendingSetup = false;
            Debug.LogException(exception);
        }
        finally
        {
            Time.timeScale = 1f;
            transitionStarted = false;
        }
    }

    public static bool ConsumePendingSetup()
    {
        if (!pendingSetup)
            return false;

        pendingSetup = false;
        return true;
    }
}
#endif
