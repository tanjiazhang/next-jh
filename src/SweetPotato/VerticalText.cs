using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

[ExecuteInEditMode]
public class VerticalText : BaseMeshEffect
{
	public float spacing = 1f;

	public int perStrCount = 10;

	private float lineSpacing = 1f;

	private float textSpacing = 1f;

	private float xOffset;

	private float yOffset;

	public override void ModifyMesh(VertexHelper helper)
	{
		if (!IsActive())
		{
			return;
		}
		List<UIVertex> stream = new List<UIVertex>();
		helper.GetUIVertexStream(stream);
		Text component = GetComponent<Text>();
		TextGenerator cachedTextGenerator = component.cachedTextGenerator;
		lineSpacing = (float)component.fontSize * component.lineSpacing;
		textSpacing = (float)component.fontSize * spacing;
		xOffset = component.rectTransform.sizeDelta.x / 2f - (float)(component.fontSize / 2);
		yOffset = component.rectTransform.sizeDelta.y / 2f - (float)(component.fontSize / 2);
		_ = component.text;
		List<UILineInfo> list = new List<UILineInfo>();
		cachedTextGenerator.GetLines(list);
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			UILineInfo uILineInfo = list[i];
			num = i;
			if (i + 1 < list.Count)
			{
				UILineInfo uILineInfo2 = list[i + 1];
				int num2 = 0;
				for (int j = uILineInfo.startCharIdx; j < uILineInfo2.startCharIdx; j++)
				{
					modifyText(helper, j, num2++, num);
				}
			}
			else if (i + 1 == list.Count)
			{
				int num3 = 0;
				for (int k = uILineInfo.startCharIdx; k < cachedTextGenerator.characterCountVisible; k++)
				{
					modifyText(helper, k, num3++, num);
				}
			}
		}
	}

	private void modifyText(VertexHelper helper, int i, int charYPos, int charXPos)
	{
		UIVertex vertex = default(UIVertex);
		helper.PopulateUIVertex(ref vertex, i * 4);
		UIVertex vertex2 = default(UIVertex);
		helper.PopulateUIVertex(ref vertex2, i * 4 + 1);
		UIVertex vertex3 = default(UIVertex);
		helper.PopulateUIVertex(ref vertex3, i * 4 + 2);
		UIVertex vertex4 = default(UIVertex);
		helper.PopulateUIVertex(ref vertex4, i * 4 + 3);
		Matrix4x4 matrix4x = Matrix4x4.TRS(-Vector3.Lerp(vertex.position, vertex3.position, 0.5f), Quaternion.identity, Vector3.one);
		float x = (float)(-charXPos) * lineSpacing + xOffset;
		float y = (float)(-charYPos) * textSpacing + yOffset;
		Matrix4x4 matrix4x2 = Matrix4x4.TRS(new Vector3(x, y, 0f), Quaternion.identity, Vector3.one) * matrix4x;
		vertex.position = matrix4x2.MultiplyPoint(vertex.position);
		vertex2.position = matrix4x2.MultiplyPoint(vertex2.position);
		vertex3.position = matrix4x2.MultiplyPoint(vertex3.position);
		vertex4.position = matrix4x2.MultiplyPoint(vertex4.position);
		helper.SetUIVertex(vertex, i * 4);
		helper.SetUIVertex(vertex2, i * 4 + 1);
		helper.SetUIVertex(vertex3, i * 4 + 2);
		helper.SetUIVertex(vertex4, i * 4 + 3);
	}
}
