using Mono.Cecil;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

public class Scanner : MonoBehaviour
{
    [SerializeField] private float _scanInterval = 3f;
    [SerializeField] private LayerMask _resourceLayerMask;
    [SerializeField] private Collider _scanningZone;

    private const float CoefficientOfObtainingRadius = 0.5f;

    private float _scanRadius;
    private WaitForSeconds _delay;
    private Coroutine _zoneScanning;
    private Collider[] _nearbyColliders = new Collider[100];

    public event Action<ReadOnlyCollection<Transform>> Scanned;

    private void Start()
    {
        _scanRadius = GetApproximateRadius(_scanningZone);
        _delay = new WaitForSeconds(_scanInterval);
        _zoneScanning = StartCoroutine(ScanZone());
    }

    private void OnDisable()
    {
        Scanned = null;
        StopCoroutine(_zoneScanning);
    }

    private IEnumerator ScanZone()
    {
        while (enabled)
        {
            List<Transform> positionsDiscoveredResources = new List<Transform>();
            int discoveredColliderCount = Physics.OverlapSphereNonAlloc(_scanningZone.bounds.center, _scanRadius, _nearbyColliders, _resourceLayerMask, QueryTriggerInteraction.Ignore);

            for (int i = 0; i < discoveredColliderCount; i++)
            {
                Collider collider = _nearbyColliders[i];

                if (IsInsideScanningZone(collider, _scanningZone))
                {
                    if (collider.TryGetComponent(out Resource _))
                    {
                        positionsDiscoveredResources.Add(collider.transform);
                    }
                }
            }

            ReadOnlyCollection<Transform> ReadOnlypositionsDiscoveredResources = new ReadOnlyCollection<Transform>(positionsDiscoveredResources);
            Scanned?.Invoke(ReadOnlypositionsDiscoveredResources);

            yield return _delay;
        }
    }

    private float GetApproximateRadius(Collider collider)
    {
        Bounds bounds = collider.bounds;
        return Mathf.Max(bounds.size.x, bounds.size.z, bounds.size.y) * CoefficientOfObtainingRadius;
    }

    private bool IsInsideScanningZone(Collider targetCollider, Collider triggerCollider)
    {
        return triggerCollider.bounds.Contains(targetCollider.bounds.center);
    }
}