using UnityEngine;

public class EventMoveMover : BaseEventLogic
{
	[SerializeField]
	private Mover _mover;

	[SerializeField]
	private Transform _destination;

	[SerializeField]
	private float _moveSpeed = 3f;

	[SerializeField]
	private float _fadeTime;

	[SerializeField]
	private bool _waitTillDestinationReached;

	protected override void EventStart()
	{
		base.EventStart();
		_mover.MoveToPostion(_destination.position, _moveSpeed, _fadeTime);
	}

	protected override void EventUpdate()
	{
		if (!_waitTillDestinationReached || (_waitTillDestinationReached && !_mover.Moving))
		{
			eventManager.EventComplete();
		}
	}
}
