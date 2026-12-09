using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerDamageReceiver : DamageReceiver
{
    [Header("Hit Settings")]
    [SerializeField] private float hitStunDuration = 0.4f;
    [SerializeField] private float invincibilityDuration = 0.7f;
    [SerializeField] private HitFlash hitFlash;
    [Header("Hit VFX")]
    [SerializeField] private HitVFXSpawner hitVfxSpawner;
    [Header("Adaptive Hit Stop")]
    [SerializeField]
    private float adaptiveBossHitStopDuration = 0.20f;
    private bool isInvincible;
    private bool isStunned;

    public bool IsInvincible => isInvincible;
    public bool IsStunned => isStunned;
    public event Action<DamageInfo> OnDamageApplied;

    private bool isKnockedDown;
    private bool isGettingUp;
    [Header("Death Presentation")]
    [SerializeField]
    private SpriteRenderer deathSpriteRenderer;
    private PlayerMovement playerMovement;

    private Coroutine knockdownRoutine;

    public bool IsKnockedDown =>
        isKnockedDown;

    public bool IsGettingUp =>
        isGettingUp;
    private PlayerCombat playerCombat;

    private Rigidbody2D rb;
    private PlayerDash playerDash;
    private PlayerHeal playerHeal;
    public bool IsDead => health != null && health.IsDead;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCombat = GetComponent<PlayerCombat>();
        playerDash = GetComponent<PlayerDash>();
        playerHeal = GetComponent<PlayerHeal>();
        if (hitFlash == null)
            hitFlash = GetComponentInChildren<HitFlash>();
        playerMovement =GetComponent<PlayerMovement>();
        if (hitVfxSpawner == null)
        {
            hitVfxSpawner = GetComponent<HitVFXSpawner>();
        }
        if (deathSpriteRenderer == null)
        {
            deathSpriteRenderer =
                GetComponentInChildren<
                    SpriteRenderer>();
        }
    }
    private void ApplyKnockback(DamageInfo damageInfo)
    {
        float directionX = Mathf.Sign(damageInfo.HitDirection.x);

        Vector2 knockbackDirection =
            new Vector2(directionX, 0.35f).normalized;

        rb.linearVelocity =
            knockbackDirection * damageInfo.KnockbackForce;
    }
    private void ApplyKnockdown(
        DamageInfo damageInfo)
    {
        float directionX =
            Mathf.Sign(
                damageInfo.HitDirection.x
            );

        if (directionX == 0f)
            directionX = 1f;


        rb.linearVelocity =
            new Vector2(
                directionX *
                    damageInfo.KnockdownX,
                damageInfo.KnockdownY
            );
    }
    public override void TakeDamage(
        DamageInfo damageInfo)
    {
        if (health == null || health.IsDead)
            return;

        if (isInvincible)
            return;


        // 실제 공격 판정이 닿았지만
        // Perfect Dodge 성공 시 피격 아님
        if (playerDash != null &&
            playerDash.TryPerfectDodge())
        {
            return;
        }


        playerHeal?.ForceCancelHeal();
        playerCombat?.ForceCancelAttack();
        playerDash?.ForceCancelDash();


        int healthBeforeHit = health.CurrentHealth;
        base.TakeDamage(
            damageInfo
        );
        bool damageApplied = health.CurrentHealth < healthBeforeHit;
        if (damageApplied)
        {
            OnDamageApplied?.Invoke(damageInfo);
            GetComponent<PlayerSFX>()?.PlayVoice(CombatVoiceType.Hit);
        }


        BossController attackingBoss =
            damageInfo.Attacker != null
                ? damageInfo.Attacker
                    .GetComponentInParent<
                        BossController>()
                : null;


        // =====================================
        // Adaptive Attack Success
        // =====================================

        if (attackingBoss != null &&
            attackingBoss.CurrentAttackIsAdaptive)
        {
            HitStopManager.Instance?
                .Play(
                    adaptiveBossHitStopDuration
                );

            attackingBoss
                .NotifyAdaptiveAttackHit();
        }


        CombatLogger.Instance?
            .RecordPlayerHit();


        if (damageApplied && damageInfo.CameraShakeStrength > 0f)
        {
            CameraShake.Instance?
                .Shake(
                    damageInfo.CameraShakeDuration,
                    damageInfo.CameraShakeStrength,
                    damageInfo.ShakeType,
                    damageInfo.HitDirection
                );
        }


        hitFlash?.Flash();

        bool isChargeSlash = attackingBoss != null &&
            attackingBoss.GetComponent<BossAction>()?.IsChargeSlashDamage(damageInfo) == true;
        if (damageApplied && !isChargeSlash && !damageInfo.SuppressHitVfx)
            hitVfxSpawner?.Play(damageInfo.HitDirection);


        if (health.IsDead)
        {
            HandleDeath();
            return;
        }


        if (damageInfo.CausesKnockdown)
        {
            ApplyKnockdown(
                damageInfo
            );

            if (knockdownRoutine != null)
            {
                StopCoroutine(
                    knockdownRoutine
                );
            }

            knockdownRoutine =
                StartCoroutine(
                    KnockdownRoutine(
                        damageInfo.KnockdownDuration
                    )
                );

            return;
        }


        ApplyKnockback(
            damageInfo
        );

        StartCoroutine(
            HitRoutine()
        );
    }

    public void ForceDefeatByWorldBinding()
    {
        if (health == null || health.IsDead)
            return;

        // Use the usual death presentation, bypassing dodge and temporary
        // invincibility only for the Act1 binding defeat.
        health.TakeDamage(new DamageInfo(
            Mathf.Max(1, health.CurrentHealth),
            Vector2.zero,
            0f,
            null,
            "WorldBinding",
            false
        ));

        if (health.IsDead)
            HandleDeath();
    }
    public void OnGetUpEnd()
    {
        if (!isGettingUp)
            return;

        isGettingUp = false;
        isKnockedDown = false;

        isStunned = false;
        isInvincible = false;

        Debug.Log(
            "[Player Knockdown] GetUp End"
        );
    }
    private IEnumerator HitRoutine()
    {
        isStunned = true;
        isInvincible = true;

        yield return new WaitForSeconds(hitStunDuration);

        isStunned = false;

        float remainingInvincibility =
            Mathf.Max(0f, invincibilityDuration - hitStunDuration);

        yield return new WaitForSeconds(remainingInvincibility);

        isInvincible = false;
    }
    private IEnumerator KnockdownRoutine(
        float duration)
    {
        isStunned = true;
        isInvincible = true;

        isKnockedDown = true;
        isGettingUp = false;


        // 최소 Knockdown 시간
        yield return new WaitForSeconds(
            duration
        );


        // 아직 공중이면 착지할 때까지 기다림
        if (playerMovement != null)
        {
            while (!playerMovement.IsGroundedState)
            {
                yield return null;
            }
        }


        // 일어나는 동안 미끄러지지 않도록
        rb.linearVelocity =
            new Vector2(
                0f,
                rb.linearVelocity.y
            );


        isKnockedDown = false;
        isGettingUp = true;

        knockdownRoutine = null;

        // 여기서는 Stunned를 풀지 않음.
        // GetUp 애니메이션이 끝나야 조작 가능.
    }
    private void HandleDeath()
    {
        playerCombat?
            .ForceCancelAttack();

        playerDash?
            .ForceCancelDash();

        playerHeal?
            .ForceCancelHeal();

        isStunned = false;
        isInvincible = true;

        if (rb != null)
        {
            rb.linearVelocity =
                Vector2.zero;
        }

        playerMovement?.SetInputLocked(true);
        GetComponent<PlayerInput>()?.DeactivateInput();

        GameProgression.Instance?
            .RegisterDefeat();

        CombatLogger.Instance?
            .SaveBattleLog(
                "PlayerLose"
            );

        Debug.Log(
            "[Player] Death Animation Start"
        );
    }
    public void OnDeathAnimationEnd()
    {
        Debug.Log(
            "[Player] Death Animation End"
        );

        if (PlayerDeathPresentationController
            .Instance != null)
        {
            PlayerDeathPresentationController
                .Instance
                .Play(
                    deathSpriteRenderer
                );

            return;
        }

        GameFlowController.Instance?
            .HandlePlayerDefeat();
    }

}
