using System.Collections.Generic;

public class BotStateMoving : BotState
{
    public BotStateMoving(Bot bot) : base(bot) { }

    public override void Enter() { }

    public override void Update()
    {
        Bot.Mover.Move();
        TryCarryResource();

        if (Utils.IsTargetNearby(Bot.transform.position, Bot.Mover.TargetPosition, Bot.InteractionDistance))
        {
            TryingChangeState();
        }
    }

    public override void Exit() { }

    private void TryingChangeState()
    {
        if (Bot.Resource == null)
        {
            if (Bot.Detector.TryGetFlag(Bot.InteractionDistance, out Flag _))
            {
                Bot.StateMachine.ChangeState<BotStateBuilding>();
            }
            else if (Bot.Detector.TryGetResources(Bot.InteractionDistance, out List<Resource> resources) && Bot.Detector.TryGetSuitableResource(resources, Bot.RequiredID, out Resource resource))
            {
                Bot.StateMachine.ChangeState<BotStatePickingUp>();
            }
            else
            {
                if (IsBaseNear())
                {
                    Bot.StateMachine.ChangeState<BotStateIdle>();
                }
                else
                {
                    Bot.GoToBase();
                }
            }
        }
        else if ((Bot.Resource != null) && IsBaseNear())
        {
            Bot.StateMachine.ChangeState<BotStateUnloading>();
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
        return Utils.IsTargetNearby(Bot.transform.position, Bot.BasePosition.position, Bot.InteractionDistance);
    }
}