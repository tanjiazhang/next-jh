using System.Collections.Generic;
using UnityEngine;

public class NavigationHeap
{
	public Dictionary<NavCell, NavigationNode> m_NodePools;

	private List<NavigationNode> m_openNodes;

	private int m_SessionID;

	private Vector3 m_Goal;

	public NavCell EndCell;

	public Vector3 EndPos;

	public NavCell StartCell;

	public NavigationHeap()
	{
		m_openNodes = new List<NavigationNode>();
		m_NodePools = new Dictionary<NavCell, NavigationNode>();
	}

	public void Setup(Vector3 Goal)
	{
		m_Goal = Goal;
		m_SessionID++;
		m_openNodes.Clear();
	}

	public void Clean()
	{
		foreach (KeyValuePair<NavCell, NavigationNode> nodePool in m_NodePools)
		{
			NavigationNode.FreeNode(nodePool.Value);
		}
		m_NodePools.Clear();
		m_openNodes.Clear();
	}

	private void SiftUp(int index)
	{
		NavigationNode navigationNode = m_openNodes[index];
		while (index > 0)
		{
			int num = (index - 1) / 2;
			NavigationNode navigationNode2 = m_openNodes[num];
			if (navigationNode.cost >= navigationNode2.cost)
			{
				break;
			}
			m_openNodes[index] = navigationNode2;
			index = num;
		}
		m_openNodes[index] = navigationNode;
	}

	private void SiftDown(int index)
	{
		NavigationNode navigationNode = m_openNodes[index];
		int count = m_openNodes.Count;
		while (index < count / 2)
		{
			int num = index * 2 + 1;
			NavigationNode navigationNode2 = m_openNodes[num];
			if (num + 1 < count && m_openNodes[num + 1].cost < navigationNode2.cost)
			{
				num++;
				navigationNode2 = m_openNodes[num];
			}
			if (navigationNode.cost <= navigationNode2.cost)
			{
				break;
			}
			m_openNodes[index] = navigationNode2;
			index = num;
		}
		m_openNodes[index] = navigationNode;
	}

	public void AddCell(NavigationNode navNode)
	{
		navNode.cost = navNode.PathfindingCost();
		m_openNodes.Add(navNode);
		SiftUp(m_openNodes.Count - 1);
	}

	public void AdjustCell(NavigationNode navNode)
	{
		int num = m_openNodes.IndexOf(navNode);
		if (num >= 0)
		{
			navNode.cost = navNode.PathfindingCost();
			SiftUp(num);
		}
	}

	public bool NotEmpty()
	{
		return m_openNodes.Count > 0;
	}

	public NavigationNode GetTop()
	{
		NavigationNode result = m_openNodes[0];
		NavigationNode value = m_openNodes[m_openNodes.Count - 1];
		m_openNodes[0] = value;
		m_openNodes.RemoveAt(m_openNodes.Count - 1);
		if (m_openNodes.Count > 0)
		{
			SiftDown(0);
		}
		return result;
	}

	public int SessionID()
	{
		return m_SessionID;
	}

	public Vector3 Goal()
	{
		return m_Goal;
	}

	public NavigationNode GetNavNode(NavCell pCell)
	{
		if (m_NodePools.TryGetValue(pCell, out var value))
		{
			return value;
		}
		value = NavigationNode.NewNode();
		value.cell = pCell;
		m_NodePools.Add(pCell, value);
		return value;
	}
}
