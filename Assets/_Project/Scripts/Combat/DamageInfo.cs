using UnityEngine;

public struct DamageInfo
{
    public int Damage;
    public Vector2 HitDirection;
    public float KnockbackForce;
    public GameObject Attacker;
    public string AttackId;
    public bool Parryable;
    public bool CausesBossStun;
    public bool CausesKnockdown;

    public float KnockdownX;
    public float KnockdownY;
    public float KnockdownDuration;
    public float CameraShakeDuration;
    public float CameraShakeStrength;
    public CameraShakeType ShakeType;
    public float HitStopDuration;
    public bool SuppressHitVfx;
    public bool SuppressHitSfx;
    // Presentation-only contact from the resolving hitbox. Damage logic ignores it.
    public Vector2 ContactPoint;
    public bool HasContactPoint;
    public DamageInfo(
        int damage,
        Vector2 hitDirection,
        float knockbackForce,
        GameObject attacker,
        string attackId,
        bool parryable,
        bool causesBossStun = false,
        bool causesKnockdown = false,
        float knockdownX = 0f,
        float knockdownY = 0f,
        float knockdownDuration = 0f,
        float cameraShakeDuration = 0f,
        float cameraShakeStrength = 0f,
        float hitStopDuration = 0f,
        bool suppressHitVfx = false,
        bool suppressHitSfx = false)
    {
        Damage = damage;
        HitDirection = hitDirection;
        KnockbackForce = knockbackForce;
        Attacker = attacker;
        AttackId = attackId;
        Parryable = parryable;

        CausesBossStun = causesBossStun;
        CausesKnockdown = causesKnockdown;

        KnockdownX = knockdownX;
        KnockdownY = knockdownY;
        KnockdownDuration = knockdownDuration;

        CameraShakeDuration = cameraShakeDuration;
        CameraShakeStrength = cameraShakeStrength;
        ShakeType = CameraShakeType.Omni;
        HitStopDuration = hitStopDuration;

        SuppressHitVfx = suppressHitVfx;
        SuppressHitSfx = suppressHitSfx;
        ContactPoint = Vector2.zero;
        HasContactPoint = false;
    }
}
