public class EventIncreaseTaskCompleteCount : BaseEventLogic
{
	protected override void EventStart()
	{
		PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.TaskComplete);
		eventManager.EventComplete();
	}
}
