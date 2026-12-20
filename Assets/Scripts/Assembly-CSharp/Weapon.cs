using UnityEngine;

public abstract class Weapon : MonoBehaviour
{
	public Character Owner { get; protected set; }

	public abstract WeaponStats Stats { get; }

	public int DamangeBonus { get; set; }

	public float CriticalBonus { get; set; }

	public bool HeavyAttack { get; protected set; }

	public bool GuardBroke { get; protected set; }

	public virtual void ResetWeapon()
	{
	}

	public virtual void BrokeOpponentGuard()
	{
		GuardBroke = true;
	}
}
