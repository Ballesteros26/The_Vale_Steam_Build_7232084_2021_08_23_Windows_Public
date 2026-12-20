using UnityEngine;
using UnityEngine.Events;

public class EventUnityEvent : BaseEventLogic
{
	[SerializeField]
	private UnityEvent _event;

	protected override void EventStart()
	{
		_event?.Invoke();
		eventManager.EventComplete();
	}
}
