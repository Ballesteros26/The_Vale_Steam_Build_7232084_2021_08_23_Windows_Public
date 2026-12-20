using System.Collections.Generic;
using UnityEngine;

public class WeaponProjectile : Weapon
{
	private enum ArrowState
	{
		Inactive = 0,
		Draw = 1,
		Flying = 2
	}

	[SerializeField]
	private SphereCollider _arrowCollider;

	private ArrowState arrowState;

	private float _lifeTimer;

	private Vector3 defaultPos;

	private WeaponRangedStats _stats;

	private bool _inUse;

	private List<Character> _awareNearChars = new List<Character>(10);

	private List<Character> _awareFarChars = new List<Character>(10);

	public override WeaponStats Stats => _stats;

	public bool inUse
	{
		get
		{
			return _inUse;
		}
		set
		{
			_inUse = value;
		}
	}

	private void Start()
	{
		defaultPos = base.transform.position;
	}

	private void Update()
	{
		if (_inUse && arrowState == ArrowState.Flying)
		{
			base.transform.position += base.transform.forward * Time.deltaTime * _stats.Speed;
			base.transform.position = new Vector3(base.transform.position.x, 1.5f, base.transform.position.z);
			_lifeTimer += Time.deltaTime;
			if (_lifeTimer >= _stats.Lifetime)
			{
				ResetProjectile();
			}
		}
	}

	public void ShootProjectile(Character owner, WeaponRangedStats stats, bool collide = true)
	{
		base.Owner = owner;
		_stats = stats;
		_lifeTimer = 0f;
		_arrowCollider.enabled = collide;
		arrowState = ArrowState.Flying;
		SoundManager.PlaySound(_stats.Fire, GetInstanceID(), base.transform);
		SoundManager.PlaySound(_stats.Flight, GetInstanceID(), base.transform);
	}

	public void ResetProjectile()
	{
		if ((bool)_stats)
		{
			SoundManager.StopSound(_stats.Flight, GetInstanceID());
		}
		_arrowCollider.enabled = false;
		base.transform.position = defaultPos;
		_inUse = false;
		arrowState = ArrowState.Inactive;
		_awareNearChars.Clear();
		_awareFarChars.Clear();
	}

	public void UpdateAwareness(Character character)
	{
		Vector2 vector = new Vector2(base.transform.position.x, base.transform.position.z);
		Vector2 vector2 = new Vector2(character.transform.position.x, character.transform.position.z);
		float num = Vector2.Distance(vector, vector2);
		if (num < character.AwareNearRadius)
		{
			if (!_awareNearChars.Contains(character))
			{
				character.AwareArrowEnterNear();
				_awareNearChars.Add(character);
			}
		}
		else if (_awareNearChars.Contains(character))
		{
			character.AwareArrowExitNear();
			_awareNearChars.Remove(character);
		}
		if (num < character.AwareFarRadius)
		{
			if (!_awareFarChars.Contains(character))
			{
				character.AwareArrowEnterFar();
				_awareFarChars.Add(character);
			}
		}
		else if (_awareFarChars.Contains(character))
		{
			character.AwareArrowExitFar();
			_awareFarChars.Remove(character);
			Vector2 vector3 = new Vector2(base.Owner.transform.position.x, base.Owner.transform.position.z);
			if (Vector2.SignedAngle(vector - vector3, vector2 - vector3) < 0f)
			{
				character.AwareArrowExitFarLeft();
			}
			else
			{
				character.AwareArrowExitFarRight();
			}
		}
	}
}
