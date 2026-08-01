using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using UnityEngine;

public class BaseDatabase
{
    private List<Resource> _discoveredResources = new List<Resource>();

    public List<Bot> Bots { get; private set; }
    public int ResourceCount { get; private set; } = 0;
    public Bot BuilderBot { get; private set; }
    public Flag Flag { get; private set; }
    public int CostBuildingBase { get; private set; } = 5;
    public int CostBotProduction { get; private set; } = 3;
    public int MinimumPopulationForConstruction { get; private set; } = 2;

    public event Action<int> ResourceCountChanged;

    private float _maximumResourceCount = 1000;
    private float _minimumResourceCount = 0;

    public BaseDatabase()
    {
        Bots = new List<Bot>();
    }

    public void OnScanned(ReadOnlyCollection<Resource> resourcePositions)
    {
        _discoveredResources.Clear();
        _discoveredResources.AddRange(resourcePositions);
    }

    public bool TryGetAvailableResources(out ReadOnlyCollection<Resource> resources)
    {
        List<Resource> available = _discoveredResources.Where(resource => resource.IsAvailable).ToList();
        resources = new ReadOnlyCollection<Resource>(available);

        return resources.Any();
    }

    public void DeleteResource(Resource resource)
    {
        _discoveredResources.Remove(resource);
    }

    public void AddResource()
    {
        ResourceCount++;
        ResourceCountChanged.Invoke(ResourceCount);
    }

    public void SetFlag(Flag flag)
    {
        Flag = flag;
    }

    public void SetBuilderBot(Bot bot)
    {
        BuilderBot = bot;
    }

    public void ResetBuilderBot()
    {
        BuilderBot = null;
    }

    public void SpendResources(int cost)
    {
        ResourceCount = (int)Mathf.Clamp(ResourceCount - cost, _minimumResourceCount, _maximumResourceCount);
        ResourceCountChanged.Invoke(ResourceCount);
    }
}