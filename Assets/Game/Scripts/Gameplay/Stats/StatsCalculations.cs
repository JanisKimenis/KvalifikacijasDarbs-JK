using UnityEngine;

// Holds every derived ("under") stat, ready to plug straight into other code.
// Put it on any object that has a Stats component (tanks, bots, anything that shoots or gets shot).
public class StatsCalculations : MonoBehaviour
{
    public const int PiecesPerUnit = 16;            // pierce depth is measured in 1/16 Unity units
    private const float PierceAngleLossDegrees = 30f; // withstand angle removed at 100% pierce resistance

    [SerializeField] private Stats stats;
    public Stats Stats => stats;

    private void Awake()
    {
        if (stats == null)
            stats = GetComponent<Stats>();
    }

    //Shooting stuff
    public float ShotsPerSecond => stats.AttackSpeed / 4f;

    //resistance stuff
    public float PhysicalReductionPct => ReductionPct(stats.PhysicalResistance);
    public float FireReductionPct => ReductionPct(stats.FireResistance);
    public float MagicReductionPct => ReductionPct(stats.MagicResistance);
    public float WaterReductionPct => ReductionPct(stats.WaterResistance);
    public float ElectricityReductionPct => ReductionPct(stats.ElectricityResistance);
    public float ErosionReductionPct => ReductionPct(stats.ErosionResistance);

    //piercing things
    public float PierceAngleLimit => Mathf.Clamp(stats.PierceAngle, 1f, 89f);
    public float GetPenetration(float speedScale = 1f) => stats.PierceDepth * Mathf.Max(0f, speedScale); // pieces

    public float PierceAngleLoss => Mathf.Clamp01(stats.PierceResistance / 100f) * PierceAngleLossDegrees;
    public float PierceResistancePieces =>
        Mathf.Max(0.05f, stats.PierceResistance / 100f) * (stats.Scale > 0f ? stats.Scale : 1f) * PiecesPerUnit;

    //formulas
    public static float ReductionPct(float resistance)
    {
        resistance = Mathf.Max(0f, resistance);
        return resistance / (100f + resistance) * 100f;
    }

        public static float PenetrationPct(float penetration, float resistance) =>
        penetration > 0f && penetration > resistance ? (penetration - resistance) / penetration : 0f;

    public static float PassThroughForce(float penetration, float resistance) =>
        Mathf.Max(0f, penetration - resistance);
}