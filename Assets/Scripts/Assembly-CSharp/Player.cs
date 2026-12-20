using System;
using System.Collections;
using UnityEngine;

public class Player : Character
{
	public enum eGender
	{
		Male = 0,
		Female = 1
	}

	public enum eEffort
	{
		EffortNone = 0,
		EffortLow = 1,
		EffortMedium = 2,
		EffortHigh = 3
	}

	public enum eSoundSources
	{
		None = 0,
		Head = 1,
		Feet = 2,
		LeftShoulder = 3,
		RightShoulder = 4,
		FrontCenter = 5,
		FrontLeft = 6,
		FrontRight = 7,
		Body = 8,
		HeadNoLook = 9,
		Impact = 10
	}

	public class CinemaMoveRequest
	{
		public bool Request;

		public float MaxMoveSpeed;

		public float CurrentSpeed;

		public float RotateSpeed;

		public float StepDistance;

		public eMoveType MoveType;

		public Transform Destination;
	}

	[SerializeField]
	private SphereCollider _collider;

	[SerializeField]
	[EnumArray(typeof(ControlType))]
	private PlayerState[] _states = new PlayerState[0];

	private int _stateIndex;

	[Header("Equipment")]
	private WeaponMeleeStatsPlayer _overrideMeleeWeapon;

	private WeaponMeleeStatsPlayer _weaponStats;

	private WeaponRangedStatsPlayer _overrideRangedWeapon;

	private WeaponRangedStatsPlayer _weaponRangedStats;

	private Armour _overrideArmour;

	private Armour _armourSet;

	private ShieldStats _overrideShield;

	private ShieldStats _shieldStats;

	[SerializeField]
	private Shield _shield;

	[SerializeField]
	private WeaponMeleePlayer _playerWeapon;

	[SerializeField]
	private RelicStats _relicStats;

	private int _blockManaTier;

	private int _hitManaTier;

	[SerializeField]
	private MagicStatsFireSword _fireSwordStats;

	private int _fireSwordTier;

	[SerializeField]
	private MagicStatsFireWall _fireWallStats;

	private int _fireWallTier;

	[SerializeField]
	private MovementSet _movementSet;

	[SerializeField]
	private VoiceSet _voiceSet;

	[SerializeField]
	[EnumArray(typeof(eSoundSources))]
	private Transform[] _soundSources = new Transform[0];

	[SerializeField]
	private ForceFeedback _hitFeedback;

	[SerializeField]
	private ForceFeedback _heartbeatFeedback;

	[SerializeField]
	private SoundEvent _heartbeatSound;

	public bool enableSword = true;

	public bool enableShield = true;

	public bool enableBow;

	public bool enableFireSword = true;

	public bool enableFireWall = true;

	[Header("Player Settings")]
	[SerializeField]
	private int _startHitPoints = 5;

	[SerializeField]
	private int _maxMana = 5;

	[SerializeField]
	private SoundEvent _manaFull;

	[SerializeField]
	private SoundEvent _manaFullLoop;

	[SerializeField]
	private float _hitReactTime = 0.5f;

	[SerializeField]
	[Range(0f, 1f)]
	private float _heartbeatPct = 0.3f;

	public CinemaMoveRequest CinemaMove = new CinemaMoveRequest();

	[SerializeField]
	private float _countDownDeathTime = 2.3f;

	[SerializeField]
	private float _attackInterruptDuration = 1f;

	private float _attackInterruptTimer;

	[Header("Locomotion Settings")]
	[SerializeField]
	private float _maxMoveSpeed = 1.5f;

	[SerializeField]
	private float _moveDamp = 3.5f;

	[SerializeField]
	private float _maxRotateSpeed = 70f;

	[SerializeField]
	private float _rotateDamp = 1f;

	[SerializeField]
	[Range(0f, 90f)]
	private float _moveRotateAngle = 45f;

	[SerializeField]
	[Range(0f, 1f)]
	private float _sneakThreshold = 0.8f;

	private Vector3 _dampMove = Vector2.zero;

	private float _dampLook;

	[SerializeField]
	private LayerMask _wallLayer = 0;

	private Vector3[] _moveRaycheckDirection = new Vector3[3];

	private float _moveRaycheckDistance = 0.85f;

	private bool _pressingAgainstWall;

	public PlayerState CurrentState => _states[_stateIndex];

	public eGender Gender { get; set; }

	public override eFaction Faction => eFaction.Player;

	public bool Invincible { get; set; }

	public bool DisableMove { get; set; }

	public WeaponMeleeStatsPlayer WeaponStats
	{
		get
		{
			if (!_overrideMeleeWeapon)
			{
				return _weaponStats;
			}
			return _overrideMeleeWeapon;
		}
	}

	public WeaponMeleeStatsPlayer InventoryWeaponStats => _weaponStats;

	public bool IsWeaponOverride => _overrideMeleeWeapon;

	public WeaponRangedStatsPlayer WeaponRangedStats
	{
		get
		{
			if (!_overrideRangedWeapon)
			{
				return _weaponRangedStats;
			}
			return _overrideRangedWeapon;
		}
	}

	public WeaponRangedStatsPlayer InventoryWeaponRangedStats => _weaponRangedStats;

	public bool IsRangedWeaponOverride => _overrideRangedWeapon;

	public override Armour ArmourSet
	{
		get
		{
			if (!_overrideArmour)
			{
				return _armourSet;
			}
			return _overrideArmour;
		}
	}

	public Armour InventoryArmourSet => _armourSet;

	public bool IsArmourOverride => _overrideArmour;

	public ShieldStats ShieldStats
	{
		get
		{
			if (!_overrideShield)
			{
				return _shieldStats;
			}
			return _overrideShield;
		}
	}

	public ShieldStats InventoryShieldStats => _shieldStats;

	public bool IsShieldOverride => _overrideShield;

	public Shield Shield => _shield;

	public WeaponMeleePlayer PlayerWeapon => _playerWeapon;

	public RelicStats RelicStats => _relicStats;

	public int OverrideBlockManaTier { get; set; }

	public int BlockManaTier
	{
		get
		{
			if (!IsBlockManaOverride)
			{
				return _blockManaTier;
			}
			return OverrideBlockManaTier;
		}
		set
		{
			_blockManaTier = value;
		}
	}

	public bool IsBlockMana => _blockManaTier > 0;

	public bool IsBlockManaOverride => OverrideBlockManaTier > 0;

	public int OverrideHitManaTier { get; set; }

	public int HitManaTier
	{
		get
		{
			if (!IsHitManaOverride)
			{
				return _hitManaTier;
			}
			return OverrideHitManaTier;
		}
		set
		{
			_hitManaTier = value;
		}
	}

	public bool IsHitMana => _hitManaTier > 0;

	public bool IsHitManaOverride => OverrideHitManaTier > 0;

	public MagicStatsFireSword FireSwordStats => _fireSwordStats;

	public int OverrideFireSwordTier { get; set; }

	public int FireSwordTier
	{
		get
		{
			if (!IsFireSwordOverride)
			{
				return _fireSwordTier;
			}
			return OverrideFireSwordTier;
		}
		set
		{
			_fireSwordTier = value;
		}
	}

	public bool IsFireSword => _fireSwordTier > 0;

	public bool IsFireSwordOverride => OverrideFireSwordTier > 0;

	public MagicStatsFireWall FireWallStats => _fireWallStats;

	public int OverrideFireWallTier { get; set; }

	public int FireWallTier
	{
		get
		{
			if (!IsFireWallOverride)
			{
				return _fireWallTier;
			}
			return OverrideFireWallTier;
		}
		set
		{
			_fireWallTier = value;
		}
	}

	public bool IsFireWall => _fireWallTier > 0;

	public bool IsFireWallOverride => OverrideFireWallTier > 0;

	public override MovementSet MovementSet => _movementSet;

	public override VoiceSet VoiceSet => _voiceSet;

	public override Transform Head => SoundSource(eSoundSources.Head);

	public override Transform Body => SoundSource(eSoundSources.Body);

	public override Transform Feet => SoundSource(eSoundSources.Feet);

	public override Transform Impact => SoundSource(eSoundSources.Impact);

	public int MaxHitPoints => (int)((float)_startHitPoints * CombatManager.DifficultyModifierHitPoint);

	public int HitPoints { get; private set; }

	public int MaxMana => _maxMana;

	public int Mana { get; set; }

	public SoundEvent ManaFull => _manaFull;

	public SoundEvent ManaFullLoop => _manaFullLoop;

	public float HitReactTimer { get; private set; }

	public int Coin { get; set; }

	public bool Exhausted { get; set; }

	public StoryFlag QuestComplete { get; set; }

	public override float StepDistance
	{
		get
		{
			if (CinemaMove.Request)
			{
				return CinemaMove.StepDistance;
			}
			return base.StepDistance;
		}
	}

	public override eMoveType MoveType
	{
		get
		{
			if (CinemaMove.Request)
			{
				return CinemaMove.MoveType;
			}
			return base.MoveType;
		}
	}

	public bool AttackInterrupted => _attackInterruptTimer > 0f;

	public override float CriticialHitModifier => CombatManager.DifficultyModifierEnemyCriticalHitDamage;

	public float MoveDamp => _moveDamp;

	public Transform SoundSource(eSoundSources source)
	{
		return _soundSources[(int)source];
	}

	public void SetState(ControlType type)
	{
		if ((bool)_states[_stateIndex])
		{
			_states[_stateIndex].ExitState();
		}
		_stateIndex = (int)type;
		if ((bool)_states[_stateIndex])
		{
			_states[_stateIndex].EnterState();
		}
		_dampMove = Vector3.zero;
		_dampLook = 0f;
	}

	public void GiveFullMana()
	{
		if ((bool)_states[_stateIndex])
		{
			_states[_stateIndex].NotifyGiveFullMana();
		}
	}

	public bool HasItem(ItemStats item)
	{
		bool result = false;
		if (item != null)
		{
			if (item.ItemType == ItemStats.eItemType.MeleeWeapon)
			{
				result = _weaponStats == (WeaponMeleeStatsPlayer)item;
			}
			else if (item.ItemType == ItemStats.eItemType.RangedWeapon)
			{
				result = _weaponRangedStats == (WeaponRangedStatsPlayer)item;
			}
			else if (item.ItemType == ItemStats.eItemType.Armour)
			{
				result = _armourSet == (Armour)item;
			}
			else if (item.ItemType == ItemStats.eItemType.Shield)
			{
				result = _shieldStats == (ShieldStats)item;
			}
		}
		return result;
	}

	public void GiveItem(ItemStats item)
	{
		if (item != null)
		{
			GiveItem(item.ItemType, item);
		}
	}

	public void GiveItem(ItemStats.eItemType itemType, ItemStats item)
	{
		switch (itemType)
		{
		case ItemStats.eItemType.MeleeWeapon:
			_weaponStats = (WeaponMeleeStatsPlayer)item;
			break;
		case ItemStats.eItemType.RangedWeapon:
			_weaponRangedStats = (WeaponRangedStatsPlayer)item;
			break;
		case ItemStats.eItemType.Armour:
			_armourSet = (Armour)item;
			break;
		case ItemStats.eItemType.Shield:
			_shieldStats = (ShieldStats)item;
			break;
		}
	}

	public void OverrideItem(ItemStats item)
	{
		if (item != null)
		{
			if (item.ItemType == ItemStats.eItemType.MeleeWeapon)
			{
				_overrideMeleeWeapon = (WeaponMeleeStatsPlayer)item;
			}
			else if (item.ItemType == ItemStats.eItemType.RangedWeapon)
			{
				_overrideRangedWeapon = (WeaponRangedStatsPlayer)item;
			}
			else if (item.ItemType == ItemStats.eItemType.Armour)
			{
				_overrideArmour = (Armour)item;
			}
			else if (item.ItemType == ItemStats.eItemType.Shield)
			{
				_overrideShield = (ShieldStats)item;
			}
		}
		else
		{
			ClearItemOverrides();
		}
	}

	public ItemStats GetInventoryItemStats(ItemStats.eItemType itemType)
	{
		switch (itemType)
		{
		case ItemStats.eItemType.MeleeWeapon:
			return InventoryWeaponStats;
		case ItemStats.eItemType.RangedWeapon:
			return InventoryWeaponRangedStats;
		case ItemStats.eItemType.Armour:
			return InventoryArmourSet;
		case ItemStats.eItemType.Shield:
			return InventoryShieldStats;
		default:
			return null;
		}
	}

	public void ClearItemOverrides()
	{
		_overrideMeleeWeapon = null;
		_overrideRangedWeapon = null;
		_overrideArmour = null;
		_overrideShield = null;
	}

	public void ClearMagicOverrides()
	{
		OverrideBlockManaTier = 0;
		OverrideHitManaTier = 0;
		OverrideFireSwordTier = 0;
		OverrideFireWallTier = 0;
	}

	public void FireSwordActivate(bool forced)
	{
		if (!forced)
		{
			Talk(_voiceSet.fireSwordActivate[FireSwordTier - 1]);
		}
		PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.PlayerUsedMagic);
		PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.PlayerUsedMagicFireSword);
	}

	public void FireWallActivate()
	{
		Talk(_voiceSet.fireWallActivate[FireWallTier - 1]);
		PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.PlayerUsedMagic);
		PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.PlayerUsedMagicFireWall);
	}

	public void ForceFlamingSwordSounds()
	{
		if ((bool)_states[_stateIndex])
		{
			_states[_stateIndex].NotifyForceFlamingSwordSounds();
		}
	}

	public void ForceFlamingSword()
	{
		if ((bool)_states[_stateIndex])
		{
			_states[_stateIndex].NotifyForceFlamingSword();
		}
	}

	public void ForceFailState()
	{
		StartCoroutine(ProcessPlayerDeath(playDeathEffect: false));
	}

	private void Awake()
	{
		Gender = eGender.Female;
		for (int i = 0; i < _states.Length; i++)
		{
			if ((bool)_states[i])
			{
				_states[i].Initialize(this);
			}
		}
		CombatManager.OnDifficultyChanged = (Action<CombatManager.Difficulties, CombatManager.Difficulties>)Delegate.Combine(CombatManager.OnDifficultyChanged, new Action<CombatManager.Difficulties, CombatManager.Difficulties>(OnDifficultyChanged));
	}

	protected override void CharacterUpdate()
	{
		base.CharacterUpdate();
		SoundSource(eSoundSources.Head).position = CameraManager.HeadLook.position;
		SoundSource(eSoundSources.Head).rotation = CameraManager.HeadLook.rotation;
		_attackInterruptTimer = Mathf.Max(0f, _attackInterruptTimer - Time.deltaTime);
		HitReactTimer = Mathf.Max(0f, HitReactTimer - Time.deltaTime);
		if (HitReactTimer > 0f)
		{
			DebugExtension.DebugLocalCube(base.transform, Vector3.one * 0.5f, Color.magenta);
		}
		if (!base.Dead && !MenuPause.Paused && !MenuCharacter.Opened && (bool)_states[_stateIndex])
		{
			_states[_stateIndex].UpdateState();
		}
	}

	public override void NotifyHitOpponent()
	{
		base.NotifyHitOpponent();
		if ((bool)_states[_stateIndex])
		{
			_states[_stateIndex].NotifyHitOpponent();
		}
	}

	public override void NotifyBlockedOpponent()
	{
		base.NotifyBlockedOpponent();
		_attackInterruptTimer = _attackInterruptDuration;
	}

	protected override void NotifyHit(Weapon weapon)
	{
		base.NotifyHit(weapon);
		Vector3 vector = new Vector3(weapon.transform.position.x - Body.position.x, 0f, weapon.transform.position.z - Body.position.z);
		Vector3 vector2 = new Vector3(Body.position.x, weapon.transform.position.y, Body.position.z);
		Impact.position = vector2 + vector.normalized * _collider.radius;
		ProcessHit(weapon);
	}

	public override void NotifyBlocked()
	{
		base.NotifyBlocked();
		if ((bool)_states[_stateIndex])
		{
			_states[_stateIndex].NotifyBlocked();
		}
	}

	protected override void NotifyDamaged(int damage, bool criticalHit, bool heavyAttack)
	{
		base.NotifyDamaged(damage, criticalHit, heavyAttack);
		if (!Invincible)
		{
			if (HitReactTimer == 0f)
			{
				HitReactTimer = _hitReactTime;
			}
			if (criticalHit)
			{
				PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.CritialInjuredPlayer);
			}
			PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.InjuredPlayer);
			HitPoints -= damage;
			InputManager.SetRumble(_hitFeedback);
			if (HitPoints <= 0 && !base.Dead)
			{
				StartCoroutine(ProcessPlayerDeath());
			}
			else if ((float)HitPoints / (float)MaxHitPoints < _heartbeatPct)
			{
				StartHeartbeat();
			}
		}
	}

	public void UpdateMovement(Vector2 move, Vector2 look)
	{
		Vector3 target = Vector3.zero;
		float target2 = 0f;
		if (InputManager.PlayerForceSneak.ReadValue<float>() > 0f)
		{
			move *= _sneakThreshold;
		}
		float magnitude = move.magnitude;
		if (magnitude > 0f)
		{
			Boundary boundary = null;
			Vector3 direction = new Vector3(move.x, 0f, move.y);
			Vector3 vector = base.transform.TransformDirection(direction);
			_moveRaycheckDirection[0] = vector * _moveRaycheckDistance;
			_moveRaycheckDirection[1] = Quaternion.Euler(0f, -45f, 0f) * vector * _moveRaycheckDistance;
			_moveRaycheckDirection[2] = Quaternion.Euler(0f, 45f, 0f) * vector * _moveRaycheckDistance;
			for (int i = 0; i < _moveRaycheckDirection.Length; i++)
			{
				if (Physics.Raycast(Vector3.up + base.transform.position, _moveRaycheckDirection[i], out var hitInfo, _moveRaycheckDistance, _wallLayer))
				{
					Debug.DrawRay(Vector3.up + base.transform.position, _moveRaycheckDirection[i], Color.red);
					boundary = hitInfo.collider.GetComponent<Boundary>();
				}
				else
				{
					Debug.DrawRay(Vector3.up + base.transform.position, _moveRaycheckDirection[i], Color.green);
				}
			}
			if ((bool)boundary)
			{
				if (!_pressingAgainstWall)
				{
					int instanceID = GetInstanceID();
					if (!SoundManager.IsSoundPlaying(_movementSet.HitWalls[(int)boundary.Surface], instanceID) && !SoundManager.IsSoundPlaying(_voiceSet.boundaryHit, instanceID))
					{
						SoundManager.PlaySound(_movementSet.HitWalls[(int)boundary.Surface], GetInstanceID(), SoundSource(eSoundSources.Feet));
						if (!GameManager.SequencerPlaying)
						{
							Talk(VoiceSet.boundaryHit);
						}
					}
					_pressingAgainstWall = true;
				}
			}
			else
			{
				if (magnitude > _sneakThreshold)
				{
					_moveType = eMoveType.Walk;
				}
				else
				{
					_moveType = eMoveType.Sneak;
				}
				_pressingAgainstWall = false;
				target = vector;
			}
		}
		else
		{
			_pressingAgainstWall = false;
		}
		if (look.magnitude > 0f && Vector3.Angle(Vector3.forward, new Vector3(Mathf.Abs(look.x), 0f, Mathf.Abs(look.y))) > _moveRotateAngle)
		{
			if (ArmourSet != null && !SoundManager.IsSoundPlaying(ArmourSet.TurnBase, GetInstanceID()))
			{
				SoundManager.PlaySound(ArmourSet.TurnBase, GetInstanceID(), SoundSource(eSoundSources.Feet));
			}
			if (!SoundManager.IsSoundPlaying(MovementSet.Turns[base.LocationTypeIndex], GetInstanceID()))
			{
				SoundManager.PlaySound(MovementSet.Turns[base.LocationTypeIndex], GetInstanceID(), SoundSource(eSoundSources.Feet));
			}
			target2 = look.x;
		}
		_dampMove = Vector3.MoveTowards(_dampMove, target, _moveDamp * Time.deltaTime);
		_dampLook = Mathf.MoveTowards(_dampLook, target2, _rotateDamp * Time.deltaTime);
		base.transform.position += _dampMove * _maxMoveSpeed * Time.deltaTime;
		base.transform.Rotate(new Vector3(0f, _dampLook, 0f) * _maxRotateSpeed * Time.deltaTime);
	}

	public void PlayHeavyBreathing()
	{
		Talk(VoiceSet.exhausted, isBreathing: true);
	}

	public void StopHeavyBreathing()
	{
		if (SoundManager.IsSoundPlaying(VoiceSet.exhausted, GetInstanceID()))
		{
			StopTalk();
		}
	}

	private IEnumerator ProcessPlayerDeath(bool playDeathEffect = true)
	{
		base.Dead = true;
		CombatManager.CombatTransitionAudio = false;
		PlayerManager.SwitchControlType(ControlType.Cinema);
		StopHeartbeat();
		PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.PlayerDeath);
		Vector3 headPosition = SoundSource(eSoundSources.Head).position;
		if (playDeathEffect)
		{
			Talk(VoiceSet.critReact);
			while (IsTalking())
			{
				yield return null;
			}
			Talk(VoiceSet.death);
			SoundManager.PlaySound(_weaponStats.drops[base.LocationTypeIndex], GetInstanceID(), SoundSource(eSoundSources.Feet));
			SoundManager.PlaySound(ArmourSet.death, GetInstanceID(), SoundSource(eSoundSources.Head));
			SoundManager.PlaySound(_movementSet.Deaths[base.LocationTypeIndex], GetInstanceID(), SoundSource(eSoundSources.Head));
			float timer = _countDownDeathTime;
			while (timer >= 0f)
			{
				float y = SoundSource(eSoundSources.Head).position.y;
				SoundSource(eSoundSources.Head).position = new Vector3(SoundSource(eSoundSources.Head).position.x, Mathf.Clamp(y - Time.deltaTime * 1.5f, SoundSource(eSoundSources.Feet).position.y, 2f), SoundSource(eSoundSources.Head).position.z);
				timer -= Time.deltaTime;
				yield return null;
			}
		}
		PlayerManager.OnPlayerEndDeath?.Invoke();
		MusicManager.StartTransition(MusicTransitionList.SFX_transition_death);
		while (!MusicManager.TransitionOutComplete)
		{
			yield return null;
		}
		SoundSource(eSoundSources.Head).position = headPosition;
		GameManager.PlayDeathSequence();
	}

	public void ResurrectPlayer()
	{
		base.Dead = false;
		HitPoints = MaxHitPoints;
	}

	public void ResetHealth()
	{
		HitPoints = MaxHitPoints;
	}

	public void StartHeartbeat()
	{
		InputManager.SetRumble(_heartbeatFeedback);
		if (!SoundManager.IsSoundPlaying(_heartbeatSound, GetInstanceID()))
		{
			SoundManager.PlaySound(_heartbeatSound, GetInstanceID(), Body);
		}
	}

	public void StopHeartbeat()
	{
		InputManager.StopRumble(_heartbeatFeedback);
		SoundManager.StopSound(_heartbeatSound, GetInstanceID());
	}

	private void OnDifficultyChanged(CombatManager.Difficulties fromDifficulty, CombatManager.Difficulties toDifficulty)
	{
		if (fromDifficulty != toDifficulty)
		{
			int num = (int)((float)_startHitPoints * CombatManager.DifficultyModifierHitPoints[(int)fromDifficulty]);
			int num2 = (int)((float)_startHitPoints * CombatManager.DifficultyModifierHitPoints[(int)toDifficulty]);
			float num3 = (float)HitPoints / (float)num;
			HitPoints = Mathf.RoundToInt(num3 * (float)num2);
		}
	}
}
