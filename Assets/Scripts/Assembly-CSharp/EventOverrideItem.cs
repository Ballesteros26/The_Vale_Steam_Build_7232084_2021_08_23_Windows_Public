using UnityEngine;

public class EventOverrideItem : BaseEventLogic
{
	[SerializeField]
	private ItemStats _item;

	protected override void EventStart()
	{
		PlayerManager.Player.OverrideItem(_item);
		eventManager.EventComplete();
	}
}
