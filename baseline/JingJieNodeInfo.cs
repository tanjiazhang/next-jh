using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class JingJieNodeInfo : UIItemData
{
	public int nodeGroupId;

	public int nodeId;

	public Vector3 pos;

	public List<JingJieNodeInfo> childList = new List<JingJieNodeInfo>();

	public List<JingJieNodeInfo> parentList = new List<JingJieNodeInfo>();

	public bool isActive;

	public bool canActive;

	public JingJie_node FindNode(JingJieGraphMgr jingMai)
	{
		int key = jingMai.GetNodeId(nodeGroupId);
		return JingJie_node.mTemplateList[key];
	}
}
