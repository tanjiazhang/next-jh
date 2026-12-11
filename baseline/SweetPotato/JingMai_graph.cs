using System.Collections.Generic;

namespace SweetPotato;

public class JingMai_graph : UIItemData
{
	public static Dictionary<int, JingMai_graph> mTemplateList = new Dictionary<int, JingMai_graph>();

	public static Dictionary<int, JingMaiNodeInfo> renduNodeInfoList = new Dictionary<int, JingMaiNodeInfo>();

	public static Dictionary<int, JingMaiNodeInfo> other6NodeInfoList = new Dictionary<int, JingMaiNodeInfo>();

	public int id;

	public int startNodeGroup;

	public int endNodeGroup;

	public string lineStr;

	public static JingMai_graph GetInfoById(int startNodeGroup, int endNodeGroup)
	{
		JingMai_graph result = null;
		foreach (KeyValuePair<int, JingMai_graph> mTemplate in mTemplateList)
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
			JingMai_graph jingMai_graph = new JingMai_graph();
			int num = 0;
			int.TryParse(array[num++], out jingMai_graph.id);
			int.TryParse(array[num++], out jingMai_graph.startNodeGroup);
			int.TryParse(array[num++], out jingMai_graph.endNodeGroup);
			jingMai_graph.lineStr = StringPool.InternZero(array[num++]);
			mTemplateList[jingMai_graph.id] = jingMai_graph;
		}
	}

	public static string GetTableName()
	{
		return "jingmai_graph";
	}

	public static void InitGraphNodes()
	{
		renduNodeInfoList.Clear();
		other6NodeInfoList.Clear();
		foreach (KeyValuePair<int, JingMai_graph> mTemplate in mTemplateList)
		{
			JingMaiNodeInfo jingMaiNodeInfo = new JingMaiNodeInfo();
			jingMaiNodeInfo.nodeGroupId = mTemplate.Value.startNodeGroup;
			jingMaiNodeInfo.pos = JingMai_node_pos.GetInfoById(mTemplate.Value.startNodeGroup).pos;
			GetChildNode(jingMaiNodeInfo.nodeGroupId, ref jingMaiNodeInfo.childList, ref jingMaiNodeInfo.parentList);
			if (jingMaiNodeInfo.nodeGroupId.ToString().StartsWith("1") || jingMaiNodeInfo.nodeGroupId.ToString().StartsWith("2"))
			{
				if (!renduNodeInfoList.ContainsKey(jingMaiNodeInfo.nodeGroupId))
				{
					renduNodeInfoList.Add(jingMaiNodeInfo.nodeGroupId, jingMaiNodeInfo);
				}
			}
			else if (!other6NodeInfoList.ContainsKey(jingMaiNodeInfo.nodeGroupId))
			{
				other6NodeInfoList.Add(jingMaiNodeInfo.nodeGroupId, jingMaiNodeInfo);
			}
			jingMaiNodeInfo = new JingMaiNodeInfo();
			jingMaiNodeInfo.nodeGroupId = mTemplate.Value.endNodeGroup;
			jingMaiNodeInfo.pos = JingMai_node_pos.GetInfoById(mTemplate.Value.endNodeGroup).pos;
			if (jingMaiNodeInfo.nodeGroupId == 0)
			{
				continue;
			}
			GetChildNode(jingMaiNodeInfo.nodeGroupId, ref jingMaiNodeInfo.childList, ref jingMaiNodeInfo.parentList);
			if (jingMaiNodeInfo.nodeGroupId.ToString().StartsWith("1") || jingMaiNodeInfo.nodeGroupId.ToString().StartsWith("2"))
			{
				if (!renduNodeInfoList.ContainsKey(jingMaiNodeInfo.nodeGroupId))
				{
					renduNodeInfoList.Add(jingMaiNodeInfo.nodeGroupId, jingMaiNodeInfo);
				}
			}
			else if (!other6NodeInfoList.ContainsKey(jingMaiNodeInfo.nodeGroupId))
			{
				other6NodeInfoList.Add(jingMaiNodeInfo.nodeGroupId, jingMaiNodeInfo);
			}
		}
	}

	private static void GetChildNode(int nodeGroup, ref List<JingMaiNodeInfo> childrenList, ref List<JingMaiNodeInfo> parentList)
	{
		foreach (KeyValuePair<int, JingMai_graph> mTemplate in mTemplateList)
		{
			if (mTemplate.Value.startNodeGroup == nodeGroup && mTemplate.Value.endNodeGroup != 0)
			{
				JingMaiNodeInfo jingMaiNodeInfo = new JingMaiNodeInfo();
				jingMaiNodeInfo.nodeGroupId = mTemplate.Value.endNodeGroup;
				jingMaiNodeInfo.pos = JingMai_node_pos.GetInfoById(mTemplate.Value.endNodeGroup).pos;
				childrenList.Add(jingMaiNodeInfo);
			}
			else if (mTemplate.Value.endNodeGroup == nodeGroup && mTemplate.Value.endNodeGroup != 0)
			{
				JingMaiNodeInfo jingMaiNodeInfo2 = new JingMaiNodeInfo();
				jingMaiNodeInfo2.nodeGroupId = mTemplate.Value.startNodeGroup;
				jingMaiNodeInfo2.pos = JingMai_node_pos.GetInfoById(mTemplate.Value.startNodeGroup).pos;
				parentList.Add(jingMaiNodeInfo2);
			}
		}
	}
}
