using UnityEngine;

// explo1: normal tank. W/S = forward/back, A/D = rotate the hull, the turret aims at the mouse with a delay.
public class Explo1Movement : BotMovement
{
    [Tooltip("The turret/gun child. It rotates toward the mouse at the turret rotation speed.")]
    [SerializeField] private Transform turret;

    // Where the gun points (use this for shooting later).
    public Vector2 TurretForward => ForwardFromZ(turret != null ? turret.eulerAngles.z : rb.rotation);

    private void Update()
    {
        if (turret == null) return;

        Vector2 dir = AimDirectionFrom(turret.position);
        float z = RotateToward(turret.eulerAngles.z, dir, calc.EffectiveTurretRotationSpeed, Time.deltaTime);
        turret.rotation = Quaternion.Euler(0f, 0f, z);
    }

    private void FixedUpdate()
    {
        // A/D rotate the hull (A = counterclockwise).
        rb.MoveRotation(rb.rotation - BotInput.Horizontal * calc.EffectiveBaseRotationSpeed * Time.fixedDeltaTime);

        // W/S drive along the hull's forward direction.
        Vector2 forward = ForwardFromZ(rb.rotation);
        DriveToward(forward * (BotInput.Vertical * calc.EffectiveMovementSpeed));
    }
}