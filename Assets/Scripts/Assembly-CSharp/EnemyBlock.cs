using UnityEngine;

public class EnemyBlock : MonoBehaviour
{
	[SerializeField]
	private BaseEnemy _enemy;

	private void Awake()
	{
		if (_enemy == null)
		{
			Debug.LogError("Block has no enemy assigned for " + base.name);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!_enemy.Dead)
		{
			WeaponMelee component = other.GetComponent<WeaponMelee>();
			if ((bool)component && component.Faction != _enemy.Faction)
			{
				_enemy.NotifyBlock(component);
			}
		}
	}
}
