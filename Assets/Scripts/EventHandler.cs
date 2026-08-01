using UnityEngine;

public class EventHandler : MonoBehaviour
{
    [SerializeField] BaseSpawner _baseSpawner;
    [SerializeField] BotSpawner _botSpawner;
    [SerializeField] BaseBuilder _baseBuilder;

    private void Start()
    {
        SubscribeToBaseSpawner();
        SubscribeToBotSpawner();
    }

    private void SubscribeToBaseSpawner()
    {
        _baseSpawner.BaseSpawned += OnBaseSpawning;
    }

    private void OnBaseSpawning(Base @base)
    {
        @base.BotConstructionPaid += OnConditionsCreatingBotFulfilled;
    }

    private void OnConditionsCreatingBotFulfilled(Base @base)
    {
        Bot bot = _botSpawner.Spawn();
        bot.transform.position = @base.BotSpawnPoint.position;
        @base.AcceptBot(bot);
    }

    private void SubscribeToBotSpawner()
    {
        _botSpawner.BotSpawned += OnBotSpawning;
    }

    private void OnBotSpawning(Bot bot)
    {
        bot.StartedBuilding += _baseBuilder.BuildBase;
    }
}