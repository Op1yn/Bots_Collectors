using UnityEngine;

public class BotStateBuilding : BotState
{
    public BotStateBuilding(Bot bot) : base(bot) { }

    public override void Enter()
    {
        Bot.BaseBuilt += SetIdleState;
        Bot.NotifyConstructionStarted(GetCoordinatesBuilding());
    }

    public override void Exit()
    {
        Bot.BaseBuilt -= SetIdleState;
    }

    private Vector3 GetCoordinatesBuilding()
    {
        Bot.Detector.TryGetFlag(Bot.InteractionDistance, out Flag flag);

        return new Vector3(flag.transform.position.x, 0, flag.transform.position.z);
    }

    private void SetIdleState()
    {
        Bot.StateMachine.ChangeState<BotStateIdle>();
    }
}