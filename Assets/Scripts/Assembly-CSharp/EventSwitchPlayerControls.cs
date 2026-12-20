using UnityEngine;

public class EventSwitchPlayerControls : BaseEventLogic
{
	[SerializeField]
	private ControlType _controlType;

	protected override void EventStart()
	{
		PlayerManager.SwitchControlType(_controlType);
		eventManager.EventComplete();
	}
}
