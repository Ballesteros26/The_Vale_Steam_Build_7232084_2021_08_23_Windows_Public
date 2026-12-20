using UnityEngine;

public class EventStateHitCounter : BaseEventLogic
{
	[Tooltip("Input how many times the enemy needs to be hit before this event is finished")]
	public int hitCounter;

	[Tooltip("Before moving to next event this timer must reach 0")]
	public float waitBeforeMovingToNextEvent;

	[SerializeField]
	private Uncle _uncle;

	protected override void EventStart()
	{
		base.EventStart();
		_uncle.TutorialHitCount = hitCounter;
	}

	protected override void EventUpdate()
	{
		if (_uncle.TutorialHitCount <= 0 && waitBeforeMovingToNextEvent <= 0f)
		{
			eventManager.EventComplete();
		}
		else if (_uncle.TutorialHitCount <= 0 && waitBeforeMovingToNextEvent > 0f)
		{
			waitBeforeMovingToNextEvent -= Time.deltaTime;
		}
	}
}
