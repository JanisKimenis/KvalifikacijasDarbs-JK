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

    // ---- Shooting ----
    public float ShotsPerSecond => stats.AttackSpeed / 4f;

    // ---- Damage reduction in % (diminishing returns, never reaches 100) ----
    public float PhysicalReductionPct => ReductionPct(stats.PhysicalResistance);
    public float FireReductionPct => ReductionPct(stats.FireResistance);
    public float MagicReductionPct => ReductionPct(stats.MagicResistance);
    public float WaterReductionPct => ReductionPct(stats.WaterResistance);
    public float ElectricityReductionPct => ReductionPct(stats.ElectricityResistance);
    public float ErosionReductionPct => ReductionPct(stats.ErosionResistance);

    // ---- Piercing: shooter side ----
    public float PierceGripAngle => stats.PierceGripAngle; // flat degrees of the allowed angle that speed can't take away
    public float GetPenetration(float speedScale = 1f) => stats.PierceDepth * Mathf.Max(0f, speedScale); // pieces

    // ---- Piercing: target side ----
    public float PierceGripResistanceAngle => stats.PierceGripResistanceAngle; // angle this object lets projectiles bite in up to, before they ricochet
    public float PierceResistancePieces =>
        Mathf.Max(0.05f, stats.PierceResistance / 100f) * (stats.Scale > 0f ? stats.Scale : 1f) * PiecesPerUnit;

    // ---- Pure formulas ----
    public static float ReductionPct(float resistance)
    {
        resistance = Mathf.Max(0f, resistance);
        return resistance / (100f + resistance) * 100f;
    }

    // Largest impact angle that does NOT ricochet.
    // total = target's gripResistanceAngle. The first `gripAngle` degrees (shooter's flat grip) ignore speed; the rest scales with speedScale (0-1).
    // Small total -> no speed penalty at all. Big total -> full angle at full speed, only `gripAngle` at ~0 speed.
    public static float AllowedAngle(float gripResistanceAngle, float gripAngle, float speedScale)
    {
        float total = Mathf.Max(0f, gripResistanceAngle);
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