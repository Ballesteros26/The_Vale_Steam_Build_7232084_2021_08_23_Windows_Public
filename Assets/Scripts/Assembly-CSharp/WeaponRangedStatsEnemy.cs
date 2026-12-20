using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "EnemyRangedWeapon.asset", menuName = "Item/Weapon/Ranged Enemy")]
public class WeaponRangedStatsEnemy : WeaponRangedStats
{
	public override eFaction Faction => eFaction.Enemy;
}
