using UnityEngine;

public class EventDelay : BaseEventLogic
{
	protected override void EventStart()
	{
		Debug.Log("Event Delay - Description = " + description);
		eventManager.EventComplete();
	}
}
