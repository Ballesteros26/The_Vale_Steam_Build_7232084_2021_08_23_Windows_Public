using System;
using UnityEngine;

public class PlayerManager : Manager<PlayerManager>
{
	public enum eReactEvent
	{
		FarAware = 0,
		NearAware = 1,
		KilledEnemy = 2,
		KilledAnimal = 3,
		ArrowAwareEnterNear = 4,
		ArrowAwareEnterFar = 5,
		InjuredEnemy = 6,
		InjuredAnimal = 7,
		EscapedAnimal = 8,
		ArrowAwareExitFar = 9,
		ArrowAwareExitFarLeft = 10,
		ArrowAwareExitFarRight = 11,
		EscapedEnemy = 12,
		CombatAware = 13,
		ArrowAwareExitNear = 14,
		EnemyBeginSingleAttack = 15,
		EnemyBeginComboAttack = 16,
		EnemyBeginSideSwipeAttack = 17,
		EnemyBeginTaunt = 18,
		PlayerUsedMagic = 19,
		TaskComplete = 20,
		PlayerUsedMagicFireWall = 21,
		PlayerUsedMagicFireSword = 22,
		CritialInjuredEnemy = 23,
		CritialInjuredPlayer = 24,
		EnemyBeginSideSwipeAttackLeft = 25,
		EnemyBeginSideSwipeAttackRight = 26,
		PlayerSwings = 27,
		EnemyParry = 28,
		EnemyGuardBroken = 29,
		PlayerGuardBroken = 30,
		InjuredPlayer = 31,
		EvadedAnimal = 32,
		PlayerDeath = 33,
		EnemySwingSingleAttack = 34,
		EnemySwingComboAttack = 35,
		EnemySwingSideSwipeAttack = 36,
		EnemySwingSideSwipeAttackCenter = 37,
		EnemySwingSideSwipeAttackLeft = 38,
		EnemySwingSideSwipeAttackRight = 39
	}

	[SerializeField]
	private Player _player;

	[SerializeField]
	private CoinPlayback _coinPlayback;

	private static int CombatCount = 0;

	private int[] _reactionCounts = new int[Enum.GetNames(typeof(eReactEvent)).Length];

	public static Player Player => Manager<PlayerManager>.Instance._player;

	public static Action OnPlayerEndDeath { get; set; }

	public static CoinPlayback CoinPlayback => Manager<PlayerManager>.Instance._coinPlayback;

	public static ControlType ControlType { get; private set; }

	public static bool HuntingTransitionAudio { get; set; } = true;

	public static int ReactionCount(eReactEvent reactEvent)
	{
		return Manager<PlayerManager>.Instance._reactionCounts[(int)reactEvent];
	}

	public static void IncreaseReactionCount(eReactEvent reactEvent)
	{
		Manager<PlayerManager>.Instance._reactionCounts[(int)reactEvent]++;
	}

	private void Awake()
	{
		SceneController.OnLevelLoading = (Action<LoadingEvent>)Delegate.Combine(SceneController.OnLevelLoading, new Action<LoadingEvent>(OnLevelLoading));
		SceneController.OnLevelLoaded = (Action)Delegate.Combine(SceneController.OnLevelLoaded, new Action(OnLevelLoaded));
	}

	public static void SwitchControlType(ControlType type)
	{
		if (type == ControlType.Combat)
		{
			if (CombatCount == 0)
			{
				CombatManager.CombatStart();
				SetControlType(type);
			}
			CombatCount++;
		}
		else if (ControlType == ControlType.Combat && type != ControlType.Combat)
		{
			CombatCount--;
			if (CombatCount == 0)
			{
				CombatManager.CombatEnd();
				SetControlType(type);
			}
		}
		else
		{
			SetControlType(type);
		}
	}

	private static void SetControlType(ControlType type)
	{
		ControlType = type;
		Manager<PlayerManager>.Instance._player.SetState(type);
	}

	private void OnLevelLoading(LoadingEvent loadingEvent)
	{
		_player.gameObject.SetActive(value: false);
		_player.ResetLocationTypeOverride();
		_player.StopHeartbeat();
		HuntingTransitionAudio = true;
		CombatCount = 0;
	}

	private void OnLevelLoaded()
	{
		for (int i = 0; i < _reactionCounts.Length; i++)
		{
			_reactionCounts[i] = 0;
		}
		_player.gameObject.SetActive(value: true);
		_player.ClearItemOverrides();
		_player.ClearMagicOverrides();
		_player.ResurrectPlayer();
		SetControlType(ControlType.Cinema);
	}
}
