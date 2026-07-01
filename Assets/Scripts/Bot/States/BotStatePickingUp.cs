using Mono.Cecil;
using System.Collections.Generic;
using UnityEngine;

public class BotStatePickingUp : BotState
{
    private Resource _resource;

    public BotStatePickingUp(Bot bot) : base(bot) { }

    public override void Enter()
    {
        _resource = null;

        if (Bot.Detector.TryGetResources(Bot.InteractionDistance, out List<Resource> resources) && Bot.Detector.TryGetSuitableResource(resources, Bot.Mover.TargetPosition, out Resource resource))
        {
            _resource = resource;
        }
    }

    public override void Update()
    {
        if (_resource != null)
        {
            _resource.transform.position = Vector3.MoveTowards(_resource.transform.position, Bot.AttachmentPoint.position, Bot.LoadingUnloadingSpeed * Time.deltaTime);

            if (Bot.Detector.IsTargetNearby(_resource.transform, Bot.AttachmentPoint, Bot.InteractionDistance))
            {
                Bot.SetResource(_resource);
                Bot.Mover.SetTargetPosition(Bot.BasePosition);
                Bot.StateMachine.ChangeState<BotStateMoving>();
            }
        }
    }

    public override void Exit() { }
}