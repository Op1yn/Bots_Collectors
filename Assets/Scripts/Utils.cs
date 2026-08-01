using UnityEngine;

public static class Utils
{
    public static bool IsTargetNearby(Vector3 position, Vector3 targetPosition, float interactionDistance)
    {
        Vector3 positionDifference = targetPosition - position;
        float squarePositionDifference = positionDifference.sqrMagnitude;

        return squarePositionDifference < interactionDistance * interactionDistance;
    }
}