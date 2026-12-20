using UnityEngine;

public class EventReactToPlayer : BaseEventLogic
{
	public enum CountStart
	{
		Event = 0,
		Scene = 1
	}

	[SerializeField]
	private PlayerManager.eReactEvent _event;

	[SerializeField]
	private int _eventCount = 1;

	private int _cachedEventCount;

	[SerializeField]
	private bool _useExactCount;

	[SerializeField]
	private CountStart _countStart;

	private int CurrentEventCount => PlayerManager.ReactionCount(_event);

	protected override void EventStart()
	{
		base.EventStart();
		if (_countStart == CountStart.Event)
		{
			_cachedEventCount = CurrentEventCount;
		}
		else if (_countStart == CountStart.Scene)
		{
			_cachedEventCount = 0;
		}
	}

	protected override void EventUpdate()
	{
		int num = CurrentEventCount - _cachedEventCount;
		if (_useExactCount)
		{
			if (num == _eventCount)
			{
				eventManager.EventComplete();
			}
		}
		else if (num >= _eventCount)
		{
			eventManager.EventComplete();
		}
	}
}
