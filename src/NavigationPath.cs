using System.Collections.Generic;
using UnityEngine;

public class NavigationPath
{
	public struct WAYPOINT
	{
		public Vector3 Position;

		public NavCell Cell;
	}

	private WAYPOINT m_StartPoint;

	private WAYPOINT m_EndPoint;

	public List<WAYPOINT> m_WaypointList;

	public NavigationPath()
	{
		m_WaypointList = new List<WAYPOINT>();
	}

	private void CleanWayPointList()
	{
		m_WaypointList.Clear();
	}

	public void Setup(Vector3 StartPoint, NavCell StartCell, Vector3 EndPoint, NavCell EndCell)
	{
		m_WaypointList.Clear();
		m_StartPoint = default(WAYPOINT);
		m_StartPoint.Position = StartPoint;
		m_StartPoint.Cell = StartCell;
		m_EndPoint = default(WAYPOINT);
		m_EndPoint.Position = EndPoint;
		m_EndPoint.Cell = EndCell;
		m_WaypointList.Add(m_StartPoint);
	}

	public void AddWayPoint(Vector3 Point, NavCell Cell)
	{
		WAYPOINT item = new WAYPOINT
		{
			Position = Point,
			Cell = Cell
		};
		m_WaypointList.Add(item);
	}

	public void EndPath()
	{
		m_WaypointList.Add(m_EndPoint);
	}

	private WAYPOINT StartPoint()
	{
		return m_StartPoint;
	}

	private WAYPOINT EndPoint()
	{
		return m_EndPoint;
	}

	public int GetFurthestVisibleWayPoint(int VantagePoint)
	{
		if (VantagePoint == m_WaypointList.Count)
		{
			return VantagePoint;
		}
		WAYPOINT wAYPOINT = m_WaypointList[VantagePoint];
		int num = VantagePoint;
		num++;
		if (num == m_WaypointList.Count)
		{
			return num;
		}
		int result = num;
		for (num++; num != m_WaypointList.Count; num++)
		{
			WAYPOINT wAYPOINT2 = m_WaypointList[num];
			if (!NavTile.LineOfSightTest(wAYPOINT.Cell, ref wAYPOINT.Position, wAYPOINT2.Cell, ref wAYPOINT2.Position, null))
			{
				return result;
			}
			result = num;
		}
		return result;
	}
}
