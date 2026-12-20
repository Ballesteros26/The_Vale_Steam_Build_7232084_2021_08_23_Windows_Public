using UnityEngine;

public abstract class Character : MonoBehaviour
{
	public enum eMoveType
	{
		Walk = 0,
		Run = 1,
		Sneak = 2,
		Silent = 3
	}

	[Header("Awareness")]
	[SerializeField]
	private float _awareNearRadius;

	[SerializeField]
	private float _awareFarRadius;

	[SerializeField]
	private float _awarePlayerWalkedTooLongTime = 2f;

	private float _awarePlayerWalkTimer;

	[Header("Footsteps")]
	[SerializeField]
	[EnumArray(typeof(eMoveType))]
	private float[] _stepDistance = new float[3];

	private float _stepAccumulateDistance;

	private Vector3 _lastPosition;

	protected eMoveType _moveType;

	private SoundEvent _currentTalk;

	private bool _currentTalkBreathing;

	[SerializeField]
	private float _voiceInterruptFadeTime = 0.3f;

	private int _useLocationTypeOverride;

	private LocationType _locationTypeOverride;

	public bool Untouchable { get; protected set; }

	public float AwareNearRadius => _awareNearRadius;

	protected bool AwarePlayerNear { get; private set; }

	public float AwareFarRadius => _awareFarRadius;

	protected bool AwarePlayerFar { get; private set; }

	public bool DisableAwareness { get; set; }

	public virtual float StepDistance => _stepDistance[(int)MoveType];

	public virtual eMoveType MoveType => _moveType;

	public bool Moving { get; private set; }

	public bool Dead { get; protected set; }

	public abstract Transform Head { get; }

	public abstract Transform Body { get; }

	public abstract Transform Feet { get; }

	public abstract Transform Impact { get; }

	public abstract VoiceSet VoiceSet { get; }

	public abstract Armour ArmourSet { get; }

	public abstract MovementSet MovementSet { get; }

	public abstract eFaction Faction { get; }

	public float Noise
	{
		get
		{
			if (!ArmourSet)
			{
				return 0f;
			}
			return ArmourSet.NoiseRadius;
		}
	}

	public virtual float CriticialHitModifier => 1f;

	public virtual bool CriticalVulnerable { get; protected set; }

	protected int LocationTypeIndex
	{
		get
		{
			if (_useLocationTypeOverride > 0)
			{
				return (int)_locationTypeOverride;
			}
			return (int)GameManager.LocationType;
		}
	}

	public void SetLocationTypeOverride(LocationType locationType)
	{
		_useLocationTypeOverride++;
		_locationTypeOverride = locationType;
	}

	public void UnSetLocationTypeOverride()
	{
		_useLocationTypeOverride--;
	}

	public void ResetLocationTypeOverride()
	{
		_useLocationTypeOverride = 0;
	}

	public void Teleport(Vector3 position, Quaternion rotation)
	{
		base.transform.position = position;
		base.transform.rotation = rotation;
		_stepAccumulateDistance = 0f;
		_lastPosition = position;
	}

	protected virtual void CharacterAwake()
	{
		_lastPosition = base.transform.position;
	}

	protected virtual void CharacterStart()
	{
	}

	protected virtual void CharacterDestroy()
	{
	}

	protected virtual void CharacterUpdate()
	{
		if (UseAwareness())
		{
			UpdateAwarenessForPlayer();
			ProjectileManager.UpdateAwareness(this);
		}
	}

	protected virtual void AwarePlayerEnterNear()
	{
		PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.NearAware);
	}

	protected virtual void AwarePlayerExitNear()
	{
	}

	protected virtual void AwarePlayerEnterFar()
	{
		PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.FarAware);
	}

	protected virtual void AwarePlayerExitFar()
	{
	}

	protected virtual void AwarePlayerWalkedTooLong()
	{
	}

	public virtual void AwareArrowEnterNear()
	{
		PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.ArrowAwareEnterNear);
	}

	public virtual void AwareArrowExitNear()
	{
		PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.ArrowAwareExitNear);
	}

	public virtual void AwareArrowEnterFar()
	{
		PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.ArrowAwareEnterFar);
	}

	public virtual void AwareArrowExitFar()
	{
		PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.ArrowAwareExitFar);
	}

	public virtual void AwareArrowExitFarLeft()
	{
		PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.ArrowAwareExitFarLeft);
	}

	public virtual void AwareArrowExitFarRight()
	{
		PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.ArrowAwareExitFarRight);
	}

	protected virtual void CharacterLateUpdate()
	{
		Vector3 position = base.transform.position;
		if (position != _lastPosition && StepDistance > 0f)
		{
			_stepAccumulateDistance += Vector3.Distance(position, _lastPosition);
			if (_stepAccumulateDistance >= StepDistance)
			{
				_stepAccumulateDistance = 0f;
				SoundEvent soundEvent = null;
				SoundEvent soundEvent2 = null;
				if (MoveType == eMoveType.Walk)
				{
					if ((bool)ArmourSet)
					{
						soundEvent = ArmourSet.WalkBase;
					}
					if (MovementSet.Walks.Length > LocationTypeIndex)
					{
						soundEvent2 = MovementSet.Walks[LocationTypeIndex];
					}
				}
				else if (MoveType == eMoveType.Run)
				{
					if ((bool)ArmourSet)
					{
						soundEvent = ArmourSet.RunBase;
					}
					if (MovementSet.Runs.Length > LocationTypeIndex)
					{
						soundEvent2 = MovementSet.Runs[LocationTypeIndex];
					}
				}
				else if (MoveType == eMoveType.Sneak)
				{
					if ((bool)ArmourSet)
					{
						soundEvent = ArmourSet.lightWalkBase;
					}
					if (MovementSet.lightWalks.Length > LocationTypeIndex)
					{
						soundEvent2 = MovementSet.lightWalks[LocationTypeIndex];
					}
				}
				if ((bool)soundEvent)
				{
					SoundManager.PlaySound(soundEvent, GetInstanceID(), Feet);
				}
				if ((bool)soundEvent2)
				{
					SoundManager.PlaySound(soundEvent2, GetInstanceID(), Feet);
				}
			}
		}
		bool moving = Moving;
		if (position != _lastPosition)
		{
			Moving = true;
		}
		else
		{
			Moving = false;
		}
		if (!moving && Moving)
		{
			_stepAccumulateDistance = 0f;
			if ((bool)ArmourSet)
			{
				SoundManager.PlaySound(ArmourSet.TurnBase, GetInstanceID(), Feet);
			}
			if (MovementSet.Turns.Length > LocationTypeIndex)
			{
				SoundManager.PlaySound(MovementSet.Turns[LocationTypeIndex], GetInstanceID(), Feet);
			}
		}
		_lastPosition = position;
	}

	private void Awake()
	{
		CharacterAwake();
	}

	private void Start()
	{
		CharacterStart();
	}

	private void Destory()
	{
		CharacterDestroy();
	}

	private void Update()
	{
		CharacterUpdate();
	}

	private void LateUpdate()
	{
		CharacterLateUpdate();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!Dead && !Untouchable)
		{
			WeaponMelee component = other.GetComponent<WeaponMelee>();
			if ((bool)component && component.Faction != Faction)
			{
				NotifyHit(component);
				component.ResetWeapon();
			}
			WeaponProjectile component2 = other.GetComponent<WeaponProjectile>();
			if ((bool)component2 && component2.Stats.Faction != Faction)
			{
				NotifyHit(component2);
				component2.ResetProjectile();
			}
		}
	}

	protected virtual void NotifyHit(Weapon weapon)
	{
	}

	protected virtual void NotifyDamaged(int damage, bool criticalHit, bool heavyAttack)
	{
	}

	public virtual void NotifyBlocked()
	{
	}

	public virtual void NotifyHitOpponent()
	{
	}

	public virtual void NotifyBlockedOpponent()
	{
	}

	public virtual void ForceDamage(int damage)
	{
		if (!Dead)
		{
			if ((bool)VoiceSet.critReact)
			{
				Talk(VoiceSet.critReact);
			}
			NotifyDamaged(damage, criticalHit: false, heavyAttack: false);
		}
	}

	protected virtual void ProcessHit(Weapon weapon)
	{
		int num = 0;
		weapon.Owner.NotifyHitOpponent();
		float num2 = Random.Range(0f, 1f);
		bool flag = false;
		if (!weapon.GuardBroke)
		{
			if (CriticalVulnerable)
			{
				flag = true;
			}
			else if (weapon.HeavyAttack && num2 < ArmourSet.takeHeavyCriticalChance + weapon.Stats.heavyCritChanceModifier + weapon.CriticalBonus)
			{
				flag = true;
			}
			else if (!weapon.HeavyAttack && num2 < ArmourSet.takeCriticalChance + weapon.Stats.critChanceModifier + weapon.CriticalBonus)
			{
				flag = true;
			}
		}
		if (weapon.Stats.ItemType == ItemStats.eItemType.MeleeWeapon)
		{
			WeaponMeleeStats weaponMeleeStats = (WeaponMeleeStats)weapon.Stats;
			if (flag)
			{
				SoundManager.PlaySound(ArmourSet.CritModifiers[(int)weaponMeleeStats.Category], GetInstanceID(), Impact);
			}
			SoundManager.PlaySound(ArmourSet.MeleeImpacts[WeaponMeleeStats.GetImpactIndex(weaponMeleeStats.Category, weapon.HeavyAttack)], GetInstanceID(), Impact);
			num = ArmourSet.DamageReductions[(int)weaponMeleeStats.Category];
		}
		else if (weapon.Stats.ItemType == ItemStats.eItemType.RangedWeapon)
		{
			if (flag)
			{
				SoundManager.PlaySound(ArmourSet.critModifierRanged, GetInstanceID(), Impact);
			}
			SoundManager.PlaySound(ArmourSet.rangedImpact, GetInstanceID(), Impact);
		}
		if (weapon.DamangeBonus > 0)
		{
			SoundManager.PlaySound(weapon.Stats.fireEffectImpact, GetInstanceID(), Impact);
		}
		if ((bool)weapon.Stats.fireWeaponImpact)
		{
			SoundManager.PlaySound(weapon.Stats.fireWeaponImpact, GetInstanceID(), Impact);
		}
		if (flag && (bool)VoiceSet.critReact)
		{
			Talk(VoiceSet.critReact);
		}
		else if (!IsTalking(VoiceSet.critReact))
		{
			if (weapon.Stats.ItemType == ItemStats.eItemType.RangedWeapon && (bool)VoiceSet.rangedReact)
			{
				Talk(VoiceSet.rangedReact);
			}
			else if ((bool)VoiceSet.hitReact)
			{
				Talk(VoiceSet.hitReact);
			}
		}
		int num3 = 0;
		if (weapon.HeavyAttack)
		{
			num3 = weapon.Stats.heavyBaseDamage + weapon.DamangeBonus - num;
			if (flag)
			{
				num3 *= (int)((float)weapon.Stats.heavyCritMultiplier * CriticialHitModifier);
			}
		}
		else
		{
			num3 = weapon.Stats.baseDamage + weapon.DamangeBonus - num;
			if (flag)
			{
				num3 *= (int)((float)weapon.Stats.critMultiplier * CriticialHitModifier);
			}
		}
		if (num3 == 0 && weapon.Stats.baseDamage != 0)
		{
			Debug.LogWarning(string.Concat(weapon.name, " - ", weapon.Stats, " caused zero damage on character ", base.name));
		}
		NotifyDamaged(num3, flag, weapon.HeavyAttack);
	}

	private void OnDrawGizmos()
	{
		if (UseAwareness())
		{
			Vector3 position = new Vector3(base.transform.position.x, 0f, base.transform.position.z);
			if (_awareNearRadius > 0f)
			{
				DebugExtension.DrawCircle(position, Color.red, _awareNearRadius);
			}
			if (_awareFarRadius > 0f)
			{
				DebugExtension.DrawCircle(position, Color.green, _awareFarRadius);
			}
		}
		if (Noise > 0f)
		{
			DebugExtension.DrawCircle(new Vector3(base.transform.position.x, 0f, base.transform.position.z), Color.blue, Noise);
		}
	}

	public bool IsTalking(bool includeBreathing = true)
	{
		if ((bool)_currentTalk && (includeBreathing || (!includeBreathing && !_currentTalkBreathing)) && SoundManager.IsSoundPlaying(_currentTalk, GetInstanceID()))
		{
			return true;
		}
		return false;
	}

	protected bool IsTalking(SoundEvent line)
	{
		if ((bool)_currentTalk && _currentTalk == line && SoundManager.IsSoundPlaying(_currentTalk, GetInstanceID()))
		{
			return true;
		}
		return false;
	}

	public void Talk(SoundEvent se, bool isBreathing = false)
	{
		StopTalk();
		_currentTalk = se;
		_currentTalkBreathing = isBreathing;
		SoundManager.PlaySound(_currentTalk, GetInstanceID(), Head);
	}

	protected void StopTalk(bool includeBreathing = true)
	{
		if ((bool)_currentTalk && (includeBreathing || (!includeBreathing && !_currentTalkBreathing)))
		{
			SoundManager.StopSound(_currentTalk, GetInstanceID(), _voiceInterruptFadeTime);
			_currentTalk = null;
		}
	}

	protected virtual bool UseAwareness()
	{
		if (!DisableAwareness && (_awareFarRadius > 0f || _awareNearRadius > 0f))
		{
			return true;
		}
		return false;
	}

	private void UpdateAwarenessForPlayer()
	{
		Vector2 a = new Vector2(base.transform.position.x, base.transform.position.z);
		Vector2 b = new Vector2(PlayerManager.Player.transform.position.x, PlayerManager.Player.transform.position.z);
		float num = Vector2.Distance(a, b) - PlayerManager.Player.Noise;
		if (_awareNearRadius > 0f)
		{
			if (num < _awareNearRadius)
			{
				if (!AwarePlayerNear)
				{
					AwarePlayerEnterNear();
				}
				AwarePlayerNear = true;
			}
			else
			{
				if (AwarePlayerNear)
				{
					AwarePlayerExitNear();
				}
				AwarePlayerNear = false;
			}
		}
		if (_awareFarRadius > 0f)
		{
			if (num < _awareFarRadius)
			{
				if (!AwarePlayerFar)
				{
					AwarePlayerEnterFar();
				}
				AwarePlayerFar = true;
			}
			else
			{
				if (AwarePlayerFar)
				{
					AwarePlayerExitFar();
				}
				AwarePlayerFar = false;
			}
		}
		if (AwarePlayerFar)
		{
			if (PlayerManager.Player.MoveType != eMoveType.Sneak && PlayerManager.Player.Moving)
			{
				_awarePlayerWalkTimer += Time.deltaTime;
				if (_awarePlayerWalkTimer > _awarePlayerWalkedTooLongTime)
				{
					AwarePlayerWalkedTooLong();
					_awarePlayerWalkTimer = 0f;
				}
			}
			else
			{
				_awarePlayerWalkTimer = 0f;
			}
		}
		else
		{
			_awarePlayerWalkTimer = 0f;
		}
	}
}
