using System.Collections.Generic;
using UnityEngine;

public class NavigationNode
{
	public NavCell cell;

	public float cost;

	private int m_NavId;

	private int m_SceneId;

	private int m_SessionID;

	private float m_ArrivalCost;

	private float m_Heuristic;

	private bool m_Open;

	private int m_ArrivalWall;

	public static List<NavigationNode> m_FreesNavNodes = new List<NavigationNode>();

	public NavigationNode()
	{
		m_SessionID = 0;
		m_NavId = -1;
		cell = null;
		cost = 0f;
	}

	public void Clean()
	{
		m_SessionID = 0;
		m_Open = false;
		m_ArrivalCost = 0f;
		m_Heuristic = 0f;
		m_ArrivalWall = -1;
	}

	public float PathfindingCost()
	{
		return m_ArrivalCost + m_Heuristic;
	}

	private void ComputeHeuristic(Vector3 Goal)
	{
		Vector3 centerPos = cell.GetCenterPos();
		float a = Mathf.Abs(Goal.x - centerPos.x);
		float b = Mathf.Abs(Goal.y - centerPos.y);
		float b2 = Mathf.Abs(Goal.z - centerPos.z);
		m_Heuristic = Mathf.Max(Mathf.Max(a, b2), b);
	}

	public bool QueryForPath(NavigationHeap pHeap, NavCell Caller, float arrivalcost)
	{
		if (m_SessionID != pHeap.SessionID())
		{
			m_SessionID = pHeap.SessionID();
			if (Caller != null)
			{
				m_Open = true;
				ComputeHeuristic(pHeap.Goal());
				m_ArrivalCost = arrivalcost;
				if (cell.IsLink(0, Caller))
				{
					m_ArrivalWall = 0;
				}
				else if (cell.IsLink(1, Caller))
				{
					m_ArrivalWall = 1;
				}
				else if (cell.IsLink(2, Caller))
				{
					m_ArrivalWall = 2;
				}
				else
				{
					m_ArrivalWall = -1;
				}
			}
			else
			{
				m_Open = false;
				m_ArrivalCost = 0f;
				m_Heuristic = 0f;
				m_ArrivalWall = 0;
			}
			if (m_ArrivalWall == -1)
			{
				return false;
			}
			pHeap.AddCell(this);
			return true;
		}
		if (m_Open && arrivalcost + m_Heuristic < m_ArrivalCost + m_Heuristic)
		{
			m_ArrivalCost = arrivalcost;
			if (cell.IsLink(0, Caller))
			{
				m_ArrivalWall = 0;
			}
			if (cell.IsLink(1, Caller))
			{
				m_ArrivalWall = 1;
			}
			if (cell.IsLink(2, Caller))
			{
				m_ArrivalWall = 2;
			}
			pHeap.AdjustCell(this);
			return true;
		}
		return false;
	}

	public bool ProcessCell(NavigationHeap pHeap)
	{
		if (m_SessionID == pHeap.SessionID())
		{
			m_Open = false;
			for (int i = 0; i < 3; i++)
			{
				NavCell linkNavCell = cell.GetLinkNavCell(i);
				if (linkNavCell != null)
				{
					NavigationNode navNode = pHeap.GetNavNode(linkNavCell);
					float num = 0f;
					num = ((cell != pHeap.EndCell) ? cell.WallDistance(i, m_ArrivalWall) : (cell.WallMidpoint(i) - pHeap.EndPos).magnitude);
					navNode.QueryForPath(pHeap, cell, m_ArrivalCost + num);
				}
			}
			return true;
		}
		return false;
	}

	public int ArrivalWall()
	{
		return m_ArrivalWall;
	}

	public static NavigationNode NewNode()
	{
		if (m_FreesNavNodes.Count > 0)
		{
			NavigationNode result = m_FreesNavNodes[m_FreesNavNodes.Count - 1];
			m_FreesNavNodes.RemoveAt(m_FreesNavNodes.Count - 1);
			return result;
		}
		return new NavigationNode
		{
			m_SessionID = 0,
			m_NavId = -1,
			cell = null,
			cost = 0f
		};
	}

	public static void FreeNode(NavigationNode item)
	{
		item.Clean();
		m_FreesNavNodes.Add(item);
	}
}
