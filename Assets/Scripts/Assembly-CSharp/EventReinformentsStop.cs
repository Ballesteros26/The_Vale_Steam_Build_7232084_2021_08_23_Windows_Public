using UnityEngine;

public class EventReinformentsStop : BaseEventLogic
{
	[SerializeField]
	private Reinforcements _reinforcements;

	protected override void EventStart()
	{
		base.EventStart();
		_reinforcements.Stop();
		eventManager.EventComplete();
	}
}
