using UnityEngine;

public class EventMoveEnemy : BaseEventLogic
{
	[SerializeField]
	private BaseEnemy _enemy;

	[SerializeField]
	private bool _waitTillDestinationReached = true;

	[SerializeField]
	private Character.eMoveType _moveType;

	[SerializeField]
	private CombatManager.eSlot _moveMeleeSlot;

	public GameObject customLocation;

	protected override void EventStart()
	{
		base.EventStart();
		if ((bool)customLocation)
		{
			_enemy.ActionMoveToPos(customLocation.transform.position, _moveType);
		}
		else if (_moveMeleeSlot != CombatManager.eSlot.None)
		{
			if (CombatManager.CheckMeleeSlotOpen(_moveMeleeSlot))
			{
				_enemy.ActionMoveToPos(_moveMeleeSlot, _moveType);
				return;
			}
			Debug.LogError(string.Concat("Slot ", _moveMeleeSlot, " is not open for ", _enemy.name));
		}
		else
		{
			Debug.LogError("EventMoveEnemy - No custom location or valid melee slot!");
		}
	}

	protected override void EventUpdate()
	{
		if (!_waitTillDestinationReached || (_waitTillDestinationReached && !_enemy.GetMoving()))
		{
			eventManager.EventComplete();
		}
	}
}
