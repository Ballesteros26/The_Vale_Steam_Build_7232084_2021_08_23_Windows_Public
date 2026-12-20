using System;
using UnityEngine;

[Serializable]
public abstract class WeaponStats : ItemStats
{
	[Header("Damage")]
	public int baseDamage = 1;

	public int critMultiplier = 3;

	[Range(0f, 1f)]
	public float critChanceModifier;

	[Header("Heavy")]
	[Range(0f, 1f)]
	public float guardBreakChance;

	public int heavyBaseDamage = 1;

	public int heavyCritMultiplier = 3;

	[Range(0f, 1f)]
	public float heavyCritChanceModifier;

	public float heavyStaminaDrainRate = 0.5f;

	[Header("Special Impacts")]
	public SoundEvent fireEffectImpact;

	public SoundEvent fireWeaponImpact;

	public abstract eFaction Faction { get; }
}
