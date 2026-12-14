using System;
using System.Collections.Generic;
using UnityEngine;

// Velocity ("ram") damage between bots/summons. TRUE damage.
// Each side only deals damage with its OWN pre-impact velocity toward the other, so a boosting tank
// hurts a standing one a lot, and takes little back. Put on every bot/summon that should be able to ram.
[RequireComponent(typeof(Rigidbody2D))]
public class RamDamage : MonoBehaviour
{
    public struct RamResult2D
    {
        public StatsCalculations attacker;
        public StatsCalculations victim;
        public float closingSpeed;  // speed toward the victim at impact
        public float trueDamage;    // 0 if too slow
        public float blockMult;     // 1 = no block bonus
        public float zoneMult;      // DamageZone of the part that was hit, 1 if none
        public bool didRam;
    }

    // Plug damage code in here.
    public event Action<RamResult2D> RamResolved;

    [SerializeField] private StatsCalculations calc;
    [Tooltip("Closing speed below this does nothing (normal bumping).")]
    [SerializeField] private float minRamSpeed = 3f;
    [Tooltip("True damage per (speed above minimum x mass).")]
    [SerializeField] private float damagePerMomentum = 1f;
    [Tooltip("Ram damage multiplier when this bot was blocking the moment it hit (explo2 block). Cancelled if the victim uses the same block.")]
    [SerializeField] private float blockRamBonusMult = 1.5f;
    [Tooltip("Seconds before the same victim can be rammed again by this bot.")]
    [SerializeField] private float cooldownSeconds = 0.3f;

    [Tooltip("Log every contact (and why one was ignored), even when no damage is dealt. Turn off once it works.")]
    [SerializeField] private bool debugContacts = true;

    private Rigidbody2D rb;
    private BotMovement move;
    private Vector2 preImpactVelocity;
    private readonly Dictionary<int, float> lastRamTime = new();

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        move = GetComponent<BotMovement>();
        if (calc == null) calc = GetComponentInParent<StatsCalculations>();
    }

    // Runs before the physics step, so this is the velocity before the solver changes it.
    private void FixedUpdate() => preImpactVelocity = rb.linearVelocity;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        var victim = collision.collider.GetComponentInParent<StatsCalculations>();
        if (calc == null || victim == null || victim == calc || collision.contactCount == 0)
        {
            if (debugContacts)
                Debug.Log($"[Ram] {name}: ignored contact with {collision.collider.name} " +
                          $"(calc: {(calc == null ? "missing" : "ok")}, victim: {(victim == null ? "no StatsCalculations above that collider" : victim == calc ? "is itself" : "ok")})");
            return;
        }

        int id = victim.GetInstanceID();
        if (lastRamTime.TryGetValue(id, out float last) && Time.time - last < cooldownSeconds)
            return;

        // Normal pointing from this bot toward the victim (sign-fixed, so contact order doesn't matter).
        Vector2 n = collision.GetContact(0).normal;
        Vector2 victimPos = collision.rigidbody != null ? collision.rigidbody.position : (Vector2)victim.transform.position;
        if (Vector2.Dot(n, victimPos - rb.position) < 0f) n = -n;

        float closing = Mathf.Max(0f, Vector2.Dot(preImpactVelocity, n));
        float momentum = Mathf.Max(0f, closing - minRamSpeed) * calc.EffectiveMass;
        // Block bonus: only if we were blocking with the ram block at this exact moment, and the victim isn't doing the same.
        var victimMove = victim.GetComponentInChildren<BotMovement>();
        bool weBoost = move != null && move.IsBlocking && move.BlockBoostsRam;
        bool theyEqualize = victimMove != null && victimMove.IsBlocking && victimMove.BlockBoostsRam;
        float blockMult = weBoost && !theyEqualize ? blockRamBonusMult : 1f;

        float zoneMult = DamageZone.For(collision.collider);

        float damage = StatsCalculations.ApplyPct(momentum * damagePerMomentum, calc.TrueAmplifierPct) * blockMult * zoneMult;

        var result = new RamResult2D
        {
            attacker = calc,
            victim = victim,
            closingSpeed = closing,
            trueDamage = damage,
            blockMult = blockMult,
            zoneMult = zoneMult,
            didRam = damage > 0f
        };

        if (result.didRam) lastRamTime[id] = Time.time;
        if (result.didRam || debugContacts)
            Debug.Log($"[Ram] {calc.name} -> {victim.name}: closing {closing:0.##} u/s (velocity {preImpactVelocity}), mass {calc.EffectiveMass:0.##}, true damage {damage:0.##} (block x{blockMult:0.##}, zone x{zoneMult:0.##})");

        RamResolved?.Invoke(result);
    }
}