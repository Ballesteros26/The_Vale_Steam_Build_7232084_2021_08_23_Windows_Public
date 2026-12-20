using System;
using UnityEngine;

[CreateAssetMenu(fileName = "FireWall.asset", menuName = "Magic/FireWall")]
public class MagicStatsFireWall : MagicStats
{
	[SerializeField]
	[EnumArray(typeof(Tiers))]
	private int[] _damages = new int[Enum.GetNames(typeof(Tiers)).Length];

	[SerializeField]
	[EnumArray(typeof(Tiers))]
	private SoundEvent[] _burstSound = new SoundEvent[Enum.GetNames(typeof(Tiers)).Length];

	[SerializeField]
	private float _damageDelay = 1f;

	public int Damage => _damages[PlayerManager.Player.FireWallTier - 1];

	public SoundEvent BurstSound => _burstSound[PlayerManager.Player.FireWallTier - 1];

	public float DamageDelay => _damageDelay;
}
