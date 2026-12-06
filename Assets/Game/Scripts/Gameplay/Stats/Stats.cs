using UnityEngine;

public class Stats : MonoBehaviour
{
    //Health stuff
    [Header("Health Stats")]
    [SerializeField] private int maxHitpoints;
    [SerializeField] private int matchMaxHitpoints;
    [SerializeField] private int currentHitpoints;
    [SerializeField] private int hitPointRegenerationRate;

    //Immunity stuff
    [Header("Immunities")]
    [SerializeField] private bool hasPhysicalImmunity;
    [SerializeField] private bool hasFireImmunity;
    [SerializeField] private bool hasMagicImmunity;
    [SerializeField] private bool hasWaterImmunity;
    [SerializeField] private bool hasElectricityImmunity;
    [SerializeField] private bool hasErosionImmunity;


    //Resistance stuff
    [Header("Resistance Stats")]
    [SerializeField] private int physicalResistance;
    [SerializeField] private int fireResistance;
    [SerializeField] private int magicResistance;
    [SerializeField] private int waterResistance;
    [SerializeField] private int electricityResistance;
    [SerializeField] private int erosionResistance;
    [SerializeField] private int pierceResistance; //procentual meant for piercing projectiles, to ressist pierce depth.
    [SerializeField] private int totalKnockbackResistance;

    //Critical Damage stuff
    [Header("Critical Damage")]
    [SerializeField] private int criticalDamageMultiplier;
    [SerializeField] private int criticalDamageChance;

    //Damage stuff
    [Header("Damage Stats")]
    [SerializeField] private int physicalDamage;
    [SerializeField] private int fireDamage;
    [SerializeField] private int magicDamage;
    [SerializeField] private int waterDamage;
    [SerializeField] private int electricityDamage;
    [SerializeField] private int erosionDamage;
    [SerializeField] private int trueDamage;

    //Damage Amplifier stuff
    [Header("Damage Amplifiers")]
    [SerializeField] private int physicalAmplifier;
    [SerializeField] private int magicalAmplifier;
    [SerializeField] private int fireAmplifier;
    [SerializeField] private int waterAmplifier;
    [SerializeField] private int electricityAmplifier;
    [SerializeField] private int erosionAmplifier;
    [SerializeField] private int trueDamageAmplifier;

    //Shooting stuff
    [Header("Shooting Stats")]
    [SerializeField] private int attackSpeed;
    [SerializeField] private int reloadSpeed;
    [SerializeField] private int randomInaccuracy; //degrees

    //Projectile stuff
    [Header("Projectile Stats")]
    [SerializeField] private int projectileSpeed;
    [SerializeField] private int maxProjectileSize;
    [SerializeField] private int currentProjectileSize;
    [SerializeField] private int projectileCount;
    [SerializeField] private int timeBetweenProjectiles;
    [SerializeField] private int pierceDepth; //Unity measurement units x 16 or smth (and to get true pierce depth in unity, divide by 16)
    [SerializeField] private int pierceAngle; //degrees that the projectile will pierce in to a surface.

    //Movement stuff
    [Header("Movement Stats")]
    [SerializeField] private int movementSpeed;
    [SerializeField] private int selfKnockback;
    


    //Mana stuff
    [Header("Mana Stats")]
    [SerializeField] private int maxMana;
    [SerializeField] private int matchMaxMana;
    [SerializeField] private int currentMana;
    [SerializeField] private int manaRegenerationRate;

    //Camera stuff
    [Header("Camera Stats")]
    [SerializeField] private int cameraZoom;

    //summons/creation stuff
    [Header("Summon Stats")]
    [SerializeField] private bool isSummon;
    [SerializeField] private int summonDuration;
    [SerializeField] private int maxSummons;
    

    //Currency stuff
    [Header("Currency Stats")]
    [SerializeField] private int gold;

    [Header("Scale Stats")]
    [SerializeField] private float scale;

    //public getters for all the stats
    public int MaxHitpoints => maxHitpoints;
    public int MatchMaxHitpoints => matchMaxHitpoints;
    public int CurrentHitpoints => currentHitpoints;
    public int HitPointRegenerationRate => hitPointRegenerationRate;
    public bool HasPhysicalImmunity => hasPhysicalImmunity;
    public bool HasFireImmunity => hasFireImmunity;
    public bool HasMagicImmunity => hasMagicImmunity;
    public bool HasWaterImmunity => hasWaterImmunity;
    public bool HasElectricityImmunity => hasElectricityImmunity;
    public bool HasErosionImmunity => hasErosionImmunity;
    public int PhysicalResistance => physicalResistance;
    public int FireResistance => fireResistance;
    public int MagicResistance => magicResistance;
    public int WaterResistance => waterResistance;
    public int ElectricityResistance => electricityResistance;
    public int ErosionResistance => erosionResistance;
    public int PierceResistance => pierceResistance;
    public int CriticalDamageMultiplier => criticalDamageMultiplier;
    public int CriticalDamageChance => criticalDamageChance;
    public int PhysicalDamage => physicalDamage;
    public int FireDamage => fireDamage;
    public int MagicDamage => magicDamage;
    public int WaterDamage => waterDamage;
    public int ElectricityDamage => electricityDamage;
    public int ErosionDamage => erosionDamage;
    public int TrueDamage => trueDamage;
    public int PhysicalAmplifier => physicalAmplifier;
    public int MagicalAmplifier => magicalAmplifier;
    public int FireAmplifier => fireAmplifier;
    public int WaterAmplifier => waterAmplifier;
    public int ElectricityAmplifier => electricityAmplifier;
    public int ErosionAmplifier => erosionAmplifier;
    public int TrueDamageAmplifier => trueDamageAmplifier;
    public int AttackSpeed => attackSpeed;
    public int ReloadSpeed => reloadSpeed;
    public int RandomInaccuracy => randomInaccuracy;
    public int ProjectileSpeed => projectileSpeed;
    public int MaxProjectileSize => maxProjectileSize;
    public int CurrentProjectileSize => currentProjectileSize;
    public int ProjectileCount => projectileCount;
    public int TimeBetweenProjectiles => timeBetweenProjectiles;
    public int PierceDepth => pierceDepth;
    public int PierceAngle => pierceAngle;
    public int MovementSpeed => movementSpeed;
    public int TotalKnockbackResistance => totalKnockbackResistance;
    public int SelfKnockback => selfKnockback;
    public int MaxMana => maxMana;
    public int MatchMaxMana => matchMaxMana;
    public int CurrentMana => currentMana;
    public int ManaRegenerationRate => manaRegenerationRate;
    public int CameraZoom => cameraZoom;
    public bool IsSummon => isSummon;
    public int SummonDuration => summonDuration;
    public int MaxSummons => maxSummons;
    public int Gold => gold;
    public float Scale => scale;
}
