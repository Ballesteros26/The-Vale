using System;
using UnityEngine;

[Serializable]
public struct MinMaxInt(int min, int max)
{
	public int Min = min;

	public int Max = max;

	public int RandomValue => UnityEngine.Random.Range(Min, Max + 1);

	public int Clamp(int value)
	{
		return Mathf.Clamp(value, Min, Max);
	}
}
