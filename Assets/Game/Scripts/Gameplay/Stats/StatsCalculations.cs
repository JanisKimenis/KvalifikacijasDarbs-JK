using UnityEngine;

public class StatsCalculations : MonoBehaviour
{
    [SerializeField] private Stats stats;

    public Stats Stats => stats;
    private float attackSpeed => stats.AttackSpeed;
    private int physicalResistance => stats.PhysicalResistance;
    private int fireResistance => stats.FireResistance;
    private int magicResistance => stats.MagicResistance;
    private int waterResistance => stats.WaterResistance;
    private int electricityResistance => stats.ElectricityResistance;
    private int erosionResistance => stats.ErosionResistance;


    public float GetAttackSpeedInShotsPerSecond()
    {
        return attackSpeed / 4f; // Convert to shots per second
    }

    public float GetReductionPct(float resistance)
    {
        return (resistance / (100f + resistance)) * 100f;
    }
    // 0 = fully stopped, approaches 1 (never reaches it) as penetration far exceeds resistance
    public static float PenetrationPct(float penetration, float resistance)
    {
        if (penetration <= 0f || penetration <= resistance)
            return 0f;

        return (penetration - resistance) / penetration;
    }

// the leftover force that goes through, in the same units as penetration
    public static float PassThroughForce(float penetration, float resistance)
    {
        return Mathf.Max(0f, penetration - resistance);
    }

    public float attackSpeedPerSecond => GetAttackSpeedInShotsPerSecond();
    public float fireResistancePct => GetReductionPct(fireResistance);
    public float magicResistancePct => GetReductionPct(magicResistance);
    public float waterResistancePct => GetReductionPct(waterResistance);
    public float electricityResistancePct => GetReductionPct(electricityResistance);
    public float erosionResistancePct => GetReductionPct(erosionResistance);

    private void Awake()
    {
        if (stats == null)
        {
            stats = GetComponent<Stats>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
