using UnityEngine;

public class EventSetSoundState : BaseEventLogic
{
	[SerializeField]
	private string _stateGroup = "";

	[SerializeField]
	private string _soundState = "";

	protected override void EventStart()
	{
		AkSoundEngine.SetState(_stateGroup, _soundState);
		eventManager.EventComplete();
	}
}
