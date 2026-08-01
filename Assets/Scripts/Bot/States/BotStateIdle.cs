using UnityEngine;

public class BotStateIdle : BotState
{
    public BotStateIdle(Bot bot) : base(bot) { }

    public override void Enter()
    {
        Bot.GotPositionOfResource += OnReceivingTargetPosition;
        Bot.Mover.SetTargetPosition(null);
        Bot.SetRequiredID(0);
        Bot.SetIsAvailable(true);
    }

    public override void Update() { }
    public override void Exit()
    {
        Bot.GotPositionOfResource -= OnReceivingTargetPosition;
        Bot.SetIsAvailable(false);
    }

    private void OnReceivingTargetPosition(Transform targetPosition)
    {
        Bot.Mover.SetTargetPosition(targetPosition);
        Bot.StateMachine.ChangeState<BotStateMoving>();
    }
}