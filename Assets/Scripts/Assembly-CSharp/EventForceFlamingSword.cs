public class EventForceFlamingSword : BaseEventLogic
{
	protected override void EventStart()
	{
		PlayerManager.Player.ForceFlamingSword();
		eventManager.EventComplete();
	}
}
