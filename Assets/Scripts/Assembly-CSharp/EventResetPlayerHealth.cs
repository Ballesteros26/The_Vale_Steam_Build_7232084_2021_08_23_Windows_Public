public class EventResetPlayerHealth : BaseEventLogic
{
	protected override void EventStart()
	{
		PlayerManager.Player.ResetHealth();
		eventManager.EventComplete();
	}
}
