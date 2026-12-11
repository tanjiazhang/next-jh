using System.Collections.Generic;
using UnityEngine;

namespace KWS;

public class KW_MeshGenerator : MonoBehaviour
{
	private enum Side
	{
		Down,
		Right,
		Up,
		Left,
		Fringe
	}

	private static List<int> triangles = new List<int>();

	private static List<Vector3> vertices = new List<Vector3>();

	private static List<Color> colors = new List<Color>();

	private static bool IsOutFarDistance;

	private static bool IsOutBoxFarDistance;

	private static float FarDistance;

	private static float BottomDistance;

	private static Vector3 GlobalScale;

	public static Mesh GeneratePlane(float startSizeMeters, int quadsPerStartSize, float maxSizeMeters)
	{
		IsOutFarDistance = false;
		IsOutBoxFarDistance = false;
		FarDistance = maxSizeMeters;
		BottomDistance = maxSizeMeters * 0.5f;
		GlobalScale = Vector3.one;
		vertices.Clear();
		triangles.Clear();
		colors.Clear();
		float num = CreateStartChunk(startSizeMeters, quadsPerStartSize);
		int num2 = quadsPerStartSize / 2 + 4;
		int num3 = (int)((float)quadsPerStartSize / 4f);
		int lastCount = num2 - 2;
		do
		{
			int count = num3;
			num += CreateChunk(lastCount + 2, startSizeMeters * 0.5f + num, count, out lastCount);
		}
		while (num * 0.5f < maxSizeMeters);
		return new Mesh
		{
			vertices = vertices.ToArray(),
			triangles = triangles.ToArray(),
			colors = colors.ToArray()
		};
	}

	public static Mesh GenerateFinitePlane(int quadsPerStartSize, Vector3 scale)
	{
		IsOutFarDistance = false;
		IsOutBoxFarDistance = false;
		FarDistance = scale.y;
		BottomDistance = FarDistance;
		GlobalScale = scale;
		vertices.Clear();
		triangles.Clear();
		colors.Clear();
		CreateStartChunk(2f, quadsPerStartSize, isFiniteMesh: true);
		return new Mesh
		{
			vertices = vertices.ToArray(),
			triangles = triangles.ToArray(),
			colors = colors.ToArray()
		};
	}

	private static float CreateStartChunk(float startSizeMeters, int quadsPerStartSize, bool isFiniteMesh = false)
	{
		int num = quadsPerStartSize / 2;
		float num2 = startSizeMeters / (float)quadsPerStartSize;
		for (int i = 0; i < num; i++)
		{
			AddRing(quadsPerStartSize - i * 2, startSizeMeters * 0.5f - num2 * (float)i, isTripple: false, isFiniteMesh);
		}
		float num3 = num2 * 2f;
		AddRing(num + 2, startSizeMeters * 0.5f + num3, isTripple: true, isFiniteMesh);
		return num3;
	}

	private static float CreateChunk(int size, float startScale, int count, out int lastCount)
	{
		float num = 0f;
		for (int i = 0; i < count; i++)
		{
			if (i < count - 1)
			{
				int size2 = size + 2 * i;
				num += 1f / (float)(size - 2) * startScale * 2f;
				AddRing(size2, startScale + num);
			}
			else
			{
				int size3 = (size + 2 * i) / 2 + 1;
				num += 1f / (float)(size - 2) * startScale * 4f;
				AddRing(size3, startScale + num, isTripple: true);
			}
		}
		lastCount = (size + 2 * (count - 1)) / 2 + 1;
		return num;
	}

	private static void AddRing(int size, float scale, bool isTripple = false, bool isFiniteMesh = false)
	{
		if (!IsOutFarDistance)
		{
			if (!IsOutFarDistance && scale * 0.5f > FarDistance)
			{
				IsOutFarDistance = true;
			}
			if (!IsOutBoxFarDistance && scale > (isFiniteMesh ? 1f : FarDistance))
			{
				IsOutBoxFarDistance = true;
				AddBoxUnderwater(size, scale, Color.white);
			}
			int y = 0;
			int i;
			for (i = 0; i < size; i++)
			{
				CreateQuad(size, scale, i, y, Side.Down, isTripple, Color.black);
			}
			i = size - 1;
			for (y = 1; y < size; y++)
			{
				CreateQuad(size, scale, i, y, Side.Right, isTripple, Color.black);
			}
			y = size - 1;
			for (i = size - 2; i >= 0; i--)
			{
				CreateQuad(size, scale, i, y, Side.Up, isTripple, Color.black);
			}
			i = 0;
			for (y = size - 2; y > 0; y--)
			{
				CreateQuad(size, scale, i, y, Side.Left, isTripple, Color.black);
			}
		}
	}

	private static void AddBoxUnderwater(int size, float scale, Color color)
	{
		int y = 0;
		int i;
		for (i = 0; i < size; i++)
		{
			CreateQuadVertical(size, scale, i, y, Side.Down, color);
		}
		i = size - 1;
		for (y = 0; y < size; y++)
		{
			CreateQuadVertical(size, scale, i, y, Side.Right, color);
		}
		y = size - 1;
		for (i = size - 1; i >= 0; i--)
		{
			CreateQuadVertical(size, scale, i, y, Side.Up, color);
		}
		i = 0;
		for (y = size - 1; y >= 0; y--)
		{
			CreateQuadVertical(size, scale, i, y, Side.Left, color);
		}
		i = 0;
		y = 0;
		for (i = 0; i < size; i++)
		{
			CreateQuadBootom(size, scale, i, y, Side.Down, color);
		}
		i = size - 1;
		for (y = 0; y < size; y++)
		{
			CreateQuadBootom(size, scale, i, y, Side.Right, color);
		}
		y = size - 1;
		for (i = size - 1; i >= 0; i--)
		{
			CreateQuadBootom(size, scale, i, y, Side.Up, color);
		}
		i = 0;
		for (y = size - 1; y >= 0; y--)
		{
			CreateQuadBootom(size, scale, i, y, Side.Left, color);
		}
	}

	private static void CreateQuad(int size, float scale, int x, int y, Side side, bool isTripple, Color color)
	{
		Vector3 offset = 1f / (float)size * GlobalScale * scale;
		Vector3 vector = new Vector3(((float)x / (float)size - 0.5f) * GlobalScale.x, 0f, ((float)y / (float)size - 0.5f) * GlobalScale.z) * scale;
		int num = AddPoint(vector, color);
		int num2 = AddPoint(vector + new Vector3(offset.x, 0f, 0f), color);
		int num3 = AddPoint(vector + new Vector3(0f, 0f, offset.z), color);
		int num4 = AddPoint(vector + new Vector3(offset.x, 0f, offset.z), color);
		if (isTripple)
		{
			if (Mathf.Abs(x - y) == size - 1 || Mathf.Abs(x - y) == 0)
			{
				side = Side.Fringe;
			}
			AddTripplePoint(side, num, num2, num3, num4, vector, offset, color);
		}
		else
		{
			AddQuadIndexes(num, num2, num3, num4);
		}
	}

	private static void CreateQuadVertical(int size, float scale, int x, int y, Side side, Color color)
	{
		Vector3 vector = 1f / (float)size * GlobalScale * scale;
		Vector3 vector2 = new Vector3(((float)x / (float)size - 0.5f) * GlobalScale.x, 0f, ((float)y / (float)size - 0.5f) * GlobalScale.z) * scale;
		Vector3 vector3 = Vector3.zero;
		Vector3 vector4 = new Vector3(vector.x, 0f, 0f);
		Vector3 vector5 = new Vector3(0f, 0f, vector.z);
		Vector3 vector6 = new Vector3(vector.x, 0f, vector.z);
		switch (side)
		{
		case Side.Down:
			vector5 = new Vector3(0f, 0f - FarDistance, 0f);
			vector6 = new Vector3(vector.x, 0f - FarDistance, 0f);
			break;
		case Side.Right:
			vector3 = new Vector3(vector.x, 0f - FarDistance, 0f);
			vector5 = new Vector3(vector.x, 0f - FarDistance, vector.z);
			break;
		case Side.Up:
			vector3 = new Vector3(0f, 0f - FarDistance, vector.z);
			vector4 = new Vector3(vector.x, 0f - FarDistance, vector.z);
			break;
		case Side.Left:
			vector4 = new Vector3(0f, 0f - FarDistance, 0f);
			vector6 = new Vector3(0f, 0f - FarDistance, vector.z);
			break;
		}
		int index = AddPoint(vector2 + vector3, color);
		int index2 = AddPoint(vector2 + vector4, color);
		int index3 = AddPoint(vector2 + vector5, color);
		int index4 = AddPoint(vector2 + vector6, color);
		AddQuadIndexes(index2, index, index4, index3);
	}

	private static void CreateQuadBootom(int size, float scale, int x, int y, Side side, Color color)
	{
		Vector3 vector = 1f / (float)size * GlobalScale * scale;
		Vector3 vector2 = new Vector3(((float)x / (float)size - 0.5f) * GlobalScale.x, 0f, ((float)y / (float)size - 0.5f) * GlobalScale.z) * scale;
		Vector3 position = vector2 + new Vector3(0f, 0f - BottomDistance, 0f);
		Vector3 position2 = vector2 + new Vector3(vector.x, 0f - BottomDistance, 0f);
		Vector3 position3 = vector2 + new Vector3(0f, 0f - BottomDistance, vector.z);
		Vector3 position4 = vector2 + new Vector3(vector.x, 0f - BottomDistance, vector.z);
		if (side == Side.Down)
		{
			position3 = new Vector3(vector2.x, 0f - BottomDistance, 0f - vector2.z);
			position4 = new Vector3(vector2.x + vector.x, 0f - BottomDistance, 0f - vector2.z);
		}
		int index = AddPoint(position, color);
		int index2 = AddPoint(position2, color);
		int index3 = AddPoint(position3, color);
		int index4 = AddPoint(position4, color);
		AddQuadIndexes(index2, index, index4, index3);
	}

	private static void AddTripplePoint(Side side, int leftBottomIndex, int rightBottomIndex, int rightUpIndex, int leftUpIndex, Vector3 position, Vector3 offset, Color color)
	{
		switch (side)
		{
		case Side.Fringe:
			AddQuadIndexes(leftBottomIndex, rightBottomIndex, rightUpIndex, leftUpIndex);
			return;
		case Side.Down:
		{
			int index = AddPoint(position + new Vector3(offset.x / 2f, 0f, offset.z), color);
			AddTripleIndexesDown(leftBottomIndex, rightBottomIndex, rightUpIndex, leftUpIndex, index);
			break;
		}
		}
		if (side == Side.Right)
		{
			int index = AddPoint(position + new Vector3(0f, 0f, offset.z / 2f), color);
			AddTripleIndexesRight(leftBottomIndex, rightBottomIndex, rightUpIndex, leftUpIndex, index);
		}
		if (side == Side.Up)
		{
			int index = AddPoint(position + new Vector3(offset.x / 2f, 0f, 0f), color);
			AddTripleIndexesUp(leftBottomIndex, rightBottomIndex, rightUpIndex, leftUpIndex, index);
		}
		if (side == Side.Left)
		{
			int index = AddPoint(position + new Vector3(offset.x, 0f, offset.z / 2f), color);
			AddTripleIndexesLeft(leftBottomIndex, rightBottomIndex, rightUpIndex, leftUpIndex, index);
		}
	}

	private static void AddQuadIndexes(int index1, int index2, int index3, int index4)
	{
		triangles.Add(index1);
		triangles.Add(index3);
		triangles.Add(index2);
		triangles.Add(index2);
		triangles.Add(index3);
		triangles.Add(index4);
	}

	private static void AddTripleIndexesDown(int index1, int index2, int index3, int index4, int index5)
	{
		triangles.Add(index3);
		triangles.Add(index5);
		triangles.Add(index1);
		triangles.Add(index1);
		triangles.Add(index5);
		triangles.Add(index2);
		triangles.Add(index5);
		triangles.Add(index4);
		triangles.Add(index2);
	}

	private static void AddTripleIndexesRight(int index1, int index2, int index3, int index4, int index5)
	{
		triangles.Add(index3);
		triangles.Add(index4);
		triangles.Add(index5);
		triangles.Add(index1);
		triangles.Add(index5);
		triangles.Add(index2);
		triangles.Add(index5);
		triangles.Add(index4);
		triangles.Add(index2);
	}

	private static void AddTripleIndexesUp(int index1, int index2, int index3, int index4, int index5)
	{
		triangles.Add(index3);
		triangles.Add(index4);
		triangles.Add(index5);
		triangles.Add(index3);
		triangles.Add(index5);
		triangles.Add(index1);
		triangles.Add(index5);
		triangles.Add(index4);
		triangles.Add(index2);
	}

	private static void AddTripleIndexesLeft(int index1, int index2, int index3, int index4, int index5)
	{
		triangles.Add(index3);
		triangles.Add(index4);
		triangles.Add(index5);
		triangles.Add(index1);
		triangles.Add(index5);
		triangles.Add(index2);
		triangles.Add(index3);
		triangles.Add(index5);
		triangles.Add(index1);
	}

	private static int AddPoint(Vector3 position, Color color)
	{
		vertices.Add(position);
		colors.Add(color);
		return vertices.Count - 1;
	}
}
