using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class BallisticsHitTest2D : MonoBehaviour
{
    private const float Eps = 0.0001f;
    private const int MaxSweepIterations = 64;

    // Plug damage code in here: subscribe and read the ricochet / pierce / pierce-through results.
    public event Action<BallisticsSystem2D.HitResult2D> HitResolved;
    // Ray mode only: each travelled piece of the ray, for driving tracer particles.
    public event Action<Vector2, Vector2> RaySegmentTraveled;

    [Header("Ballistics")]
    [SerializeField] private StatsCalculations shooter;
    [Tooltip("Projectile speed at which penetration is 100%.")]
    [SerializeField] private float referenceSpeed = 12f;
    [SerializeField] private float mergeRadiusLocal = 0.15f;
    [SerializeField] private float maxNormalAngleDegrees = 35f;
    [SerializeField] private float minPiercePieces = 1f;
    [Tooltip("Physics steps during which further hits on the same target are ignored (2 = this step and the next). Physical mode only.")]
    [SerializeField] private int hitCooldownSteps = 2;
    [SerializeField] private bool allowPhaseThrough = true;

    [Header("Ray Mode (projectiles faster than the physics step)")]
    [SerializeField] private bool useRayMode = true;
    [Tooltip("Switch to ray mode when the projectile moves farther than this per physics step (Unity units).")]
    [SerializeField] private float rayModeStepDistance = 0.5f;
    [Tooltip("The ray is cast in pieces of at most this length.")]
    [SerializeField] private float raySegmentLength = 1f;
    [SerializeField] private float rayCastRadius = 0.05f;

    [Header("Projectile Velocity")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float velocitySpeed = 12f;
    [SerializeField] private Vector2 launchDirection = Vector2.up;
    [SerializeField] private bool useTransformRightAsDirection;
    [SerializeField] private bool launchOnStart = true;
    [SerializeField] private bool overrideVelocityEachFixedUpdate;

    private Collider2D myCollider;
    private bool originalIsTrigger;
    private bool inRayMode;
    private ContactFilter2D rayFilter;
    private readonly RaycastHit2D[] hitBuffer = new RaycastHit2D[16];
    private readonly HashSet<Collider2D> passedColliders = new();
    private Vector2 currentVelocity;
    private readonly Dictionary<int, List<BallisticsSystem2D.PierceMark2D>> marksByTarget = new();
    private readonly Dictionary<int, float> lastHitTime = new();

    private void Awake()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        myCollider = GetComponent<Collider2D>();
        originalIsTrigger = myCollider.isTrigger;
        rayFilter = new ContactFilter2D
        {
            useLayerMask = true,
            layerMask = Physics2D.GetLayerCollisionMask(gameObject.layer),
            useTriggers = false
        };
    }

    private void Start()
    {
        if (launchOnStart) Launch();
    }

    private void FixedUpdate()
    {
        // Too fast for the physics step -> become a ray (no physical body/collisions, we sweep manually).
        bool ray = useRayMode && velocitySpeed * Time.fixedDeltaTime > rayModeStepDistance;
        if (ray != inRayMode)
        {
            inRayMode = ray;
            myCollider.isTrigger = ray || originalIsTrigger;
            rb.linearVelocity = ray ? Vector2.zero : currentVelocity;
        }

        if (inRayMode)
        {
            Sweep();
            return;
        }

        // Cache pre-impact velocity: by the time the collision callback runs, the solver has already changed it.
        if (overrideVelocityEachFixedUpdate)
            SetVelocity((currentVelocity.sqrMagnitude > Eps ? currentVelocity.normalized : ConfiguredDirection()) * velocitySpeed);
        else if (rb.linearVelocity.sqrMagnitude > Eps)
            currentVelocity = rb.linearVelocity;
    }

    public void Launch() => Launch(ConfiguredDirection(), velocitySpeed);

    public void Launch(Vector2 direction, float speed)
    {
        launchDirection = direction.sqrMagnitude > Eps ? direction.normalized : Vector2.right;
        SetVelocity(launchDirection * Mathf.Max(0f, speed));
    }

    public void SetVelocity(Vector2 velocity)
    {
        currentVelocity = velocity;
        velocitySpeed = velocity.magnitude;
        if (velocity.sqrMagnitude > Eps) launchDirection = velocity.normalized;
        rb.linearVelocity = inRayMode ? Vector2.zero : velocity;
    }

    private Vector2 ConfiguredDirection() =>
        useTransformRightAsDirection ? transform.right :
        launchDirection.sqrMagnitude > Eps ? launchDirection.normalized : Vector2.right;

    // ---------- Physical mode ----------
    private void OnCollisionEnter2D(Collision2D collision)
    {
        var target = collision.collider.GetComponentInParent<StatsCalculations>();
        if (target == null || collision.contactCount == 0)
            return;

        Vector2 incoming =
            currentVelocity.sqrMagnitude > Eps ? currentVelocity.normalized :
            collision.relativeVelocity.sqrMagnitude > 0.001f ? -collision.relativeVelocity.normalized :
            ConfiguredDirection();

        ContactPoint2D contact = collision.GetContact(0);
        HandleHit(target, contact.point, contact.normal, incoming, collision.collider);
    }

    // ---------- Ray mode ----------
    // Moves this step's distance as a ray, cast in pieces. Each hit is resolved in order, at the time it happens within the step.
    private void Sweep()
    {
        Vector2 pos = rb.position;
        float timeLeft = Time.fixedDeltaTime;

        for (int i = 0; i < MaxSweepIterations && timeLeft > 0f && velocitySpeed > Eps; i++)
        {
            float speed = velocitySpeed;
            Vector2 dir = currentVelocity.normalized;
            float segment = Mathf.Min(speed * timeLeft, raySegmentLength);

            RaycastHit2D hit = FirstValidHit(pos, dir, segment);
            if (hit.collider == null)
            {
                Vector2 end = pos + dir * segment;
                RaySegmentTraveled?.Invoke(pos, end);
                pos = end;
                timeLeft -= segment / speed;
                continue;
            }

            RaySegmentTraveled?.Invoke(pos, hit.centroid);
            pos = hit.centroid;
            timeLeft -= hit.distance / speed;

            var target = hit.collider.GetComponentInParent<StatsCalculations>();
            if (target == null)
            {
                SetVelocity(Vector2.zero); // plain obstacle: stop
                break;
            }

            var result = HandleHit(target, hit.point, hit.normal, dir, hit.collider, Time.fixedDeltaTime - timeLeft, true);

            if (result.ricochet.didRicochet)
                pos = hit.centroid + hit.normal * 0.01f;      // step off the surface, continue along the deflected direction
            else if (result.pierceThrough.didPierceThrough)
                pos = hit.point;                               // continue through at the reduced speed
            else
            {
                SetVelocity(Vector2.zero);                     // stopped by the target
                break;
            }
        }

        rb.position = pos;
        transform.position = pos;
    }

    private RaycastHit2D FirstValidHit(Vector2 origin, Vector2 dir, float distance)
    {
        int count = Physics2D.CircleCast(origin, rayCastRadius, dir, rayFilter, hitBuffer, distance);
        RaycastHit2D best = default;
        float bestDistance = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            RaycastHit2D h = hitBuffer[i];
            if (h.collider == myCollider || passedColliders.Contains(h.collider) || h.distance >= bestDistance)
                continue;

            best = h;
            bestDistance = h.distance;
        }

        return best;
    }

    // ---------- Shared ----------
    public BallisticsSystem2D.HitResult2D HandleHit(
        StatsCalculations target, Vector2 worldPoint, Vector2 worldNormal, Vector2 incoming,
        Collider2D hitCollider = null, float timeIntoStep = 0f, bool rayMode = false)
    {
        if (target == null || shooter == null)
            return default;

        // Debounce per target: one impact can fire several collision callbacks in the same physics step.
        // Ray mode resolves each hit exactly once, so it skips this.
        int id = target.GetInstanceID();
        if (!rayMode)
        {
            if (lastHitTime.TryGetValue(id, out float last) && Time.time - last < (hitCooldownSteps - 0.5f) * Time.fixedDeltaTime)
                return default;
            lastHitTime[id] = Time.time;
        }

        var result = new BallisticsSystem2D.HitResult2D
        {
            target = target,
            timeIntoStepSeconds = timeIntoStep,
            zoneDamageMult = DamageZone.For(hitCollider)
        };

        float speedScale = referenceSpeed > 0f ? velocitySpeed / referenceSpeed : 1f;

        // 1) Ricochet
        result.ricochet = BallisticsSystem2D.EvaluateRicochet(incoming, worldNormal, shooter, target, speedScale);
        string angleInfo = AngleInfo(result.ricochet);
        if (result.ricochet.didRicochet)
        {
            if (velocitySpeed > 0f) SetVelocity(result.ricochet.deflectedDirection * velocitySpeed);
            Debug.Log($"[Ricochet] {target.name} | {angleInfo} | dir: {result.ricochet.deflectedDirection}");
            HitResolved?.Invoke(result);
            return result;
        }

        // 2) Pierce
        if (!marksByTarget.TryGetValue(id, out var marks))
            marksByTarget[id] = marks = new List<BallisticsSystem2D.PierceMark2D>();

        float penetration = shooter.GetPenetration(speedScale);
        float resistance = target.PierceResistancePieces;
        Transform tr = target.transform;

        result.pierce = BallisticsSystem2D.EvaluatePierce(
            marks, tr.InverseTransformPoint(worldPoint), tr.InverseTransformDirection(worldNormal),
            penetration, target, mergeRadiusLocal, maxNormalAngleDegrees, minPiercePieces);

        if (!result.pierce.didPierce)
        {
            Debug.Log($"[No Pierce] {target.name} (penetration {penetration:0.##} <= resistance {resistance:0.##}) | {angleInfo}");
            HitResolved?.Invoke(result);
            return result;
        }

        Debug.Log(
            $"[Pierce] {(result.pierce.isNewMark ? "New Mark" : "Deepened Mark")} #{result.pierce.activeMark.markId} on {target.name}: " +
            $"depth {result.pierce.pierceDepthPieces:0.##} pieces ({result.pierce.pierceDepthPieces / StatsCalculations.PiecesPerUnit:0.###} u, " +
            $"hits: {result.pierce.activeMark.hitCount}), passes {StatsCalculations.PenetrationPct(penetration, resistance):P0} of force | {angleInfo}");

        // 3) Pierce-through
        if (allowPhaseThrough && velocitySpeed > 0f)
        {
            Vector2 dir = incoming.normalized;
            result.pierceThrough = BallisticsSystem2D.EvaluatePierceThrough(hitCollider, worldPoint, dir, result.pierce.pierceDepthPieces);
            if (result.pierceThrough.didPierceThrough)
                PhaseThrough(target, worldPoint, dir, result.pierceThrough);
        }

        HitResolved?.Invoke(result);
        return result;
    }

    private static string AngleInfo(BallisticsSystem2D.RicochetResult2D r) =>
        $"angle {r.impactAngleDegrees:0.#}° vs max {r.maxAngleDegrees:0.#}° " +
        $"(target PierceGripResistanceAngle {r.gripResistanceDegrees:0.#}°, shooter PierceGripAngle {r.gripDegrees:0.#}°, at {r.speedScale:P0} speed)";

    // Lets the projectile continue through the target at the reduced exit speed.
    private void PhaseThrough(StatsCalculations target, Vector2 entry, Vector2 dir, BallisticsSystem2D.PierceThroughResult2D through)
    {
        // Ignore every collider of the target (physics + ray casts), then restart from the entry point.
        foreach (var c in target.GetComponentsInChildren<Collider2D>())
        {
            Physics2D.IgnoreCollision(myCollider, c);
            passedColliders.Add(c);
        }

        rb.position = entry;
        transform.position = entry;
        SetVelocity(dir * velocitySpeed * through.speedFactor);

        Debug.Log($"[Pierce Through] {target.name}: thickness {through.thicknessPieces:0.##} pieces, leftover {through.leftoverPieces:0.##}, speed x{through.speedFactor:P0}");
    }
}