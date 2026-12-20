using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "PlayerMeleeWeapon.asset", menuName = "Item/Weapon/Melee Player")]
public class WeaponMeleeStatsPlayer : WeaponMeleeStats
{
	[Range(0f, 1f)]
	public float staminaCost = 0.2f;

	public float swingCooldown;

	[EnumArray(typeof(Player.eEffort))]
	public float[] staminaThresholds;

	[EnumArray(typeof(Player.eEffort))]
	public SoundEvent[] swing;

	[EnumArray(typeof(Player.eEffort))]
	public float[] swingDuration;

	public override eFaction Faction => eFaction.Player;
}
