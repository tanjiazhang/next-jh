using System;
using UnityEngine;

[Serializable]
public class VertPosition
{
	public SubRadarChart subRaderChart;

	[Range(0f, 1f)]
	[SerializeField]
	private float vert0;

	[Range(0f, 1f)]
	[SerializeField]
	private float vert1;

	[Range(0f, 1f)]
	[SerializeField]
	private float vert2;

	[Range(0f, 1f)]
	[SerializeField]
	private float vert3;

	[Range(0f, 1f)]
	[SerializeField]
	private float vert4;

	[Range(0f, 1f)]
	[SerializeField]
	private float vert5;

	public void SetVertPosition(float value0, float value1, float value2, float value3, float value4, float value5, float maxValue)
	{
		vert0 = value0 / maxValue;
		vert1 = value1 / maxValue;
		vert2 = value2 / maxValue;
		vert3 = value3 / maxValue;
		vert4 = value4 / maxValue;
		vert5 = value5 / maxValue;
	}

	public void RebuildSubRadar(float edges)
	{
		subRaderChart.SetRadarVertext(new float[6] { vert0, vert1, vert2, vert3, vert4, vert5 }, edges);
		subRaderChart.SetVerticesDirty();
	}
}
