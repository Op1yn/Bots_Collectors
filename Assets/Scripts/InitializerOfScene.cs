using UnityEngine;

public class InitializerOfScene : MonoBehaviour
{
    [SerializeField] BaseSpawner _baseSpawner;
    [SerializeField] BotSpawner _botSpawner;

    private void Start()
    {
        Base startingBase = _baseSpawner.Spawn(Vector3.zero);
        startingBase.AcceptBot(_botSpawner.Spawn());
        startingBase.AcceptBot(_botSpawner.Spawn());
        startingBase.AcceptBot(_botSpawner.Spawn());
    }
}