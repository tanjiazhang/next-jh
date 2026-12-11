using System.Collections.Generic;

namespace SweetPotato;

public class JingJie_graph : UIItemData
{
	public static Dictionary<int, JingJie_graph> mTemplateList = new Dictionary<int, JingJie_graph>();

	public static Dictionary<int, JingJieNodeInfo> allNodeInfoList = new Dictionary<int, JingJieNodeInfo>();

	public int id;

	public int startNodeGroup;

	public int endNodeGroup;

	public static JingJie_graph GetInfoById(int startNodeGroup, int endNodeGroup)
	{
		JingJie_graph result = null;
		foreach (KeyValuePair<int, JingJie_graph> mTemplate in mTemplateList)
		{
			if (mTemplate.Value != null && mTemplate.Value.startNodeGroup == startNodeGroup && mTemplate.Value.endNodeGroup == endNodeGroup)
			{
				result = mTemplate.Value;
				break;
			}
		}
		return result;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			JingJie_graph jingJie_graph = new JingJie_graph();
			int num = 0;
			int.TryParse(array[num++], out jingJie_graph.id);
			int.TryParse(array[num++], out jingJie_graph.startNodeGroup);
			int.TryParse(array[num++], out jingJie_graph.endNodeGroup);
			mTemplateList[jingJie_graph.id] = jingJie_graph;
		}
	}

	public static string GetTableName()
	{
		return "jingjie_graph";
	}

	public static void InitGraphNodes()
	{
		allNodeInfoList.Clear();
		foreach (KeyValuePair<int, JingJie_graph> mTemplate in mTemplateList)
		{
			JingJieNodeInfo jingJieNodeInfo = new JingJieNodeInfo();
			jingJieNodeInfo.nodeGroupId = mTemplate.Value.startNodeGroup;
			jingJieNodeInfo.pos = JingJie_node_pos.GetInfoById(mTemplate.Value.startNodeGroup).pos;
			GetChildNode(jingJieNodeInfo.nodeGroupId, ref jingJieNodeInfo.childList, ref jingJieNodeInfo.parentList);
			if (!allNodeInfoList.ContainsKey(jingJieNodeInfo.nodeGroupId))
			{
				allNodeInfoList.Add(jingJieNodeInfo.nodeGroupId, jingJieNodeInfo);
			}
			jingJieNodeInfo = new JingJieNodeInfo();
			jingJieNodeInfo.nodeGroupId = mTemplate.Value.endNodeGroup;
			jingJieNodeInfo.pos = JingJie_node_pos.GetInfoById(mTemplate.Value.endNodeGroup).pos;
			if (jingJieNodeInfo.nodeGroupId != 0)
			{
				GetChildNode(jingJieNodeInfo.nodeGroupId, ref jingJieNodeInfo.childList, ref jingJieNodeInfo.parentList);
				if (!allNodeInfoList.ContainsKey(jingJieNodeInfo.nodeGroupId))
				{
					allNodeInfoList.Add(jingJieNodeInfo.nodeGroupId, jingJieNodeInfo);
				}
			}
		}
	}

	private static void GetChildNode(int nodeGroup, ref List<JingJieNodeInfo> childrenList, ref List<JingJieNodeInfo> parentList)
	{
		foreach (KeyValuePair<int, JingJie_graph> mTemplate in mTemplateList)
		{
			if (mTemplate.Value.startNodeGroup == nodeGroup && mTemplate.Value.endNodeGroup != 0)
			{
				JingJieNodeInfo jingJieNodeInfo = new JingJieNodeInfo();
				jingJieNodeInfo.nodeGroupId = mTemplate.Value.endNodeGroup;
				jingJieNodeInfo.pos = JingJie_node_pos.GetInfoById(mTemplate.Value.endNodeGroup).pos;
				childrenList.Add(jingJieNodeInfo);
			}
			else if (mTemplate.Value.endNodeGroup == nodeGroup && mTemplate.Value.endNodeGroup != 0)
			{
				JingJieNodeInfo jingJieNodeInfo2 = new JingJieNodeInfo();
				jingJieNodeInfo2.nodeGroupId = mTemplate.Value.startNodeGroup;
				jingJieNodeInfo2.pos = JingJie_node_pos.GetInfoById(mTemplate.Value.startNodeGroup).pos;
				parentList.Add(jingJieNodeInfo2);
			}
		}
	}
}
