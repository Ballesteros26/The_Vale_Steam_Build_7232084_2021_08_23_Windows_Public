using System;
using UnityEngine;

[Serializable]
public struct MinMaxInt
{
	public int Min;

	public int Max;

	public int RandomValue => UnityEngine.Random.Range(Min, Max + 1);

	public MinMaxInt(int min, int max)
	{
		Min = min;
		Max = max;
	}

	public int Clamp(int value)
	{
		return Mathf.Clamp(value, Min, Max);
	}
}
