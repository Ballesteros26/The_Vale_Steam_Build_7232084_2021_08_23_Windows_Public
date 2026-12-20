using System;
using UnityEngine;

public class CombatManager : Manager<CombatManager>
{
	public enum eSlot
	{
		None = 0,
		Left = 1,
		Center = 2,
		Right = 3
	}

	[Serializable]
	private class SoundState
	{
		public string StateGroup = "";

		public string StateName = "";
	}

	public enum Difficulties
	{
		Normal = 0,
		Easy = 1,
		Hard = 2
	}

	[Header("Slots")]
	[SerializeField]
	private Transform _slotRoot;

	[SerializeField]
	[EnumArray(typeof(eSlot))]
	private Transform[] _meleeSlots = new Transform[0];

	[Header("Transition")]
	[SerializeField]
	private SoundState[] _startSoundStates = new SoundState[0];

	[SerializeField]
	private SoundState[] _endSoundStates = new SoundState[0];

	[SerializeField]
	private SoundEvent _startSound;

	[SerializeField]
	private SoundEvent _endSound;

	[Header("Difficulty")]
	[EnumArray(typeof(Difficulties))]
	[SerializeField]
	private float[] _difficultyModifierHitPoint = new float[3] { 1f, 1f, 1f };

	[EnumArray(typeof(Difficulties))]
	[SerializeField]
	private float[] _difficultyModifierDamageDealt = new float[3] { 1f, 1f, 1f };

	[EnumArray(typeof(Difficulties))]
	[SerializeField]
	private float[] _difficultyModifierEnemyCriticalHitDamage = new float[3] { 1f, 1f, 1f };

	[EnumArray(typeof(Difficulties))]
	[SerializeField]
	private float[] _difficultyModifierCoordinatedAttackTime = new float[3] { 1f, 1f, 1f };

	private BaseEnemy[] _enemies = new BaseEnemy[20];

	public static float DifficultyModifierHitPoint => Manager<CombatManager>.Instance._difficultyModifierHitPoint[(int)Difficulty];

	public static float[] DifficultyModifierHitPoints => Manager<CombatManager>.Instance._difficultyModifierHitPoint;

	public static float DifficultyModifierDamageDealt => Manager<CombatManager>.Instance._difficultyModifierDamageDealt[(int)Difficulty];

	public static float DifficultyModifierEnemyCriticalHitDamage => Manager<CombatManager>.Instance._difficultyModifierEnemyCriticalHitDamage[(int)Difficulty];

	public static float DifficultyModifierCoordinatedAttackTime => Manager<CombatManager>.Instance._difficultyModifierCoordinatedAttackTime[(int)Difficulty];

	private static Difficulties _difficulty { get; set; }

	public static Difficulties Difficulty
	{
		get
		{
			return _difficulty;
		}
		set
		{
			OnDifficultyChanged?.Invoke(_difficulty, value);
			_difficulty = value;
		}
	}

	public static Action<Difficulties, Difficulties> OnDifficultyChanged { get; set; }

	public static int EnemyCount { get; private set; }

	public static float TimeSinceLastAttack { get; private set; }

	public static bool CombatTransitionAudio { get; set; }

	public static Action OnCombatStart { get; set; }

	public static Action OnCombatEnd { get; set; }

	public static Transform MeleeSlot(eSlot slot)
	{
		return Manager<CombatManager>.Instance._meleeSlots[(int)slot];
	}

	public static void Attack()
	{
		TimeSinceLastAttack = 0f;
	}

	public static void AddToCombat(BaseEnemy enemy)
	{
		Manager<CombatManager>.Instance.AddEnemy(enemy);
	}

	public static void RemoveFromCombat(BaseEnemy enemy, bool killed = true)
	{
		if (!Manager<CombatManager>.IsQuitting)
		{
			Manager<CombatManager>.Instance.RemoveEnemy(enemy, killed);
		}
	}

	public static void CombatStart()
	{
		if (CombatTransitionAudio)
		{
			for (int i = 0; i < Manager<CombatManager>.Instance._startSoundStates.Length; i++)
			{
				AkSoundEngine.SetState(Manager<CombatManager>.Instance._startSoundStates[i].StateGroup, Manager<CombatManager>.Instance._startSoundStates[i].StateName);
			}
			if ((bool)PlayerManager.Player.WeaponStats)
			{
				SoundManager.PlaySound(PlayerManager.Player.WeaponStats.draw, PlayerManager.Player.GetInstanceID(), PlayerManager.Player.SoundSource(Player.eSoundSources.Body));
			}
			else
			{
				Debug.LogError("Player doesn't have a weapon!!!");
			}
			SoundManager.PlaySound(Manager<CombatManager>.Instance._startSound, Manager<CombatManager>.Instance.GetInstanceID(), Manager<CombatManager>.Instance.transform);
		}
		OnCombatStart?.Invoke();
	}

	public static void CombatEnd()
	{
		if (CombatTransitionAudio)
		{
			for (int i = 0; i < Manager<CombatManager>.Instance._endSoundStates.Length; i++)
			{
				AkSoundEngine.SetState(Manager<CombatManager>.Instance._endSoundStates[i].StateGroup, Manager<CombatManager>.Instance._endSoundStates[i].StateName);
			}
			SoundManager.PlaySound(PlayerManager.Player.WeaponStats.sheath, PlayerManager.Player.GetInstanceID(), PlayerManager.Player.SoundSource(Player.eSoundSources.Body));
			SoundManager.PlaySound(Manager<CombatManager>.Instance._endSound, Manager<CombatManager>.Instance.GetInstanceID(), Manager<CombatManager>.Instance.transform);
		}
		OnCombatEnd?.Invoke();
	}

	public static bool CheckForAttackers()
	{
		bool result = false;
		for (int i = 0; i < Manager<CombatManager>.Instance._enemies.Length; i++)
		{
			if ((bool)Manager<CombatManager>.Instance._enemies[i] && Manager<CombatManager>.Instance._enemies[i].GetAttacking())
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public static bool CheckForTaunters()
	{
		bool result = false;
		for (int i = 0; i < Manager<CombatManager>.Instance._enemies.Length; i++)
		{
			if ((bool)Manager<CombatManager>.Instance._enemies[i] && Manager<CombatManager>.Instance._enemies[i].GetTaunting())
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public static bool CheckForChargers()
	{
		bool result = false;
		for (int i = 0; i < Manager<CombatManager>.Instance._enemies.Length; i++)
		{
			if ((bool)Manager<CombatManager>.Instance._enemies[i] && Manager<CombatManager>.Instance._enemies[i].GetCharging())
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public static bool CheckForMovers()
	{
		bool result = false;
		for (int i = 0; i < Manager<CombatManager>.Instance._enemies.Length; i++)
		{
			if ((bool)Manager<CombatManager>.Instance._enemies[i] && Manager<CombatManager>.Instance._enemies[i].GetMoving())
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public static eSlot GetClosestOpenMeleeSlot(BaseEnemy _enemy)
	{
		eSlot result = eSlot.None;
		float num = float.PositiveInfinity;
		for (int i = 1; i < Manager<CombatManager>.Instance._meleeSlots.Length; i++)
		{
			if (CheckMeleeSlotOpen((eSlot)i))
			{
				float num2 = Vector3.Distance(_enemy.transform.position, Manager<CombatManager>.Instance._meleeSlots[i].position);
				if (num2 < num)
				{
					result = (eSlot)i;
					num = num2;
				}
			}
		}
		return result;
	}

	public static eSlot GetClosestMeleeSlot(BaseEnemy _enemy)
	{
		eSlot result = eSlot.None;
		float num = float.PositiveInfinity;
		for (int i = 1; i < Manager<CombatManager>.Instance._meleeSlots.Length; i++)
		{
			float num2 = Vector3.Distance(_enemy.transform.position, Manager<CombatManager>.Instance._meleeSlots[i].position);
			if (num2 < num)
			{
				result = (eSlot)i;
				num = num2;
			}
		}
		return result;
	}

	public static bool CheckMeleeSlotOpen(eSlot slot)
	{
		bool result = true;
		for (int i = 0; i < Manager<CombatManager>.Instance._enemies.Length; i++)
		{
			if ((bool)Manager<CombatManager>.Instance._enemies[i] && Manager<CombatManager>.Instance._enemies[i].MeleeSlot == slot)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public static eSlot CheckRandomMeleeSlotOpen(eSlot enemySlot)
	{
		eSlot result = eSlot.None;
		switch (enemySlot)
		{
		case eSlot.Left:
			result = GetRandomOpenSlot(eSlot.Center, eSlot.Right);
			break;
		case eSlot.Center:
			result = GetRandomOpenSlot(eSlot.Left, eSlot.Right);
			break;
		case eSlot.Right:
			result = GetRandomOpenSlot(eSlot.Left, eSlot.Center);
			break;
		}
		return result;
	}

	public static eSlot CheckAdjacentMeleeSlotOpen(eSlot enemySlot)
	{
		eSlot result = eSlot.None;
		switch (enemySlot)
		{
		case eSlot.Left:
			if (CheckMeleeSlotOpen(eSlot.Center))
			{
				result = eSlot.Center;
			}
			break;
		case eSlot.Center:
			result = GetRandomOpenSlot(eSlot.Left, eSlot.Right);
			break;
		case eSlot.Right:
			if (CheckMeleeSlotOpen(eSlot.Center))
			{
				result = eSlot.Center;
			}
			break;
		}
		return result;
	}

	public static eSlot GetRandomOpenSlot(eSlot Slot1, eSlot Slot2)
	{
		eSlot result = eSlot.None;
		if (UnityEngine.Random.value < 0.5f)
		{
			if (CheckMeleeSlotOpen(Slot1))
			{
				result = Slot1;
			}
			else if (CheckMeleeSlotOpen(Slot2))
			{
				result = Slot2;
			}
		}
		else if (CheckMeleeSlotOpen(Slot2))
		{
			result = Slot2;
		}
		else if (CheckMeleeSlotOpen(Slot1))
		{
			result = Slot1;
		}
		return result;
	}

	public static void DamageAllMelee(int damage)
	{
		for (int i = 0; i < Manager<CombatManager>.Instance._enemies.Length; i++)
		{
			if ((bool)Manager<CombatManager>.Instance._enemies[i] && Manager<CombatManager>.Instance._enemies[i].MeleeSlot != eSlot.None)
			{
				Manager<CombatManager>.Instance._enemies[i].ForceDamage(damage);
			}
		}
	}

	private void Awake()
	{
		CombatTransitionAudio = true;
		SceneController.OnLevelLoading = (Action<LoadingEvent>)Delegate.Combine(SceneController.OnLevelLoading, new Action<LoadingEvent>(OnLevelLoading));
	}

	private void Update()
	{
		TimeSinceLastAttack += Time.deltaTime;
		_slotRoot.transform.position = PlayerManager.Player.transform.position;
		_slotRoot.transform.rotation = PlayerManager.Player.transform.rotation;
	}

	private void OnLevelLoading(LoadingEvent loadingEvent)
	{
		CombatTransitionAudio = true;
	}

	private void AddEnemy(BaseEnemy enemy)
	{
		BaseEnemy baseEnemy = null;
		for (int i = 0; i < _enemies.Length; i++)
		{
			if (_enemies[i] == enemy)
			{
				baseEnemy = _enemies[i];
				break;
			}
		}
		if ((bool)baseEnemy)
		{
			return;
		}
		bool flag = false;
		for (int j = 0; j < _enemies.Length; j++)
		{
			if (_enemies[j] == null)
			{
				_enemies[j] = enemy;
				EnemyCount++;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			Debug.LogError("CombatManager: Enemy list is full!");
		}
	}

	private void RemoveEnemy(BaseEnemy enemy, bool killed = true)
	{
		bool flag = false;
		for (int i = 0; i < _enemies.Length; i++)
		{
			if (_enemies[i] == enemy)
			{
				_enemies[i] = null;
				EnemyCount--;
				if (killed)
				{
					PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.KilledEnemy);
				}
				else
				{
					PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.EscapedEnemy);
				}
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			Debug.LogError(string.Concat("CombatManager: Can't find enemy ", enemy, " in list!"));
		}
	}
}
