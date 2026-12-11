using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace SweetPotato;

public class SpellIndicator
{
	public float angle;

	public float radius;

	public int precision;

	public GameObject origin;

	private Mesh mesh;

	private Material material;

	public void Init(GameObject originObj, int precision, float radius, float angle)
	{
		mesh = new Mesh();
		material = new Material(Resources.Load<Material>("Materials/MotionTrail/IndicatorMat"));
		origin = originObj;
		this.radius = radius;
		this.angle = angle;
		this.precision = precision;
		CalTriangles2();
		origin.AddComponent<MeshFilter>().mesh = mesh;
		MeshRenderer meshRenderer = origin.AddComponent<MeshRenderer>();
		meshRenderer.material = material;
		meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
	}

	private void CalTriangles2()
	{
		int num = precision;
		float num2 = angle;
		Vector3[] array = new Vector3[num + 2];
		int[] array2 = new int[num * 3];
		Vector2[] array3 = new Vector2[array.Length];
		float num3 = MathF.PI / 180f * num2 / (float)num;
		array[0] = Vector3.zero;
		array3[0] = new Vector2(0.5f, 0.5f);
		for (int i = 0; i <= num; i++)
		{
			float f = num3 * (float)i;
			Vector3 vector = (array[i + 1] = new Vector3(Mathf.Sin(f), 0f, Mathf.Cos(f)) * radius);
			array3[i + 1] = new Vector2(vector.x / (2f * radius) + 0.5f, vector.z / (2f * radius) + 0.5f);
			if (i < num)
			{
				array2[i * 3] = 0;
				array2[i * 3 + 1] = i + 1;
				array2[i * 3 + 2] = i + 2;
			}
		}
		mesh.vertices = array;
		mesh.triangles = array2;
		mesh.uv = array3;
		mesh.RecalculateNormals();
	}

	public bool ManageUpdate()
	{
		DrawSpellIndicator();
		return false;
	}

	private void CalTriangles()
	{
		mesh.vertices = GetVectors(precision, Vector3.zero, origin.transform.forward);
		mesh.triangles = GetTriangles(precision);
		mesh.RecalculateNormals();
	}

	public void DrawSpellIndicator(bool recal = false)
	{
		if (recal)
		{
			CalTriangles2();
		}
	}

	public void Remove()
	{
		_ = origin != null;
	}

	private int[] GetTriangles(int precision)
	{
		int[] array = new int[precision * 3];
		for (int i = 0; i < precision; i++)
		{
			int num = i * 3;
			array[num] = 0;
			array[num + 1] = i + 1;
			array[num + 2] = i + 2;
		}
		return array;
	}

	private Vector3[] GetVectors(int precision, Vector3 originPos, Vector3 forward)
	{
		Vector3[] array = new Vector3[precision + 2];
		float num = angle / (float)precision;
		forward = Quaternion.AngleAxis((0f - angle) / 2f, Vector3.up) * forward;
		array[0] = originPos;
		array[1] = originPos + forward * radius;
		for (int i = 2; i < precision + 2; i++)
		{
			forward = Quaternion.AngleAxis(num, Vector3.up) * forward;
			array[i] = originPos + forward * radius;
		}
		return array;
	}
}
