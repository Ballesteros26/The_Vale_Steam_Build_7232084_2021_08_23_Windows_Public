using System;
using UnityEngine;

[CreateAssetMenu(fileName = "FireSword.asset", menuName = "Magic/FireSword")]
public class MagicStatsFireSword : MagicStats
{
	[SerializeField]
	[EnumArray(typeof(Tiers))]
	private int[] _damages = new int[Enum.GetNames(typeof(Tiers)).Length];

	[SerializeField]
	[EnumArray(typeof(Tiers))]
	private float[] _criticalBonus = new float[Enum.GetNames(typeof(Tiers)).Length];

	[SerializeField]
	[EnumArray(typeof(Tiers))]
	private float[] _durations = new float[Enum.GetNames(typeof(Tiers)).Length];

	[SerializeField]
	[EnumArray(typeof(Tiers))]
	private SoundEvent[] _igniteSound = new SoundEvent[Enum.GetNames(typeof(Tiers)).Length];

	[SerializeField]
	[EnumArray(typeof(Tiers))]
	private SoundEvent[] _onFireSound = new SoundEvent[Enum.GetNames(typeof(Tiers)).Length];

	[SerializeField]
	private float _onFireFadeOutTime = 1f;

	public int Damage => _damages[PlayerManager.Player.FireSwordTier - 1];

	public float CriticalBonus => _criticalBonus[PlayerManager.Player.FireSwordTier - 1];

	public float Duration => _durations[PlayerManager.Player.FireSwordTier - 1];

	public SoundEvent IgniteSound
	{
		get
		{
			if (PlayerManager.Player.FireSwordTier > 0)
			{
				return _igniteSound[PlayerManager.Player.FireSwordTier - 1];
			}
			return null;
		}
	}

	public SoundEvent HighestIgniteSound => _igniteSound[_igniteSound.Length - 1];

	public SoundEvent OnFireSound
	{
		get
		{
			if (PlayerManager.Player.FireSwordTier > 0)
			{
				return _onFireSound[PlayerManager.Player.FireSwordTier - 1];
			}
			return null;
		}
	}

	public SoundEvent HighestOnFireSound => _onFireSound[_onFireSound.Length - 1];

	public float OnFireFadeOutTime => _onFireFadeOutTime;
}
