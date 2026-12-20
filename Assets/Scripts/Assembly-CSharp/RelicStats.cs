using System;
using UnityEngine;

[CreateAssetMenu(fileName = "RelicStats.asset", menuName = "RelicStats")]
public class RelicStats : ScriptableObject
{
	[Serializable]
	public class DescriptionChain
	{
		public SoundEvent[] Audio;
	}

	[SerializeField]
	private int[] _blockManaValues = new int[1] { 1 };

	[SerializeField]
	private DescriptionChain[] _blockManaDescriptions;

	[SerializeField]
	private int[] _hitManaValues = new int[1] { 1 };

	[SerializeField]
	private DescriptionChain[] _hitManaDescriptions;

	public int BlockManaValue
	{
		get
		{
			int num = PlayerManager.Player.BlockManaTier - 1;
			if (num >= 0 && num < _blockManaValues.Length)
			{
				return _blockManaValues[num];
			}
			return 0;
		}
	}

	public int MaxBlockManaTier => _blockManaValues.Length;

	public int HitManaValue
	{
		get
		{
			int num = PlayerManager.Player.HitManaTier - 1;
			if (num >= 0 && num < _hitManaValues.Length)
			{
				return _hitManaValues[num];
			}
			return 0;
		}
	}

	public int MaxHitManaTier => _hitManaValues.Length;

	public SoundEvent[] BlockManaTierDescription(int tier)
	{
		return _blockManaDescriptions[tier - 1].Audio;
	}

	public SoundEvent[] HitManaTierDescription(int tier)
	{
		return _hitManaDescriptions[tier - 1].Audio;
	}
}
