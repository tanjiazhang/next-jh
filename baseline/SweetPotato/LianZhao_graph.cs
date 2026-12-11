using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class LianZhao_graph : UIItemData
{
	public static Dictionary<int, LianZhao_graph> mTemplateList = new Dictionary<int, LianZhao_graph>();

	public static Dictionary<int, List<LianZhaoNodeInfo>> allNodeInfoDic = new Dictionary<int, List<LianZhaoNodeInfo>>();

	public static Dictionary<int, List<LianZhao_graph>> mSameGraphGroupDic = new Dictionary<int, List<LianZhao_graph>>();

	public int id;

	public int startNodeGroup;

	public int endNodeGroup;

	public Vector3 startPos;

	public Vector3 endPos;

	public int group;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			LianZhao_graph lianZhao_graph = new LianZhao_graph();
			int num = 0;
			int.TryParse(array[num++], out lianZhao_graph.id);
			int.TryParse(array[num++], out lianZhao_graph.startNodeGroup);
			int.TryParse(array[num++], out lianZhao_graph.endNodeGroup);
			string[] array2 = StringPool.InternZero(array[num++]).Split('|');
			if (array2.Length == 2)
			{
				lianZhao_graph.startPos = new Vector3(float.Parse(array2[0]), float.Parse(array2[1]), 0f);
			}
			array2 = StringPool.InternZero(array[num++]).Split('|');
			if (array2.Length == 2)
			{
				lianZhao_graph.endPos = new Vector3(float.Parse(array2[0]), float.Parse(array2[1]), 0f);
			}
			int.TryParse(array[num++], out lianZhao_graph.group);
			mTemplateList[lianZhao_graph.id] = lianZhao_graph;
			if (!mSameGraphGroupDic.ContainsKey(lianZhao_graph.group))
			{
				mSameGraphGroupDic.Add(lianZhao_graph.group, new List<LianZhao_graph>());
			}
			if (!mSameGraphGroupDic[lianZhao_graph.group].Contains(lianZhao_graph))
			{
				mSameGraphGroupDic[lianZhao_graph.group].Add(lianZhao_graph);
			}
		}
	}

	public static string GetTableName()
	{
		return "lianzhao_graph";
	}

	public static void InitGraphNodes()
	{
		allNodeInfoDic.Clear();
		foreach (KeyValuePair<int, List<LianZhao_graph>> item in mSameGraphGroupDic)
		{
			int key = item.Key;
			List<LianZhao_graph> value = item.Value;
			if (value == null)
			{
				break;
			}
			for (int i = 0; i < value.Count; i++)
			{
				LianZhaoNodeInfo lianZhaoNodeInfo = new LianZhaoNodeInfo();
				lianZhaoNodeInfo.graphGroupId = key;
				lianZhaoNodeInfo.nodeGroupId = value[i].startNodeGroup;
				lianZhaoNodeInfo.pos = value[i].startPos;
				GetChildNode(key, lianZhaoNodeInfo.nodeGroupId, ref lianZhaoNodeInfo.childList, ref lianZhaoNodeInfo.parentList);
				if (!allNodeInfoDic.ContainsKey(key))
				{
					allNodeInfoDic.Add(key, new List<LianZhaoNodeInfo>());
				}
				if (!allNodeInfoDic[key].Contains(lianZhaoNodeInfo))
				{
					allNodeInfoDic[key].Add(lianZhaoNodeInfo);
				}
				lianZhaoNodeInfo = new LianZhaoNodeInfo();
				lianZhaoNodeInfo.graphGroupId = key;
				lianZhaoNodeInfo.nodeGroupId = value[i].endNodeGroup;
				lianZhaoNodeInfo.pos = value[i].endPos;
				if (lianZhaoNodeInfo.nodeGroupId != 0)
				{
					GetChildNode(key, lianZhaoNodeInfo.nodeGroupId, ref lianZhaoNodeInfo.childList, ref lianZhaoNodeInfo.parentList);
					if (!allNodeInfoDic.ContainsKey(key))
					{
						allNodeInfoDic.Add(key, new List<LianZhaoNodeInfo>());
					}
					if (!allNodeInfoDic[key].Contains(lianZhaoNodeInfo))
					{
						allNodeInfoDic[key].Add(lianZhaoNodeInfo);
					}
				}
			}
		}
	}

	private static void GetChildNode(int graphGroupId, int nodeGroupId, ref List<LianZhaoNodeInfo> childrenList, ref List<LianZhaoNodeInfo> parentList)
	{
		new List<LianZhaoNodeInfo>();
		List<LianZhao_graph> list = mSameGraphGroupDic[graphGroupId];
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].startNodeGroup == nodeGroupId && list[i].endNodeGroup != 0)
			{
				LianZhaoNodeInfo lianZhaoNodeInfo = new LianZhaoNodeInfo();
				lianZhaoNodeInfo.graphGroupId = graphGroupId;
				lianZhaoNodeInfo.nodeGroupId = list[i].endNodeGroup;
				lianZhaoNodeInfo.pos = list[i].endPos;
				childrenList.Add(lianZhaoNodeInfo);
			}
			else if (list[i].endNodeGroup == nodeGroupId && list[i].endNodeGroup != 0)
			{
				LianZhaoNodeInfo lianZhaoNodeInfo2 = new LianZhaoNodeInfo();
				lianZhaoNodeInfo2.graphGroupId = graphGroupId;
				lianZhaoNodeInfo2.nodeGroupId = list[i].startNodeGroup;
				lianZhaoNodeInfo2.pos = list[i].startPos;
				parentList.Add(lianZhaoNodeInfo2);
			}
		}
	}
}
