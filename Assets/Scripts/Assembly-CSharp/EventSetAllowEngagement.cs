using UnityEngine;

public class EventSetAllowEngagement : BaseEventLogic
{
	[SerializeField]
	private MenuMain _mainMenu;

	[SerializeField]
	private bool _allowEngagement = true;

	protected override void EventStart()
	{
		_mainMenu.AllowEngagement = _allowEngagement;
		eventManager.EventComplete();
	}
}
