using System;
using UnityEngine;

public class BaseSpawner : MonoBehaviour
{
    [SerializeField] private Base _sample;

    public event Action<Base> BaseSpawned;

    public Base Spawn(Vector3 position)
    {
        Base @base = Instantiate(_sample);
        @base.transform.position = position;
        BaseSpawned?.Invoke(@base);

        return @base;
    }
}