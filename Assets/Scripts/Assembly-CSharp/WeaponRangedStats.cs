using System;
using UnityEngine;

[Serializable]
public abstract class WeaponRangedStats : WeaponStats
{
	[Header("Projectile")]
	public float Speed = 10f;

	public float Lifetime = 3f;

	[Header("Sound Events")]
	public SoundEvent Draw;

	public SoundEvent Fire;

	public SoundEvent Flight;

	public SoundEvent Nock;

	public SoundEvent Cancel;

	public override eItemType ItemType => eItemType.RangedWeapon;
}
