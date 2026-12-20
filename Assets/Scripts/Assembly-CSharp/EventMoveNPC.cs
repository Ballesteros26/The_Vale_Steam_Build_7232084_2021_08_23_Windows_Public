using UnityEngine;

public class EventMoveNPC : BaseEventLogic
{
	[SerializeField]
	private NPC _npc;

	[SerializeField]
	private Transform _destination;

	[SerializeField]
	private Character.eMoveType _moveType;

	[SerializeField]
	private bool _waitTillDestinationReached;

	[SerializeField]
	private bool _useSmoothStep = true;

	protected override void EventStart()
	{
		base.EventStart();
		_npc.MoveToPostion(_destination.position, _moveType, _useSmoothStep);
	}

	protected override void EventUpdate()
	{
		if (!_waitTillDestinationReached || (_waitTillDestinationReached && !_npc.Moving))
		{
			eventManager.EventComplete();
		}
	}
}
