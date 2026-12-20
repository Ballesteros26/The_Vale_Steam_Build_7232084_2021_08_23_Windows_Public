using System;
using UnityEngine;

[Serializable]
public struct MinMaxFloat
{
	public float Min;

	public float Max;

	public float RandomValue => UnityEngine.Random.Range(Min, Max);

	public MinMaxFloat(float min, float max)
	{
		Min = min;
		Max = max;
	}

	public float Clamp(float value)
	{
		return Mathf.Clamp(value, Min, Max);
	}
}
