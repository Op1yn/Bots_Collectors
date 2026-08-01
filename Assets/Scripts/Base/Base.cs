using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

public class Base : MonoBehaviour
{
    [SerializeField] private Scanner _scanner;
    [SerializeField] private ResourceReceiver _receiver;
    [SerializeField] private Flag _sampleFlag;

    [field: SerializeField] public Transform BotSpawnPoint { get; private set; }

    public BaseDatabase Database { get; private set; }
    public bool IsFlagPlaced { get; private set; }

    public event Action<Base> BotConstructionPaid;

    private void Awake()
    {
        Database = new BaseDatabase();
        _scanner.Scanned += Database.OnScanned;
        _receiver.ResourceAccepted += OnReceiveResource;
        Database.SetFlag(InitializeFlag());
    }

    private void Update()
    {
        if (IsFlagPlaced && Database.Bots.Count >= Database.MinimumPopulationForConstruction)
        {
            if (Database.ResourceCount >= Database.CostBuildingBase && Database.BuilderBot == null && Database.Flag.isActiveAndEnabled == true && TryGetAvailableBots(out List<Bot> availableBots))
            {
                SendBuilder(availableBots[0]);
            }
        }
        else if (Database.ResourceCount >= Database.CostBotProduction)
        {
            CreateBot();
        }

        TrySendBotsForResource();
    }

    private void OnDisable()
    {
        _scanner.Scanned -= Database.OnScanned;
        _receiver.ResourceAccepted -= OnReceiveResource;
    }

    public void TrySendBotsForResource()
    {
        if (Database.TryGetAvailableResources(out ReadOnlyCollection<Resource> availableResources) && TryGetAvailableBots(out List<Bot> availableBots))
        {
            DispatchForResourceGathering(availableBots, availableResources);
        }
    }

    public void PlaceFlag(Vector3 position)
    {
        Database.Flag.gameObject.SetActive(true);
        Database.Flag.transform.position = position;

        IsFlagPlaced = true;
    }

    public void RemoveFlag()
    {
        Database.Flag.gameObject.SetActive(false);
        IsFlagPlaced = false;
        Database.ResetBuilderBot();
    }

    public void AcceptBot(Bot bot)
    {
        Database.Bots.Add(bot);
        bot.SetBasePosition(transform);
    }

    public void CreateBot()
    {
        Database.SpendResources(Database.CostBotProduction);
        BotConstructionPaid?.Invoke(this);
    }

    private bool TryGetAvailableBots(out List<Bot> bots)
    {
        bots = new List<Bot>();

        for (int i = 0; i < Database.Bots.Count; i++)
        {
            if (Database.Bots[i].IsAvailable == true)
            {
                bots.Add(Database.Bots[i]);
            }
        }

        return bots.Count > 0;
    }

    private void DispatchForResourceGathering(List<Bot> availableBots, ReadOnlyCollection<Resource> availableResources)
    {
        int minimumValue = Math.Min(availableBots.Count, availableResources.Count);

        for (int i = 0; i < minimumValue; i++)
        {
            availableBots[i].GoToTargetPosition(availableResources[i].transform);
            availableBots[i].SetRequiredID(availableResources[i].ID);
            availableResources[i].MakeUnavailable();
        }
    }

    private void OnReceiveResource(Resource resource)
    {
        resource.ReportDelivery();
        Database.DeleteResource(resource);
        Database.AddResource();
    }

    private Flag InitializeFlag()
    {
        Flag flag = Instantiate(_sampleFlag);
        flag.gameObject.SetActive(false);
        return flag;
    }

    private void RemoveBot(Bot bot)
    {
        Database.Bots.Remove(bot);
        bot.BaseBuilt -= RemoveFlag;
    }

    private void SendBuilder(Bot bot)
    {
        Database.SpendResources(Database.CostBuildingBase);
        bot.GoToTargetPosition(Database.Flag.transform);
        Database.SetBuilderBot(bot);
        RemoveBot(bot);
        bot.BaseBuilt += RemoveFlag;
    }
}