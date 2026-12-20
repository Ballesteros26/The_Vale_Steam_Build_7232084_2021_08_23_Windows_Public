using UnityEngine;

public class HuntingPlayerState : PlayerState
{
	private float _bowCooldown;

	private bool _drawingBow;

	private float _drawingBowTimer;

	public override void EnterState()
	{
		_player.PlayerWeapon.enabled = false;
		_player.Shield.enabled = false;
		_player.enableSword = false;
		_player.enableShield = false;
		_player.enableBow = true;
		_bowCooldown = 0f;
		_drawingBow = false;
		if ((bool)_player.WeaponRangedStats && PlayerManager.HuntingTransitionAudio)
		{
			SoundManager.PlaySound(_player.WeaponRangedStats.Nock, GetInstanceID(), _player.Shield.transform);
		}
	}

	public override void ExitState()
	{
	}

	public override void UpdateState()
	{
		base.UpdateState();
		_bowCooldown = Mathf.Max(0f, _bowCooldown - Time.deltaTime);
		if (!_player.DisableMove)
		{
			_player.UpdateMovement(InputManager.PlayerMove.ReadValue<Vector2>(), InputManager.PlayerAttack.ReadValue<Vector2>());
		}
		if (_bowCooldown <= 0f)
		{
			CheckAttack();
		}
	}

	private void CheckAttack()
	{
		if (InputManager.PlayerRangedFire.ReadValue<float>() > 0f)
		{
			if (!_drawingBow)
			{
				SoundManager.PlaySound(_player.WeaponRangedStats.Draw, GetInstanceID(), _player.Shield.transform);
				_drawingBow = true;
			}
			_drawingBowTimer += Time.deltaTime;
			return;
		}
		if (_drawingBow)
		{
			SoundManager.StopSound(_player.WeaponRangedStats.Draw, GetInstanceID());
			_drawingBow = false;
			if (_drawingBowTimer >= _player.WeaponRangedStats.DrawThreshold)
			{
				Vector2 vector = InputManager.PlayerAttack.ReadValue<Vector2>();
				Quaternion rotation = base.transform.rotation;
				if ((vector.x != 0f) | (vector.y != 0f))
				{
					float num = Mathf.Atan2(vector.x, vector.y);
					float num2 = 57.29578f * num;
					float y = base.transform.rotation.eulerAngles.y;
					rotation.eulerAngles = new Vector3(0f, y + num2, 0f);
				}
				ProjectileManager.ShootProjectile(base.transform.position, rotation, _player, _player.WeaponRangedStats);
				SoundManager.PlaySound(_player.WeaponRangedStats.Nock, GetInstanceID(), _player.Shield.transform);
				_bowCooldown = _player.WeaponRangedStats.ReloadTime;
			}
			else
			{
				SoundManager.PlaySound(_player.WeaponRangedStats.Cancel, GetInstanceID(), _player.Shield.transform);
			}
		}
		_drawingBowTimer = 0f;
	}
}
