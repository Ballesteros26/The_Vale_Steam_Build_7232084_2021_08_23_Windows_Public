using System;
using UnityEngine;

[Serializable]
public abstract class WeaponMeleeStats : WeaponStats
{
	public enum Categories
	{
		Blade = 0,
		Blunt = 1,
		Slash = 2
	}

	public enum Impacts
	{
		LightBlade = 0,
		HeavyBlade = 1,
		LightBlunt = 2,
		HeavyBlunt = 3,
		LightSlash = 4,
		HeavySlash = 5
	}

	[Header("Category")]
	public Categories Category;

	[Header("Sound Events")]
	public SoundEvent draw;

	public SoundEvent sheath;

	public SoundEvent parry;

	public SoundEvent fireParry;

	public SoundEvent heavyCharged;

	public SoundEvent guardBroken;

	[EnumArray(typeof(LocationType))]
	public SoundEvent[] drops;

	[Range(0f, 1f)]
	public float guardBrokeSpeedModifier = 0.5f;

	public override eItemType ItemType => eItemType.MeleeWeapon;

	public static int GetImpactIndex(Categories category, bool heavyAttack)
	{
		if (!heavyAttack)
		{
			return (int)category * 2;
		}
		return (int)category * 2 + 1;
	}
}
