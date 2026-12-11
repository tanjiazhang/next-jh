using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class GradientText : BaseMeshEffect
{
	public Color topColor = Color.white;

	public Color bottomColor = Color.black;

	public override void ModifyMesh(VertexHelper vh)
	{
		if (!IsActive())
		{
			return;
		}
		int currentVertCount = vh.currentVertCount;
		if (currentVertCount == 0)
		{
			return;
		}
		List<UIVertex> list = new List<UIVertex>();
		for (int i = 0; i < currentVertCount; i++)
		{
			UIVertex vertex = default(UIVertex);
			vh.PopulateUIVertex(ref vertex, i);
			list.Add(vertex);
		}
		float num = list[0].position.y;
		float num2 = list[0].position.y;
		for (int j = 1; j < currentVertCount; j++)
		{
			float y = list[j].position.y;
			if (y > num)
			{
				num = y;
			}
			else if (y < num2)
			{
				num2 = y;
			}
		}
		float num3 = num - num2;
		for (int k = 0; k < currentVertCount; k++)
		{
			UIVertex vertex2 = list[k];
			Color color = Color.Lerp(bottomColor, topColor, (vertex2.position.y - num2) / num3);
			vertex2.color = color;
			vh.SetUIVertex(vertex2, k);
		}
	}
}
