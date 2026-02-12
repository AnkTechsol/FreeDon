using UnityEngine;

public class AimAssist : MonoBehaviour
{
    // Static helper to correct aim
    // Returns the corrected direction if a target is within the cone, else returns original direction
    public static Vector3 GetCorrectedAimDirection(Transform origin, Vector3 originalDir, float maxAngle, float maxRange, LayerMask targetLayer)
    {
        // Find potential targets
        Collider[] hits = Physics.OverlapSphere(origin.position, maxRange, targetLayer);
        
        Transform bestTarget = null;
        float bestAngle = maxAngle;

        foreach (var hit in hits)
        {
            // Check if it is a player (and not self, handled by caller passing appropriate layer or check)
            // Ideally we check line of sight too
            Vector3 directionToTarget = (hit.transform.position - origin.position).normalized;
            float angle = Vector3.Angle(originalDir, directionToTarget);

            if (angle < bestAngle)
            {
                // Check visibility
                RaycastHit rayHit;
                if (Physics.Raycast(origin.position, directionToTarget, out rayHit, maxRange))
                {
                    if (rayHit.transform == hit.transform)
                    {
                        bestAngle = angle;
                        bestTarget = hit.transform;
                    }
                }
            }
        }

        if (bestTarget != null)
        {
            // Return direction to target
            // Maybe aim for the chest/center? (which transform.position usually is)
            return (bestTarget.position - origin.position).normalized;
        }

        return originalDir;
    }
}
