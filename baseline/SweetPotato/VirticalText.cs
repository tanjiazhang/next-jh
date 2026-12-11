using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

[ExecuteInEditMode]
public class VirticalText : Text
{
	protected override void OnPopulateMesh(VertexHelper toFill)
	{
		if (toFill != null)
		{
			base.OnPopulateMesh(toFill);
			List<UIVertex> list = new List<UIVertex>();
			toFill.GetUIVertexStream(list);
			UIVertex[] array = list.ToArray();
			for (int i = 0; i < array.Length; i += 6)
			{
				float num = Mathf.Abs(array[i + 1].position.y - array[i + 2].position.y) / 2f;
				float num2 = Mathf.Abs(array[i + 1].position.x - array[i].position.x) / 2f;
				Vector3 vector = (array[i].position + array[i + 2].position) / 2f;
				float f = -MathF.PI / 2f;
				Matrix4x4 matrix4x = default(Matrix4x4);
				matrix4x.SetRow(0, new Vector4(Mathf.Cos(f), 0f - Mathf.Sin(f), 0f, 0f));
				matrix4x.SetRow(1, new Vector4(Mathf.Sin(f), Mathf.Cos(f), 0f, 0f));
				matrix4x.SetRow(2, new Vector4(0f, 0f, 1f, 0f));
				matrix4x.SetRow(3, new Vector4(0f, 0f, 0f, 1f));
				float f2 = -MathF.PI;
				Matrix4x4 matrix4x2 = default(Matrix4x4);
				matrix4x2.SetRow(0, new Vector4(Mathf.Cos(f2), 0f, Mathf.Sin(f2), 0f));
				matrix4x2.SetRow(1, new Vector4(0f, 1f, 0f, 0f));
				matrix4x2.SetRow(2, new Vector4(0f - Mathf.Sin(f2), 0f, Mathf.Cos(f2), 0f));
				matrix4x2.SetRow(3, new Vector4(0f, 0f, 0f, 1f));
				float f3 = -MathF.PI;
				Matrix4x4 matrix4x3 = default(Matrix4x4);
				matrix4x3.SetRow(0, new Vector4(1f, 0f, 0f, 0f));
				matrix4x3.SetRow(1, new Vector4(0f, Mathf.Cos(f3), 0f - Mathf.Sin(f3), 0f));
				matrix4x3.SetRow(2, new Vector4(0f, Mathf.Sin(f3), Mathf.Cos(f3), 0f));
				matrix4x3.SetRow(3, new Vector4(0f, 0f, 0f, 1f));
				Matrix4x4 matrix4x4 = matrix4x;
				vector = matrix4x4.MultiplyVector(vector);
				array[i].position = vector + new Vector3(0f - num2, num, 0f);
				array[i + 1].position = vector + new Vector3(num2, num, 0f);
				array[i + 2].position = vector + new Vector3(num2, 0f - num, 0f);
				array[i + 3].position = vector + new Vector3(num2, 0f - num, 0f);
				array[i + 4].position = vector + new Vector3(0f - num2, 0f - num, 0f);
				array[i + 5].position = vector + new Vector3(0f - num2, num, 0f);
				list[i] = array[i];
				list[i + 1] = array[i + 1];
				list[i + 2] = array[i + 2];
				list[i + 3] = array[i + 3];
				list[i + 4] = array[i + 4];
				list[i + 5] = array[i + 5];
			}
			toFill.Clear();
			toFill.AddUIVertexTriangleStream(list);
		}
	}
}
