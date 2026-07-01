using Mono.Cecil;
using System.Collections.Generic;

public class BotStateMoving : BotState
{
    public BotStateMoving(Bot bot) : base(bot) { }

    public override void Enter() { }

    public override void Update()
    {
        Bot.Mover.Move();
        TryCarryResource();

        if (Bot.Detector.IsTargetNearby(Bot.transform, Bot.Mover.TargetPosition, Bot.InteractionDistance))
        {
            TryingChangeState();
        }
    }

    public override void Exit() { }

    private void TryingChangeState()
    {
        if ((Bot.Resource != null) && IsBaseNear())
        {
            Bot.StateMachine.ChangeState<BotStateUnloading>();
        }
        else if (Bot.Detector.TryGetResources(Bot.InteractionDistance, out List<Resource> resources) && Bot.Detector.TryGetSuitableResource(resources, Bot.Mover.TargetPosition, out Resource _))
        {
            Bot.StateMachine.ChangeState<BotStatePickingUp>();
        }
    }

    public void TryCarryResource()
    {
        if (Bot.Resource != null)
        {
            Bot.Resource.transform.position = Bot.AttachmentPoint.position;
            Bot.Resource.transform.rotation = Bot.AttachmentPoint.rotation;
        }
    }

    private bool IsBaseNear()
    {
        return Bot.Detector.IsTargetNearby(Bot.transform, Bot.BasePosition, Bot.InteractionDistance);
    }
}