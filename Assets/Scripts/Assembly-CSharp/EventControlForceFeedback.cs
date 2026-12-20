using UnityEngine;

public class EventControlForceFeedback : BaseEventLogic
{
	private enum eControl
	{
		Play = 0,
		Stop = 1
	}

	[SerializeField]
	private ForceFeedback _forceFeedback;

	[SerializeField]
	private eControl _control;

	protected override void EventStart()
	{
		base.EventStart();
		if (_control == eControl.Play)
		{
			InputManager.SetRumble(_forceFeedback);
		}
		else if (_control == eControl.Stop)
		{
			InputManager.StopRumble(_forceFeedback);
		}
		eventManager.EventComplete();
	}
}
