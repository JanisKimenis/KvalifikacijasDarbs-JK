using UnityEngine;

// Put on a collider's GameObject (or a parent of it) to scale the damage dealt to that part of a bot.
// mage1: shield collider = 0.5, core collider = 2. Everything without one counts as 1.
public class DamageZone : MonoBehaviour
{
    [SerializeField] private float damageMult = 1f;
    public float DamageMult => Mathf.Max(0f, damageMult);

    // Multiplier for whatever part this collider belongs to (1 if it has no zone).
    public static float For(Collider2D collider)
    {
        if (collider == null) return 1f;
        var zone = collider.GetComponentInParent<DamageZone>();
        return zone != null ? zone.DamageMult : 1f;
    }
}