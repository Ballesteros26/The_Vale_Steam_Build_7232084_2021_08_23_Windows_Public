using UnityEngine;

public abstract class BaseEventLogic : MonoBehaviour
{
	private enum eState
	{
		Delay = 0,
		Update = 1
	}

	[SerializeField]
	protected string description = "";

	[Tooltip("Used to delay this event script from starting.")]
	[SerializeField]
	private float delay;

	private float _delayTimer;

	protected EventManager eventManager;

	private eState _state;

	public bool Played { get; private set; }

	protected virtual void EventStart()
	{
	}

	protected virtual void EventUpdate()
	{
	}

	protected virtual void EventOnEnable()
	{
	}

	protected virtual void EventOnDisable()
	{
	}

	private void Reset()
	{
		base.enabled = false;
	}

	private void OnEnable()
	{
		if (!eventManager)
		{
			eventManager = GetComponent<EventManager>();
			if (!eventManager)
			{
				Debug.LogError(string.Concat(GetType(), " on ", base.name, ": Can't find event manager!"));
			}
		}
		_delayTimer = delay;
		_state = eState.Delay;
		Played = false;
		EventOnEnable();
	}

	private void OnDisable()
	{
		Played = true;
		EventOnDisable();
	}

	private void Update()
	{
		if (!(Time.deltaTime > 0f))
		{
			return;
		}
		if (_state == eState.Delay)
		{
			_delayTimer -= Time.deltaTime;
			if (_delayTimer <= 0f)
			{
				EventStart();
				_state = eState.Update;
			}
		}
		else if (_state == eState.Update)
		{
			EventUpdate();
		}
	}
}
