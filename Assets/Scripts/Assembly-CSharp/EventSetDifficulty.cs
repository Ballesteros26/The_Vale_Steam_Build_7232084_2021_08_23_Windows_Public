using UnityEngine;

public class EventSetDifficulty : BaseEventLogic
{
	[SerializeField]
	private CombatManager.Difficulties _difficulty;

	protected override void EventStart()
	{
		CombatManager.Difficulty = _difficulty;
		eventManager.EventComplete();
	}
}
