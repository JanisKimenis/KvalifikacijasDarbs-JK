using System;
using UnityEngine;

// Shared movement/rotation helpers for every battle bot.
// Put the subclass on the same object as the Rigidbody2D (StatsCalculations may be on a parent).
[RequireComponent(typeof(Rigidbody2D))]
public abstract class BotMovement : MonoBehaviour
{
    [SerializeField] protected StatsCalculations calc;
    [SerializeField] protected Rigidbody2D rb;
    [Tooltip("How fast velocity follows the wanted velocity (units/s^2). Lower = floatier, so knockback and rams aren't wiped instantly.")]
    [SerializeField] protected float acceleration = 40f;
    [Tooltip("-90 if the sprite faces UP at rotation 0, 0 if it faces RIGHT.")]
    [SerializeField] protected float spriteForwardOffset = -90f;

    public bool IsBlocking { get; private set; }

    // True for the block type that adds ram (velocity) damage when you run in while blocking. See RamDamage.
    public virtual bool BlockBoostsRam => false;
    public event Action<bool> BlockChanged;

    protected Stats Stats => calc.Stats;
    private Camera cam;

    protected virtual void Awake()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (calc == null) calc = GetComponentInParent<StatsCalculations>();
        cam = Camera.main;
    }

    // Unit direction from origin to the mouse (zero if the mouse is on the origin).
    protected Vector2 AimDirectionFrom(Vector2 origin)
    {
        Vector2 d = BotInput.MouseWorld(cam) - origin;
        return d.sqrMagnitude > 0.0001f ? d.normalized : Vector2.zero;
    }

    // Turns currentZ toward `direction` at a limited speed (degrees/s). Returns the new z angle.
    protected float RotateToward(float currentZ, Vector2 direction, float degreesPerSecond, float deltaTime)
    {
        if (direction == Vector2.zero) return currentZ;
        float targetZ = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + spriteForwardOffset;
        return Mathf.MoveTowardsAngle(currentZ, targetZ, degreesPerSecond * deltaTime);
    }

    // World direction a sprite with rotation z is facing.
    protected Vector2 ForwardFromZ(float z) =>
        (Vector2)(Quaternion.Euler(0f, 0f, z - spriteForwardOffset) * Vector3.right);

    protected void DriveToward(Vector2 wantedVelocity) => DriveToward(wantedVelocity, acceleration);

    protected void DriveToward(Vector2 wantedVelocity, float accel) =>
        rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, wantedVelocity, accel * Time.fixedDeltaTime);

    protected void SetBlocking(bool blocking)
    {
        if (blocking == IsBlocking) return;
        IsBlocking = blocking;
        OnBlockChanged(blocking);
        BlockChanged?.Invoke(blocking);
    }

    protected virtual void OnBlockChanged(bool blocking) { }
}