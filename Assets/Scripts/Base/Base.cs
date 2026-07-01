using Mono.Cecil;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

public class Base : MonoBehaviour
{
    [SerializeField] private Scanner _scanner;
    [SerializeField] private ResourceReceiver _receiver;
    [SerializeField] private List<Bot> _bots;

    private BaseDatabase _database;
    private int _resourceCount = 0;

    public event Action<int> ResourceCountChanged;

    private void Awake()
    {
        _database = new BaseDatabase();
        _scanner.Scanned += _database.OnScanned;
        _receiver.ResourceAccepted += OnReceiveResource;
        SetBasePositionForBots();
    }

    private void Update()
    {
        TrySendBotsForResource();
    }

    private void OnDisable()
    {
        _scanner.Scanned -= _database.OnScanned;
        _receiver.ResourceAccepted -= OnReceiveResource;
    }

    public void TrySendBotsForResource()
    {
        if (_database.TryGetPositionsAvailableResources(out ReadOnlyCollection<Transform> positionsAvailableResources) && TryGetAvailableBots(out List<Bot> availableBots))
        {
            DispatchForResourceGathering(availableBots, positionsAvailableResources);
        }
    }

    private bool TryGetAvailableBots(out List<Bot> bots)
    {
        bots = new List<Bot>();

        for (int i = 0; i < _bots.Count; i++)
        {
            if (_bots[i].IsAvailable == true)
            {
                bots.Add(_bots[i]);
            }
        }

        return bots.Count > 0;
    }

    private void DispatchForResourceGathering(List<Bot> availableBots, ReadOnlyCollection<Transform> positionsAvailableResources)
    {
        int minimumValue = Math.Min(availableBots.Count, positionsAvailableResources.Count);

        for (int i = 0; i < minimumValue; i++)
        {
            availableBots[i].GoToResource(positionsAvailableResources[i]);
            _database.AddPositionAssignedResource(positionsAvailableResources[i]);
        }
    }

    public void SetBasePositionForBots()
    {
        for (int i = 0; i < _bots.Count; i++)
        {
            _bots[i].SetBasePosition(transform);
        }
    }

    private void OnReceiveResource(Resource resource)
    {
        resource.ReportDelivery();
        _database.DeleteResourcePosition(resource.transform);

        _resourceCount++;
        ResourceCountChanged.Invoke(_resourceCount);
    }
}