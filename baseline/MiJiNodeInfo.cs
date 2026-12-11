using System;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class MiJiNodeInfo : UIItemData, IEquatable<MiJiNodeInfo>
{
	public long graphGroupId;

	public long nodeGroupId;

	public long nodeId;

	public Vector3 pos;

	public List<MiJiNodeInfo> childList = new List<MiJiNodeInfo>();

	public List<MiJiNodeInfo> parentList = new List<MiJiNodeInfo>();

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
		MiJiNodeInfo other = obj as MiJiNodeInfo;
		return Equals(other);
	}

	public bool Equals(MiJiNodeInfo other)
	{
		if (other == null)
		{
			return base.Equals(other);
		}
		return nodeGroupId == other.nodeGroupId;
	}

	public MiJi_node FindNode(MiJiGraphMgr miJiGraphMgr)
	{
		long key = miJiGraphMgr.GetNodeId(nodeGroupId);
		return MiJi_node.mTemplateList[key];
	}
}
