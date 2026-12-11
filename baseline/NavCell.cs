using System.Collections.Generic;
using UnityEngine;

public class NavCell
{
	public enum PATH_RESULT
	{
		NO_RELATIONSHIP,
		ENDING_CELL,
		EXITING_CELL
	}

	public NavTile m_tile;

	public ushort m_tri;

	private static Vector3[] pos = new Vector3[3];

	public void Init(NavTile tile, int tri, Vector3[] pos)
	{
		m_tile = tile;
		m_tri = (ushort)tri;
		m_tile.GetTriangle(m_tri, out pos[0], out pos[1], out pos[2]);
	}

	private float Cross(Vector2 p1, Vector2 p2, Vector2 p0)
	{
		return (p1.x - p0.x) * (p2.y - p0.y) - (p2.x - p0.x) * (p1.y - p0.y);
	}

	public bool IsPointInCellCollumn(Vector2 TestPoint)
	{
		m_tile.GetTriangle(m_tri, out pos[0], out pos[1], out pos[2]);
		int num = 0;
		for (int i = 0; i < 3; i++)
		{
			if (new Line2D(pos[i].XZ(), pos[(i + 1) % 3].XZ()).ClassifyPoint(TestPoint) != Line2D.POINT_CLASSIFICATION.LEFT_SIDE)
			{
				num++;
			}
		}
		return num == 3;
	}

	public void MapVectorHeightToCell(ref Vector3 MotionPoint)
	{
		m_tile.GetTriangle(m_tri, out var p, out var p2, out var p3);
		Plane plane = new Plane(p, p2, p3);
		if (plane.normal.y != 0f)
		{
			MotionPoint.y = (0f - (plane.normal.x * MotionPoint.x + plane.normal.z * MotionPoint.z + plane.distance)) / plane.normal.y;
		}
		else
		{
			MotionPoint.y = 0f;
		}
	}

	public void Bound(ref float minX, ref float maxX, ref float minZ, ref float maxZ)
	{
		m_tile.GetTriangle(m_tri, out var p, out var p2, out var p3);
		minX = Mathf.Min(p.x, p2.x);
		minX = Mathf.Min(p3.x, minX);
		maxX = Mathf.Max(p.x, p2.x);
		maxX = Mathf.Max(p3.x, maxX);
		minZ = Mathf.Min(p.z, p2.z);
		minZ = Mathf.Min(p3.z, minZ);
		maxZ = Mathf.Max(p.z, p2.z);
		maxZ = Mathf.Max(p3.z, maxZ);
	}

	public bool IsPointInCellCollumn(Vector3 TestPoint)
	{
		float minX = 0f;
		float maxX = 0f;
		float minZ = 0f;
		float maxZ = 0f;
		Bound(ref minX, ref maxX, ref minZ, ref maxZ);
		if (minX <= TestPoint.x && maxX >= TestPoint.x && minZ <= TestPoint.z && maxZ >= TestPoint.z)
		{
			return IsPointInCellCollumn(new Vector2(TestPoint.x, TestPoint.z));
		}
		return false;
	}

	public Vector3 GetCenterPos()
	{
		m_tile.GetTriangle(m_tri, out var p, out var p2, out var p3);
		return (p + p2 + p3) / 3f;
	}

	public bool IsLink(int edge, NavCell cell)
	{
		Vector4Int link = m_tile.GetLink(m_tri, edge);
		if (link.z == cell.m_tri && link.x == cell.m_tile.tilePos.x && link.y == cell.m_tile.tilePos.y)
		{
			return true;
		}
		return false;
	}

	public Vector4Int GetLink(int edge)
	{
		return m_tile.GetLink(m_tri, edge);
	}

	public float WallDistance(int a, int b)
	{
		m_tile.GetEdgeMid(m_tri, a, out var p);
		m_tile.GetEdgeMid(m_tri, b, out var p2);
		return (p - p2).magnitude;
	}

	public Vector3 WallMidpoint(int edge)
	{
		m_tile.GetEdgeMid(m_tri, edge, out var p);
		return p;
	}

	public NavCell GetLinkNavCell(int edge)
	{
		Vector4Int link = GetLink(edge);
		return NavMeshMgr.Instance.GetNavTile(link.x, link.y)?.GetNavCell(link.z);
	}

	public void GetTriangle(out Vector3 p0, out Vector3 p1, out Vector3 p2)
	{
		m_tile.GetTriangle(m_tri, out p0, out p1, out p2);
	}

	public PATH_RESULT ClassifyPathToCell(ref Line2D MotionPath, ref NavCell pNextCell, int Side, List<Vector3> paths)
	{
		m_tile.GetTriangle(m_tri, out pos[0], out pos[1], out pos[2]);
		int num = 0;
		for (int i = 0; i < 3; i++)
		{
			Line2D Line = new Line2D(pos[i].XZ(), pos[(i + 1) % 3].XZ());
			if (Line.ClassifyPoint(MotionPath.EndPointB()) == Line2D.POINT_CLASSIFICATION.LEFT_SIDE)
			{
				if (Line.ClassifyPoint(MotionPath.EndPointA(), 0.01f) == Line2D.POINT_CLASSIFICATION.LEFT_SIDE)
				{
					continue;
				}
				Vector2 pIntersectPoint = Vector2.zero;
				if (MotionPath.Intersection(ref Line, ref pIntersectPoint) == Line2D.LINE_CLASSIFICATION.SEGMENTS_INTERSECT)
				{
					if (paths != null)
					{
						Vector3 MotionPoint = new Vector3(pIntersectPoint.x, 0f, pIntersectPoint.y);
						pNextCell.MapVectorHeightToCell(ref MotionPoint);
						paths.Add(MotionPoint);
					}
					pNextCell = GetLinkNavCell(i);
					Side = i;
					return PATH_RESULT.EXITING_CELL;
				}
				num++;
			}
			else
			{
				num++;
			}
		}
		if (num == 3)
		{
			return PATH_RESULT.ENDING_CELL;
		}
		return PATH_RESULT.NO_RELATIONSHIP;
	}
}
