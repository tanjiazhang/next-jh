using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class JingMaiNodeInfo : UIItemData
{
	public List<JingMaiNodeInfo> childList = new List<JingMaiNodeInfo>();

	public List<JingMaiNodeInfo> parentList = new List<JingMaiNodeInfo>();

	public Vector3 pos;

	public int nodeGroupId;

	public int nodeId;

	public int prevNode;

	public bool isZhouTian;

	public JingMai_node FindNode(JingMaiGraphMgr jingMai)
	{
		int key = jingMai.GetNodeId(nodeGroupId);
		return JingMai_node.mTemplateList[key];
	}
}
