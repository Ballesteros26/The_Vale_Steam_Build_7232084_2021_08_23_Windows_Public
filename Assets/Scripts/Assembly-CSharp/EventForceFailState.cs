public class EventForceFailState : BaseEventLogic
{
	protected override void EventStart()
	{
		PlayerManager.Player.ForceFailState();
		eventManager.EventComplete();
	}
}
