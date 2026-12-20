using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "EnemyMeleeWeapon.asset", menuName = "Item/Weapon/Melee Enemy")]
public class WeaponMeleeStatsEnemy : WeaponMeleeStats
{
	[EnumArray(typeof(BaseEnemy.AttackTypes))]
	public float[] _swingDurations = new float[Enum.GetNames(typeof(BaseEnemy.AttackTypes)).Length];

	[EnumArray(typeof(BaseEnemy.AttackTypes))]
	public SoundEvent[] _swingSounds = new SoundEvent[Enum.GetNames(typeof(BaseEnemy.AttackTypes)).Length];

	[EnumArray(typeof(BaseEnemy.AttackTypes))]
	public bool[] _heavyAttacks = new bool[Enum.GetNames(typeof(BaseEnemy.AttackTypes)).Length];

	public override eFaction Faction => eFaction.Enemy;

	public float SwingDuration(BaseEnemy.AttackTypes attackType)
	{
		return _swingDurations[(int)attackType];
	}

	public SoundEvent SwingSound(BaseEnemy.AttackTypes attackType)
	{
		return _swingSounds[(int)attackType];
	}

	public bool HeavyAttack(BaseEnemy.AttackTypes attackType)
	{
		return _heavyAttacks[(int)attackType];
	}
}
