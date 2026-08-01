using System;
using UnityEngine;

public class Bot : MonoBehaviour
{
    [field: SerializeField] public Mover Mover { get; private set; }
    [field: SerializeField] public float InteractionDistance { get; private set; } = 1f;
    [field: SerializeField] public Transform AttachmentPoint { get; private set; }
    [field: SerializeField] public BotDetector Detector { get; private set; }
    [field: SerializeField] public float LoadingUnloadingSpeed { get; private set; } = 3;
    [field: SerializeField] public int RequiredID { get; private set; }

    private BotStateMachineFactory _botStateMachineFactory;

    public event Action<Transform> GotPositionOfResource;
    public event Action<Vector3, Bot> StartedBuilding;
    public event Action BaseBuilt;

    public BotStateMachine StateMachine { get; private set; }
    public bool IsAvailable { get; private set; } = true;
    public Resource Resource { get; private set; } = null;
    public Transform BasePosition { get; private set; }

    private void Awake()
    {
        _botStateMachineFactory = new BotStateMachineFactory(this);
        StateMachine = _botStateMachineFactory.GatStateMachine();

        StateMachine.ChangeState<BotStateIdle>();
    }

    private void Update()
    {
        StateMachine?.Update();
    }

    private void OnDisable()
    {
        GotPositionOfResource = null;
        StartedBuilding = null;
    }

    public void GoToTargetPosition(Transform resourcePosition)
    {
        GotPositionOfResource?.Invoke(resourcePosition);
    }

    public void SetBasePosition(Transform position)
    {
        BasePosition = position;
    }

    public void TakeResource(Resource resource)
    {
        Resource = resource;
    }

    public void RemoveResource()
    {
        Resource = null;
    }

    public void SetIsAvailable(bool value)
    {
        IsAvailable = value;
    }

    public void NotifyConstructionStarted(Vector3 position)
    {
        StartedBuilding?.Invoke(position, this);
        BaseBuilt?.Invoke();
    }

    public void GoToBase()
    {
        RequiredID = 0;
        Mover.SetTargetPosition(BasePosition);
    }

    public void SetRequiredID(int ID)
    {
        RequiredID = ID;
    }
}