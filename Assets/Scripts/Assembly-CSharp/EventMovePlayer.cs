using UnityEngine;

public class EventMovePlayer : BaseEventLogic
{
	[SerializeField]
	private float _moveSpeed = 2f;

	[SerializeField]
	private float _rotateSpeed = 70f;

	[SerializeField]
	private float _stepDistance = 0.7f;

	[SerializeField]
	private Character.eMoveType _moveType;

	[SerializeField]
	private Transform _destination;

	[SerializeField]
	private bool _waitTillDestinationReached;

	protected override void EventStart()
	{
		base.EventStart();
		PlayerManager.Player.CinemaMove.Request = true;
		PlayerManager.Player.CinemaMove.MaxMoveSpeed = _moveSpeed;
		PlayerManager.Player.CinemaMove.CurrentSpeed = 0f;
		PlayerManager.Player.CinemaMove.RotateSpeed = _rotateSpeed;
		PlayerManager.Player.CinemaMove.StepDistance = _stepDistance;
		PlayerManager.Player.CinemaMove.MoveType = _moveType;
		PlayerManager.Player.CinemaMove.Destination = _destination;
	}

	protected override void EventUpdate()
	{
		if (!_waitTillDestinationReached || (_waitTillDestinationReached && !PlayerManager.Player.CinemaMove.Request))
		{
			eventManager.EventComplete();
		}
	}
}
