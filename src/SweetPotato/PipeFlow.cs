using System;
using System.Collections.Generic;
using Excalibur;
using UnityEngine;

namespace SweetPotato;

public class PipeFlow : Singleton<PipeFlow>
{
	private float indentationValue;

	private int devide = 10;

	public Vector3 center = Vector3.zero;

	private List<Vector3> vertices = new List<Vector3>();

	private List<Vector2> uvs = new List<Vector2>();

	private List<int> triangles = new List<int>();

	private float radius;

	private float textureSizeL = 10.24f;

	private float uvPosU;

	private void ResetData()
	{
		indentationValue = 0f;
		devide = 10;
		center = Vector3.zero;
		vertices.Clear();
		uvs.Clear();
		triangles.Clear();
		radius = 0f;
		textureSizeL = 10.24f;
		uvPosU = 0f;
	}

	public GameObject DrawAirDuct(Vector3 centerPos, List<Vector3> posList, float radius)
	{
		ResetData();
		center = centerPos;
		this.radius = radius;
		PrepareVertexData(posList);
		SetIndexData();
		Mesh mesh = new Mesh
		{
			vertices = vertices.ToArray(),
			triangles = triangles.ToArray(),
			uv = uvs.ToArray()
		};
		mesh.RecalculateNormals();
		GameObject gameObject = new GameObject("PipeFlow");
		gameObject.AddComponent<MeshFilter>().mesh = mesh;
		gameObject.AddComponent<MeshRenderer>().material = new Material(Resources.Load<Material>("Materials/pipeflow"));
		gameObject.AddComponent<PipeFlowShaderControl>();
		return gameObject;
	}

	private void PrepareVertexData(List<Vector3> posList)
	{
		for (int i = 0; i < posList.Count; i++)
		{
			if (i == 0)
			{
				SetStartVertexData(posList[i], posList[i + 1]);
			}
			else if (i != posList.Count - 1)
			{
				SetPrepareVertexData(posList[i], posList[i - 1], posList[i + 1]);
			}
			else
			{
				SetEndVertexData(posList[i], posList[i - 1]);
			}
		}
	}

	private void SetStartVertexData(Vector3 startPos, Vector3 nextPos)
	{
		Vector3 vector = startPos - center;
		Vector3 normalized = (nextPos - center - vector).normalized;
		Vector3 normalized2 = Vector3.Cross(Vector3.up, normalized).normalized;
		Vector3 normalized3 = Vector3.Cross(normalized, normalized2).normalized;
		SetSectionVertexData(vector, normalized, normalized3, normalized2, uvPosU);
	}

	private void SetEndVertexData(Vector3 endPos, Vector3 previousPos)
	{
		Vector3 vector = endPos - center;
		Vector3 vector2 = previousPos - center;
		Vector3 normalized = (vector - vector2).normalized;
		Vector3 normalized2 = Vector3.Cross(Vector3.up, normalized).normalized;
		Vector3 normalized3 = Vector3.Cross(normalized, normalized2).normalized;
		uvPosU += GetPointDistance(vector, vector2) / textureSizeL;
		SetSectionVertexData(vector, normalized, normalized3, normalized2, uvPosU);
	}

	private void SetSectionVertexData(Vector3 currentPos, Vector3 direction, Vector3 up, Vector3 right, float u)
	{
		Matrix4x4 matrix4x = MakeBasis(right, up, direction);
		int num = 2;
		for (float num2 = 0f; num2 < 360f; num2 += 36f)
		{
			float f = MathF.PI / 180f * num2;
			Vector3 item = currentPos + matrix4x.MultiplyPoint3x4(new Vector3(Mathf.Cos(f) * radius, Mathf.Sin(f) * radius, 0f));
			float y = (float)num * 36f / 360f;
			vertices.Add(item);
			uvs.Add(new Vector2(u, y));
			num = ((!(num2 > 108f)) ? (num + 2) : (num - 2));
		}
	}

	private Matrix4x4 MakeBasis(Vector3 xAxis, Vector3 yAxis, Vector3 zAxis)
	{
		Matrix4x4 identity = Matrix4x4.identity;
		identity.m00 = xAxis.x;
		identity.m10 = xAxis.y;
		identity.m20 = xAxis.z;
		identity.m01 = yAxis.x;
		identity.m11 = yAxis.y;
		identity.m21 = yAxis.z;
		identity.m02 = zAxis.x;
		identity.m12 = zAxis.y;
		identity.m22 = zAxis.z;
		return identity;
	}

	private void SetPrepareVertexData(Vector3 currentPos, Vector3 prevPos, Vector3 nextPos)
	{
		Vector3 vector = prevPos - center;
		Vector3 vector2 = currentPos - center;
		Vector3 vector3 = nextPos - center;
		Vector3 normalized = (vector2 - vector).normalized;
		Vector3 normalized2 = Vector3.Cross(Vector3.up, normalized).normalized;
		Vector3 normalized3 = Vector3.Cross(normalized, normalized2).normalized;
		Vector3 normalized4 = (vector3 - vector2).normalized;
		Vector3 normalized5 = Vector3.Cross(Vector3.up, normalized4).normalized;
		Vector3 normalized6 = Vector3.Cross(normalized4, normalized5).normalized;
		if ((double)Vector3.Angle(-normalized, normalized4) >= 179.0)
		{
			uvPosU += GetPointDistance(vector2, vector) / textureSizeL;
			SetSectionVertexData(vector2, normalized, normalized3, normalized2, uvPosU);
			return;
		}
		float num = Vector3.Distance(vector2, vector);
		float num2 = Vector3.Distance(vector2, vector3);
		indentationValue = ((num > num2) ? (num2 * 0.25f) : (num * 0.25f));
		Vector3 vector4 = vector2 - normalized * indentationValue;
		Vector3 vector5 = vector2 + normalized4 * indentationValue;
		uvPosU += GetPointDistance(vector, vector4) / textureSizeL;
		SetSectionVertexData(vector4, normalized, normalized3, normalized2, uvPosU);
		float num3 = 0.02f;
		Vector3 vector6 = vector4;
		for (float num4 = 1f; num4 <= 49f; num4 += 1f)
		{
			Vector3 vector7 = CalculateCubicBezierPoint(num3, vector4, vector2, vector5);
			Vector3 normalized7 = (vector7 - vector6).normalized;
			Vector3 normalized8 = Vector3.Cross(Vector3.up, normalized7).normalized;
			Vector3 normalized9 = Vector3.Cross(normalized7, normalized8).normalized;
			uvPosU += GetPointDistance(vector7, vector6) / textureSizeL;
			SetSectionVertexData(vector7, normalized7, normalized9, normalized8, uvPosU);
			num3 += 0.02f;
			vector6 = vector7;
		}
		SetSectionVertexData(vector5, normalized4, normalized6, normalized5, uvPosU += 1f);
	}

	private static Vector3 CalculateCubicBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2)
	{
		float num = 1f - t;
		float num2 = t * t;
		float num3 = num * num;
		return p0 * num3 + p1 * 2f * num * t + p2 * num2;
	}

	private void SetIndexData()
	{
		int num = vertices.Count / devide - 1;
		for (int i = 0; i < num; i++)
		{
			int num2 = 0;
			for (int j = 1; j <= 10; j++)
			{
				if (j < 10)
				{
					triangles.Add(i * 10 + num2);
					triangles.Add(i * 10 + 11 + num2);
					triangles.Add(i * 10 + num2 + 10);
					triangles.Add(i * 10 + num2);
					triangles.Add(i * 10 + num2 + 1);
					triangles.Add(i * 10 + 11 + num2);
				}
				else
				{
					triangles.Add(i * 10 + num2);
					triangles.Add(i * 10 + 10);
					triangles.Add(i * 10 + num2 + 10);
					triangles.Add(i * 10 + num2);
					triangles.Add(i * 10);
					triangles.Add(i * 10 + 10);
				}
				num2++;
			}
		}
	}

	private float GetPointDistance(Vector3 prevPos, Vector3 nextPos)
	{
		return Vector3.Distance(prevPos, nextPos);
	}
}
