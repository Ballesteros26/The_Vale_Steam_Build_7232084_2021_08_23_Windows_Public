public class EventForceFlamingSwordSounds : BaseEventLogic
{
	protected override void EventStart()
	{
		PlayerManager.Player.ForceFlamingSwordSounds();
		eventManager.EventComplete();
	}
}
