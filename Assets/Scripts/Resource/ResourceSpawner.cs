using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ResourceSpawner : MonoBehaviour
{
    [SerializeField] private int _poolCapacity = 5;
    [SerializeField] private int _poolMaximumSize = 10;
    [SerializeField] private Resource _sample;
    [SerializeField] private float _spawnRate = 1f;
    [SerializeField] private Collider _spawnArea;

    private Bounds _spawnBoundaries;
    private Coroutine _startTimerCoroutine;
    private List<Resource> _allResources;
    private Quaternion _spawnRotation = Quaternion.Euler(0, 0, 90);
    private WaitForSeconds _waiting;
    private int _lastAssignedID = 0;

    public ObjectPool<Resource> Pool { get; private set; }

    private void Awake()
    {
        _waiting = new WaitForSeconds(_spawnRate);
        _allResources = new List<Resource>();

        _spawnBoundaries = _spawnArea.bounds;

        Pool = new ObjectPool<Resource>(
            createFunc: () => InstantiateObject(),
            actionOnGet: resource => resource.gameObject.SetActive(true),
            actionOnRelease: resource => resource.gameObject.SetActive(false),
            actionOnDestroy: resource => Destroy(resource),
            collectionCheck: true,
            defaultCapacity: _poolCapacity,
            maxSize: _poolMaximumSize
            );
    }

    private void Start()
    {
        _startTimerCoroutine = StartCoroutine(Spawn());
    }

    private void OnDisable()
    {
        if (_startTimerCoroutine != null)
            StopCoroutine(_startTimerCoroutine);

        UnsubscribeFromAllResources();
    }

    private IEnumerator Spawn()
    {
        while (enabled)
        {
            Resource resource = Pool.Get();
            Initialize(resource);

            yield return _waiting;
        }
    }

    private void Initialize(Resource resource)
    {
        resource.transform.position = GetSpawnPosition();
        resource.transform.rotation = _spawnRotation;
        resource.MakeAvailable();
    }

    private Resource InstantiateObject()
    {
        Resource resource = Instantiate(_sample);
        _allResources.Add(resource);
        resource.Delivered += ReturnToPool;
        resource.SetID(_lastAssignedID++);
        return resource;
    }

    private Vector3 GetSpawnPosition()
    {
        return new Vector3(
            Random.Range(_spawnBoundaries.min.x, _spawnBoundaries.max.x),
            Random.Range(_spawnBoundaries.min.y, _spawnBoundaries.max.y),
            Random.Range(_spawnBoundaries.min.z, _spawnBoundaries.max.z));
    }

    private void ReturnToPool(Resource resource)
    {
        Pool.Release(resource);
    }

    private void UnsubscribeFromAllResources()
    {
        for (int i = 0; i < _allResources.Count; i++)
        {
            _allResources[i].Delivered -= ReturnToPool;
        }
    }
}