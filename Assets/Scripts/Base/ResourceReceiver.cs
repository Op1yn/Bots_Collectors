using Mono.Cecil;
using System;
using UnityEngine;

public class ResourceReceiver : MonoBehaviour
{
    [field: SerializeField] public float AcceptanceRadius { get; private set; } = 0.2f;

    public event Action<Resource> ResourceAccepted;

    public void AcceptResource(Resource resource)
    {
        ResourceAccepted?.Invoke(resource);
    }
}