using System;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class SubRadarChart : Graphic
{
	public ShadeType shadeType;

	private VertexHelper vertextHelper;

	[SerializeField]
	private Color bottomColor;

	[SerializeField]
	private Color topColor;

	private Vector2[] vertPos = new Vector2[7];

	private Color[] vertColor = new Color[6];

	public void SetRadarVertext(float[] vertArray, float edges)
	{
		float num = edges / 2f / Mathf.Cos(MathF.PI / 3f);
		Rect pixelAdjustedRect = GetPixelAdjustedRect();
		Vector4 vector = new Vector4(pixelAdjustedRect.x, pixelAdjustedRect.y, pixelAdjustedRect.x + edges, pixelAdjustedRect.y + edges);
		vertPos[0] = new Vector2(vector.x + (1f - vertArray[0]) * edges / 2f, vector.y + Mathf.Tan(MathF.PI / 3f) * (1f - vertArray[0]) * edges / 2f);
		vertPos[1] = new Vector2(vector.x + edges - (1f - vertArray[1]) * edges / 2f, vector.y + Mathf.Tan(MathF.PI / 3f) * (1f - vertArray[1]) * edges / 2f);
		vertPos[2] = new Vector2(vector.x + edges / 2f + vertArray[2] * num, vector.y + edges * (float)Math.Sin(1.0471975803375244));
		vertPos[3] = new Vector2(vector.x + edges - (1f - vertArray[3]) * edges / 2f, vector.y + edges * (float)Math.Sin(1.0471975803375244) * 2f - Mathf.Tan(MathF.PI / 3f) * (1f - vertArray[3]) * edges / 2f);
		vertPos[4] = new Vector2(vector.x + (1f - vertArray[4]) * edges / 2f, vector.y + edges * (float)Math.Sin(1.0471975803375244) * 2f - Mathf.Tan(MathF.PI / 3f) * (1f - vertArray[4]) * edges / 2f);
		vertPos[5] = new Vector2(vector.x + edges / 2f - vertArray[5] * num, vector.y + edges * (float)Math.Sin(1.0471975803375244));
		vertPos[6] = new Vector2(vector.x + edges / 2f, vector.y + edges * (float)Math.Sin(1.0471975803375244));
	}

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		if (shadeType == ShadeType.Hexagon)
		{
			DrawHexagon(vh);
			DebugManager.ExDebugLog("重绘制子雷达图");
		}
	}

	private void DrawHexagon(VertexHelper vh)
	{
		Color32 color = this.color;
		vh.Clear();
		vh.AddVert(new Vector3(vertPos[0].x, vertPos[0].y), color, new Vector2(0f, 0f));
		vh.AddVert(new Vector3(vertPos[1].x, vertPos[1].y), color, new Vector2(1f, 0f));
		vh.AddVert(new Vector3(vertPos[2].x, vertPos[2].y), color, new Vector2(1f, 0.5f));
		vh.AddVert(new Vector3(vertPos[3].x, vertPos[3].y), color, new Vector2(1f, 1f));
		vh.AddVert(new Vector3(vertPos[4].x, vertPos[4].y), color, new Vector2(0f, 1f));
		vh.AddVert(new Vector3(vertPos[5].x, vertPos[5].y), color, new Vector2(0f, 0.5f));
		vh.AddVert(new Vector3(vertPos[6].x, vertPos[6].y), color, new Vector2(0.5f, 0.5f));
		vh.AddTriangle(0, 1, 6);
		vh.AddTriangle(6, 1, 2);
		vh.AddTriangle(6, 2, 3);
		vh.AddTriangle(6, 3, 4);
		vh.AddTriangle(6, 4, 5);
		vh.AddTriangle(6, 5, 0);
	}
}
