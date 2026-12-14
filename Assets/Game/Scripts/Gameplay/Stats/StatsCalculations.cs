using UnityEngine;

// Holds every derived ("under") stat, ready to plug straight into other code.
// Put it on any object that has a Stats component (tanks, bots, anything that shoots or gets shot).
public class StatsCalculations : MonoBehaviour
{
    public const int PiecesPerUnit = 16;            // pierce depth is measured in 1/16 Unity units

    [SerializeField] private Stats stats;
    public Stats Stats => stats;

    private void Awake()
    {
        if (stats == null)
            stats = GetComponent<Stats>();
    }

    // ---- Mass & movement (set Mass to 1 for a baseline bot) ----
    private const float MassSpeedPenalty = 0.15f; // speed lost per point of mass above 1
    private const float MinMassSpeedMult = 0.5f;  // heavy bots never drop below 50% speed

    private float SafeScale => stats.Scale > 0f ? stats.Scale : 1f;

    // Mass grows with scale (2D: area ~ scale^2). An unset (0) Mass counts as the baseline 1, like Scale.
    public float EffectiveMass => Mathf.Max(0.01f, stats.Mass > 0f ? stats.Mass : 1f) * SafeScale * SafeScale;

    // % of knockback ignored: mass 1 = 0%, mass 2 = 50%, mass 3 = 67%... never reaches 100 (apply with ApplyPct(knockback, -pct))
    public float KnockbackResistancePct => ReductionPct(Mathf.Max(0f, EffectiveMass - 1f) * 100f);

    // Gentle slowdown: mass 1 = x1.0, mass 2 = x0.87, mass 5 = x0.63, floor x0.5. Lighter bots get no bonus.
    public float MassSpeedMult => Mathf.Max(MinMassSpeedMult, 1f / (1f + MassSpeedPenalty * Mathf.Max(0f, EffectiveMass - 1f)));
    public float EffectiveMovementSpeed => stats.MovementSpeed * MassSpeedMult;

    // Hull (base) rotation: mass only takes half of the movement penalty, so heavy bots still turn fine. Turret is not affected.
    private const float RotationPenaltyShare = 0.5f;
    public float BaseRotationSpeedMult => 1f - (1f - MassSpeedMult) * RotationPenaltyShare;
    public float EffectiveBaseRotationSpeed => stats.HasBaseRotation ? stats.BaseRotationSpeed * BaseRotationSpeedMult : 0f;

    // Turret / aiming rotation (degrees per second). Not slowed by mass. 0 if the bot has no turret rotation.
    public float EffectiveTurretRotationSpeed => stats.HasTurretRotation ? stats.TurretRotationSpeed : 0f;

    // Recoil from firing: heavier bots get pushed less (same % as knockback resistance).
    public float EffectiveSelfKnockback => ApplyPct(stats.SelfKnockback, -KnockbackResistancePct);

    // Camera zoom grows with scale: scale 1 = x1.0, scale 2 = x1.5, scale 3 = x2.0 (smaller bots floor at x0.5).
    private const float CameraZoomPerScale = 0.5f;
    private const float MinCameraZoomMult = 0.5f;
    public float CameraZoomScaleMult => Mathf.Max(MinCameraZoomMult, 1f + CameraZoomPerScale * (SafeScale - 1f));
    public float EffectiveCameraZoom => stats.CameraZoom * CameraZoomScaleMult;

    // ---- Shooting ----
    public float ShotsPerSecond => stats.AttackSpeed / 4f;

    // ---- Damage reduction in % (diminishing returns, never reaches 100 unless immune) ----
    public float PhysicalReductionPct => stats.HasPhysicalImmunity ? 100f : ReductionPct(stats.PhysicalResistance);
    public float FireReductionPct => stats.HasFireImmunity ? 100f : ReductionPct(stats.FireResistance);
    public float MagicReductionPct => stats.HasMagicImmunity ? 100f : ReductionPct(stats.MagicResistance);
    public float WaterReductionPct => stats.HasWaterImmunity ? 100f : ReductionPct(stats.WaterResistance);
    public float ElectricityReductionPct => stats.HasElectricityImmunity ? 100f : ReductionPct(stats.ElectricityResistance);
    public float ErosionReductionPct => stats.HasErosionImmunity ? 100f : ReductionPct(stats.ErosionResistance);

    // ---- Piercing: shooter side ----
    public float PierceGripAngle => stats.PierceGripAngle; // flat degrees of the allowed angle that speed can't take away
    public float GetPenetration(float speedScale = 1f) => stats.PierceDepth * Mathf.Max(0f, speedScale); // pieces

    // ---- Piercing: target side ----
    public float PierceGripResistanceAngle => stats.PierceGripResistanceAngle; // degrees from grazing (90) that ricochet: resist 5 -> shots up to 85 deg bite in, only the last 5 deg ricochet
    public float PierceResistancePieces =>
        Mathf.Max(0.05f, stats.PierceResistance / 100f) * SafeScale * PiecesPerUnit;

    // ---- Damage bonus in % from amplifiers (25 = +25%) ----
    public float PhysicalAmplifierPct => Mathf.Max(-100f, stats.PhysicalAmplifier);
    public float FireAmplifierPct => Mathf.Max(-100f, stats.FireAmplifier);
    public float MagicAmplifierPct => Mathf.Max(-100f, stats.MagicalAmplifier);
    public float WaterAmplifierPct => Mathf.Max(-100f, stats.WaterAmplifier);
    public float ElectricityAmplifierPct => Mathf.Max(-100f, stats.ElectricityAmplifier);
    public float ErosionAmplifierPct => Mathf.Max(-100f, stats.ErosionAmplifier);
    public float TrueAmplifierPct => Mathf.Max(-100f, stats.TrueDamageAmplifier);

    // ---- Critical (stored as percents) ----
    public float CritChance => Mathf.Clamp01(stats.CriticalDamageChance / 100f);          // 0-1
    public float CritMultiplier => Mathf.Max(1f, stats.CriticalDamageMultiplier / 100f);   // 150 -> x1.5

    // ---- Shooting ----
    public float SecondsBetweenShots => ShotsPerSecond > 0f ? 1f / ShotsPerSecond : float.PositiveInfinity;

    // ---- Pure formulas ----
    public static float ReductionPct(float resistance)
    {
        resistance = Mathf.Max(0f, resistance);
        return resistance / (100f + resistance) * 100f;
    }

    // Applies a percent change to a value: ApplyPct(100, 25) = 125, ApplyPct(100, -40) = 60. Never below 0.
    // Damage dealt:  ApplyPct(dmg, shooterCalc.FireAmplifierPct)
    // Damage taken:  ApplyPct(dmg, -targetCalc.FireReductionPct)
    public static float ApplyPct(float value, float pct) => Mathf.Max(0f, value * (1f + pct / 100f));

    // Largest impact angle that does NOT ricochet.
    // total = 90 - target's gripResistanceAngle (resist 5 -> 85 allowed). The first `gripAngle` degrees (shooter's flat grip) ignore speed;
    // the rest scales with speedScale (0-1). Small total -> no speed penalty at all. Big total -> full angle at full speed, only `gripAngle` at ~0 speed.
    public static float AllowedAngle(float gripResistanceAngle, float gripAngle, float speedScale)
    {
        float total = Mathf.Clamp(90f - gripResistanceAngle, 0f, 90f);
        float safe = Mathf.Min(total, gripAngle);
        return safe + (total - safe) * Mathf.Clamp01(speedScale);
    }

    // 0 = stopped, approaches 1 as penetration far exceeds resistance
    public static float PenetrationPct(float penetration, float resistance) =>
        penetration > 0f && penetration > resistance ? (penetration - resistance) / penetration : 0f;

    // leftover force that goes through, same units as penetration
    public static float PassThroughForce(float penetration, float resistance) =>
        Mathf.Max(0f, penetration - resistance);
}