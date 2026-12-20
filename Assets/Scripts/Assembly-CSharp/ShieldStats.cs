using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "Shield.asset", menuName = "Item/Shield")]
public class ShieldStats : ItemStats
{
	public float ChipDamageReduction;

	public bool Unusable;

	public float SwingCooldownModifier;

	[Range(0f, 1f)]
	public float GuardBreakReduction;

	[Header("Sound Events")]
	public SoundEvent RaiseShield;

	public SoundEvent LowerShield;

	public SoundEvent DropShield;

	[EnumArray(typeof(WeaponMeleeStats.Impacts))]
	public SoundEvent[] MeleeImpacts = new SoundEvent[Enum.GetNames(typeof(WeaponMeleeStats.Impacts)).Length];

	public SoundEvent RangedImpact;

	public SoundEvent FireImpact;

	public SoundEvent GuardBreak;

	public override eItemType ItemType => eItemType.Shield;
}
