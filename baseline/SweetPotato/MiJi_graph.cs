using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class MiJi_graph : UIItemData
{
	public static Dictionary<long, MiJi_graph> mTemplateList = new Dictionary<long, MiJi_graph>();

	public static Dictionary<long, List<MiJiNodeInfo>> allNodeInfoDic = new Dictionary<long, List<MiJiNodeInfo>>();

	public static Dictionary<long, List<MiJi_graph>> mTemplateGroupList = new Dictionary<long, List<MiJi_graph>>();

	public long id;

	public long startNodeGroup;

	public long endNodeGroup;

	public Vector3 startPos;

	public Vector3 endPos;

	public long groupId;

	public static DataMgr.ConditionCheck IsModReserve = (long id) => id >= 500000000;

	public int ModId => DataMgr.GetModId(id);

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length != 0)
		{
			MiJi_graph miJi_graph = new MiJi_graph();
			int num = 0;
			long.TryParse(array[num++], out miJi_graph.id);
			long.TryParse(array[num++], out miJi_graph.startNodeGroup);
			long.TryParse(array[num++], out miJi_graph.endNodeGroup);
			string[] array2 = StringPool.InternZero(array[num++]).Split('|');
			if (array2.Length == 2)
			{
				miJi_graph.startPos = new Vector3(float.Parse(array2[0]), float.Parse(array2[1]), 0f);
			}
			array2 = StringPool.InternZero(array[num++]).Split('|');
			if (array2.Length == 2)
			{
				miJi_graph.endPos = new Vector3(float.Parse(array2[0]), float.Parse(array2[1]), 0f);
			}
			long.TryParse(array[num++], out miJi_graph.groupId);
			DataMgr.ConditionMakeInt64(modId, ref miJi_graph.id, IsModReserve);
			DataMgr.ConditionMakeInt64(modId, ref miJi_graph.groupId, SpellPrototype.IsModReserve);
			DataMgr.ConditionMakeInt64(modId, ref miJi_graph.startNodeGroup, SpellPrototype.IsModReserve);
			DataMgr.ConditionMakeInt64(modId, ref miJi_graph.endNodeGroup, SpellPrototype.IsModReserve);
			mTemplateList[miJi_graph.id] = miJi_graph;
			if (!mTemplateGroupList.ContainsKey(miJi_graph.groupId))
			{
				mTemplateGroupList.Add(miJi_graph.groupId, new List<MiJi_graph>());
			}
			if (!mTemplateGroupList[miJi_graph.groupId].Contains(miJi_graph))
			{
				mTemplateGroupList[miJi_graph.groupId].Add(miJi_graph);
			}
		}
	}

	public static void ClearModData()
	{
		List<long> list = new List<long>();
		foreach (KeyValuePair<long, MiJi_graph> mTemplate in mTemplateList)
		{
			if (mTemplate.Value.ModId != 0)
			{
				list.Add(mTemplate.Key);
			}
		}
		foreach (long item in list)
		{
			mTemplateList.Remove(item);
		}
		list.Clear();
		foreach (KeyValuePair<long, List<MiJi_graph>> mTemplateGroup in mTemplateGroupList)
		{
			if (DataMgr.GetModId(mTemplateGroup.Key) != 0)
			{
				list.Add(mTemplateGroup.Key);
			}
		}
		foreach (long item2 in list)
		{
			mTemplateGroupList.Remove(item2);
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static string GetTableName()
	{
		return "miji_graph";
	}

	public static void InitGraphNodes()
	{
		allNodeInfoDic.Clear();
		foreach (KeyValuePair<long, List<MiJi_graph>> mTemplateGroup in mTemplateGroupList)
		{
			long key = mTemplateGroup.Key;
			List<MiJi_graph> value = mTemplateGroup.Value;
			if (value == null)
			{
				break;
			}
			for (int i = 0; i < value.Count; i++)
			{
				MiJiNodeInfo miJiNodeInfo = new MiJiNodeInfo();
				miJiNodeInfo.graphGroupId = key;
				miJiNodeInfo.nodeGroupId = value[i].startNodeGroup;
				miJiNodeInfo.pos = value[i].startPos;
				GetChildNode(key, miJiNodeInfo.nodeGroupId, ref miJiNodeInfo.childList, ref miJiNodeInfo.parentList);
				if (!allNodeInfoDic.ContainsKey(key))
				{
					allNodeInfoDic.Add(key, new List<MiJiNodeInfo>());
				}
				if (!allNodeInfoDic[key].Contains(miJiNodeInfo))
				{
					allNodeInfoDic[key].Add(miJiNodeInfo);
				}
				miJiNodeInfo = new MiJiNodeInfo();
				miJiNodeInfo.graphGroupId = key;
				miJiNodeInfo.nodeGroupId = value[i].endNodeGroup;
				miJiNodeInfo.pos = value[i].endPos;
				if (miJiNodeInfo.nodeGroupId != 0L)
				{
					GetChildNode(key, miJiNodeInfo.nodeGroupId, ref miJiNodeInfo.childList, ref miJiNodeInfo.parentList);
					if (!allNodeInfoDic.ContainsKey(key))
					{
						allNodeInfoDic.Add(key, new List<MiJiNodeInfo>());
					}
					if (!allNodeInfoDic[key].Contains(miJiNodeInfo))
					{
						allNodeInfoDic[key].Add(miJiNodeInfo);
					}
				}
			}
		}
	}

	private static void GetChildNode(long graphGroupId, long nodeGroupId, ref List<MiJiNodeInfo> childrenList, ref List<MiJiNodeInfo> parentList)
	{
		new List<MiJiNodeInfo>();
		List<MiJi_graph> list = mTemplateGroupList[graphGroupId];
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].startNodeGroup == nodeGroupId && list[i].endNodeGroup != 0L)
			{
				MiJiNodeInfo miJiNodeInfo = new MiJiNodeInfo();
				miJiNodeInfo.graphGroupId = graphGroupId;
				miJiNodeInfo.nodeGroupId = list[i].endNodeGroup;
				miJiNodeInfo.pos = list[i].endPos;
				childrenList.Add(miJiNodeInfo);
			}
			else if (list[i].endNodeGroup == nodeGroupId && list[i].endNodeGroup != 0L)
			{
				MiJiNodeInfo miJiNodeInfo2 = new MiJiNodeInfo();
				miJiNodeInfo2.graphGroupId = graphGroupId;
				miJiNodeInfo2.nodeGroupId = list[i].startNodeGroup;
				miJiNodeInfo2.pos = list[i].startPos;
				parentList.Add(miJiNodeInfo2);
			}
		}
	}

	public static void OnLearnSpell(long guid, int spellId)
	{
		if (WorldManager.Instance.IsPlayer(guid) && SpellPrototype.GetSpellProtype(spellId) != null && allNodeInfoDic.ContainsKey(spellId) && allNodeInfoDic[spellId].Count > 0)
		{
			MiJiNodeInfo miJiNodeInfo = allNodeInfoDic[spellId][0];
			if (miJiNodeInfo != null)
			{
				long nodeId = WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.GetNodeId(miJiNodeInfo.nodeGroupId);
				WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.GetAttri(spellId);
				WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.GetWordEntry(nodeId, new List<Item>());
				WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.UpGradeNode(miJiNodeInfo.graphGroupId, miJiNodeInfo.nodeGroupId, bCheck: false, bForceUpdate: true);
				WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.UpGradeNodeAddEffect(spellId, nodeId);
			}
		}
	}

	public static List<MiJi_node> GetClassifyNodeList(long guid, long graphGroup)
	{
		List<MiJi_node> list = new List<MiJi_node>();
		if (allNodeInfoDic.ContainsKey(graphGroup))
		{
			List<long> list2 = new List<long>();
			foreach (MiJiNodeInfo item in allNodeInfoDic[graphGroup])
			{
				if (item != null && !list2.Contains(item.nodeGroupId))
				{
					list2.Add(item.nodeGroupId);
				}
			}
			foreach (long item2 in list2)
			{
				MiJi_node miJi_node = null;
				miJi_node = ((!WorldManager.Instance.IsPlayer(guid)) ? MiJi_node.GetInfoLevelOne(item2) : MiJi_node.GetInfoById(WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.GetNodeId(item2)));
				if (miJi_node != null)
				{
					list.Add(miJi_node);
				}
			}
		}
		return list;
	}
}
