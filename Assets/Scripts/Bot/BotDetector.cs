using System.Collections.Generic;
using UnityEngine;

public class BotDetector : MonoBehaviour
{
    [SerializeField] private LayerMask _resourceLayerMask;
    [SerializeField] private LayerMask _baseLayerMask;

    public bool IsTargetNearby(Transform position, Transform targetPosition, float interactionDistance)
    {
        Vector3 positionDifference = targetPosition.position - position.position;
        float squarePositionDifference = positionDifference.sqrMagnitude;

        return squarePositionDifference < interactionDistance * interactionDistance;
    }

    public bool TryGetSuitableResource(List<Resource> resources, Transform resourcePosition, out Resource resource)
    {
        resource = null;

        for (int i = 0; i < resources.Count; i++)
        {
            if (resources[i].transform == resourcePosition)
            {
                resource = resources[i];
                return true;
            }
        }

        return false;
    }

    public bool TryGetResources(float interactionDistance, out List<Resource> resources)
    {
        Collider[] colliders = new Collider[0];
        resources = new List<Resource>();

        colliders = Physics.OverlapSphere(transform.position, interactionDistance, _resourceLayerMask, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i].TryGetComponent(out Resource resource))
            {
                resources.Add(resource);
            }
        }

        return resources.Count > 0;
    }

    public bool TryGetResourceReceiver(float interactionDistance, out ResourceReceiver receiver)
    {
        Collider[] colliders = new Collider[0];
        receiver = null;

        colliders = Physics.OverlapSphere(transform.position, interactionDistance, _baseLayerMask);

        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i].TryGetComponent(out ResourceReceiver nearestReceiver))
            {
                receiver = nearestReceiver;
                break;
            }
        }

        return receiver != null;
    }
}
