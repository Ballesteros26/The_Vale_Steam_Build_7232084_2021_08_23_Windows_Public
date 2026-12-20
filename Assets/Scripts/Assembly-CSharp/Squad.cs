using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public class Squad : MonoBehaviour
{
	private enum eSquadState
	{
		Unaware = 0,
		Searching = 1,
		UnderAttack = 2,
		CombatComplete = 3
	}

	public enum BarkCommandTypes
	{
		Noise = 0,
		Search = 1
	}

	[SerializeField]
	private EnemySoldier[] _squadMembers = new EnemySoldier[0];

	[SerializeField]
	private MinMaxFloat _memberNotifyOffsetTime = new MinMaxFloat(1f, 2f);

	[SerializeField]
	[Range(1.2f, 10f)]
	private float _playerForceCombatRadius = 1.5f;

	[SerializeField]
	[FormerlySerializedAs("_activeOnAware")]
	private GameObject[] _activeOnFound = new GameObject[0];

	[SerializeField]
	[FormerlySerializedAs("_searchOnAware")]
	private GameObject[] _activeOnSearch = new GameObject[0];

	[SerializeField]
	private bool _returnToHunting = true;

	private eSquadState _squadState;

	private float _searchTimer;

	private BaseEnemy _searchEnemy;

	private SoundEvent[] _barkSounds = new SoundEvent[Enum.GetNames(typeof(BarkCommandTypes)).Length];

	private int[] _barkSoundIds = new int[Enum.GetNames(typeof(BarkCommandTypes)).Length];

	public bool IsUnaware => _squadState == eSquadState.Unaware;

	public void AddNewEnemyToSquad(EnemySoldier newEnemy)
	{
		bool flag = true;
		for (int i = 0; i < _squadMembers.Length; i++)
		{
			if (_squadMembers[i] == null)
			{
				_squadMembers[i] = newEnemy;
				newEnemy.Squad = this;
				flag = false;
			}
		}
		if (flag)
		{
			Debug.LogError(string.Concat("Can't add enemy [", newEnemy, "] to squad [", base.gameObject.name, "] because it is full"));
		}
	}

	public bool Complete()
	{
		return _squadState == eSquadState.CombatComplete;
	}

	public bool CanBarkCommand(SoundEvent command, BarkCommandTypes commandType, int id)
	{
		SoundEvent soundEvent = _barkSounds[(int)commandType];
		if (!soundEvent || ((bool)soundEvent && !SoundManager.IsSoundPlaying(soundEvent, _barkSoundIds[(int)commandType])))
		{
			_barkSounds[(int)commandType] = command;
			_barkSoundIds[(int)commandType] = id;
			return true;
		}
		return false;
	}

	public void NotifySearching(BaseEnemy searchEnemy, float searchTime)
	{
		_squadState = eSquadState.Searching;
		_searchTimer = searchTime;
		_searchEnemy = searchEnemy;
		for (int i = 0; i < _activeOnSearch.Length; i++)
		{
			_activeOnSearch[i].SetActive(value: true);
		}
		for (int j = 0; j < _squadMembers.Length; j++)
		{
			if ((bool)_squadMembers[j])
			{
				_squadMembers[j].NotifySearchingForPlayer(_squadMembers[j] == searchEnemy);
			}
		}
	}

	public void NotifyAwareOfPlayer(bool searched)
	{
		if (_squadState == eSquadState.UnderAttack)
		{
			return;
		}
		_squadState = eSquadState.UnderAttack;
		if (!searched)
		{
			for (int i = 0; i < _activeOnSearch.Length; i++)
			{
				if ((bool)_activeOnSearch[i])
				{
					_activeOnSearch[i].SetActive(value: true);
				}
			}
		}
		for (int j = 0; j < _activeOnFound.Length; j++)
		{
			if ((bool)_activeOnFound[j])
			{
				_activeOnFound[j].SetActive(value: true);
			}
		}
		StartCoroutine(NotifySquadMembers());
		StartCoroutine(NotifyPlayer());
	}

	private IEnumerator NotifySquadMembers()
	{
		for (int i = 0; i < _squadMembers.Length; i++)
		{
			if ((bool)_squadMembers[i])
			{
				_squadMembers[i].SetBehaviour(BaseEnemy.eBehaviour.CombatStationary);
			}
		}
		for (int j = 0; j < _squadMembers.Length; j++)
		{
			if ((bool)_squadMembers[j])
			{
				yield return new WaitForSeconds(_memberNotifyOffsetTime.RandomValue);
				_squadMembers[j].SetBehaviour(BaseEnemy.eBehaviour.Combat);
			}
		}
	}

	private IEnumerator NotifyPlayer()
	{
		PlayerManager.Player.DisableMove = true;
		PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.CombatAware);
		bool playerReached = false;
		while (!playerReached && _squadState != eSquadState.CombatComplete)
		{
			for (int i = 0; i < _squadMembers.Length; i++)
			{
				if ((bool)_squadMembers[i] && Vector3.Distance(PlayerManager.Player.transform.position, _squadMembers[i].transform.position) <= _playerForceCombatRadius)
				{
					playerReached = true;
				}
			}
			yield return null;
		}
		PlayerManager.Player.DisableMove = false;
		if (_squadState != eSquadState.CombatComplete)
		{
			PlayerManager.SwitchControlType(ControlType.Combat);
		}
	}

	private void Update()
	{
		if (_squadState == eSquadState.Searching)
		{
			_searchTimer -= Time.deltaTime;
			if (_searchTimer <= 0f)
			{
				if ((bool)_searchEnemy)
				{
					_searchEnemy.NotifyAwareOfPlayer(searched: true);
				}
				else
				{
					NotifyAwareOfPlayer(searched: true);
				}
			}
		}
		else
		{
			if (_squadState != eSquadState.UnderAttack)
			{
				return;
			}
			bool flag = true;
			for (int i = 0; i < _squadMembers.Length; i++)
			{
				if ((bool)_squadMembers[i])
				{
					flag = false;
				}
			}
			if (flag)
			{
				_squadState = eSquadState.CombatComplete;
				if (_returnToHunting)
				{
					PlayerManager.SwitchControlType(ControlType.Hunting);
				}
			}
		}
	}
}
