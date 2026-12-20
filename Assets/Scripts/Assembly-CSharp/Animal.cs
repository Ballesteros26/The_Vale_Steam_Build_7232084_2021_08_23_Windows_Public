using System.Collections;
using UnityEngine;

public class Animal : Character
{
	protected enum eAnimalState
	{
		Wander = 0,
		Frozen = 1,
		Escape = 2,
		Evade = 3,
		Die = 4
	}

	[SerializeField]
	private Transform _feet;

	[SerializeField]
	private MovementSet _movementSet;

	[SerializeField]
	private AnimalSoundSet soundSet;

	[SerializeField]
	private int _HP = 1;

	[Header("Wander")]
	[SerializeField]
	private float _wanderSpeed = 2f;

	[SerializeField]
	private MinMaxFloat _wanderTime;

	private float _wanderTimer;

	[SerializeField]
	private MinMaxFloat _stopTime;

	private float _stopTimer;

	[Header("Escape/Evade")]
	[SerializeField]
	private float _escapeTime = 3f;

	[SerializeField]
	private float _escapeSpeed = 5f;

	[Header("Death")]
	[SerializeField]
	private float _deathTime = 3f;

	public override Transform Feet => _feet;

	public override Transform Body => null;

	public override Transform Head => null;

	public override Transform Impact => null;

	public override VoiceSet VoiceSet => null;

	public override Armour ArmourSet => null;

	public override MovementSet MovementSet => _movementSet;

	public override eFaction Faction => eFaction.Enemy;

	protected eAnimalState State { get; private set; }

	protected override void CharacterUpdate()
	{
		base.CharacterUpdate();
		if (State == eAnimalState.Wander)
		{
			if (_wanderTimer > 0f)
			{
				if (SoundManager.IsSoundPlaying(soundSet.idle, GetInstanceID()))
				{
					SoundManager.StopSound(soundSet.idle, GetInstanceID());
				}
				if (!SoundManager.IsSoundPlaying(soundSet.move, GetInstanceID()))
				{
					SoundManager.PlaySound(soundSet.move, GetInstanceID(), base.transform);
				}
				float num = _wanderSpeed * Time.deltaTime;
				if (Physics.Raycast(base.transform.position, base.transform.forward, out var hitInfo, num))
				{
					base.transform.forward = hitInfo.normal;
				}
				base.transform.Translate(Vector3.forward * num);
				_wanderTimer -= Time.deltaTime;
			}
			else if (_stopTimer > 0f)
			{
				if (SoundManager.IsSoundPlaying(soundSet.move, GetInstanceID()))
				{
					SoundManager.StopSound(soundSet.move, GetInstanceID());
				}
				if (!SoundManager.IsSoundPlaying(soundSet.idle, GetInstanceID()))
				{
					SoundManager.PlaySound(soundSet.idle, GetInstanceID(), base.transform);
				}
				_stopTimer -= Time.deltaTime;
			}
			else
			{
				base.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
				_wanderTimer = _wanderTime.RandomValue;
				_stopTimer = _stopTime.RandomValue;
			}
		}
		else if (State == eAnimalState.Frozen && !SoundManager.IsSoundPlaying(soundSet.alerted, GetInstanceID()))
		{
			SetState(eAnimalState.Wander);
		}
	}

	protected override void NotifyHit(Weapon weapon)
	{
		base.NotifyHit(weapon);
		SoundManager.PlaySound(soundSet.arrowHit, GetInstanceID(), base.transform);
		_HP -= weapon.Stats.baseDamage;
		PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.InjuredAnimal);
		SoundManager.PlaySound(soundSet.hitReact, GetInstanceID(), base.transform);
		if (_HP <= 0)
		{
			base.Dead = true;
			SetState(eAnimalState.Die);
		}
		else
		{
			SetState(eAnimalState.Evade);
		}
	}

	protected void SetState(eAnimalState nextState)
	{
		if (State == nextState || State == eAnimalState.Escape || State == eAnimalState.Die)
		{
			return;
		}
		State = nextState;
		if (State == eAnimalState.Wander)
		{
			SoundManager.StopSound(soundSet.alerted, GetInstanceID());
		}
		else if (State == eAnimalState.Frozen)
		{
			SoundManager.StopSound(soundSet.idle, GetInstanceID());
			if (!SoundManager.IsSoundPlaying(soundSet.alerted, GetInstanceID()))
			{
				SoundManager.PlaySound(soundSet.alerted, GetInstanceID(), base.transform);
			}
		}
		else if (State == eAnimalState.Escape)
		{
			StartCoroutine(PlayEscape());
		}
		else if (State == eAnimalState.Evade)
		{
			StartCoroutine(PlayEvade());
		}
		else if (State == eAnimalState.Die)
		{
			StartCoroutine(PlayDead());
		}
	}

	private IEnumerator PlayDead()
	{
		SoundManager.StopSound(soundSet.idle, GetInstanceID());
		SoundManager.StopSound(soundSet.move, GetInstanceID());
		SoundManager.StopSound(soundSet.alerted, GetInstanceID());
		SoundManager.PlaySound(soundSet.death, GetInstanceID(), base.transform);
		if ((bool)MovementSet)
		{
			SoundManager.PlaySound(MovementSet.Deaths[base.LocationTypeIndex], GetInstanceID(), base.transform);
		}
		PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.KilledAnimal);
		yield return new WaitForSeconds(_deathTime);
		Object.Destroy(base.gameObject);
	}

	private IEnumerator PlayEscape()
	{
		SoundManager.StopSound(soundSet.idle, GetInstanceID());
		SoundManager.StopSound(soundSet.move, GetInstanceID());
		SoundManager.StopSound(soundSet.hitReact, GetInstanceID());
		SoundManager.StopSound(soundSet.alerted, GetInstanceID());
		SoundManager.PlaySound(soundSet.runOff, GetInstanceID(), base.transform);
		PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.EscapedAnimal);
		float escapeTime = _escapeTime;
		while (escapeTime > 0f)
		{
			base.transform.rotation = PlayerManager.Player.transform.rotation;
			base.transform.Translate(Vector3.forward * _escapeSpeed * Time.deltaTime);
			escapeTime -= Time.deltaTime;
			yield return null;
		}
		Object.Destroy(base.gameObject);
	}

	private IEnumerator PlayEvade()
	{
		base.DisableAwareness = true;
		float evadeTimer = _escapeTime;
		SoundManager.StopSound(soundSet.idle, GetInstanceID());
		SoundManager.StopSound(soundSet.move, GetInstanceID());
		SoundManager.PlaySound(soundSet.alerted, GetInstanceID(), base.transform);
		SoundManager.PlaySound(soundSet.runOff, GetInstanceID(), base.transform);
		PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.EvadedAnimal);
		base.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
		while (evadeTimer > 0f)
		{
			float num = _escapeSpeed * Time.deltaTime;
			if (Physics.Raycast(base.transform.position, base.transform.forward, out var hitInfo, num))
			{
				float num2 = Vector3.SignedAngle(Vector3.forward, hitInfo.normal, Vector3.up);
				float y = Random.Range(num2 - 80f, num2 + 80f);
				base.transform.rotation = Quaternion.Euler(0f, y, 0f);
			}
			base.transform.Translate(Vector3.forward * num);
			evadeTimer -= Time.deltaTime;
			yield return null;
		}
		base.DisableAwareness = false;
		SetState(eAnimalState.Wander);
	}
}
