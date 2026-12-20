public class EventGiveFullMana : BaseEventLogic
{
	protected override void EventStart()
	{
		PlayerManager.Player.GiveFullMana();
		eventManager.EventComplete();
	}
}
