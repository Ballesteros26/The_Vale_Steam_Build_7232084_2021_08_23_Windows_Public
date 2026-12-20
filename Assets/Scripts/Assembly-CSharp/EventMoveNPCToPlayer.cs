using UnityEngine;

public class EventMoveNPCToPlayer : BaseEventLogic
{
	public Player.eSoundSources sourceOverride;

	[SerializeField]
	private NPC _npc;

	[SerializeField]
	private Character.eMoveType _moveType;

	[SerializeField]
	private bool _waitTillDestinationReached;

	[SerializeField]
	private bool _useSmoothStep = true;

	protected override void EventStart()
	{
		base.EventStart();
		if (sourceOverride == Player.eSoundSources.None)
		{
			_npc.MoveToPostion(PlayerManager.Player.transform.position, _moveType, _useSmoothStep);
			return;
		}
		Vector3 position = PlayerManager.Player.SoundSource(sourceOverride).position;
		position.y = PlayerManager.Player.transform.position.y;
		_npc.MoveToPostion(position, _moveType, _useSmoothStep);
	}

	protected override void EventUpdate()
	{
		if (!_waitTillDestinationReached || (_waitTillDestinationReached && !_npc.Moving))
		{
			eventManager.EventComplete();
		}
	}
}
