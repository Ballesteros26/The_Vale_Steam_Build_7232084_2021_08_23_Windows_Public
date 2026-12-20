using UnityEngine;

public class EventSetPlayerGender : BaseEventLogic
{
	[SerializeField]
	private Player.eGender _gender;

	protected override void EventStart()
	{
		PlayerManager.Player.Gender = _gender;
		eventManager.EventComplete();
	}
}
