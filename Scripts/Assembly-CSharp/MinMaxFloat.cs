using System;
using UnityEngine;

[Serializable]
public struct MinMaxFloat(float min, float max)
{
	public float Min = min;

	public float Max = max;

	public float RandomValue => UnityEngine.Random.Range(Min, Max);

	public float Clamp(float value)
	{
		return Mathf.Clamp(value, Min, Max);
	}
}
