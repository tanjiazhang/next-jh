using System.Collections.Generic;
using UnityEngine;

public class NavTile
{
	private NavCell[] navCells;

	private List<ushort>[] miniTileNavCells;

	private int miniCellSize;

	public NavTileData Data { get; set; }

	public Vector2Int tilePos { get; set; }

	private int Idx(int x, int y)
	{
		return x * miniCellSize + y;
	}

	public int GetTriangleCount()
	{
		return Data.indices.Length / 3;
	}

	public Vector3 GetTileCenterPos()
	{
		return NavMeshMgr.NavMeshMinPos + new Vector3((float)tilePos.x + 0.5f, 0f, (float)tilePos.y + 0.5f) * NavMeshMgr.PerTileSize;
	}

	public Vector3 GetTileMinPos()
	{
		return GetTileCenterPos() - new Vector3((float)NavMeshMgr.PerTileSize * 0.5f, 0f, (float)NavMeshMgr.PerTileSize * 0.5f);
	}

	public Vector3 GetTileMaxPos()
	{
		return GetTileCenterPos() + new Vector3((float)NavMeshMgr.PerTileSize * 0.5f, 0f, (float)NavMeshMgr.PerTileSize * 0.5f);
	}

	public void GetTriangle(int tri, out Vector3 p0, out Vector3 p1, out Vector3 p2)
	{
		p0 = Data.vertices[Data.indices[3 * tri]];
		p1 = Data.vertices[Data.indices[3 * tri + 1]];
		p2 = Data.vertices[Data.indices[3 * tri + 2]];
	}

	public void GetEdge(int tri, int edge, out Vector3 p0, out Vector3 p1)
	{
		p0 = Data.vertices[Data.indices[3 * tri + edge]];
		p1 = Data.vertices[Data.indices[3 * tri + (edge + 1) % 3]];
	}

	public void GetEdgeMid(int tri, int edge, out Vector3 p)
	{
		GetEdge(tri, edge, out var p2, out var p3);
		p = (p2 + p3) / 2f;
	}

	public Vector4Int GetLink(int tri, int edge)
	{
		return Data.links[3 * tri + edge];
	}

	public void Init()
	{
		navCells = new NavCell[GetTriangleCount()];
		miniCellSize = Mathf.CeilToInt((float)NavMeshMgr.PerTileSize / NavMeshMgr.PerMiniTileSize);
		int num = miniCellSize * miniCellSize;
		int triangleCount = GetTriangleCount();
		miniTileNavCells = new List<ushort>[num];
		int capacity = Mathf.Max(4, triangleCount / num + 1);
		for (int i = 0; i < num; i++)
		{
			miniTileNavCells[i] = new List<ushort>(capacity);
		}
		Vector3[] pos = new Vector3[3];
		for (int j = 0; j < GetTriangleCount(); j++)
		{
			navCells[j] = new NavCell();
			navCells[j].Init(this, j, pos);
			navCells[j].GetTriangle(out var p, out var p2, out var p3);
			Vector3 vector = (p + p2 + p3) / 3f - GetTileMinPos();
			int x = (int)(vector.x / NavMeshMgr.PerMiniTileSize);
			int y = (int)(vector.z / NavMeshMgr.PerMiniTileSize);
			miniTileNavCells[Idx(x, y)].Add((ushort)j);
		}
	}

	public NavCell FindClosestCell(ref Vector3 pos)
	{
		Vector3 vector = pos - GetTileMinPos();
		int x = (int)(vector.x / NavMeshMgr.PerMiniTileSize);
		int y = (int)(vector.z / NavMeshMgr.PerMiniTileSize);
		Vector3 vector2 = pos;
		float num = float.MaxValue;
		NavCell result = null;
		List<ushort> list = miniTileNavCells[Idx(x, y)];
		for (int i = 0; i < list.Count; i++)
		{
			NavCell navCell = navCells[list[i]];
			if (navCell.IsPointInCellCollumn(pos))
			{
				Vector3 MotionPoint = pos;
				navCell.MapVectorHeightToCell(ref MotionPoint);
				if (num > Mathf.Abs(pos.y - MotionPoint.y))
				{
					result = navCell;
					num = Mathf.Abs(pos.y - MotionPoint.y);
					vector2 = MotionPoint;
				}
			}
		}
		pos = vector2;
		return result;
	}

	public NavCell GetNavCell(int tril)
	{
		return navCells[tril];
	}

	public static bool LineOfSightTest(NavCell StartCell, ref Vector3 StartPos, NavCell EndCell, ref Vector3 EndPos, List<Vector3> paths)
	{
		Line2D MotionPath = new Line2D(new Vector2(StartPos.x, StartPos.z), new Vector2(EndPos.x, EndPos.z));
		NavCell pNextCell = StartCell;
		int side = 0;
		int num = 512;
		NavCell.PATH_RESULT pATH_RESULT;
		while ((pATH_RESULT = pNextCell.ClassifyPathToCell(ref MotionPath, ref pNextCell, side, paths)) == NavCell.PATH_RESULT.EXITING_CELL)
		{
			num--;
			if (pNextCell == null)
			{
				return false;
			}
			if (num < 0)
			{
				return false;
			}
		}
		return pATH_RESULT == NavCell.PATH_RESULT.ENDING_CELL;
	}
}
