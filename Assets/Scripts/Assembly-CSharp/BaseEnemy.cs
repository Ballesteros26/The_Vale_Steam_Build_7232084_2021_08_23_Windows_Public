using System;
using UnityEngine;
using UnityEngine.Serialization;

public class BaseEnemy : Character
{
	public enum AttackTypes
	{
		Single = 0,
		Combo = 1,
		BossCombo = 2
	}

	[Serializable]
	private class comboTimes
	{
		public float[] _attackDelays = new float[0];
	}

	public enum eBehaviour
	{
		Cinema = 0,
		Combat = 1,
		Unaware = 2,
		PracticeSwing = 3,
		PracticeTiming = 4,
		PracticeCounter = 5,
		PracticeBlock = 6,
		CombatStationary = 7,
		PracticeHeavyAttackStanding = 8,
		PracticeHeavyAttackMoving = 9,
		PracticeGuardBreak = 10,
		PracticeGuardBreakBlock = 11
	}

	private enum eState
	{
		Alive = 0,
		Idle = 1,
		PreAttack = 2,
		SingleAttack = 3,
		ComboAttack = 4,
		BossComboAttack = 5,
		RangedAttack = 6,
		Dead = 7,
		Blocked = 8,
		Counter = 9,
		MoveToPos = 10,
		Charge = 11,
		Taunt = 12,
		Unaware = 13,
		Escape = 14,
		Teleport = 15
	}

	private abstract class EnemyState
	{
		protected BaseEnemy _enemy;

		protected float _stateTime;

		private Color _stateColor;

		public float StateTime => _stateTime;

		public EnemyState(BaseEnemy enemy, Color stateColor)
		{
			_enemy = enemy;
			_stateColor = stateColor;
		}

		public virtual void EnterState()
		{
			_stateTime = 0f;
			_enemy._heavyAttackHitCounter = 0;
			_enemy._normalAttackHitCounter = 0;
			if ((int)_enemy._state < _enemy._untouchableStates.Length)
			{
				_enemy.Untouchable = _enemy._untouchableStates[(int)_enemy._state];
			}
		}

		public virtual void UpdateState()
		{
			_stateTime += Time.deltaTime;
			DebugExtension.DebugLocalCube(_enemy.transform, Vector3.one, _stateColor, new Vector3(0f, 1.5f, 0f));
		}

		public virtual void ExitState()
		{
		}
	}

	private class EnemyStateAlive : EnemyState
	{
		public EnemyStateAlive(BaseEnemy enemy, Color stateColor)
			: base(enemy, stateColor)
		{
		}
	}

	private class EnemyStateIdle : EnemyState
	{
		private int attackCount;

		private int rangedAttackCount;

		private float canAttackTimer;

		private float canRangedAttackTimer;

		public EnemyStateIdle(BaseEnemy enemy, Color stateColor)
			: base(enemy, stateColor)
		{
		}

		public override void EnterState()
		{
			base.EnterState();
			attackCount = _enemy._attacksBeforeChangePos.RandomValue;
			rangedAttackCount = _enemy._rangedAttacksBeforeMoveToMelee.RandomValue;
			canAttackTimer = _enemy._meleeAttackCooldown.RandomValue;
			canRangedAttackTimer = _enemy._rangedAttackCooldownTime.RandomValue;
			if ((bool)_enemy.armourSet.idle)
			{
				SoundManager.PlaySound(_enemy.armourSet.idle, _enemy.GetInstanceID(), _enemy.Body);
			}
		}

		public override void ExitState()
		{
			base.ExitState();
			SoundManager.StopSound(_enemy.armourSet.idle, _enemy.GetInstanceID());
		}

		public override void UpdateState()
		{
			base.UpdateState();
			if (_enemy.Behaviour == eBehaviour.Cinema)
			{
				return;
			}
			if (_enemy.Behaviour == eBehaviour.Unaware)
			{
				_enemy.ActionUnaware();
			}
			else
			{
				if (_enemy.HitTimer > 0f || PlayerManager.Player.Dead)
				{
					return;
				}
				if (_enemy.MeleeSlot == CombatManager.eSlot.None)
				{
					if (rangedAttackCount > _enemy.rangedAttackCount)
					{
						if (canRangedAttackTimer >= 0f)
						{
							canRangedAttackTimer -= Time.deltaTime;
						}
						else if (!CombatManager.CheckForAttackers() && _enemy.CoordinatedAttackWaitTime < CombatManager.TimeSinceLastAttack)
						{
							_enemy.ActionRangedAttack();
						}
						else
						{
							canRangedAttackTimer = _enemy._rangedAttackCooldownTime.RandomValue;
						}
					}
					else
					{
						if (!_enemy._canMove)
						{
							return;
						}
						CombatManager.eSlot eSlot = CombatManager.eSlot.None;
						if (_enemy._meleeRegion == CombatManager.eSlot.None)
						{
							if (_enemy._waitForClosestSpot)
							{
								CombatManager.eSlot closestMeleeSlot = CombatManager.GetClosestMeleeSlot(_enemy);
								if (CombatManager.CheckMeleeSlotOpen(closestMeleeSlot))
								{
									eSlot = closestMeleeSlot;
								}
							}
							else
							{
								eSlot = CombatManager.GetClosestOpenMeleeSlot(_enemy);
							}
						}
						else if (CombatManager.CheckMeleeSlotOpen(_enemy._meleeRegion))
						{
							eSlot = _enemy._meleeRegion;
						}
						if (eSlot != CombatManager.eSlot.None)
						{
							if (_enemy.playWeaponDraw)
							{
								SoundManager.PlaySound(_enemy.WeaponStats.draw, _enemy.GetInstanceID(), _enemy.Body);
							}
							if (UnityEngine.Random.Range(0f, 1f) <= _enemy.chargeInChance)
							{
								_enemy.ActionCharge(eSlot);
							}
							else
							{
								_enemy.ActionMoveToPos(eSlot, eMoveType.Walk);
							}
						}
					}
				}
				else if (canAttackTimer >= 0f)
				{
					canAttackTimer -= Time.deltaTime;
				}
				else if (_enemy.attackCount < attackCount && _enemy._canAttack)
				{
					float num = UnityEngine.Random.Range(0f, 1f);
					if (!CombatManager.CheckForAttackers() && !CombatManager.CheckForTaunters() && num <= _enemy.tauntChance && _enemy.tauntCount < _enemy.maxTauntCount)
					{
						_enemy.ActionTaunt();
					}
					else if (_enemy.CoordinatedAttackWaitTime < CombatManager.TimeSinceLastAttack && !CombatManager.CheckForTaunters() && !CombatManager.CheckForChargers() && !_enemy.IsTalking(includeBreathing: false))
					{
						_enemy.ActionAttack();
					}
					else
					{
						canAttackTimer = _enemy._meleeAttackCooldown.RandomValue;
					}
				}
				else if (_enemy._teleportChangePosition)
				{
					CombatManager.eSlot eSlot2 = CombatManager.CheckRandomMeleeSlotOpen(_enemy.MeleeSlot);
					if (eSlot2 != CombatManager.eSlot.None && _enemy._canMove)
					{
						_enemy.ActionTeleport(eSlot2);
					}
					else
					{
						_enemy.attackCount = 0;
					}
				}
				else
				{
					CombatManager.eSlot eSlot3 = CombatManager.CheckAdjacentMeleeSlotOpen(_enemy.MeleeSlot);
					if (eSlot3 != CombatManager.eSlot.None && !CombatManager.CheckForMovers() && _enemy._canMove)
					{
						_enemy.ActionMoveToPos(eSlot3, eMoveType.Sneak);
					}
					else
					{
						_enemy.attackCount = 0;
					}
				}
			}
		}
	}

	private class EnemyStatePreAttack : EnemyState
	{
		private AttackTypes _attackType;

		public EnemyStatePreAttack(BaseEnemy enemy, Color stateColor)
			: base(enemy, stateColor)
		{
		}

		public override void EnterState()
		{
			base.EnterState();
			float num = UnityEngine.Random.Range(0f, 1f);
			if (num < _enemy.comboPickerChance || (_enemy._forceComboAttackAfterMove && _enemy._lastState == eState.MoveToPos))
			{
				_attackType = AttackTypes.Combo;
				PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.EnemyBeginComboAttack);
				SoundManager.PlaySound(_enemy.armourSet.fastPreAttack, _enemy.GetInstanceID(), _enemy.Body);
				_enemy.Talk(_enemy.VoiceSet.preComboAttack);
			}
			else if (num < _enemy.comboPickerChance + _enemy._sideSwipeChance && _enemy.MeleeSlot == CombatManager.eSlot.Center)
			{
				_attackType = AttackTypes.BossCombo;
			}
			else
			{
				_attackType = AttackTypes.Single;
				PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.EnemyBeginSingleAttack);
				SoundManager.PlaySound(_enemy.armourSet.slowPreAttack, _enemy.GetInstanceID(), _enemy.Body);
				_enemy.Talk(_enemy.VoiceSet.preAttack);
			}
			_enemy.attackCount++;
			_enemy._hitResistCounter = 0;
		}

		public override void UpdateState()
		{
			base.UpdateState();
			if (_enemy.HitTimer > 0f)
			{
				SoundManager.StopSound(_enemy.armourSet.slowPreAttack, _enemy.GetInstanceID());
				SoundManager.StopSound(_enemy.armourSet.fastPreAttack, _enemy.GetInstanceID());
				SoundManager.StopSound(_enemy.armourSet.sideSwipePreAttack, _enemy.GetInstanceID());
				_enemy.ActionIdle();
			}
			else if (_attackType == AttackTypes.Single && _stateTime > _enemy._preAttackTime)
			{
				PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.EnemySwingSingleAttack);
				_enemy.ActionDirectSingleAttack();
			}
			else if (_attackType == AttackTypes.Combo && _stateTime > _enemy._preComboAttackTime)
			{
				PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.EnemySwingComboAttack);
				_enemy.ActionDirectComboAttack();
			}
			else if (_attackType == AttackTypes.BossCombo)
			{
				_enemy.ActionDirectBossComboAttack();
			}
		}
	}

	private abstract class EnemyStateAttack : EnemyState
	{
		private float swingTimer;

		protected abstract AttackTypes AttackType { get; }

		public EnemyStateAttack(BaseEnemy enemy, Color stateColor)
			: base(enemy, stateColor)
		{
		}

		public override void EnterState()
		{
			base.EnterState();
			_enemy.blockedCount = 0;
			_enemy._enemyWeapon.SwingWeapon(_enemy.WeaponStats.SwingDuration(AttackType), _enemy.WeaponStats.SwingSound(AttackType), _enemy.WeaponToPlayerAngle, _enemy, _enemy._weaponStats, _enemy.WeaponStats.HeavyAttack(AttackType));
			swingTimer = _enemy.WeaponStats.SwingDuration(AttackType);
		}

		public override void UpdateState()
		{
			base.UpdateState();
			swingTimer -= Time.deltaTime;
			if (swingTimer <= 0f)
			{
				if (_enemy.blockedCount > 0)
				{
					_enemy.ActionBlocked();
				}
				else
				{
					_enemy.ActionIdle();
				}
			}
		}
	}

	private class EnemyStateSingleAttack : EnemyStateAttack
	{
		protected override AttackTypes AttackType => AttackTypes.Single;

		public EnemyStateSingleAttack(BaseEnemy enemy, Color stateColor)
			: base(enemy, stateColor)
		{
		}
	}

	private class EnemyStateCombo : EnemyState
	{
		private int comboIndex;

		private int swingIndex;

		private float swingTimer;

		private bool wasHit;

		public EnemyStateCombo(BaseEnemy enemy, Color stateColor)
			: base(enemy, stateColor)
		{
		}

		public override void EnterState()
		{
			base.EnterState();
			swingTimer = 0f;
			swingIndex = 0;
			_enemy.blockedCount = 0;
			wasHit = false;
			comboIndex = UnityEngine.Random.Range(0, _enemy._comboPatterns.Length);
			if (!CanCombo(_enemy, comboIndex))
			{
				Debug.LogWarning("Enemy wants to combo, but no combo patterns or attack delays");
				_enemy.ActionIdle();
			}
		}

		public override void UpdateState()
		{
			base.UpdateState();
			if (_enemy.HitTimer > 0f)
			{
				wasHit = true;
			}
			if (!CanCombo(_enemy, comboIndex))
			{
				return;
			}
			swingTimer -= Time.deltaTime;
			if (swingTimer <= 0f)
			{
				if (wasHit)
				{
					_enemy.ActionIdle();
				}
				else if (swingIndex < _enemy._comboPatterns[comboIndex]._attackDelays.Length)
				{
					_enemy._enemyWeapon.SwingWeapon(_enemy.WeaponStats.SwingDuration(AttackTypes.Combo), _enemy.WeaponStats.SwingSound(AttackTypes.Combo), _enemy.WeaponToPlayerAngle, _enemy, _enemy._weaponStats, _enemy.WeaponStats.HeavyAttack(AttackTypes.Combo));
					swingTimer = _enemy.WeaponStats.SwingDuration(AttackTypes.Combo) + Mathf.Max(_enemy._comboPatterns[comboIndex]._attackDelays[swingIndex], 0f);
					swingIndex++;
				}
				else if (swingIndex == _enemy.blockedCount)
				{
					_enemy.ActionBlocked();
				}
				else
				{
					_enemy.ActionIdle();
				}
			}
		}

		private static bool CanCombo(BaseEnemy enemy, int comboIndex)
		{
			if (enemy._comboPatterns.Length != 0)
			{
				return enemy._comboPatterns[comboIndex]._attackDelays.Length != 0;
			}
			return false;
		}
	}

	private class EnemyStateBossCombo : EnemyState
	{
		private enum eBossPhase
		{
			Winding = 0,
			Swinging = 1
		}

		private Vector3 _sideSwipeStart = Vector3.zero;

		private Vector3 _sideSwipeEnd = Vector3.zero;

		private float _attackTimer;

		private float _attackCount;

		private bool _lastAttackWasLeft;

		private eBossPhase _bossPhase;

		public EnemyStateBossCombo(BaseEnemy enemy, Color stateColor)
			: base(enemy, stateColor)
		{
		}

		public override void EnterState()
		{
			base.EnterState();
			_lastAttackWasLeft = UnityEngine.Random.Range(0, 2) == 1;
			_attackCount = 0f;
			_sideSwipeStart = _enemy._enemyWeapon.RigPosition;
			BeginSwipe();
		}

		public override void UpdateState()
		{
			base.UpdateState();
			if (_bossPhase == eBossPhase.Winding)
			{
				_enemy._enemyWeapon.RigPosition = Vector3.Lerp(_sideSwipeEnd, _sideSwipeStart, _attackTimer / _enemy._preAttackSideSwipeTime);
				if (_attackTimer <= 0f)
				{
					EndSwipe();
				}
			}
			else if (_bossPhase == eBossPhase.Swinging && _attackTimer <= 0f)
			{
				if (_attackCount < (float)_enemy._sideSwipeCount)
				{
					BeginSwipe();
				}
				else
				{
					_enemy.ActionAttack();
				}
			}
			_attackTimer -= Time.deltaTime;
		}

		private void BeginSwipe()
		{
			_lastAttackWasLeft = !_lastAttackWasLeft;
			PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.EnemyBeginSideSwipeAttack);
			SoundManager.PlaySound(_enemy.armourSet.sideSwipePreAttack, _enemy.GetInstanceID(), _enemy._enemyWeapon.SoundSource);
			_enemy.Talk(_enemy.VoiceSet.preSideSwipeAttack);
			if (_lastAttackWasLeft)
			{
				PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.EnemyBeginSideSwipeAttackRight);
				_sideSwipeEnd = CombatManager.MeleeSlot(CombatManager.eSlot.Left).position;
			}
			else
			{
				PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.EnemyBeginSideSwipeAttackLeft);
				_sideSwipeEnd = CombatManager.MeleeSlot(CombatManager.eSlot.Right).position;
			}
			_sideSwipeEnd.y = _enemy._enemyWeapon.RigPosition.y;
			_attackTimer = _enemy._preAttackSideSwipeTime;
			_attackCount++;
			_bossPhase = eBossPhase.Winding;
		}

		private void EndSwipe()
		{
			PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.EnemySwingSideSwipeAttack);
			if (_lastAttackWasLeft)
			{
				PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.EnemySwingSideSwipeAttackRight);
			}
			else
			{
				PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.EnemySwingSideSwipeAttackLeft);
			}
			_enemy._enemyWeapon.SwingWeapon(_enemy.WeaponStats.SwingDuration(AttackTypes.BossCombo), _enemy.WeaponStats.SwingSound(AttackTypes.BossCombo), _enemy.WeaponToPlayerAngle, _enemy, _enemy._weaponStats, _enemy.WeaponStats.HeavyAttack(AttackTypes.BossCombo));
			_attackTimer = _enemy.WeaponStats.SwingDuration(AttackTypes.BossCombo);
			_bossPhase = eBossPhase.Swinging;
		}
	}

	private class EnemyStateRangedAttack : EnemyState
	{
		public EnemyStateRangedAttack(BaseEnemy enemy, Color stateColor)
			: base(enemy, stateColor)
		{
		}

		public override void EnterState()
		{
			base.EnterState();
			SoundManager.PlaySound(_enemy._weaponRangedStats.Draw, _enemy.GetInstanceID(), _enemy._enemyWeapon.transform);
		}

		public override void UpdateState()
		{
			base.UpdateState();
			if (!SoundManager.IsSoundPlaying(_enemy._weaponRangedStats.Draw, _enemy.GetInstanceID()))
			{
				ShootProjectile(_enemy);
				_enemy.ActionIdle();
			}
		}

		public static void ShootProjectile(BaseEnemy enemy)
		{
			float num = UnityEngine.Random.Range(0f, 1f);
			Vector3 position = PlayerManager.Player.transform.position;
			bool collide = true;
			if (num > enemy.rangeHitChance)
			{
				collide = false;
				if (UnityEngine.Random.Range(0, 2) == 0)
				{
					position.x += 0.4f;
				}
				else
				{
					position.x -= 0.4f;
				}
			}
			Quaternion rot = Quaternion.LookRotation(position - enemy._enemyWeapon.transform.position);
			ProjectileManager.ShootProjectile(enemy._enemyWeapon.transform.position, rot, enemy, enemy._weaponRangedStats, collide);
		}
	}

	private class EnemyStateDead : EnemyState
	{
		private Vector3 startEnemyHeadPosition;

		private Vector3 endEnemyHeadPosition;

		private float _deathTimer;

		private bool _dying;

		public EnemyStateDead(BaseEnemy enemy, Color stateColor)
			: base(enemy, stateColor)
		{
		}

		public override void EnterState()
		{
			base.EnterState();
			startEnemyHeadPosition = _enemy.Head.localPosition;
			endEnemyHeadPosition = new Vector3(startEnemyHeadPosition.x, 0f, startEnemyHeadPosition.z);
			if ((bool)_enemy.VoiceSet.critReact && !_enemy.IsTalking(_enemy.VoiceSet.critReact))
			{
				_enemy.Talk(_enemy.VoiceSet.critReact);
			}
			_dying = false;
			_deathTimer = _enemy._deathFallTime;
		}

		public override void UpdateState()
		{
			base.UpdateState();
			if (!_dying)
			{
				if (!_enemy.IsTalking())
				{
					SoundManager.PlaySound(_enemy._weaponStats.drops[_enemy.LocationTypeIndex], _enemy.GetInstanceID(), _enemy.Feet);
					SoundManager.PlaySound(_enemy.armourSet.death, _enemy.GetInstanceID(), _enemy.Head);
					SoundManager.PlaySound(_enemy._movementSet.Deaths[_enemy.LocationTypeIndex], _enemy.GetInstanceID(), _enemy.Head);
					_enemy.Talk(_enemy.VoiceSet.death);
					_dying = true;
				}
			}
			else
			{
				_deathTimer = Mathf.Max(_deathTimer - Time.deltaTime, 0f);
				if (_deathTimer == 0f && !_enemy.IsTalking(_enemy.VoiceSet.death))
				{
					CombatManager.RemoveFromCombat(_enemy);
					UnityEngine.Object.Destroy(_enemy.gameObject);
				}
				else
				{
					_enemy.Head.localPosition = Vector3.Lerp(endEnemyHeadPosition, startEnemyHeadPosition, _deathTimer / _enemy._deathFallTime);
				}
			}
		}
	}

	private class EnemyStateBlocked : EnemyState
	{
		public EnemyStateBlocked(BaseEnemy enemy, Color stateColor)
			: base(enemy, stateColor)
		{
		}

		public override void EnterState()
		{
			base.EnterState();
		}

		public override void UpdateState()
		{
			base.UpdateState();
			if (_enemy.HitTimer > 0f || _stateTime >= _enemy.postBlockDuration)
			{
				_enemy.ActionIdle();
			}
		}
	}

	private class EnemyStateCounter : EnemyState
	{
		public EnemyStateCounter(BaseEnemy enemy, Color stateColor)
			: base(enemy, stateColor)
		{
		}

		public override void EnterState()
		{
			base.EnterState();
			_enemy.Talk(_enemy.VoiceSet.counterAttack);
		}

		public override void UpdateState()
		{
			base.UpdateState();
			if (_stateTime > _enemy._counterDelayTime)
			{
				_enemy.attackCount++;
				if (UnityEngine.Random.Range(0f, 1f) <= _enemy.comboPickerChance && _enemy._comboPatterns.Length != 0)
				{
					_enemy.ActionDirectComboAttack();
				}
				else
				{
					_enemy.ActionDirectSingleAttack();
				}
			}
		}
	}

	private class EnemyStateMoveToPos : EnemyState
	{
		public Vector3 MovePostion = Vector3.zero;

		public EnemyStateMoveToPos(BaseEnemy enemy, Color stateColor)
			: base(enemy, stateColor)
		{
		}

		public override void EnterState()
		{
			base.EnterState();
			if (_enemy.MoveType == eMoveType.Sneak && (bool)_enemy.ArmourSet.changePosition)
			{
				SoundManager.PlaySound(_enemy.ArmourSet.changePosition, _enemy.GetInstanceID(), _enemy.Body);
			}
		}

		public override void UpdateState()
		{
			base.UpdateState();
			_enemy.transform.position = Vector3.MoveTowards(_enemy.transform.position, MovePostion, _enemy.MoveSpeed * Time.deltaTime);
			if (Vector3.Distance(_enemy.transform.position, MovePostion) < 0.001f)
			{
				if (_enemy._forceComboAttackAfterMove && _enemy.MoveType == eMoveType.Sneak)
				{
					_enemy.ActionAttack();
				}
				else
				{
					_enemy.ActionIdle();
				}
			}
		}
	}

	private class EnemyStateCharge : EnemyState
	{
		private Vector3 _chargePosition;

		private bool _chargeAudioPlayed;

		private float _chargeAudioStartTime;

		private bool _shouldThrow;

		private float _throwAudioStartTime;

		private bool _throwAudioPlayed;

		public EnemyStateCharge(BaseEnemy enemy, Color stateColor)
			: base(enemy, stateColor)
		{
		}

		public override void EnterState()
		{
			base.EnterState();
			_chargePosition = CombatManager.MeleeSlot(_enemy.MeleeSlot).position;
			float num = Vector3.Distance(_enemy.transform.position, _chargePosition) / _enemy.MoveSpeed;
			float num2 = _enemy.VoiceSet.chargeAudioLength + _enemy.chargeAudioOffset;
			float num3 = 0f;
			_shouldThrow = UnityEngine.Random.Range(0f, 1f) <= _enemy._chargeThrowChance;
			if (_shouldThrow)
			{
				num3 = _enemy.VoiceSet.chargeThrowAudioLength + _enemy._chargeThrowOffsetTime;
			}
			if (num > num2 + num3)
			{
				_chargeAudioStartTime = num - num2;
				_chargeAudioPlayed = false;
				_throwAudioStartTime = _chargeAudioStartTime - num2 - num3;
				_throwAudioPlayed = false;
			}
			else
			{
				_enemy.ActionMoveToPos(_enemy.MeleeSlot, eMoveType.Walk);
			}
		}

		public override void UpdateState()
		{
			base.UpdateState();
			if (_enemy._state == _enemy._nextState)
			{
				if (_shouldThrow && !_throwAudioPlayed && _stateTime >= _throwAudioStartTime)
				{
					EnemyStateRangedAttack.ShootProjectile(_enemy);
					_enemy.Talk(_enemy.VoiceSet.chargeThrow);
					_throwAudioPlayed = true;
				}
				if (!_chargeAudioPlayed && _stateTime >= _chargeAudioStartTime)
				{
					_enemy.Talk(_enemy.VoiceSet.charge);
					_chargeAudioPlayed = true;
				}
				_enemy.transform.position = Vector3.MoveTowards(_enemy.transform.position, _chargePosition, _enemy.MoveSpeed * Time.deltaTime);
				if (Vector3.Distance(_enemy.transform.position, _chargePosition) < 0.001f)
				{
					_enemy._moveType = eMoveType.Sneak;
					_enemy.attackCount++;
					_enemy.ActionDirectSingleAttack();
				}
			}
		}
	}

	private class EnemyStateTaunt : EnemyState
	{
		public EnemyStateTaunt(BaseEnemy enemy, Color stateColor)
			: base(enemy, stateColor)
		{
		}

		public override void EnterState()
		{
			base.EnterState();
			_enemy.tauntCount++;
			_enemy.Talk(_enemy.VoiceSet.taunt);
			_enemy.CriticalVulnerable = true;
			PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.EnemyBeginTaunt);
		}

		public override void ExitState()
		{
			base.ExitState();
			_enemy.CriticalVulnerable = false;
		}

		public override void UpdateState()
		{
			base.UpdateState();
			if (_enemy.HitTimer > 0f)
			{
				SoundManager.StopSound(_enemy.VoiceSet.taunt, _enemy.GetInstanceID());
				_enemy.ActionIdle();
			}
			else if (!SoundManager.IsSoundPlaying(_enemy.VoiceSet.taunt, _enemy.GetInstanceID()))
			{
				_enemy.ActionIdle();
			}
		}
	}

	private class EnemyStateUnaware : EnemyState
	{
		private float idleTalkTimer;

		public EnemyStateUnaware(BaseEnemy enemy, Color stateColor)
			: base(enemy, stateColor)
		{
		}

		public override void EnterState()
		{
			base.EnterState();
			_enemy._arrowNearAware = false;
			if (!_enemy.Squad)
			{
				Debug.LogError(string.Concat("Unaware Enemy [", _enemy, "] doesn't have a squad. Becoming aware will break!"));
			}
		}

		public override void ExitState()
		{
			base.ExitState();
			if (_enemy.IsTalking(_enemy.VoiceSet.unawareIdle))
			{
				_enemy.StopTalk();
			}
			if ((bool)_enemy.Squad && _enemy.Squad.IsUnaware && _enemy.HitTimer > 0f)
			{
				_enemy.Squad.NotifySearching(_enemy, _enemy._unawareSearchTime.RandomValue);
			}
		}

		public override void UpdateState()
		{
			base.UpdateState();
			if ((bool)_enemy.Squad && _enemy.Squad.IsUnaware)
			{
				bool flag = false;
				if (_enemy._arrowNearAware)
				{
					_enemy._arrowNearAware = false;
					float num = UnityEngine.Random.Range(0f, 1f);
					if (num >= 0f && num <= _enemy._arrowNearAwarePct)
					{
						flag = true;
					}
				}
				if (_enemy.HitTimer > 0f)
				{
					flag = true;
				}
				if (flag)
				{
					_enemy.Squad.NotifySearching(_enemy, _enemy._unawareSearchTime.RandomValue);
				}
				else if ((bool)_enemy.VoiceSet.unawareIdle)
				{
					idleTalkTimer = Mathf.Max(0f, idleTalkTimer - Time.deltaTime);
					if (idleTalkTimer == 0f)
					{
						if (_enemy.IsBreathing())
						{
							_enemy.StopTalk();
						}
						if (!_enemy.IsTalking())
						{
							_enemy.Talk(_enemy.VoiceSet.unawareIdle);
							idleTalkTimer = _enemy._unawareIdleDelay.RandomValue;
						}
					}
				}
			}
			if (_enemy.Behaviour != eBehaviour.Unaware)
			{
				_enemy.ActionIdle();
			}
		}
	}

	private class EnemyStateEscape : EnemyState
	{
		public EnemyStateEscape(BaseEnemy enemy, Color stateColor)
			: base(enemy, stateColor)
		{
		}

		public override void EnterState()
		{
			SoundManager.PlaySound(_enemy.ArmourSet.Escape, _enemy.GetInstanceID(), _enemy.Body);
			base.EnterState();
		}

		public override void UpdateState()
		{
			base.UpdateState();
			Vector3 normalized = (_enemy.transform.position - PlayerManager.Player.transform.position).normalized;
			_enemy.transform.Translate(normalized * _enemy.MoveSpeed * Time.deltaTime);
			if (_stateTime >= _enemy._escapeTime)
			{
				CombatManager.RemoveFromCombat(_enemy, killed: false);
				UnityEngine.Object.Destroy(_enemy.gameObject);
			}
		}
	}

	private class EnemyStateTeleport : EnemyState
	{
		public EnemyStateTeleport(BaseEnemy enemy, Color stateColor)
			: base(enemy, stateColor)
		{
		}

		public override void EnterState()
		{
			base.EnterState();
			if ((bool)_enemy.ArmourSet.changePosition)
			{
				SoundManager.PlaySound(_enemy.ArmourSet.changePosition, _enemy.GetInstanceID(), _enemy.Body);
			}
		}

		public override void UpdateState()
		{
			base.UpdateState();
			if (_stateTime >= _enemy._delayBeforeTeleport)
			{
				_enemy.Teleport(CombatManager.MeleeSlot(_enemy.MeleeSlot).position, Quaternion.identity);
				_enemy.ActionIdle();
			}
		}
	}

	[Header("Movement")]
	[SerializeField]
	[EnumArray(typeof(eMoveType))]
	private float[] _moveSpeeds = new float[3] { 1f, 2f, 0.5f };

	[SerializeField]
	private MovementSet _movementSet;

	[Header("Sound Sources")]
	[Tooltip("Source where the sound emanates from the feet area")]
	[SerializeField]
	private GameObject soundSourceFeet;

	[SerializeField]
	private GameObject soundSourceBody;

	[Tooltip("Source where the sound emanates from the head area")]
	[SerializeField]
	private GameObject soundSourceHead;

	[Header("Equipment")]
	[Tooltip("Enemy's Armour containing stats and sound assets")]
	public Armour armourSet;

	[SerializeField]
	protected WeaponMeleeStatsEnemy _weaponStats;

	[SerializeField]
	protected WeaponRangedStats _weaponRangedStats;

	[Tooltip("Enemy's melee weapon")]
	[SerializeField]
	protected WeaponMeleeEnemy _enemyWeapon;

	[Header("Initial Info")]
	[FormerlySerializedAs("HP")]
	[SerializeField]
	private int _startingHitPoints = 1;

	private int _hitPoints;

	[EnumArray(typeof(eState))]
	[SerializeField]
	private bool[] _untouchableStates = new bool[Enum.GetNames(typeof(eState)).Length];

	[SerializeField]
	protected eBehaviour _startingBehaviour;

	[SerializeField]
	private CombatManager.eSlot _meleeRegion = CombatManager.eSlot.Center;

	[SerializeField]
	private bool _waitForClosestSpot = true;

	[SerializeField]
	private Squad _squad;

	[SerializeField]
	private bool playWeaponDraw = true;

	[Header("Voice")]
	[Tooltip("This number determines which voice set this enemy is using")]
	[SerializeField]
	private int voiceSelection;

	[Tooltip("Enemy's set of Voice Overs for combat")]
	[SerializeField]
	private VoiceSet[] voiceSets = new VoiceSet[0];

	[SerializeField]
	[Range(0f, 1f)]
	private float _injuredBreathingPct = 0.3f;

	[Header("Idle")]
	[Tooltip("Time you set on how long the enemy needs to wait before attempting a melee attack")]
	[SerializeField]
	protected MinMaxFloat _meleeAttackCooldown = new MinMaxFloat(4f, 5f);

	[Tooltip("Amount of attacks before the enemy switches positions. Upon spawning, enemy will randomly be assign attackCount based off min and max attackCounts")]
	[SerializeField]
	protected MinMaxInt _attacksBeforeChangePos = new MinMaxInt(3, 5);

	[Tooltip("Amount of time you set on how long the enemy needs to wait before attempting a ranged attack")]
	[SerializeField]
	protected MinMaxFloat _rangedAttackCooldownTime = new MinMaxFloat(3f, 4f);

	[Tooltip("Amount of ranged attacks before the enemy attempting to move into melee range")]
	[SerializeField]
	protected MinMaxInt _rangedAttacksBeforeMoveToMelee = new MinMaxInt(2, 3);

	[SerializeField]
	[Tooltip("Enable if you want the enemy to teleport to a random position instead of moving to adjacent")]
	protected bool _teleportChangePosition;

	[Header("Pre Attack")]
	[SerializeField]
	[FormerlySerializedAs("eventTimeOverridePreAttack")]
	protected float _preAttackTime = 2f;

	[SerializeField]
	protected float _preComboAttackTime = 2f;

	[SerializeField]
	protected float _preAttackSideSwipeTime = 2f;

	[SerializeField]
	protected float _preAttackBlockTime = 0.3f;

	[SerializeField]
	[Range(0f, 1f)]
	protected float comboPickerChance;

	[SerializeField]
	[Range(0f, 1f)]
	protected float _sideSwipeChance;

	[SerializeField]
	protected int _sideSwipeCount = 2;

	[Header("Attack")]
	[SerializeField]
	private float _coordinatedAttackWaitTime = 2f;

	[SerializeField]
	private bool _coordinatedAttackIgnoreDifficulty;

	protected int attackCount;

	[Header("Combo Attack")]
	[SerializeField]
	private comboTimes[] _comboPatterns = new comboTimes[0];

	[Header("Ranged Attack")]
	[Tooltip("Percentage the enemy will shoot directly at player")]
	[Range(0f, 1f)]
	public float rangeHitChance = 0.3f;

	private int rangedAttackCount;

	[Header("Charge")]
	[Tooltip("Percentage the enemy has to perform a charge in attack where enemy runs from ranged slot to melee and swing weapon as he enters melee slot")]
	[Range(0f, 1f)]
	public float chargeInChance = 0.25f;

	[SerializeField]
	private float chargeAudioOffset;

	[SerializeField]
	private float _chargeThrowOffsetTime = 2f;

	[SerializeField]
	[Range(0f, 1f)]
	private float _chargeThrowChance;

	[Header("Block/Counter")]
	[Tooltip("Percentage the enemy has to block player")]
	[Range(0f, 1f)]
	[SerializeField]
	private float _enemyBlockChance = 1f;

	protected int blockedCount;

	[SerializeField]
	[Range(0f, 1f)]
	protected float _guardBreakReduction;

	[Tooltip("Percentage the enemy has to counter player")]
	[Range(0f, 1f)]
	[SerializeField]
	private float enemyCounterChance = 0.5f;

	[SerializeField]
	private float _counterDelayTime = 0.2f;

	[SerializeField]
	private float _noCounterWindow = 1f;

	[Header("Hit")]
	[Tooltip("Time the enemy is off balanced for after being hit on first swing from enemy's attack")]
	[SerializeField]
	private float _hitReactTime = 1f;

	private float _timeSinceLastHit;

	[SerializeField]
	private int _hitResistCount;

	private int _hitResistCounter;

	[Header("Blocked")]
	[Tooltip("Represents the amount of time the enemy can be freely attacked after blocking his attack")]
	public float postBlockDuration = 1f;

	[Header("Move to Position")]
	[SerializeField]
	private bool _forceComboAttackAfterMove;

	[Header("Taunt")]
	[Tooltip("Percentage the enemy has to perform a taunt instead of attacking")]
	[Range(0f, 1f)]
	public float tauntChance = 0.25f;

	[Tooltip("Max amount of times the enemy can taunt the player")]
	public int maxTauntCount = 3;

	protected int tauntCount;

	[Header("Death")]
	[SerializeField]
	private float _deathFallTime = 1.5f;

	[Header("Escape")]
	[SerializeField]
	private float _escapeTime = 3f;

	[Header("Teleport")]
	[SerializeField]
	private float _delayBeforeTeleport = 1f;

	[Header("Unaware")]
	[SerializeField]
	[Range(0f, 1f)]
	private float _arrowNearAwarePct;

	private bool _arrowNearAware;

	[SerializeField]
	[Range(0f, 1f)]
	private float _awareEscapePct;

	[SerializeField]
	private MinMaxFloat _unawareSearchTime = new MinMaxFloat(2f, 5f);

	[SerializeField]
	private MinMaxFloat _unawareIdleDelay = new MinMaxFloat(2f, 5f);

	private bool _canMove = true;

	private bool _canAttack = true;

	private int _heavyAttackHitCounter;

	private int _normalAttackHitCounter;

	private EnemyState[] _states;

	private eState _state;

	private eState _nextState;

	private eState _lastState;

	public override eFaction Faction => eFaction.Enemy;

	public float MoveSpeed => _moveSpeeds[(int)_moveType];

	public override MovementSet MovementSet => _movementSet;

	public override Transform Feet => soundSourceFeet.transform;

	public override Transform Body => soundSourceBody.transform;

	public override Transform Head => soundSourceHead.transform;

	public override Transform Impact => soundSourceBody.transform;

	public override Armour ArmourSet => armourSet;

	public WeaponMeleeStatsEnemy WeaponStats => _weaponStats;

	public eBehaviour Behaviour { get; private set; }

	public CombatManager.eSlot MeleeSlot { get; private set; }

	public Squad Squad
	{
		get
		{
			return _squad;
		}
		set
		{
			_squad = value;
		}
	}

	public override VoiceSet VoiceSet => voiceSets[voiceSelection];

	public float CoordinatedAttackWaitTime
	{
		get
		{
			if (_coordinatedAttackIgnoreDifficulty)
			{
				return _coordinatedAttackWaitTime;
			}
			return _coordinatedAttackWaitTime * CombatManager.DifficultyModifierCoordinatedAttackTime;
		}
	}

	public float EnemyCounterChance
	{
		set
		{
			enemyCounterChance = value;
		}
	}

	protected float HitReactTime => _hitReactTime;

	protected float HitTimer { get; private set; }

	protected float WeaponToPlayerAngle => Vector3.SignedAngle(Vector3.forward, PlayerManager.Player.transform.position - _enemyWeapon.RigPosition, Vector3.up);

	protected override bool UseAwareness()
	{
		if (Application.isPlaying)
		{
			if (_state != eState.Unaware)
			{
				return false;
			}
		}
		else if (_startingBehaviour != eBehaviour.Unaware)
		{
			return false;
		}
		return base.UseAwareness();
	}

	public void SetBehaviour(eBehaviour newBehaviour)
	{
		Behaviour = newBehaviour;
		if (Behaviour == eBehaviour.PracticeSwing || Behaviour == eBehaviour.PracticeHeavyAttackStanding)
		{
			_canMove = false;
			_canAttack = false;
		}
		else if (Behaviour == eBehaviour.PracticeHeavyAttackMoving || Behaviour == eBehaviour.PracticeGuardBreak || Behaviour == eBehaviour.PracticeGuardBreakBlock)
		{
			_canMove = true;
			_canAttack = false;
		}
		else if (Behaviour == eBehaviour.PracticeTiming || Behaviour == eBehaviour.CombatStationary)
		{
			_canMove = false;
			_canAttack = true;
		}
		else
		{
			_canMove = true;
			_canAttack = true;
		}
		if (Behaviour == eBehaviour.Cinema)
		{
			StopTalk();
		}
	}

	public void ActionAttack()
	{
		CombatManager.Attack();
		_nextState = eState.PreAttack;
	}

	public void ActionRangedAttack()
	{
		rangedAttackCount++;
		CombatManager.Attack();
		if ((bool)_weaponRangedStats)
		{
			_nextState = eState.RangedAttack;
		}
		else
		{
			Debug.LogError(base.name + " can't do a ranged attack without a weapon ranged stats!");
		}
	}

	protected void ActionIdle()
	{
		_nextState = eState.Idle;
	}

	protected void ActionCounter()
	{
		_nextState = eState.Counter;
	}

	protected void ActionTaunt()
	{
		_nextState = eState.Taunt;
	}

	public void ActionMoveToPos(Vector3 position, eMoveType moveType)
	{
		MeleeSlot = CombatManager.eSlot.None;
		ActionMoveToPosInternal(position, moveType);
	}

	public void ActionMoveToPos(CombatManager.eSlot slot, eMoveType moveType)
	{
		MeleeSlot = slot;
		ActionMoveToPosInternal(CombatManager.MeleeSlot(slot).position, moveType);
	}

	private void ActionMoveToPosInternal(Vector3 position, eMoveType moveType)
	{
		attackCount = 0;
		_enemyWeapon.ResetWeapon();
		_moveType = moveType;
		((EnemyStateMoveToPos)State(eState.MoveToPos)).MovePostion = position;
		_nextState = eState.MoveToPos;
	}

	private void ActionCharge(CombatManager.eSlot slot)
	{
		_nextState = eState.Charge;
		_moveType = eMoveType.Run;
		MeleeSlot = slot;
	}

	private void ActionTeleport(CombatManager.eSlot slot)
	{
		attackCount = 0;
		_enemyWeapon.ResetWeapon();
		_nextState = eState.Teleport;
		_moveType = eMoveType.Silent;
		MeleeSlot = slot;
	}

	protected void ActionBlocked()
	{
		_nextState = eState.Blocked;
	}

	private void ActionUnaware()
	{
		_nextState = eState.Unaware;
	}

	private void ActionDirectSingleAttack()
	{
		_nextState = eState.SingleAttack;
	}

	private void ActionDirectComboAttack()
	{
		_nextState = eState.ComboAttack;
	}

	private void ActionDirectBossComboAttack()
	{
		_nextState = eState.BossComboAttack;
	}

	private void ActionDead()
	{
		base.Dead = true;
		_nextState = eState.Dead;
	}

	private void ActionEscape()
	{
		_moveType = eMoveType.Silent;
		_nextState = eState.Escape;
	}

	public void NotifyBlock(Weapon weapon)
	{
		if (weapon.Stats.ItemType == ItemStats.eItemType.MeleeWeapon)
		{
			if (GetPreAttack() && !weapon.HeavyAttack && _hitResistCounter < _hitResistCount)
			{
				_hitResistCounter++;
				WeaponMeleeStats weaponMeleeStats = (WeaponMeleeStats)weapon.Stats;
				SoundManager.PlaySound(ArmourSet.MeleeImpacts[WeaponMeleeStats.GetImpactIndex(weaponMeleeStats.Category, weapon.HeavyAttack)], GetInstanceID(), Impact);
				weapon.ResetWeapon();
			}
			else
			{
				bool flag = false;
				if (HitTimer == 0f && (GetIdle() || GetTaunting() || GetPreAttackBlock() || GetMoving()) && UnityEngine.Random.Range(0f, 1f) < _enemyBlockChance)
				{
					float num = UnityEngine.Random.Range(0f, 1f) + _guardBreakReduction;
					if (weapon.HeavyAttack && num < weapon.Stats.guardBreakChance)
					{
						weapon.BrokeOpponentGuard();
						SoundManager.PlaySound(_weaponStats.guardBroken, GetInstanceID(), _enemyWeapon.SoundSource);
						PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.EnemyGuardBroken);
					}
					else
					{
						flag = true;
					}
				}
				if (flag)
				{
					SoundManager.PlaySound(_weaponStats.parry, GetInstanceID(), _enemyWeapon.SoundSource);
					if (weapon.DamangeBonus > 0 && (bool)_weaponStats.fireParry)
					{
						SoundManager.PlaySound(_weaponStats.fireParry, GetInstanceID(), _enemyWeapon.SoundSource);
					}
					PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.EnemyParry);
					if (!GetMoving())
					{
						float num2 = UnityEngine.Random.Range(0f, 1f);
						if ((GetIdle() || GetPreAttackBlock()) && num2 < enemyCounterChance && _timeSinceLastHit > _noCounterWindow)
						{
							ActionCounter();
						}
						else if (GetPreAttackBlock())
						{
							StopTalk();
							ActionIdle();
						}
					}
					NotifyBlocked();
					weapon.Owner.NotifyBlockedOpponent();
					weapon.ResetWeapon();
				}
			}
		}
		_timeSinceLastHit = 0f;
	}

	protected override void NotifyHit(Weapon weapon)
	{
		base.NotifyHit(weapon);
		ProcessHit(weapon);
	}

	protected override void NotifyDamaged(int damage, bool criticalHit, bool heavyAttack)
	{
		base.NotifyDamaged(damage, criticalHit, heavyAttack);
		int num = Mathf.Max(1, (int)((float)damage * CombatManager.DifficultyModifierDamageDealt));
		_hitPoints -= num;
		PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.InjuredEnemy);
		if (criticalHit)
		{
			PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.CritialInjuredEnemy);
		}
		if (heavyAttack)
		{
			_heavyAttackHitCounter++;
		}
		else
		{
			_normalAttackHitCounter++;
		}
		if (_hitPoints <= 0)
		{
			ActionDead();
		}
		if (HitTimer == 0f)
		{
			HitTimer = _hitReactTime;
		}
	}

	public override void NotifyBlockedOpponent()
	{
		base.NotifyBlockedOpponent();
		blockedCount++;
	}

	protected override void AwarePlayerEnterFar()
	{
		base.AwarePlayerEnterFar();
		if ((bool)Squad && Squad.CanBarkCommand(VoiceSet.noise, Squad.BarkCommandTypes.Noise, GetInstanceID()))
		{
			Talk(VoiceSet.noise);
		}
	}

	protected override void AwarePlayerEnterNear()
	{
		base.AwarePlayerEnterNear();
		if (UnityEngine.Random.Range(0f, 1f) <= _awareEscapePct)
		{
			ActionEscape();
		}
		else
		{
			NotifyAwareOfPlayer(searched: false);
		}
	}

	protected override void AwarePlayerWalkedTooLong()
	{
		base.AwarePlayerWalkedTooLong();
		if (UnityEngine.Random.Range(0f, 1f) <= _awareEscapePct)
		{
			ActionEscape();
		}
		else
		{
			NotifyAwareOfPlayer(searched: false);
		}
	}

	public override void AwareArrowExitNear()
	{
		base.AwareArrowExitNear();
		if (UnityEngine.Random.Range(0f, 1f) <= _awareEscapePct)
		{
			ActionEscape();
		}
		else
		{
			_arrowNearAware = true;
		}
	}

	public void NotifySearchingForPlayer(bool searchingEnemy)
	{
		if (IsTalking(VoiceSet.unawareIdle))
		{
			StopTalk();
		}
		if (searchingEnemy && (bool)Squad && Squad.CanBarkCommand(VoiceSet.search, Squad.BarkCommandTypes.Search, GetInstanceID()))
		{
			Talk(VoiceSet.search);
		}
	}

	public void NotifyAwareOfPlayer(bool searched)
	{
		if (searched)
		{
			Talk(VoiceSet.found);
		}
		else
		{
			Talk(VoiceSet.discover);
		}
		if ((bool)Squad)
		{
			Squad.NotifyAwareOfPlayer(searched);
		}
	}

	public bool GetTaunting()
	{
		return _state == eState.Taunt;
	}

	public bool GetCharging()
	{
		return _state == eState.Charge;
	}

	public bool GetMoving()
	{
		if (_state != eState.Charge)
		{
			return _state == eState.MoveToPos;
		}
		return true;
	}

	public bool GetIdle()
	{
		return _state == eState.Idle;
	}

	public bool GetPreAttack()
	{
		return _state == eState.PreAttack;
	}

	public bool GetPreAttackBlock()
	{
		if (GetPreAttack())
		{
			return _states[2].StateTime < _preAttackBlockTime;
		}
		return false;
	}

	public bool GetAttacking()
	{
		if (_state != eState.PreAttack && _state != eState.SingleAttack && _state != eState.RangedAttack && _state != eState.ComboAttack)
		{
			return _state == eState.BossComboAttack;
		}
		return true;
	}

	public bool GetSwinging()
	{
		if (_state != eState.SingleAttack && _state != eState.ComboAttack)
		{
			return _state == eState.BossComboAttack;
		}
		return true;
	}

	public bool GetBlocked()
	{
		return _state == eState.Blocked;
	}

	public bool IsBreathing()
	{
		if (!IsTalking(VoiceSet.breathingIdle) && !IsTalking(VoiceSet.injuredBreathingIdle))
		{
			return IsTalking(VoiceSet.runningBreathingIdle);
		}
		return true;
	}

	private EnemyState State(eState state)
	{
		return _states[(int)state];
	}

	protected override void CharacterAwake()
	{
		base.CharacterAwake();
		_states = new EnemyState[Enum.GetNames(typeof(eState)).Length];
		_states[0] = new EnemyStateAlive(this, Color.black);
		_states[1] = new EnemyStateIdle(this, Color.white);
		_states[2] = new EnemyStatePreAttack(this, Color.yellow);
		_states[3] = new EnemyStateSingleAttack(this, Color.red);
		_states[4] = new EnemyStateCombo(this, new Color(0.6f, 0f, 0f));
		_states[5] = new EnemyStateBossCombo(this, new Color(0.4f, 0f, 0f));
		_states[6] = new EnemyStateRangedAttack(this, new Color(1f, 0.75f, 0.8f));
		_states[7] = new EnemyStateDead(this, Color.black);
		_states[8] = new EnemyStateBlocked(this, new Color(0.5f, 0f, 1f));
		_states[9] = new EnemyStateCounter(this, new Color(1f, 0.5f, 0f));
		_states[10] = new EnemyStateMoveToPos(this, Color.blue);
		_states[11] = new EnemyStateCharge(this, Color.cyan);
		_states[12] = new EnemyStateTaunt(this, Color.green);
		_states[13] = new EnemyStateUnaware(this, Color.gray);
		_states[14] = new EnemyStateEscape(this, new Color(0.58f, 0.78f, 0f));
		_states[15] = new EnemyStateTeleport(this, new Color(0f, 0.5f, 0.5f));
	}

	protected override void CharacterStart()
	{
		_moveType = eMoveType.Silent;
		_hitPoints = _startingHitPoints;
		CombatManager.AddToCombat(this);
		SetBehaviour(_startingBehaviour);
		ActionIdle();
	}

	protected override void CharacterUpdate()
	{
		base.CharacterUpdate();
		HitTimer = Mathf.Max(0f, HitTimer - Time.deltaTime);
		_timeSinceLastHit = Mathf.Min(float.MaxValue, _timeSinceLastHit + Time.deltaTime);
		if (HitTimer > 0f)
		{
			DebugExtension.DebugLocalCube(base.transform, Vector3.one * 0.5f, Color.magenta, new Vector3(0f, 1.5f, 0f));
		}
		if (!base.Dead && !IsTalking() && Behaviour != eBehaviour.Cinema)
		{
			SoundEvent soundEvent = null;
			soundEvent = (((bool)VoiceSet.runningBreathingIdle && _moveType == eMoveType.Run) ? VoiceSet.runningBreathingIdle : ((!((float)_hitPoints / (float)_startingHitPoints <= _injuredBreathingPct)) ? VoiceSet.breathingIdle : VoiceSet.injuredBreathingIdle));
			if ((bool)soundEvent)
			{
				Talk(soundEvent, isBreathing: true);
			}
		}
		if (_state != _nextState)
		{
			_states[(int)_state].ExitState();
			_lastState = _state;
			_state = _nextState;
			_states[(int)_state].EnterState();
		}
		_states[(int)_state].UpdateState();
	}
}
