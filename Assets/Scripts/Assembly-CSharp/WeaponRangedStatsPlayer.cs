using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "PlayerRangedWeapon.asset", menuName = "Item/Weapon/Ranged Player")]
public class WeaponRangedStatsPlayer : WeaponRangedStats
{
	[Header("Reload")]
	public float ReloadTime;

	[Header("Threshold")]
	public float DrawThreshold;

	public override eFaction Faction => eFaction.Player;
}
