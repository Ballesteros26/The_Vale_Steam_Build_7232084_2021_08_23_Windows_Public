using UnityEngine;

public class DamageTrigger : MonoBehaviour
{
	[SerializeField]
	private int _damage = 2;

	[SerializeField]
	private float _interval = 2f;

	[SerializeField]
	private bool _continuous = true;

	private float _timer;

	private bool _playerInside;

	private void OnTriggerEnter(Collider col)
	{
		if (col.tag == "Player")
		{
			_playerInside = true;
		}
	}

	private void OnTriggerExit(Collider col)
	{
		if (col.tag == "Player")
		{
			_playerInside = false;
		}
	}

	private void Update()
	{
		if (!_playerInside)
		{
			return;
		}
		_timer -= Time.deltaTime;
		if (_timer <= 0f)
		{
			PlayerManager.Player.ForceDamage(_damage);
			_timer = _interval;
			if (!_continuous)
			{
				base.gameObject.SetActive(value: false);
			}
		}
	}
}
