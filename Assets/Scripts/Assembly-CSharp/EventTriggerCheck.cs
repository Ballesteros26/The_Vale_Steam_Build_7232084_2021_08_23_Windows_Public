using UnityEngine;

public class EventTriggerCheck : BaseEventLogic
{
	[SerializeField]
	private Zone _zoneToCheck;

	protected override void EventStart()
	{
		if (_zoneToCheck != null)
		{
			_zoneToCheck.Collider.enabled = true;
		}
	}

	protected override void EventUpdate()
	{
		if ((bool)_zoneToCheck && _zoneToCheck.PlayerInside)
		{
			Debug.Log("EventTriggerCheck is DONE! Disabling itself!");
			eventManager.EventComplete();
		}
	}
}
