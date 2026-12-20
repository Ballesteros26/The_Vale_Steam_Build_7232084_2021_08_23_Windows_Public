using UnityEngine;

public class EventSetEnemyBehaviour : BaseEventLogic
{
	[SerializeField]
	private BaseEnemy _enemy;

	[SerializeField]
	private BaseEnemy.eBehaviour _behaviour;

	protected override void EventUpdate()
	{
		_enemy.SetBehaviour(_behaviour);
		eventManager.EventComplete();
	}
}
