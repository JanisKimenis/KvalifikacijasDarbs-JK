using UnityEngine;

public class Stats : MonoBehaviour
{
    //Health stuff
    [Header("Health Stats")]
    [SerializeField] private int maxHitpoints;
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

    //Damage Amplifier stuff
    [Header("Damage Amplifiers")]
    [SerializeField] private int physicalAmplifier;
    [SerializeField] private int magicalAmplifier;
    [SerializeField] private int fireAmplifier;
    [SerializeField] private int waterAmplifier;
    [SerializeField] private int electricityAmplifier;
    [SerializeField] private int erosionAmplifier;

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
    [SerializeField] private int totalKnockbackResistance;


    //Mana stuff
    [Header("Mana Stats")]
    [SerializeField] private int maxMana;
    [SerializeField] private int currentMana;
    [SerializeField] private int manaRegenerationRate;

    //Camera stuff
    [Header("Camera Stats")]
    [SerializeField] private int cameraZoom;

    //summons/creation stuff
    [Header("Summon Stats")]
    [SerializeField] private int summonDuration;
    [SerializeField] private int maxSummons;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

   

    void Update()
    {
        
    }
}
