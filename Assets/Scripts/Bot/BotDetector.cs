using System.Collections.Generic;
using UnityEngine;

public class BotDetector : MonoBehaviour
{
    [SerializeField] private LayerMask _resourceLayerMask;
    [SerializeField] private LayerMask _baseLayerMask;
    public bool TryGetSuitableResource(List<Resource> resources, int requiredID, out Resource resource)
    {
        resource = null;

        for (int i = 0; i < resources.Count; i++)
        {
            if (resources[i].ID == requiredID)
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

    public bool TryGetFlag(float interactionDistance, out Flag flag)
    {
        Collider[] colliders = new Collider[0];
        flag = null;

        colliders = Physics.OverlapSphere(transform.position, interactionDistance);

        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i].TryGetComponent(out Flag detectedFlag))
            {
                flag = detectedFlag;
                break;
            }
        }

        return flag != null;
    }
}
