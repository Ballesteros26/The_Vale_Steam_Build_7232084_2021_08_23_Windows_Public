using UnityEngine;

public class OneShotDamageTrigger : MonoBehaviour
{
	[SerializeField]
	private int _damage = 2;

	[SerializeField]
	private bool _damagePlayer;

	[SerializeField]
	private bool _damageEnemy;

	private void OnTriggerEnter(Collider col)
	{
		Character component = col.GetComponent<Character>();
		if ((bool)component)
		{
			if (_damagePlayer && component is Player)
			{
				component.ForceDamage(_damage);
			}
			if (_damageEnemy && component is BaseEnemy)
			{
				component.ForceDamage(_damage);
			}
		}
	}
}
