using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class QingGong_graph : UIItemData
{
	public static Dictionary<int, QingGong_graph> mTemplateList = new Dictionary<int, QingGong_graph>();

	public static Dictionary<int, List<QingGongNodeInfo>> allNodeInfoDic = new Dictionary<int, List<QingGongNodeInfo>>();

	public static Dictionary<int, List<QingGong_graph>> mSameGraphGroupDic = new Dictionary<int, List<QingGong_graph>>();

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
			QingGong_graph qingGong_graph = new QingGong_graph();
			int num = 0;
			int.TryParse(array[num++], out qingGong_graph.id);
			int.TryParse(array[num++], out qingGong_graph.startNodeGroup);
			int.TryParse(array[num++], out qingGong_graph.endNodeGroup);
			string[] array2 = StringPool.InternZero(array[num++]).Split('|');
			if (array2.Length == 2)
			{
				qingGong_graph.startPos = new Vector3(float.Parse(array2[0]), float.Parse(array2[1]), 0f);
			}
			array2 = StringPool.InternZero(array[num++]).Split('|');
			if (array2.Length == 2)
			{
				qingGong_graph.endPos = new Vector3(float.Parse(array2[0]), float.Parse(array2[1]), 0f);
			}
			int.TryParse(array[num++], out qingGong_graph.group);
			mTemplateList[qingGong_graph.id] = qingGong_graph;
			if (!mSameGraphGroupDic.ContainsKey(qingGong_graph.group))
			{
				mSameGraphGroupDic.Add(qingGong_graph.group, new List<QingGong_graph>());
			}
			if (!mSameGraphGroupDic[qingGong_graph.group].Contains(qingGong_graph))
			{
				mSameGraphGroupDic[qingGong_graph.group].Add(qingGong_graph);
			}
		}
	}

	public static string GetTableName()
	{
		return "qinggong_graph";
	}

	public static void InitGraphNodes()
	{
		allNodeInfoDic.Clear();
		foreach (KeyValuePair<int, List<QingGong_graph>> item in mSameGraphGroupDic)
		{
			int key = item.Key;
			List<QingGong_graph> value = item.Value;
			if (value == null)
			{
				break;
			}
			for (int i = 0; i < value.Count; i++)
			{
				QingGongNodeInfo qingGongNodeInfo = new QingGongNodeInfo();
				qingGongNodeInfo.graphGroupId = key;
				qingGongNodeInfo.nodeGroupId = value[i].startNodeGroup;
				qingGongNodeInfo.pos = value[i].startPos;
				GetChildNode(key, qingGongNodeInfo.nodeGroupId, ref qingGongNodeInfo.childList, ref qingGongNodeInfo.parentList);
				if (!allNodeInfoDic.ContainsKey(key))
				{
					allNodeInfoDic.Add(key, new List<QingGongNodeInfo>());
				}
				if (!allNodeInfoDic[key].Contains(qingGongNodeInfo))
				{
					allNodeInfoDic[key].Add(qingGongNodeInfo);
				}
				qingGongNodeInfo = new QingGongNodeInfo();
				qingGongNodeInfo.graphGroupId = key;
				qingGongNodeInfo.nodeGroupId = value[i].endNodeGroup;
				qingGongNodeInfo.pos = value[i].endPos;
				if (qingGongNodeInfo.nodeGroupId != 0)
				{
					GetChildNode(key, qingGongNodeInfo.nodeGroupId, ref qingGongNodeInfo.childList, ref qingGongNodeInfo.parentList);
					if (!allNodeInfoDic.ContainsKey(key))
					{
						allNodeInfoDic.Add(key, new List<QingGongNodeInfo>());
					}
					if (!allNodeInfoDic[key].Contains(qingGongNodeInfo))
					{
						allNodeInfoDic[key].Add(qingGongNodeInfo);
					}
				}
			}
		}
	}

	private static void GetChildNode(int graphGroupId, int nodeGroupId, ref List<QingGongNodeInfo> childrenList, ref List<QingGongNodeInfo> parentList)
	{
		new List<QingGongNodeInfo>();
		List<QingGong_graph> list = mSameGraphGroupDic[graphGroupId];
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].startNodeGroup == nodeGroupId && list[i].endNodeGroup != 0)
			{
				QingGongNodeInfo qingGongNodeInfo = new QingGongNodeInfo();
				qingGongNodeInfo.graphGroupId = graphGroupId;
				qingGongNodeInfo.nodeGroupId = list[i].endNodeGroup;
				qingGongNodeInfo.pos = list[i].endPos;
				childrenList.Add(qingGongNodeInfo);
			}
			else if (list[i].endNodeGroup == nodeGroupId && list[i].endNodeGroup != 0)
			{
				QingGongNodeInfo qingGongNodeInfo2 = new QingGongNodeInfo();
				qingGongNodeInfo2.graphGroupId = graphGroupId;
				qingGongNodeInfo2.nodeGroupId = list[i].startNodeGroup;
				qingGongNodeInfo2.pos = list[i].startPos;
				parentList.Add(qingGongNodeInfo2);
			}
		}
	}
}
