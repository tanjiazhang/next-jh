using System;
using System.Collections.Generic;
using UnityEngine;

public class WarningSector : MonoBehaviour
{
	public MeshFilter m_filter;

	public float radius;

	public float angle;

	public bool update;

	private void Awake()
	{
		m_filter = GetComponentInChildren<MeshFilter>();
	}

	private void Start()
	{
		SetSector(radius, angle);
	}

	private void Update()
	{
		if (update)
		{
			update = false;
			SetSector(radius, angle);
		}
	}

	public void SetSector(float radius, float angle)
	{
		angle = Mathf.Clamp(angle, 0f, 360f);
		angle /= 2f;
		Mesh mesh = new Mesh();
		List<Vector3> list = new List<Vector3>();
		if (angle <= 45f)
		{
			float num = (0f - Mathf.Tan(MathF.PI / 180f * angle)) * radius;
			list.Add(Vector3.zero);
			list.Add(new Vector3(num, 0f, radius));
			list.Add(new Vector3(0f, 0f, radius));
			list.Add(Vector3.zero);
			list.Add(new Vector3(0f, 0f, radius));
			list.Add(new Vector3(0f - num, 0f, radius));
		}
		else if (angle > 45f && angle <= 135f)
		{
			list.Add(Vector3.zero);
			list.Add(new Vector3(0f - radius, 0f, radius));
			list.Add(new Vector3(radius, 0f, radius));
			float num2 = 90f - angle;
			float z = ((!(angle <= 90f)) ? ((0f - Mathf.Tan(MathF.PI / 180f * (0f - num2))) * radius) : (Mathf.Tan(MathF.PI / 180f * num2) * radius));
			list.Add(Vector3.zero);
			list.Add(new Vector3(0f - radius, 0f, z));
			list.Add(new Vector3(0f - radius, 0f, radius));
			list.Add(Vector3.zero);
			list.Add(new Vector3(radius, 0f, radius));
			list.Add(new Vector3(radius, 0f, z));
		}
		else
		{
			list.Add(Vector3.zero);
			list.Add(new Vector3(0f - radius, 0f, radius));
			list.Add(new Vector3(radius, 0f, radius));
			list.Add(Vector3.zero);
			list.Add(new Vector3(0f - radius, 0f, 0f - radius));
			list.Add(new Vector3(0f - radius, 0f, radius));
			list.Add(Vector3.zero);
			list.Add(new Vector3(radius, 0f, radius));
			list.Add(new Vector3(radius, 0f, 0f - radius));
			float num3 = 180f - angle;
			float num4 = Mathf.Tan(MathF.PI / 180f * num3) * radius;
			list.Add(Vector3.zero);
			list.Add(new Vector3(0f - num4, 0f, 0f - radius));
			list.Add(new Vector3(0f - radius, 0f, 0f - radius));
			list.Add(Vector3.zero);
			list.Add(new Vector3(radius, 0f, 0f - radius));
			list.Add(new Vector3(num4, 0f, 0f - radius));
		}
		List<Vector2> list2 = new List<Vector2>();
		int[] array = new int[list.Count];
		for (int i = 0; i < list.Count; i++)
		{
			float x = (list[i].x + radius) / radius / 2f;
			float y = (list[i].z + radius) / radius / 2f;
			list2.Add(new Vector2(x, y));
			array[i] = i;
		}
		mesh.vertices = list.ToArray();
		mesh.triangles = array;
		mesh.uv = list2.ToArray();
		m_filter.mesh = mesh;
	}
}
