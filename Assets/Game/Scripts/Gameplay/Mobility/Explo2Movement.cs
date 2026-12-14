using UnityEngine;

// explo2: no gun or turret. The body turns toward the mouse (turret rotation speed),
// hold left click to boost forward, hold right click for the block. No WASD walking.
public class Explo2Movement : BotMovement
{
    [Tooltip("Boost top speed = movement speed x this.")]
    [SerializeField] private float boostSpeedMult = 3f;
    [SerializeField] private float boostAcceleration = 60f;
    [Tooltip("How fast it slows down when not boosting.")]
    [SerializeField] private float coastAcceleration = 15f;

    public bool IsBoosting { get; private set; }

    // Blocking while ramming adds extra ram damage (unless the victim uses the same block).
    public override bool BlockBoostsRam => true;

    private void FixedUpdate()
    {
        // Body rotates toward the mouse, it takes time.
        float z = RotateToward(rb.rotation, AimDirectionFrom(rb.position), calc.EffectiveTurretRotationSpeed, Time.fixedDeltaTime);
        rb.MoveRotation(z);

        // Boost goes where the body (boosters) points, so you have to turn first.
        IsBoosting = BotInput.PrimaryHeld;
        Vector2 wanted = IsBoosting ? ForwardFromZ(rb.rotation) * (calc.EffectiveMovementSpeed * boostSpeedMult) : Vector2.zero;
        DriveToward(wanted, IsBoosting ? boostAcceleration : coastAcceleration);

        SetBlocking(BotInput.SecondaryHeld);
    }

    protected override void OnBlockChanged(bool blocking)
    {
        // >>> PLACE THE BLOCK HERE: show/hide the block (outline, particles or object) in front of the bot. <<<
        // `blocking` is true while right click is held.
    }
}