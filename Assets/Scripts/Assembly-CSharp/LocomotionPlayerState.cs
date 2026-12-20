using UnityEngine;

public class LocomotionPlayerState : PlayerState
{
	public override void EnterState()
	{
		_player.enableSword = false;
		_player.enableShield = false;
		_player.Shield.enabled = false;
	}

	public override void UpdateState()
	{
		base.UpdateState();
		if (!_player.DisableMove)
		{
			_player.UpdateMovement(InputManager.PlayerMove.ReadValue<Vector2>(), InputManager.PlayerAttack.ReadValue<Vector2>());
		}
	}
}
