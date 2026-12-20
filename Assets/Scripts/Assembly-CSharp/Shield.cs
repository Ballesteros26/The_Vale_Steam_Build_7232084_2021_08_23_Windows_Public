using UnityEngine;

public class Shield : MonoBehaviour
{
	[SerializeField]
	private Transform _shieldImpactSoundSource;

	[SerializeField]
	private Transform _rigTransform;

	[SerializeField]
	private Collider _collider;

	[SerializeField]
	private Renderer _mesh;

	private Material _mat;

	private ShieldStats _stats;

	private float _raisedTimer;

	public bool ShieldRaised { get; private set; }

	private void Start()
	{
		_mat = _mesh.material;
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
		if (ShieldRaised)
		{
			_mat.color = Color.green;
		}
		else
		{
			_mat.color = Color.gray;
		}
	}

	private void OnTriggerEnter(Collider col)
	{
		WeaponMeleeEnemy component = col.GetComponent<WeaponMeleeEnemy>();
		if ((bool)component)
		{
			float num = Random.Range(0f, 1f) + _stats.GuardBreakReduction;
			_shieldImpactSoundSource.position = component.transform.position;
			if (component.HeavyAttack && num < component.Stats.guardBreakChance)
			{
				component.BrokeOpponentGuard();
				SoundManager.PlaySound(_stats.GuardBreak, GetInstanceID(), _shieldImpactSoundSource);
				PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.PlayerGuardBroken);
			}
			else
			{
				PlayerManager.Player.NotifyBlocked();
				WeaponMeleeStats weaponMeleeStats = (WeaponMeleeStats)component.Stats;
				if ((bool)component.Stats.fireWeaponImpact)
				{
					SoundManager.PlaySound(_stats.FireImpact, GetInstanceID(), _shieldImpactSoundSource);
				}
				else
				{
					SoundManager.PlaySound(_stats.MeleeImpacts[WeaponMeleeStats.GetImpactIndex(weaponMeleeStats.Category, component.HeavyAttack)], GetInstanceID(), _shieldImpactSoundSource);
				}
				component.Owner.NotifyBlockedOpponent();
				component.ResetWeapon();
			}
		}
		WeaponProjectile component2 = col.GetComponent<WeaponProjectile>();
		if ((bool)component2 && component2.Stats.Faction == eFaction.Enemy)
		{
			PlayerManager.Player.NotifyBlocked();
			_shieldImpactSoundSource.position = component2.transform.position;
			if ((bool)component2.Stats.fireWeaponImpact)
			{
				SoundManager.PlaySound(_stats.FireImpact, GetInstanceID(), _shieldImpactSoundSource);
			}
			else
			{
				SoundManager.PlaySound(_stats.RangedImpact, GetInstanceID(), _shieldImpactSoundSource);
			}
			component2.ResetProjectile();
		}
	}

	public void RaiseShield(ShieldStats stats)
	{
		_stats = stats;
		_raisedTimer += Time.deltaTime;
		if (!ShieldRaised)
		{
			SoundManager.PlaySound(_stats.RaiseShield, GetInstanceID(), base.transform);
			ShieldRaised = true;
		}
		if (_raisedTimer >= stats.SwingCooldownModifier)
		{
			_collider.enabled = true;
			_mesh.enabled = true;
		}
	}

	public void LowerShield(bool playLowerSound = true)
	{
		if (ShieldRaised & playLowerSound)
		{
			SoundManager.PlaySound(_stats.LowerShield, GetInstanceID(), base.transform);
		}
		_collider.enabled = false;
		ShieldRaised = false;
		_mesh.enabled = false;
		_raisedTimer = 0f;
	}

	public void RotateShield(float angle)
	{
		_rigTransform.rotation = Quaternion.Euler(new Vector3(0f, angle, 0f));
	}
}
