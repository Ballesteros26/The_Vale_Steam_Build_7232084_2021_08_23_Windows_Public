using UnityEngine;

public class EventGiveItem : BaseEventLogic
{
	[SerializeField]
	private ItemStats _item;

	protected override void EventStart()
	{
		PlayerManager.Player.GiveItem(_item);
		eventManager.EventComplete();
	}
}
