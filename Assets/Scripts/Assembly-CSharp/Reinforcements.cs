using System;
using UnityEngine;

public class Reinforcements : MonoBehaviour
{
	private enum eSpawnType
	{
		FarthestFromPlayer = 0,
		Random = 1
	}

	[Serializable]
	public class SpawnCharacter
	{
		public GameObject CharacterPrefab;

		public int SpawnCount = 1;

		[NonSerialized]
		public int CurrentCount;
	}

	[SerializeField]
	private Transform[] _spawnPositions = new Transform[0];

	[SerializeField]
	private eSpawnType _spawnType;

	[SerializeField]
	[Range(0f, 180f)]
	private float _maxSpawnPlayerAngle = 145f;

	[SerializeField]
	private SpawnCharacter[] _spawnCharacters = new SpawnCharacter[0];

	[SerializeField]
	private GameObject[] _startingCharacters = new GameObject[0];

	[SerializeField]
	[Range(0f, 10f)]
	private int _maxCharactersAlive = 1;

	[SerializeField]
	private bool _infiniteSpawn;

	[SerializeField]
	private Squad _setSquad;

	private GameObject[] _characters = new GameObject[10];

	private int _spawnCharacterIndex;

	private void Start()
	{
		for (int i = 0; i < _startingCharacters.Length; i++)
		{
			AddCharacter(_startingCharacters[i]);
		}
	}

	private void Update()
	{
		while (CanSpawn())
		{
			Transform spawnTransform = GetSpawnTransform();
			GameObject gameObject = UnityEngine.Object.Instantiate(_spawnCharacters[_spawnCharacterIndex].CharacterPrefab, spawnTransform.position, spawnTransform.rotation);
			AddCharacter(gameObject);
			if ((bool)_setSquad)
			{
				EnemySoldier component = gameObject.GetComponent<EnemySoldier>();
				if ((bool)component)
				{
					_setSquad.AddNewEnemyToSquad(component);
				}
				else
				{
					Debug.LogError(string.Concat("Can't add character [", gameObject, "] to squad because it isn't an EnemySoldier!"));
				}
			}
			if (!_infiniteSpawn)
			{
				_spawnCharacters[_spawnCharacterIndex].CurrentCount++;
				if (_spawnCharacters[_spawnCharacterIndex].CurrentCount == _spawnCharacters[_spawnCharacterIndex].SpawnCount)
				{
					_spawnCharacterIndex++;
				}
			}
		}
	}

	public bool Complete()
	{
		if (_spawnCharacterIndex >= _spawnCharacters.Length && CharacterCount() == 0)
		{
			return true;
		}
		return false;
	}

	public void Stop()
	{
		_spawnCharacterIndex = _spawnCharacters.Length;
		for (int i = 0; i < _characters.Length; i++)
		{
			if ((bool)_characters[i])
			{
				UnityEngine.Object.Destroy(_characters[i]);
			}
		}
	}

	private bool CanSpawn()
	{
		if (_spawnCharacterIndex >= _spawnCharacters.Length)
		{
			return false;
		}
		if (CharacterCount() >= _maxCharactersAlive)
		{
			return false;
		}
		return true;
	}

	private Transform GetSpawnTransform()
	{
		Transform result = base.transform;
		if (_spawnType == eSpawnType.FarthestFromPlayer)
		{
			float num = 0f;
			for (int i = 0; i < _spawnPositions.Length; i++)
			{
				if (SpawnPositionOpen(_spawnPositions[i].position))
				{
					float num2 = Vector3.Distance(_spawnPositions[i].position, PlayerManager.Player.transform.position);
					if (num2 > num)
					{
						num = num2;
						result = _spawnPositions[i];
					}
				}
			}
		}
		else if (_spawnType == eSpawnType.Random)
		{
			for (int j = 0; j < _spawnPositions.Length; j++)
			{
				Transform transform = _spawnPositions[j];
				int num3 = UnityEngine.Random.Range(j, _spawnPositions.Length);
				_spawnPositions[j] = _spawnPositions[num3];
				_spawnPositions[num3] = transform;
			}
			for (int k = 0; k < _spawnPositions.Length; k++)
			{
				if (SpawnPositionOpen(_spawnPositions[k].position))
				{
					result = _spawnPositions[k];
					break;
				}
			}
		}
		return result;
	}

	private bool SpawnPositionOpen(Vector3 position)
	{
		float num = 0.6f;
		if (Vector3.Distance(PlayerManager.Player.transform.position, position) < num)
		{
			return false;
		}
		for (int i = 0; i < _characters.Length; i++)
		{
			if ((bool)_characters[i] && Vector3.Distance(_characters[i].transform.position, position) < num)
			{
				return false;
			}
		}
		Vector3 to = position - PlayerManager.Player.transform.position;
		if (Vector3.Angle(PlayerManager.Player.transform.forward, to) >= _maxSpawnPlayerAngle)
		{
			return false;
		}
		return true;
	}

	private void AddCharacter(GameObject character)
	{
		for (int i = 0; i < _characters.Length; i++)
		{
			if (_characters[i] == null)
			{
				_characters[i] = character;
				break;
			}
		}
	}

	private int CharacterCount()
	{
		int num = 0;
		for (int i = 0; i < _characters.Length; i++)
		{
			if ((bool)_characters[i])
			{
				num++;
			}
		}
		return num;
	}
}
