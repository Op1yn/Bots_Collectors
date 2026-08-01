using UnityEngine;

public class BotStateUnloading : BotState
{
    private ResourceReceiver _resourceReceiver;

    public BotStateUnloading(Bot bot) : base(bot) { }

    public override void Enter()
    {
        if (Bot.Detector.TryGetResourceReceiver(Bot.InteractionDistance, out ResourceReceiver resourceReceiver))
        {
            _resourceReceiver = resourceReceiver;
        }
    }

    public override void Update()
    {
        Bot.Resource.transform.position = Vector3.MoveTowards(Bot.Resource.transform.position, Bot.BasePosition.position, Bot.LoadingUnloadingSpeed * Time.deltaTime);

        if (_resourceReceiver != null)
        {
            if (Utils.IsTargetNearby(Bot.Resource.transform.position, Bot.BasePosition.position, _resourceReceiver.AcceptanceRadius))
            {
                _resourceReceiver.AcceptResource(Bot.Resource);
                Bot.RemoveResource();
                SetIdleState();
            }
        }
    }

    public override void Exit()
    {
        _resourceReceiver = null;
    }

    private void SetIdleState()
    {
        Bot.StateMachine.ChangeState<BotStateIdle>();
    }
}