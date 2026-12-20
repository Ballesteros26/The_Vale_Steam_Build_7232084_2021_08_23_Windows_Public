using UnityEngine;

public class EventEnableDisableObjects : BaseEventLogic
{
	[SerializeField]
	private GameObject[] _objects = new GameObject[0];

	[Tooltip("True to enable, false to disable")]
	[SerializeField]
	private bool _enable = true;

	protected override void EventStart()
	{
		for (int i = 0; i < _objects.Length; i++)
		{
			_objects[i].SetActive(_enable);
		}
		eventManager.EventComplete();
	}
}
