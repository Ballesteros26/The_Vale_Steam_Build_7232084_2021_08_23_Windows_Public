using UnityEngine;

public class EventSetAward : BaseEventLogic
{
	[SerializeField]
	private UserStatsManager.AwardIDs _awardID;

	protected override void EventStart()
	{
		UserStatsManager.SetAward(_awardID);
		eventManager.EventComplete();
	}
}
