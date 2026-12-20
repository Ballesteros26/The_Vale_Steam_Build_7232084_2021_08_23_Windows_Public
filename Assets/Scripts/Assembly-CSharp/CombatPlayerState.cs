using UnityEngine;

public class CombatPlayerState : PlayerState
{
	private bool _attackReset;

	private float _flamingSwordTimer;

	private bool _flamingSwordForced;

	private float _fireWallQueueTimer;

	private bool _wasSwinging;

	[SerializeField]
	[Range(0f, 180f)]
	private float _shieldClampAngle = 90f;

	[SerializeField]
	[Range(0f, 180f)]
	private float _weaponClampAngle = 45f;

	[Header("Stamina")]
	[Tooltip("value * deltaTime")]
	[SerializeField]
	private float _staminaRecovery = 0.5f;

	private float _stamina;

	[SerializeField]
	private float _chargeRecovery = 0.5f;

	private float _charge;

	[SerializeField]
	private float _exhaustionDuration = 4f;

	private float _exhuastionTimer;

	private float _allowSwingTimer;

	[Header("Heavy Attack")]
	[SerializeField]
	private float _heavyChargeTime = 1.5f;

	[SerializeField]
	private float _heavySwingWindow = 0.5f;

	private float _heavyChargingTimer;

	private float _heavyNotChargingTimer;

	private bool _heavyChargeReady;

	[SerializeField]
	[Range(0f, 180f)]
	private float _heavyChargeThreshold = 135f;

	private bool HasMaxMana => _player.Mana == _player.MaxMana;

	public override void EnterState()
	{
		_player.enableSword = true;
		_player.enableShield = true;
		_player.PlayerWeapon.enabled = true;
		_player.Shield.enabled = true;
		_player.enableBow = false;
		_player.Mana = 0;
		_wasSwinging = false;
		_stamina = 0f;
		_charge = 0f;
		_exhuastionTimer = 0f;
		_allowSwingTimer = 0f;
		_heavyChargingTimer = 0f;
		_flamingSwordForced = false;
		_flamingSwordTimer = 0f;
	}

	public override void ExitState()
	{
		_player.OverrideFireSwordTier = 0;
		_player.PlayerWeapon.DamangeBonus = 0;
		_player.PlayerWeapon.CriticalBonus = 0f;
		_stamina = 0f;
		_charge = 0f;
		ManaConsume();
		_player.StopHeavyBreathing();
		SoundManager.StopSound(_player.FireSwordStats.OnFireSound, GetInstanceID(), _player.FireSwordStats.OnFireFadeOutTime);
		SoundManager.StopSound(_player.FireSwordStats.HighestOnFireSound, GetInstanceID(), _player.FireSwordStats.OnFireFadeOutTime);
		if (_player.Shield.ShieldRaised)
		{
			_player.Shield.LowerShield(playLowerSound: false);
		}
	}

	public override void NotifyHitOpponent()
	{
		IncreaseMana(_player.RelicStats.HitManaValue);
	}

	public override void NotifyBlocked()
	{
		IncreaseMana(_player.RelicStats.BlockManaValue);
	}

	public override void NotifyGiveFullMana()
	{
		IncreaseMana(_player.MaxMana);
	}

	public override void NotifyForceFlamingSwordSounds()
	{
		SoundManager.PlaySound(_player.FireSwordStats.HighestIgniteSound, GetInstanceID(), _player.PlayerWeapon.SoundSource);
		SoundManager.PlaySound(_player.FireSwordStats.HighestOnFireSound, GetInstanceID(), _player.PlayerWeapon.SoundSource);
	}

	public override void NotifyForceFlamingSword()
	{
		_player.OverrideFireSwordTier = _player.FireSwordStats.MaxTier;
		FireSwordActivate(forced: true);
	}

	public override void UpdateState()
	{
		bool heavyCharge = false;
		if (!_player.PlayerWeapon.Swinging)
		{
			_stamina = Mathf.Max(0f, _stamina - _staminaRecovery * Time.deltaTime);
			_charge = Mathf.Max(0f, _charge - _chargeRecovery * Time.deltaTime);
		}
		_exhuastionTimer = Mathf.Clamp(_exhuastionTimer - Time.deltaTime, 0f, _exhaustionDuration);
		_allowSwingTimer = Mathf.Max(_allowSwingTimer - Time.deltaTime, 0f);
		if (_exhuastionTimer > 0f)
		{
			_player.Exhausted = true;
		}
		else
		{
			_player.Exhausted = false;
		}
		if (_player.enableBow)
		{
			ControlBow();
			return;
		}
		if ((bool)_player.ShieldStats && !_player.ShieldStats.Unusable)
		{
			if (_player.enableShield)
			{
				if (!_player.PlayerWeapon.Swinging)
				{
					ControlShield();
				}
			}
			else
			{
				_player.Shield.LowerShield();
			}
		}
		if (_exhuastionTimer == 0f && _player.enableSword && !_player.AttackInterrupted)
		{
			ControlSword(ref heavyCharge);
		}
		if (heavyCharge)
		{
			if (_heavyChargingTimer == 0f && (bool)_player.VoiceSet.heavyWindup)
			{
				SoundManager.StopSound(_player.ArmourSet.fastPreAttack, GetInstanceID());
				SoundManager.PlaySound(_player.ArmourSet.fastPreAttack, GetInstanceID(), _player.SoundSource(Player.eSoundSources.Body));
				_player.Talk(_player.VoiceSet.heavyWindup);
			}
			_heavyNotChargingTimer = 0f;
			_heavyChargingTimer += Time.deltaTime;
			if (_heavyChargingTimer >= _heavyChargeTime)
			{
				if (!_heavyChargeReady)
				{
					SoundManager.PlaySound(_player.WeaponStats.heavyCharged, GetInstanceID(), _player.SoundSource(Player.eSoundSources.Body));
				}
				_heavyChargeReady = true;
			}
			_charge += Time.deltaTime * _player.WeaponStats.heavyStaminaDrainRate;
		}
		else
		{
			_heavyChargingTimer = 0f;
			_heavyNotChargingTimer += Time.deltaTime;
			if (_heavyNotChargingTimer >= _heavySwingWindow)
			{
				_heavyChargeReady = false;
			}
		}
		if (_player.FireSwordTier > 0)
		{
			ControlFireSword();
		}
		if (_player.FireWallTier > 0)
		{
			ControlFireWall();
		}
		if (_wasSwinging && !_player.PlayerWeapon.Swinging && (_stamina >= 1f || _charge >= 1f) && _exhuastionTimer == 0f)
		{
			_exhuastionTimer = _exhaustionDuration;
			_player.PlayHeavyBreathing();
		}
		_wasSwinging = _player.PlayerWeapon.Swinging;
	}

	private void ControlFireSword()
	{
		if (_flamingSwordTimer > 0f || _flamingSwordForced)
		{
			_player.PlayerWeapon.DamangeBonus = _player.FireSwordStats.Damage;
			_player.PlayerWeapon.CriticalBonus = _player.FireSwordStats.CriticalBonus;
			if (!_flamingSwordForced)
			{
				_flamingSwordTimer = Mathf.Max(0f, _flamingSwordTimer - Time.deltaTime);
				if (_flamingSwordTimer == 0f)
				{
					SoundManager.StopSound(_player.FireSwordStats.OnFireSound, GetInstanceID(), _player.FireSwordStats.OnFireFadeOutTime);
				}
			}
		}
		else
		{
			_player.PlayerWeapon.DamangeBonus = 0;
			_player.PlayerWeapon.CriticalBonus = 0f;
			if (InputManager.PlayerFireSword.triggered && HasMaxMana && _player.enableFireSword)
			{
				FireSwordActivate();
			}
		}
	}

	private void FireSwordActivate(bool forced = false)
	{
		_flamingSwordForced = forced;
		ManaConsume();
		_player.FireSwordActivate(forced);
		SoundManager.PlaySound(_player.FireSwordStats.IgniteSound, GetInstanceID(), _player.PlayerWeapon.SoundSource);
		SoundManager.PlaySound(_player.FireSwordStats.OnFireSound, GetInstanceID(), _player.PlayerWeapon.SoundSource);
		_flamingSwordTimer = _player.FireSwordStats.Duration;
	}

	private void ControlFireWall()
	{
		if (InputManager.PlayerFireWall.triggered && HasMaxMana && _player.enableFireWall)
		{
			ManaConsume();
			_player.FireWallActivate();
			SoundManager.PlaySound(_player.FireWallStats.BurstSound, GetInstanceID(), _player.SoundSource(Player.eSoundSources.Body));
			_fireWallQueueTimer = _player.FireWallStats.DamageDelay;
		}
		if (_fireWallQueueTimer > 0f)
		{
			_fireWallQueueTimer = Mathf.Max(_fireWallQueueTimer - Time.deltaTime, 0f);
			if (_fireWallQueueTimer == 0f)
			{
				CombatManager.DamageAllMelee(_player.FireWallStats.Damage);
			}
		}
	}

	private void ControlShield()
	{
		Vector2 vector = InputManager.PlayerMove.ReadValue<Vector2>();
		float num = Vector3.SignedAngle(Vector3.forward, new Vector3(vector.x, 0f, vector.y), Vector3.up);
		if (vector.magnitude > 0f && Mathf.Abs(num) <= 135f)
		{
			_player.Shield.RaiseShield(_player.ShieldStats);
			num = Mathf.Clamp(num, 0f - _shieldClampAngle, _shieldClampAngle);
			num += _player.transform.rotation.eulerAngles.y;
			_player.Shield.RotateShield(num);
		}
		else
		{
			_player.Shield.LowerShield();
		}
	}

	private void ControlBow()
	{
		Debug.LogWarning("Bow Combat not implemented!");
	}

	private void ControlSword(ref bool heavyCharge)
	{
		Vector2 vector = InputManager.PlayerAttack.ReadValue<Vector2>();
		if (vector.magnitude > 0f)
		{
			if (_player.Shield.ShieldRaised || _attackReset || _allowSwingTimer != 0f || _player.HitReactTimer != 0f)
			{
				return;
			}
			float num = Vector3.SignedAngle(Vector3.forward, new Vector3(vector.x, 0f, vector.y), Vector3.up);
			if (Mathf.Abs(num) <= _heavyChargeThreshold)
			{
				_attackReset = true;
				WeaponMeleeStatsPlayer weaponStats = _player.WeaponStats;
				_stamina += weaponStats.staminaCost * _player.ArmourSet.staminaModifier;
				Player.eEffort eEffort = ((_heavyChargeReady || _stamina > weaponStats.staminaThresholds[3]) ? Player.eEffort.EffortHigh : ((_stamina > weaponStats.staminaThresholds[2]) ? Player.eEffort.EffortMedium : ((_stamina > weaponStats.staminaThresholds[1]) ? Player.eEffort.EffortLow : Player.eEffort.EffortNone)));
				num = Mathf.Clamp(num, 0f - _weaponClampAngle, _weaponClampAngle);
				num += _player.transform.rotation.eulerAngles.y;
				float num2 = weaponStats.swingDuration[(int)eEffort] * _player.ArmourSet.swingDurationModifier;
				_player.PlayerWeapon.SwingWeapon(num2, weaponStats.swing[(int)eEffort], num, _player, weaponStats, _heavyChargeReady);
				_allowSwingTimer = weaponStats.swingCooldown + num2;
				if (_heavyChargeReady)
				{
					_player.Talk(_player.VoiceSet.heavyAttack);
				}
				else if ((bool)_player.VoiceSet.effort[(int)eEffort])
				{
					_player.Talk(_player.VoiceSet.effort[(int)eEffort]);
				}
			}
			else
			{
				heavyCharge = true;
			}
		}
		else
		{
			_attackReset = false;
		}
	}

	private void IncreaseMana(int addMana = 1)
	{
		if ((_player.enableFireSword || _player.enableFireWall) && (_player.FireSwordTier > 0 || _player.FireWallTier > 0))
		{
			bool hasMaxMana = HasMaxMana;
			_player.Mana = Mathf.Min(_player.Mana + addMana, _player.MaxMana);
			if (!hasMaxMana && HasMaxMana)
			{
				SoundManager.PlaySound(_player.ManaFull, GetInstanceID(), _player.SoundSource(Player.eSoundSources.Body));
				SoundManager.PlaySound(_player.ManaFullLoop, GetInstanceID(), _player.SoundSource(Player.eSoundSources.Body));
			}
		}
	}

	private void ManaConsume()
	{
		_player.Mana = 0;
		SoundManager.StopSound(_player.ManaFullLoop, GetInstanceID(), 0.1f);
	}
}
