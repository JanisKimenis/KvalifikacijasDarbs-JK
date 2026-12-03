using UnityEngine;

public class Stats : MonoBehaviour
{
    //Health stuff
    [SerializeField] private int maxHitpoints;
    [SerializeField] private int currentHitpoints;
    [SerializeField] private int hitPointRegenerationRate;

    //Immunity stuff
    [SerializeField] private bool hasPhysicalImmunity;
    [SerializeField] private bool hasFireImmunity;
    [SerializeField] private bool hasMagicImmunity;
    [SerializeField] private bool hasWaterImmunity;
    [SerializeField] private bool hasElectricityImmunity;
    [SerializeField] private bool hasErosionImmunity;


    //Resistance stuff
    [SerializeField] private int physicalResistance;
    [SerializeField] private int fireResistance;
    [SerializeField] private int magicResistance;
    [SerializeField] private int waterResistance;
    [SerializeField] private int electricityResistance;
    [SerializeField] private int erosionResistance;


    //Critical Damage stuff
    [SerializeField] private int criticalDamageMultiplier;
    [SerializeField] private int criticalDamageChance;

    //Damage stuff
    [SerializeField] private int physicalDamage;
    [SerializeField] private int fireDamage;
    [SerializeField] private int magicDamage;
    [SerializeField] private int waterDamage;
    [SerializeField] private int electricityDamage;
    [SerializeField] private int erosionDamage;

    //Damage Amplifier stuff
    [SerializeField] private int physicalAmplifier;
    [SerializeField] private int magicalAmplifier;
    [SerializeField] private int fireAmplifier;
    [SerializeField] private int waterAmplifier;
    [SerializeField] private int electricityAmplifier;
    [SerializeField] private int erosionAmplifier;

    //Shooting stuff
    [SerializeField] private int attackSpeed;
    [SerializeField] private int reloadSpeed;
    [SerializeField] private int randomInaccuracy; //degrees

    //Projectile stuff
    [SerializeField] private int projectileSpeed;
    [SerializeField] private int maxProjectileSize;
    [SerializeField] private int currentProjectileSize;
    [SerializeField] private int projectileCount;
    [SerializeField] private int timeBetweenProjectiles;
    [SerializeField] private int pierceDepth;


    //Movement stuff
    [SerializeField] private int movementSpeed;
    [SerializeField] private int selfKnockback;
    [SerializeField] private int totalKnockbackResistance;


    //Mana stuff
    [SerializeField] private int maxMana;
    [SerializeField] private int currentMana;
    [SerializeField] private int manaRegenerationRate;

    //Camera stuff
    [SerializeField] private int cameraZoom;
    //summons/creation stuff
    [SerializeField] private int summonDuration;
    [SerializeField] private int maxSummons;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
