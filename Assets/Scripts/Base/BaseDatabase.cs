using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using UnityEngine;

public class BaseDatabase
{
    private List<Transform> _positionsDiscoveredResources = new List<Transform>();
    private List<Transform> _positionsAssignedResources = new List<Transform>();

    public void OnScanned(ReadOnlyCollection<Transform> resourcePositions)
    {
        _positionsDiscoveredResources.Clear();
        _positionsDiscoveredResources.AddRange(resourcePositions);
    }

    public bool TryGetPositionsAvailableResources(out ReadOnlyCollection<Transform> resourcePositions)
    {
        List<Transform> available = _positionsDiscoveredResources.Where(position => !_positionsAssignedResources.Contains(position)).ToList();
        resourcePositions = new ReadOnlyCollection<Transform>(available);

        return resourcePositions.Any();
    }

    public void AddPositionAssignedResource(Transform resourcePositions)
    {
        _positionsAssignedResources.Add(resourcePositions);
    }

    public void DeleteResourcePosition(Transform resourcePositions)
    {
        _positionsAssignedResources.Remove(resourcePositions);
        _positionsDiscoveredResources.Remove(resourcePositions);
    }
}