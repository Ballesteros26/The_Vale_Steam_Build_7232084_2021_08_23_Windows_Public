using System;
using UnityEngine;

[Serializable]
public class Armour : ItemStats
{
	[Header("Critical Hit")]
	[Range(-1f, 1f)]
	public float takeCriticalChance;

	[Range(-1f, 1f)]
	public float takeHeavyCriticalChance;

	[Header("Damage")]
	[EnumArray(typeof(WeaponMeleeStats.Categories))]
	public int[] DamageReductions = new int[Enum.GetNames(typeof(WeaponMeleeStats.Categories)).Length];

	[Header("Noise")]
	public float NoiseRadius;

	[Header("Modifiers")]
	public float staminaModifier = 1f;

	public float swingDurationModifier = 1f;

	[Header("Impact")]
	[EnumArray(typeof(WeaponMeleeStats.Impacts))]
	public SoundEvent[] MeleeImpacts = new SoundEvent[Enum.GetNames(typeof(WeaponMeleeStats.Impacts)).Length];

	public SoundEvent rangedImpact;

	[EnumArray(typeof(WeaponMeleeStats.Categories))]
	public SoundEvent[] CritModifiers = new SoundEvent[Enum.GetNames(typeof(WeaponMeleeStats.Categories)).Length];

	public SoundEvent critModifierRanged;

	[Header("Movement")]
	public SoundEvent fastPreAttack;

	public SoundEvent slowPreAttack;

	public SoundEvent sideSwipePreAttack;

	public SoundEvent idle;

	public SoundEvent death;

	public SoundEvent changePosition;

	public SoundEvent lightWalkBase;

	public SoundEvent WalkBase;

	public SoundEvent RunBase;

	public SoundEvent TurnBase;

	public SoundEvent Escape;

	public override eItemType ItemType => eItemType.Armour;
}
