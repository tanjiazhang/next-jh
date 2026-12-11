using System;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class LianZhaoNodeInfo : UIItemData, IEquatable<LianZhaoNodeInfo>
{
	public int graphGroupId;

	public int nodeGroupId;

	public int nodeId;

	public Vector3 pos;

	public List<LianZhaoNodeInfo> childList = new List<LianZhaoNodeInfo>();

	public List<LianZhaoNodeInfo> parentList = new List<LianZhaoNodeInfo>();

	public bool isActive;

	public bool canActive;

	public bool mbEquip;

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
		LianZhaoNodeInfo other = obj as LianZhaoNodeInfo;
		return Equals(other);
	}

	public bool Equals(LianZhaoNodeInfo other)
	{
		if (other == null)
		{
			return base.Equals(other);
		}
		return nodeGroupId == other.nodeGroupId;
	}

	public LianZhao_node FindNode(LianZhaoGraphMgr lianZhaoGraphMgr)
	{
		int key = lianZhaoGraphMgr.GetNodeId(nodeGroupId);
		return LianZhao_node.mTemplateList[key];
	}
}
