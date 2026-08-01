public class BotStateMachineFactory
{
    private BotStateMachine _stateMachine;

    public BotStateMachineFactory(Bot bot)
    {
        _stateMachine = new BotStateMachine();

        _stateMachine.AddState(new BotStateIdle(bot));
        _stateMachine.AddState(new BotStateMoving(bot));
        _stateMachine.AddState(new BotStateBuilding(bot));
        _stateMachine.AddState(new BotStatePickingUp(bot));
        _stateMachine.AddState(new BotStateUnloading(bot));
    }

    public BotStateMachine GatStateMachine()
    {
        return _stateMachine;
    }
}