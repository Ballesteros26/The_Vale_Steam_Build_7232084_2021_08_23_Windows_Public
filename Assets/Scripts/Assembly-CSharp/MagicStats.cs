using System;
using UnityEngine;

[Serializable]
public abstract class MagicStats : ScriptableObject
{
	public enum Tiers
	{
		MagicTier1 = 0,
		MagicTier2 = 1,
		MagicTier3 = 2,
		MagicTier4 = 3,
		MagicTier5 = 4
	}

	[Serializable]
	public class DescriptionChain
	{
		public SoundEvent[] Audio;
	}

	[SerializeField]
	private DescriptionChain[] _descriptionAudio;

	public int MaxTier => Enum.GetNames(typeof(Tiers)).Length;

	public SoundEvent[] MagicTierDescription(int tier)
	{
		return _descriptionAudio[tier - 1].Audio;
	}
}
