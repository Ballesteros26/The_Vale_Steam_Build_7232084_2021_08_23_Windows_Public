using UnityEngine;

public class EventSetEnemyCounter : BaseEventLogic
{
	[SerializeField]
	private BaseEnemy _enemy;

	[SerializeField]
	[Range(0f, 1f)]
	private float _counterChance = 1f;

	protected override void EventUpdate()
	{
		_enemy.EnemyCounterChance = _counterChance;
		eventManager.EventComplete();
	}
}
