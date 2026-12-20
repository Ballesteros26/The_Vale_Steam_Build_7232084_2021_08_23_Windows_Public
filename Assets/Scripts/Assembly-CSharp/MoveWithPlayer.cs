using UnityEngine;

public class MoveWithPlayer : MonoBehaviour
{
	[SerializeField]
	private Player.eSoundSources _playerSource;

	private Transform _playerT;

	[SerializeField]
	private bool _updatePosition = true;

	[SerializeField]
	private bool _updateRotation = true;

	private void Start()
	{
		_playerT = PlayerManager.Player.SoundSource(_playerSource);
	}

	private void LateUpdate()
	{
		if (_updatePosition)
		{
			base.transform.position = _playerT.position;
		}
		if (_updateRotation)
		{
			base.transform.rotation = _playerT.rotation;
		}
	}
}
