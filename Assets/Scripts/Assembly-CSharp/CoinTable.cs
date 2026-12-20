using System;
using UnityEngine;

[CreateAssetMenu(fileName = "CoinTable.asset", menuName = "Data/CoinTable")]
public class CoinTable : ScriptableObject
{
	[Serializable]
	public class SoundValueMap
	{
		public int Value;

		public SoundEvent Sound;
	}

	[SerializeField]
	private SoundEvent _zero;

	[SerializeField]
	private SoundValueMap[] _tens;

	[SerializeField]
	private SoundValueMap[] _hundreds;

	[SerializeField]
	private SoundValueMap[] _thousands;

	public SoundEvent GetZero()
	{
		return _zero;
	}

	public SoundEvent GetTens(int coin)
	{
		int num = coin % 100;
		SoundValueMap[] tens = _tens;
		foreach (SoundValueMap soundValueMap in tens)
		{
			if (soundValueMap.Value == num)
			{
				return soundValueMap.Sound;
			}
		}
		return null;
	}

	public SoundEvent GetHundreds(int coin)
	{
		int num = coin / 100 % 10;
		SoundValueMap[] hundreds = _hundreds;
		foreach (SoundValueMap soundValueMap in hundreds)
		{
			if (soundValueMap.Value == num)
			{
				return soundValueMap.Sound;
			}
		}
		return null;
	}

	public SoundEvent GetThousands(int coin)
	{
		int num = coin / 1000 % 10;
		SoundValueMap[] thousands = _thousands;
		foreach (SoundValueMap soundValueMap in thousands)
		{
			if (soundValueMap.Value == num)
			{
				return soundValueMap.Sound;
			}
		}
		return null;
	}
}
