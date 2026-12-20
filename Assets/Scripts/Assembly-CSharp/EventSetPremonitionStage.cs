using UnityEngine;

public class EventSetPremonitionStage : BaseEventLogic
{
	[SerializeField]
	private int _stage;

	protected override void EventStart()
	{
		base.EventStart();
		GameManager.PremonitionStage = _stage;
		eventManager.EventComplete();
	}
}
