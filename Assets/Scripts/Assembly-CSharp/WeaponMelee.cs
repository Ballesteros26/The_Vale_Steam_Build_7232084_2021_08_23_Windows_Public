using UnityEngine;

public abstract class WeaponMelee : Weapon
{
	private WeaponMeleeStats _stats;

	[SerializeField]
	private Transform _rigTransform;

	[SerializeField]
	private Transform _meleeSoundSource;

	[SerializeField]
	private Transform _meleeRestPosition;

	[SerializeField]
	private Transform _meleeSwingPosition;

	[SerializeField]
	private float _dampSoundTime = 1f;

	private Vector3 _dampSoundVelocity = Vector3.zero;

	[SerializeField]
	private Collider _collider;

	[SerializeField]
	private Renderer _mesh;

	private Material _mat;

	private Vector3 _swingStartPos;

	private Vector3 _swingEndPos;

	private float _swingLength = 1.25f;

	private SoundEvent _swingSound;

	private float _swingDuration;

	private float _speedModifier = 1f;

	private float _swingTimer;

	public abstract eFaction Faction { get; }

	public override WeaponStats Stats => _stats;

	public Vector3 RigPosition
	{
		get
		{
			return _rigTransform.position;
		}
		set
		{
			_rigTransform.position = value;
		}
	}

	public Transform SoundSource
	{
		get
		{
			if ((bool)_meleeSoundSource)
			{
				return _meleeSoundSource;
			}
			return _rigTransform;
		}
	}

	public bool Swinging { get; private set; }

	private void Start()
	{
		_mat = _mesh.material;
		_swingStartPos = base.transform.localPosition;
		_swingEndPos = _swingStartPos + new Vector3(0f, 0f, _swingLength);
		ResetWeapon();
	}

	private void OnDestroy()
	{
		if ((bool)_mat)
		{
			Object.Destroy(_mat);
		}
	}

	private void Update()
	{
		if (Swinging)
		{
			base.transform.localPosition = Vector3.Lerp(_swingEndPos, _swingStartPos, _swingTimer / _swingDuration);
			_swingTimer -= _speedModifier * Time.deltaTime;
			if (_swingTimer < 0f)
			{
				ResetWeapon();
			}
		}
		if ((bool)_meleeSoundSource)
		{
			Transform transform = (Swinging ? _meleeSwingPosition : _meleeRestPosition);
			_meleeSoundSource.position = Vector3.SmoothDamp(_meleeSoundSource.position, transform.position, ref _dampSoundVelocity, _dampSoundTime);
		}
	}

	public override void BrokeOpponentGuard()
	{
		base.BrokeOpponentGuard();
		_speedModifier = _stats.guardBrokeSpeedModifier;
	}

	public override void ResetWeapon()
	{
		if ((bool)_swingSound)
		{
			SoundManager.StopSound(_swingSound, GetInstanceID());
			_swingSound = null;
		}
		Swinging = false;
		_collider.enabled = false;
		_mat.color = Color.white;
		_swingDuration = 0f;
		_rigTransform.rotation = Quaternion.identity;
		_speedModifier = 1f;
		base.transform.localPosition = _swingStartPos;
		_rigTransform.localPosition = Vector3.zero;
	}

	public void SwingWeapon(float duration, SoundEvent swingSound, float angle, Character owner, WeaponMeleeStats stats, bool heavyAttack = false)
	{
		base.Owner = owner;
		base.HeavyAttack = heavyAttack;
		base.GuardBroke = false;
		_stats = stats;
		_collider.enabled = true;
		_mat.color = Color.red;
		Swinging = true;
		_swingDuration = duration;
		_swingTimer = _swingDuration;
		_speedModifier = 1f;
		_rigTransform.rotation = Quaternion.Euler(new Vector3(0f, angle, 0f));
		base.transform.localPosition = _swingStartPos;
		_swingSound = swingSound;
		SoundManager.PlaySound(_swingSound, GetInstanceID(), SoundSource);
	}
}
