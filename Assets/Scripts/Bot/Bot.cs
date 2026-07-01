using System;
using UnityEngine;

public class Bot : MonoBehaviour
{
    [field: SerializeField] public Mover Mover { get; private set; }
    [field: SerializeField] public float InteractionDistance { get; private set; } = 1f;
    [field: SerializeField] public Transform AttachmentPoint { get; private set; }
    [field: SerializeField] public BotDetector Detector { get; private set; }
    [field: SerializeField] public float LoadingUnloadingSpeed { get; private set; } = 3;

    private BotStateMachineFactory _botStateMachineFactory;

    public event Action<Transform> GotPositionOfResource;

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
    }

    public void GoToResource(Transform resourcePosition)
    {
        GotPositionOfResource?.Invoke(resourcePosition);
    }

    public void SetBasePosition(Transform position)
    {
        BasePosition = position;
    }

    public void SetResource(Resource resource)
    {
        Resource = resource;
    }

    public void SetIsAvailable(bool value)
    {
        IsAvailable = value;
    }
}