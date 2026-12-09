using System.Collections;
using UnityEngine;

public enum CombatVoiceType { Basic, Heavy, Charge, Enhanced, Counter, Hit }

[System.Serializable]
public class CombatVoiceCue
{
    public AudioClip[] clips;
    [Range(0f, 1f)] public float probability = 0.65f;
    [Range(0f, 1f)] public float volume = 0.8f;
}

public static class CombatVoicePlayback
{
    public static void Play(AudioSource source, CombatVoiceCue cue,
        ref AudioClip lastClip)
    {
        if (source == null || cue == null || cue.clips == null ||
            cue.clips.Length == 0 || AdaptivePresentationController.IsSpeechActive ||
            Random.value > cue.probability)
            return;

        int available = 0;
        for (int i = 0; i < cue.clips.Length; i++)
            if (cue.clips[i] != null && cue.clips[i] != lastClip)
                available++;
        bool excludeLast = available > 0;
        if (available == 0)
        {
            for (int i = 0; i < cue.clips.Length; i++)
                if (cue.clips[i] != null) available++;
        }
        if (available == 0) return;
        int choice = Random.Range(0, available);
        for (int i = 0; i < cue.clips.Length; i++)
        {
            AudioClip clip = cue.clips[i];
            if (clip == null || (excludeLast && clip == lastClip)) continue;
            if (choice-- != 0) continue;
            source.PlayOneShot(clip, cue.volume);
            lastClip = clip;
            return;
        }
    }
}

public class BossSFX : MonoBehaviour
{
    public static BossSFX Instance
    {
        get;
        private set;
    }

    [SerializeField]
    private AudioSource audioSource;

    private Coroutine duckRoutine;
    private float defaultVolume;
    [Header("Voice Source")]
    [SerializeField] private AudioSource voiceSource;
    [Header("Combat Voice")]
    [SerializeField] private CombatVoiceCue basicVoice = new CombatVoiceCue();
    [SerializeField] private CombatVoiceCue heavyVoice = new CombatVoiceCue();
    [SerializeField] private CombatVoiceCue chargeVoice = new CombatVoiceCue();
    [SerializeField] private CombatVoiceCue enhancedVoice = new CombatVoiceCue();
    [SerializeField] private CombatVoiceCue counterVoice = new CombatVoiceCue();
    [SerializeField] private CombatVoiceCue hitVoice = new CombatVoiceCue();
    private AudioClip lastVoice;

    [Header("Weapon Impact")]
    [SerializeField] private AudioClip basicSlashWeapon;
    [SerializeField] private AudioClip heavySlashWeapon;
    [SerializeField] private AudioClip chargeSlashCut;
    [SerializeField] private AudioClip counterThrustWeapon;
    [SerializeField] private AudioClip jumpSlamWeapon;

    private void Awake()
    {
        Instance = this;

        if (audioSource != null)
        {
            defaultVolume =
                audioSource.volume;
        }
        if (voiceSource == null)
        {
            voiceSource = gameObject.AddComponent<AudioSource>();
            voiceSource.playOnAwake = false;
            if (audioSource != null)
                voiceSource.outputAudioMixerGroup = audioSource.outputAudioMixerGroup;
        }
    }

    private void Update()
    {
        if (AdaptivePresentationController.IsSpeechActive &&
            voiceSource != null && voiceSource.isPlaying)
            voiceSource.Stop();
    }

    public void PlayVoice(CombatVoiceType type)
    {
        CombatVoiceCue cue = type switch {
            CombatVoiceType.Basic => basicVoice,
            CombatVoiceType.Heavy => heavyVoice,
            CombatVoiceType.Charge => chargeVoice,
            CombatVoiceType.Enhanced => enhancedVoice,
            CombatVoiceType.Counter => counterVoice,
            _ => hitVoice
        };
        CombatVoicePlayback.Play(voiceSource, cue, ref lastVoice);
    }

    public void PlayBasicSlashWeapon() => Play(basicSlashWeapon);
    public void PlayHeavySlashWeapon() => Play(heavySlashWeapon != null ? heavySlashWeapon : heavyHit);
    public void PlayChargeCut() => Play(chargeSlashCut);
    public void PlayCounterThrust() => Play(counterThrustWeapon != null ? counterThrustWeapon : counter);
    public void PlayJumpSlamWeapon() => Play(jumpSlamWeapon);

    [Header("Boss")]
    [SerializeField]
    private AudioClip start;

    [SerializeField]
    private AudioClip charge;

    [SerializeField]
    private AudioClip heavyHit;

    [SerializeField]
    private AudioClip counter;

    public void PlayStart()
    {
        Play(start);
    }

    public void PlayCharge()
    {
        Play(charge);
    }

    public void PlayHeavyHit()
    {
        Play(heavyHit);
    }

    public void PlayCounter()
    {
        Play(counter);
    }

    private void Play(
        AudioClip clip)
    {
        if (audioSource == null ||
            clip == null)
        {
            return;
        }

        audioSource.PlayOneShot(
            clip
        );
    }
    public void Duck(
        float duckVolume,
        float duration)
    {
        if (audioSource == null)
            return;

        if (duckRoutine != null)
        {
            StopCoroutine(
                duckRoutine
            );
        }

        duckRoutine =
            StartCoroutine(
                DuckRoutine(
                    duckVolume,
                    duration
                )
            );
    }

    private IEnumerator DuckRoutine(
        float duckVolume,
        float duration)
    {
        audioSource.volume =
            defaultVolume * duckVolume;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed +=
                Time.unscaledDeltaTime;

            yield return null;
        }

        audioSource.volume =
            defaultVolume;

        duckRoutine = null;
    }
}
