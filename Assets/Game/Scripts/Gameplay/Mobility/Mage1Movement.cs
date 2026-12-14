using UnityEngine;

// mage1: floating orb. WASD = move, the body turns toward the mouse (turret rotation speed).
// Right click = block: the side shields move in front, and it cannot shoot while blocking.
public class Mage1Movement : BotMovement
{
    [Tooltip("% less damage from PROJECTILES while blocking. Does not apply to ram (velocity) damage. Read this from your damage code.")]
    [SerializeField] private float projectileBlockResistPct = 70f;

    // Shooting code should check this.
    public bool CanShoot => !IsBlocking;

    public float ProjectileBlockResistPct => IsBlocking ? projectileBlockResistPct : 0f;

    private void FixedUpdate()
    {
        rb.MoveRotation(RotateToward(rb.rotation, AimDirectionFrom(rb.position), calc.EffectiveTurretRotationSpeed, Time.fixedDeltaTime));

        DriveToward(BotInput.Move * calc.EffectiveMovementSpeed);

        SetBlocking(BotInput.SecondaryHeld);
    }

    protected override void OnBlockChanged(bool blocking)
    {
        // >>> PLACE THE SHIELD MOVEMENT HERE: when `blocking` is true move both side shields in front of the orb,
        // when false move them back to the sides (lerp them for a smooth slide). <<<
    }
}