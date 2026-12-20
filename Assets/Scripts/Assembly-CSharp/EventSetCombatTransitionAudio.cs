using UnityEngine;

public class EventSetCombatTransitionAudio : BaseEventLogic
{
	[SerializeField]
	private bool _set;

	protected override void EventStart()
	{
		CombatManager.CombatTransitionAudio = _set;
		eventManager.EventComplete();
	}
}
