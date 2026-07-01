using UnityEngine;

public class BotStateIdle : BotState
{
    public BotStateIdle(Bot bot) : base(bot) { }

    public override void Enter()
    {
        Bot.GotPositionOfResource += OnResourceCoordinatesReceived;
        Bot.Mover.SetTargetPosition(null);
        Bot.SetIsAvailable(true);
    }

    public override void Update() { }
    public override void Exit()
    {
        Bot.GotPositionOfResource -= OnResourceCoordinatesReceived;
        Bot.SetIsAvailable(false);
    }

    private void OnResourceCoordinatesReceived(Transform targetPosition)
    {
        Bot.Mover.SetTargetPosition(targetPosition);
        Bot.StateMachine.ChangeState<BotStateMoving>();
    }
}