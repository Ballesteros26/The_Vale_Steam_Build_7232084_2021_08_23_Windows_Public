using UnityEngine;

public class EventForceEnemyAttack : BaseEventLogic
{
	public enum AttackType
	{
		Melee = 0,
		Ranged = 1
	}

	[SerializeField]
	private BaseEnemy _enemy;

	[SerializeField]
	private bool _waitForAttack = true;

	[SerializeField]
	private AttackType _attackType;

	protected override void EventStart()
	{
		if (_attackType == AttackType.Melee)
		{
			_enemy.ActionAttack();
		}
		else if (_attackType == AttackType.Ranged)
		{
			_enemy.ActionRangedAttack();
		}
	}

	protected override void EventUpdate()
	{
		if (!_waitForAttack || (_waitForAttack && !_enemy.GetAttacking()))
		{
			eventManager.EventComplete();
		}
	}
}
