using UnityEngine;

public class EventSetHuntingTransitionAudio : BaseEventLogic
{
	[SerializeField]
	private bool _set;

	protected override void EventStart()
	{
		PlayerManager.HuntingTransitionAudio = _set;
		eventManager.EventComplete();
	}
}
