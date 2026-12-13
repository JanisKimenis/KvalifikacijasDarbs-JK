using System;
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
    
    //Critical Damage stuff
    [Header("Critical Damage")]
    [SerializeField] private int criticalDamageMultiplier;
    [SerializeField] private int criticalDamageChance;

    //Damage stuff
    [Header("Damage Stats")]
    [SerializeField] private float physicalDamage;
    [SerializeField] private float fireDamage;
    [SerializeField] private float magicDamage;
    [SerializeField] private float waterDamage;
    [SerializeField] private float electricityDamage;
    [SerializeField] private float erosionDamage;
    [SerializeField] private float trueDamage;

    //Damage Amplifier stuff
    [Header("Damage Amplifiers")]
    [SerializeField] private float physicalAmplifier;
    [SerializeField] private float magicalAmplifier;
    [SerializeField] private float fireAmplifier;
    [SerializeField] private float waterAmplifier;
    [SerializeField] private float electricityAmplifier;
    [SerializeField] private float erosionAmplifier;
    [SerializeField] private float trueDamageAmplifier;

    //Shooting stuff
    [Header("Shooting Stats")]
    [SerializeField] private float attackSpeed; //shots per second x 4
    [SerializeField] private float reloadSpeed; //seconds 
    [SerializeField] private float randomInaccuracy; //degrees
    [SerializeField] private bool hasTurretRotation;
    [SerializeField] private float turretRotationSpeed;


    //Projectile stuff
    [Header("Projectile Stats")]
    [SerializeField] private float projectileSpeed;
    [SerializeField] private float maxProjectileSize;
    [SerializeField] private float currentProjectileSize;
    [SerializeField] private int projectileCount;
    [SerializeField] private float timeBetweenProjectiles;
    [SerializeField] private float pierceDepth; //Unity measurement units x 16 or smth (and to get true pierce depth in unity, divide by 16)
    [SerializeField] private float pierceGripResistanceAngle; //degrees that the projectile will Ricochet.
    [SerializeField] private float pierceGripAngle; //flat ignored ricochet angle, if the projectile hits a surface at this angle or less, it will ricochet instead of pierce. degrees

    //Movement stuff
    [Header("Movement Stats")]
    [SerializeField] private float movementSpeed; 
    [SerializeField] private float selfKnockback; //increases if projectile speed or size increases, should gradually decrease with concecutive shots.
    [SerializeField] private bool hasBaseRotation; //base meant as hulls for tanks
    [SerializeField] private float baseRotationSpeed;

    //Mana stuff
    [Header("Mana Stats")]
    [SerializeField] private float maxMana;
    [SerializeField] private float matchMaxMana;
    [SerializeField] private float currentMana;
    [SerializeField] private float manaRegenerationRate;

    //Camera stuff
    [Header("Camera Stats")]
    [SerializeField] private float cameraZoom; //increases if scale increases.
    [SerializeField] private float cameraVisionAngle;
    
    //summons/creation stuff
    [Header("Summon Stats")]
    [SerializeField] private bool isSummon;
    [SerializeField] private float summonDuration;
    [SerializeField] private int maxSummons;


    //Progression stuff
    
    [Header("Miscellaneous Stats")]
    [SerializeField] private float scale;
    [SerializeField] private float mass; // also known as totalKnockbackResistance, baseline of 10 in unity units, here 1. Should reduce movement speed procentualy somehow. increases if scale increases

    [Header("Progression Stats")]
    [SerializeField] private float gold;
    [SerializeField] private int level;
    [SerializeField] private float experience;

    //all of these come at small values
    [SerializeField] private int offenseLevelStat;//a small multiplier for highest damage type the player deals
    [SerializeField] private int defenseLevelStat;//a bit of everything from resistance + health stuff
    [SerializeField] private int supportLevelStat; //items that help/summons also helps with movement speed/ increases vision range
    [SerializeField] private int utilityLevelStat; //scales a bit of everything with cooldowns and other items, also helps with max resource

    //public getters/setters for all the stats
    public int MaxHitpoints
    {
        get => maxHitpoints;
        set => maxHitpoints = Mathf.Max(0, value);
    }
    public int MatchMaxHitpoints
    {
        get => matchMaxHitpoints;
        set => matchMaxHitpoints = Mathf.Max(0, value);
    }

    public int CurrentHitpoints
    {
        get => currentHitpoints;
        set => currentHitpoints = Mathf.Clamp(value, -1, maxHitpoints);
    }
    public int HitPointRegenerationRate
    {
        get => hitPointRegenerationRate;
        set => hitPointRegenerationRate = value;
    }
    public bool HasPhysicalImmunity
    {
        get => hasPhysicalImmunity;
        set => hasPhysicalImmunity = value;
    }
    public bool HasFireImmunity
    {
        get => hasFireImmunity;
        set => hasFireImmunity = value;
    }
    public bool HasMagicImmunity
    {
        get => hasMagicImmunity;
        set => hasMagicImmunity = value;
    }
    public bool HasWaterImmunity
    {
        get => hasWaterImmunity;
        set => hasWaterImmunity = value;
    }
    public bool HasElectricityImmunity
    {
        get => hasElectricityImmunity;
        set => hasElectricityImmunity = value;
    }
    public bool HasErosionImmunity
    {
        get => hasErosionImmunity;
        set => hasErosionImmunity = value;
    }
    public int PhysicalResistance
    {
        get => physicalResistance;
        set => physicalResistance = value;
    }
    public int FireResistance
    {
        get => fireResistance;
        set => fireResistance = value;
    }
    public int MagicResistance
    {
        get => magicResistance;
        set => magicResistance = value;
    }
    public int WaterResistance
    {
        get => waterResistance;
        set => waterResistance = value;
    }
    public int ElectricityResistance
    {
        get => electricityResistance;
        set => electricityResistance = value;
    }
    public int ErosionResistance
    {
        get => erosionResistance;
        set => erosionResistance = value;
    }
    public int PierceResistance
    {
        get => pierceResistance;
        set => pierceResistance = value;
    }
    public int CriticalDamageMultiplier
    {
        get => criticalDamageMultiplier;
        set => criticalDamageMultiplier = value;
    }
    public int CriticalDamageChance
    {
        get => criticalDamageChance;
        set => criticalDamageChance = Mathf.Max(0, value);
    }
    public float PhysicalDamage
    {
        get => physicalDamage;
        set => physicalDamage = Mathf.Max(0, value);
    }
    public float FireDamage
    {
        get => fireDamage;
        set => fireDamage = Mathf.Max(0, value);
    }
    public float MagicDamage
    {
        get => magicDamage;
        set => magicDamage = Mathf.Max(0, value);
    }
    public float WaterDamage
    {
        get => waterDamage;
        set => waterDamage = Mathf.Max(0, value);
    }
    public float ElectricityDamage
    {
        get => electricityDamage;
        set => electricityDamage = Mathf.Max(0, value);
    }
    public float ErosionDamage
    {
        get => erosionDamage;
        set => erosionDamage = Mathf.Max(0, value);
    }
    public float TrueDamage
    {
        get => trueDamage;
        set => trueDamage = Mathf.Max(0, value);
    }
    public float PhysicalAmplifier
    {
        get => physicalAmplifier;
        set => physicalAmplifier = value;
    }
    public float MagicalAmplifier
    {
        get => magicalAmplifier;
        set => magicalAmplifier = value;
    }
    public float FireAmplifier
    {
        get => fireAmplifier;
        set => fireAmplifier = value;
    }
    public float WaterAmplifier
    {
        get => waterAmplifier;
        set => waterAmplifier = value;
    }
    public float ElectricityAmplifier
    {
        get => electricityAmplifier;
        set => electricityAmplifier = value;
    }
    public float ErosionAmplifier
    {
        get => erosionAmplifier;
        set => erosionAmplifier = value;
    }
    public float TrueDamageAmplifier
    {
        get => trueDamageAmplifier;
        set => trueDamageAmplifier = value;
    }
    public float AttackSpeed
    {
        get => attackSpeed;
        set => attackSpeed = Mathf.Max(0, value);
    }
    public float ReloadSpeed
    {
        get => reloadSpeed;
        set => reloadSpeed = Mathf.Max(0, value);
    }
    public float RandomInaccuracy
    {
        get => randomInaccuracy;
        set => randomInaccuracy = Mathf.Max(0, value);
    }
    public bool HasTurretRotation
    {
        get => hasTurretRotation;
        set => hasTurretRotation = value;
    }
    public float TurretRotationSpeed
    {
        get => turretRotationSpeed;
        set => turretRotationSpeed = value;
    }
    public float ProjectileSpeed
    {
        get => projectileSpeed;
        set => projectileSpeed = Mathf.Max(0, value);
    }
    public float MaxProjectileSize
    {
        get => maxProjectileSize;
        set => maxProjectileSize = Mathf.Max(0, value);
    }
    public float CurrentProjectileSize
    {
        get => currentProjectileSize;
        set => currentProjectileSize = Mathf.Max(0, value);
    }
    public int ProjectileCount
    {
        get => projectileCount;
        set => projectileCount = Mathf.Max(0, value);
    }
    public float TimeBetweenProjectiles
    {
        get => timeBetweenProjectiles;
        set => timeBetweenProjectiles = Mathf.Max(0.005f, value);
    }
    public float PierceDepth
    {
        get => pierceDepth;
        set => pierceDepth = Mathf.Max(0, value);
    }
    public float PierceGripResistanceAngle
    {
        get => pierceGripResistanceAngle;
        set => pierceGripResistanceAngle = Mathf.Max(0, value);
    }
    public float PierceGripAngle
    {
        get => pierceGripAngle;
        set => pierceGripAngle = Mathf.Max(0, value);
    }
    public float MovementSpeed
    {
        get => movementSpeed;
        set => movementSpeed = Mathf.Max(0, value);
    }
    public float SelfKnockback
    {
        get => selfKnockback;
        set => selfKnockback = Mathf.Max(0, value);
    }
    public bool HasBaseRotation
    {
        get => hasBaseRotation;
        set => hasBaseRotation = value;
    }
    public float BaseRotationSpeed
    {
        get => baseRotationSpeed;
        set => baseRotationSpeed = value;
    }
    public float Mass
    {
        get => mass;
        set => mass = Mathf.Max(0, value);
    }
    public float MaxMana
    {
        get => maxMana;
        set => maxMana = Mathf.Max(0, value);
    }
    public float MatchMaxMana
    {
        get => matchMaxMana;
        set => matchMaxMana = Mathf.Max(0, value);
    }
    public float CurrentMana
    {
        get => currentMana;
        set => currentMana = Mathf.Max(0, value);
    }
    public float ManaRegenerationRate
    {
        get => manaRegenerationRate;
        set => manaRegenerationRate = Mathf.Max(0, value);
    }
    public float CameraZoom
    {
        get => cameraZoom;
        set => cameraZoom = Mathf.Max(0, value);
    }
    public bool IsSummon => isSummon;
    public float SummonDuration
    {
        get => summonDuration;
        set => summonDuration = Mathf.Max(0, value);
    }
    public int MaxSummons
    {
        get => maxSummons;
        set => maxSummons = Mathf.Max(0, value);
    }
    public float Gold
    {
        get => gold;
        set => gold = value;
    }
    public float Scale
    {
        get => scale;
        set => scale = Mathf.Max(0.005f, value);
    }
    public int Level
    {
        get => level;
        set => level = value;
    }
    public float Experience
    {
        get => experience;
        set => experience = Mathf.Max(0, value);
    }
    public int OffenseLevelStat
    {
        get => offenseLevelStat;
        set => offenseLevelStat = value;
    }
    public int DefenseLevelStat
    {
        get => defenseLevelStat;
        set => defenseLevelStat = value;
    }
    public int SupportLevelStat
    {
        get => supportLevelStat;
        set => supportLevelStat = value;
    }
    public int UtilityLevelStat
    {
        get => utilityLevelStat;
        set => utilityLevelStat = value;
    }
}
