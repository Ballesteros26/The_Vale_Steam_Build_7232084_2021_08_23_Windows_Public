using UnityEngine;

public class EventTeleportObject : BaseEventLogic
{
	[SerializeField]
	private GameObject _object;

	[SerializeField]
	private Transform _teleport;

	protected override void EventStart()
	{
		_object.transform.position = _teleport.transform.position;
		_object.transform.rotation = _teleport.transform.rotation;
		eventManager.EventComplete();
	}
}
