using UnityEngine;

public class EventSquadComplete : BaseEventLogic
{
	[SerializeField]
	private Squad _squad;

	protected override void EventUpdate()
	{
		if (_squad.Complete())
		{
			eventManager.EventComplete();
		}
	}
}
