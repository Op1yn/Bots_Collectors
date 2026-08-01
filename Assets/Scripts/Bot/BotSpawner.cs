using System;
using UnityEngine;

public class BotSpawner : MonoBehaviour
{
    [SerializeField] private Bot _sample;
    [SerializeField] private BaseBuilder _baseBuilder;

    public event Action<Bot> BotSpawned;

    public Bot Spawn()
    {
        Bot bot = Instantiate(_sample);
        BotSpawned(bot);

        return bot;
    }
}