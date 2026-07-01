public class BotState
{
    public Bot Bot { get; private set; }

    public BotState(Bot bot)
    {
        Bot = bot;
    }

    public virtual void Enter() { }
    public virtual void Update() { }
    public virtual void Exit() { }
}
