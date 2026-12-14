using System.Collections.Generic;
using UnityEngine;

// Pure ballistics results only (ricochet, pierce, pierce-through). Damage/health is plugged in elsewhere.
public static class BallisticsSystem2D
{
    public struct PierceMark2D
    {
        public int markId;
        public Vector2 localPoint;
        public Vector2 localNormal;
        public float depthPieces;
        public int hitCount;
    }

    public struct RicochetResult2D
    {
        public bool didRicochet;
        public float impactAngleDegrees;
        public float maxAngleDegrees;      // what the target's protection allows at this speed
        public float gripResistanceDegrees; // target's PierceGripResistanceAngle (degrees from grazing that ricochet; allowed = 90 - this)
        public float gripDegrees;           // shooter's PierceGripAngle (flat part of that angle that ignores speed)
        public float speedScale;           // 0-1, how much of the reference speed the shot has
        public Vector2 deflectedDirection;
    }

    public struct PierceResult2D
    {
        public bool didPierce;
        public bool isNewMark;
        public float addedDepthPieces;   // depth added by this hit
        public float pierceDepthPieces;  // total depth of the mark after this hit
        public PierceMark2D activeMark;
    }

    public struct PierceThroughResult2D
    {
        public bool didPierceThrough;
        public float thicknessPieces;
        public float leftoverPieces;
        public float speedFactor;        // exit speed / entry speed
    }

    // Everything one impact resolved to; hand this to your damage code.
    public struct HitResult2D
    {
        public StatsCalculations target;
        public float timeIntoStepSeconds; // when inside the physics step the hit happened (ray mode)
        public float zoneDamageMult;      // DamageZone of the part that was hit (shield 0.5, core 2...), 1 if none
        public RicochetResult2D ricochet;
        public PierceResult2D pierce;
        public PierceThroughResult2D pierceThrough;
    }

    // Deterministic: allowed angle = 90 - the target's PierceGripResistanceAngle. Inside the allowed angle the shot never ricochets.
    // Low speed shrinks the allowed angle, but only the part above the shooter's PierceGripAngle
    // (see StatsCalculations.AllowedAngle).
    public static RicochetResult2D EvaluateRicochet(
        Vector2 incomingDirection, Vector2 surfaceNormal, StatsCalculations shooter, StatsCalculations target,
        float speedScale = 1f)
    {
        Vector2 dir = incomingDirection.normalized;
        Vector2 normal = surfaceNormal.normalized;
        float impact = Vector2.Angle(-dir, normal);
        float speed = Mathf.Clamp01(speedScale);
        float max = StatsCalculations.AllowedAngle(target.PierceGripResistanceAngle, shooter.PierceGripAngle, speed);
        bool bounced = impact > max;

        return new RicochetResult2D
        {
            didRicochet = bounced,
            impactAngleDegrees = impact,
            maxAngleDegrees = max,
            gripResistanceDegrees = target.PierceGripResistanceAngle,
            gripDegrees = shooter.PierceGripAngle,
            speedScale = speed,
            deflectedDirection = bounced ? Vector2.Reflect(dir, normal).normalized : dir
        };
    }

    // Pierce depth = penetration left over after the target's resistance. Nearby marks merge and deepen.
    public static PierceResult2D EvaluatePierce(
        List<PierceMark2D> marks, Vector2 localPoint, Vector2 localNormal,
        float penetration, StatsCalculations target,
        float mergeRadius, float mergeAngle, float minPieces)
    {
        float depth = StatsCalculations.PassThroughForce(penetration, target.PierceResistancePieces);
        if (depth <= 0f || depth < minPieces)
            return default;

        Vector2 normal = localNormal.sqrMagnitude > 0.0001f ? localNormal.normalized : Vector2.up;
        float sqrRadius = mergeRadius * mergeRadius;
        int index = marks.FindIndex(m =>
            (m.localPoint - localPoint).sqrMagnitude <= sqrRadius && Vector2.Angle(m.localNormal, normal) <= mergeAngle);

        bool isNew = index < 0;
        float added = isNew ? depth : depth * 0.5f;
        PierceMark2D mark = isNew
            ? new PierceMark2D { markId = marks.Count + 1, localPoint = localPoint, localNormal = normal }
            : marks[index];

        mark.depthPieces += added;
        mark.hitCount++;
        if (isNew) marks.Add(mark); else marks[index] = mark;

        return new PierceResult2D
        {
            didPierce = true,
            isNewMark = isNew,
            addedDepthPieces = added,
            pierceDepthPieces = mark.depthPieces,
            activeMark = mark
        };
    }

    // Measures the collider's thickness along the shot and checks if the pierce depth exits the far side.
    public static PierceThroughResult2D EvaluatePierceThrough(
        Collider2D hit, Vector2 entryPoint, Vector2 direction, float depthPieces)
    {
        if (hit == null || depthPieces <= 0f)
            return default;

        // Ray from the far side back to the entry point.
        float reach = hit.bounds.size.magnitude;
        foreach (var h in Physics2D.RaycastAll(entryPoint + direction * reach, -direction, reach))
        {
            if (h.collider != hit) continue;

            float thickness = Vector2.Distance(entryPoint, h.point) * StatsCalculations.PiecesPerUnit;
            float leftover = depthPieces - thickness;
            bool through = leftover > 0f;

            return new PierceThroughResult2D
            {
                didPierceThrough = through,
                thicknessPieces = thickness,
                leftoverPieces = through ? leftover : 0f,
                speedFactor = through ? leftover / depthPieces : 0f
            };
        }

        return default;
    }
}