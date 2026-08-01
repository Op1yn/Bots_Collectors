using System.Collections.Generic;
using UnityEngine;

public class BotStatePickingUp : BotState
{
    private Resource _resource;

    public BotStatePickingUp(Bot bot) : base(bot) { }

    public override void Enter()
    {
        _resource = null;

        if (Bot.Detector.TryGetResources(Bot.InteractionDistance, out List<Resource> resources) && Bot.Detector.TryGetSuitableResource(resources, Bot.RequiredID, out Resource resource))
        {
            _resource = resource;
        }
        else
        {
            Bot.GoToBase();
            Bot.StateMachine.ChangeState<BotStateMoving>();
        }
    }

    public override void Update()
    {
        if (_resource != null)
        {
            _resource.transform.position = Vector3.MoveTowards(_resource.transform.position, Bot.AttachmentPoint.position, Bot.LoadingUnloadingSpeed * Time.deltaTime);

            if (Utils.IsTargetNearby(_resource.transform.position, Bot.AttachmentPoint.position, Bot.InteractionDistance))
            {
                Bot.TakeResource(_resource);
                Bot.GoToBase();
                Bot.StateMachine.ChangeState<BotStateMoving>();
            }
        }
    }
}