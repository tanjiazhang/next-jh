using System;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class QingGongNodeInfo : UIItemData, IEquatable<QingGongNodeInfo>
{
	public int graphGroupId;

	public int nodeGroupId;

	public int nodeId;

	public Vector3 pos;

	public List<QingGongNodeInfo> childList = new List<QingGongNodeInfo>();

	public List<QingGongNodeInfo> parentList = new List<QingGongNodeInfo>();

	public bool isActive;

	public bool canActive;

	public override int GetHashCode()
	{
		return nodeId.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		QingGongNodeInfo other = obj as QingGongNodeInfo;
		return Equals(other);
	}

	public bool Equals(QingGongNodeInfo other)
	{
		if (other == null)
		{
			return base.Equals(other);
		}
		return nodeGroupId == other.nodeGroupId;
	}

	public QingGong_node FindNode(QingGongGraphMgr graphMgr)
	{
		return QingGong_node.GetInfoById(graphMgr.GetNodeId(nodeGroupId));
	}
}
