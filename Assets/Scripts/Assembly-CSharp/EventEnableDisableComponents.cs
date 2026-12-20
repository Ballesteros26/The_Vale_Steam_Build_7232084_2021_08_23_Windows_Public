using UnityEngine;

public class EventEnableDisableComponents : BaseEventLogic
{
	[SerializeField]
	private MonoBehaviour[] _components = new MonoBehaviour[0];

	[Tooltip("True to enable, false to disable")]
	[SerializeField]
	private bool _enable = true;

	protected override void EventStart()
	{
		for (int i = 0; i < _components.Length; i++)
		{
			_components[i].enabled = _enable;
		}
		eventManager.EventComplete();
	}
}
