using UnityEngine;

// mage2: walking crab golem that runs on mana. WASD = walk (drains mana), hold Ctrl = slow walk (free),
// standing still regens mana, right click = block. The core rotates toward the mouse (turret rotation speed).
public class Mage2Movement : BotMovement
{
    [Tooltip("The core that rotates toward the mouse (projectiles will spawn in front of it). Defaults to this object.")]
    [SerializeField] private Transform core;
    [SerializeField] private float manaPerSecondWalking = 5f;
    [Tooltip("Speed multiplier while holding Ctrl or when out of mana.")]
    [SerializeField] private float slowWalkMult = 0.4f;
    [Tooltip("% less damage taken while blocking. Read this from your damage code.")]
    [SerializeField] private float blockDamageReductionPct = 50f;

    public float BlockDamageReductionPct => IsBlocking ? blockDamageReductionPct : 0f;
    public Vector2 CoreForward => ForwardFromZ((core != null ? core : transform).eulerAngles.z);

    private void Update()
    {
        Transform t = core != null ? core : transform;
        Vector2 dir = AimDirectionFrom(t.position);
        float z = RotateToward(t.eulerAngles.z, dir, calc.EffectiveTurretRotationSpeed, Time.deltaTime);
        t.rotation = Quaternion.Euler(0f, 0f, z);
    }

    private void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;
        Vector2 input = BotInput.Move;
        bool moving = input.sqrMagnitude > 0.01f;

        // Out of mana = forced slow walk (slow walking is free).
        bool slow = BotInput.SlowHeld || Stats.CurrentMana <= 0f;
        float speed = calc.EffectiveMovementSpeed * (slow ? slowWalkMult : 1f);

        if (moving && !slow)
        {
            Stats.CurrentMana -= manaPerSecondWalking * dt;
        }
        else if (!moving)
        {
            float cap = Stats.MatchMaxMana > 0f ? Stats.MatchMaxMana : Stats.MaxMana;
            Stats.CurrentMana = Mathf.Min(cap, Stats.CurrentMana + Stats.ManaRegenerationRate * dt);
        }

        DriveToward(input * speed);
        SetBlocking(BotInput.SecondaryHeld);
    }

    protected override void OnBlockChanged(bool blocking)
    {
        // >>> PLACE THE BLOCK VISUAL HERE (golem guard pose / outline / particles). <<<
    }
}