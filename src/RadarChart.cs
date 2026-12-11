using System;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class RadarChart : Graphic
{
	private VertexHelper vertextHelper;

	private Vector2[] vertPos;

	public float edges = 100f;

	public ShadeType shadeType;

	public List<Text> vertText;

	public SubRadarChart subRadarChart;

	public void Init()
	{
		subRadarChart.gameObject.SetActive(value: false);
	}

	public void RebuildSubRadar(float value0, float value1, float value2, float value3, float value4, float value5)
	{
		subRadarChart.gameObject.SetActive(value: true);
		VertPosition vertPosition = new VertPosition();
		vertPosition.subRaderChart = subRadarChart;
		vertPosition.SetVertPosition(value0, value1, value2, value3, value4, value5, edges);
		vertPosition.RebuildSubRadar(edges);
	}

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		if (shadeType == ShadeType.Hexagon)
		{
			DrawHexagon(vh);
			if (vertText.Count >= 6)
			{
				vertText[0].rectTransform.anchoredPosition = vertPos[0];
				vertText[1].rectTransform.anchoredPosition = vertPos[1];
				vertText[2].rectTransform.anchoredPosition = vertPos[2];
				vertText[3].rectTransform.anchoredPosition = vertPos[3];
				vertText[4].rectTransform.anchoredPosition = vertPos[4];
				vertText[5].rectTransform.anchoredPosition = vertPos[5];
			}
		}
	}

	private void DrawHexagon(VertexHelper vh)
	{
		Rect pixelAdjustedRect = GetPixelAdjustedRect();
		Color32 color = this.color;
		vh.Clear();
		Vector4 vector = new Vector4(pixelAdjustedRect.x, pixelAdjustedRect.y, pixelAdjustedRect.x + edges, pixelAdjustedRect.y + edges);
		DebugManager.ExDebugLog("初始位置：x: " + vector.x + "  y:" + vector.y + "  height:" + pixelAdjustedRect.height + "  width:" + pixelAdjustedRect.width);
		vertPos = new Vector2[6];
		vertPos[0] = new Vector2(vector.x, vector.y);
		vertPos[1] = new Vector2(vector.x + edges, vector.y);
		vertPos[2] = new Vector2(vector.x + edges + edges * (float)Math.Cos(1.0471975803375244), vector.y + edges * (float)Math.Sin(1.0471975803375244));
		vertPos[3] = new Vector2(vector.x + edges, vector.y + edges * (float)Math.Sin(1.0471975803375244) * 2f);
		vertPos[4] = new Vector2(vector.x, vector.y + edges * (float)Math.Sin(1.0471975803375244) * 2f);
		vertPos[5] = new Vector2(vector.x - edges * (float)Math.Cos(1.0471975803375244), vector.y + edges * (float)Math.Sin(1.0471975803375244));
		vh.AddVert(new Vector3(vertPos[0].x, vertPos[0].y), color, new Vector2(0f, 0f));
		vh.AddVert(new Vector3(vertPos[1].x, vertPos[1].y), color, new Vector2(1f, 0f));
		vh.AddVert(new Vector3(vertPos[2].x, vertPos[2].y), color, new Vector2(1f, 0.5f));
		vh.AddVert(new Vector3(vertPos[3].x, vertPos[3].y), color, new Vector2(1f, 1f));
		vh.AddVert(new Vector3(vertPos[3].x, vertPos[3].y), color, new Vector2(1f, 1f));
		vh.AddVert(new Vector3(vertPos[4].x, vertPos[4].y), color, new Vector2(0f, 1f));
		vh.AddVert(new Vector3(vertPos[5].x, vertPos[5].y), color, new Vector2(0f, 0.5f));
		vh.AddVert(new Vector3(vertPos[0].x, vertPos[0].y), color, new Vector2(0f, 1f));
		vh.AddTriangle(0, 1, 2);
		vh.AddTriangle(2, 3, 0);
		vh.AddTriangle(4, 5, 6);
		vh.AddTriangle(6, 7, 4);
	}
}
