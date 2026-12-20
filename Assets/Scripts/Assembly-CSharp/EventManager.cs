using UnityEngine;

public class EventManager : MonoBehaviour
{
	private BaseEventLogic[] _eventComponents;

	private int _eventStepper;

	private bool _initialized;

	private bool _shouldStartManager;

	private bool _managerStarted;

	[SerializeField]
	private bool _looping;

	private void OnEnable()
	{
		_shouldStartManager = false;
		_managerStarted = false;
		if (_initialized)
		{
			_shouldStartManager = true;
		}
	}

	private void Start()
	{
		_eventComponents = GetComponents<BaseEventLogic>();
		_initialized = true;
		_shouldStartManager = true;
	}

	private void Update()
	{
		if (!_managerStarted && _shouldStartManager && SceneController.Initialized && !SceneController.LevelLoading)
		{
			_managerStarted = true;
			StartEventManager();
		}
	}

	private void StartEventManager()
	{
		_eventStepper = 0;
		for (int i = 0; i < _eventComponents.Length; i++)
		{
			if (_eventComponents[i].enabled)
			{
				_eventStepper = i;
				break;
			}
		}
		if (_eventStepper > 0)
		{
			Debug.LogWarning(string.Concat("EventManager: Overriding Start Event! (type: ", _eventComponents[_eventStepper].GetType(), " index: ", _eventStepper, ")"));
		}
		else if (_eventComponents.Length != 0)
		{
			_eventComponents[_eventStepper].enabled = true;
		}
	}

	public void EventComplete()
	{
		_eventComponents[_eventStepper].enabled = false;
		_eventStepper++;
		if (_eventStepper == _eventComponents.Length)
		{
			if (_looping)
			{
				StartEventManager();
			}
			else
			{
				base.gameObject.SetActive(value: false);
			}
		}
		else
		{
			_eventComponents[_eventStepper].enabled = true;
		}
	}
}
