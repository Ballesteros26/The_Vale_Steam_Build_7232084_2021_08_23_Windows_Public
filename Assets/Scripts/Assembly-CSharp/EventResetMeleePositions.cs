using UnityEngine;

public class EventResetMeleePositions : BaseEventLogic
{
	protected override void EventStart()
	{
		base.EventStart();
		Debug.LogWarning("EventResetMeleePositions is not necessary since we now always reset the melee positions. Remove this event.");
		eventManager.EventComplete();
	}
}
