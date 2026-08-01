using System;
using UnityEngine;

public class BaseBuilder : MonoBehaviour
{
    [SerializeField] private RaycastHandler _raycastHandler;
    [SerializeField] private float _minimumBaseDistance = 5;
    [SerializeField] private BaseSpawner _spawner;

    private int sizeColliderArray = 30;
    private bool _isFlagTaken = false;

    private Base _sourceBase;

    public event Action FlagTaken;
    public event Action FlagPlaced;
    public event Action FlagPlacementConditionsViolated;
    public event Action ConditionsReceivingFlagViolated;

    private void Awake()
    {
        _raycastHandler.BaseSelected += TryTakeFlag;
        _raycastHandler.GroundSelected += TryPlaceFlag;
    }

    private void OnDisable()
    {
        _raycastHandler.BaseSelected -= TryTakeFlag;
        _raycastHandler.GroundSelected -= TryPlaceFlag;
    }

    public void TryTakeFlag(RaycastHit hit)
    {
        _sourceBase = null;

        if (hit.collider.TryGetComponent(out Base @base))
        {
            if (@base.Database.BuilderBot == null)
            {
                _sourceBase = @base;
                _isFlagTaken = true;
                ;
                if (@base.IsFlagPlaced == true)
                {
                    @base.RemoveFlag();
                }

                FlagTaken?.Invoke();
            }
            else
            {
                ConditionsReceivingFlagViolated?.Invoke();
            }
        }
    }

    public void TryPlaceFlag(RaycastHit hit)
    {
        Vector3 hitPoint = hit.point;

        if (hit.collider.TryGetComponent(out Ground _) && _isFlagTaken && _sourceBase != null)
        {
            if (IsBuildingNearby(hitPoint))
            {
                FlagPlacementConditionsViolated?.Invoke();
            }
            else
            {
                _sourceBase.PlaceFlag(hitPoint);
                FlagPlaced?.Invoke();
                _isFlagTaken = false;
                _sourceBase = null;
            }
        }
    }

    public bool IsBuildingNearby(Vector3 position)
    {
        bool isBuildingNearby = false;
        Collider[] colliders = new Collider[sizeColliderArray];

        int discoveredColliderCount = Physics.OverlapSphereNonAlloc(position, _minimumBaseDistance, colliders);

        for (int i = 0; i < discoveredColliderCount; i++)
        {
            if (colliders[i].TryGetComponent(out Base _) || colliders[i].TryGetComponent(out Flag _))
            {
                isBuildingNearby = true;
                break;
            }
        }

        return isBuildingNearby;
    }

    public void BuildBase(Vector3 position, Bot bot)
    {
        Base @base = _spawner.Spawn(position);
        @base.AcceptBot(bot);
    }
}