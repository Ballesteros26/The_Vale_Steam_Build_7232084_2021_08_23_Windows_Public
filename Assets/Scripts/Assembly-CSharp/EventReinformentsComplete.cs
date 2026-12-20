using UnityEngine;

public class EventReinformentsComplete : BaseEventLogic
{
	[SerializeField]
	private Reinforcements _reinforcements;

	protected override void EventUpdate()
	{
		if (_reinforcements.Complete())
		{
			eventManager.EventComplete();
		}
	}
}
