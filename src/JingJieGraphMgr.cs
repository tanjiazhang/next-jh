using System.Collections.Generic;
using LitJson;
using SweetPotato;
using UnityEngine;

public class JingJieGraphMgr
{
	[MemoryInclude(false)]
	private NpcEntity m_UnitEntity;

	public List<int> m_DirActiveNode = new List<int>();

	private List<int> m_HideNode = new List<int>();

	private List<int> m_ActiveYongLingNodeIds = new List<int>();

	public Dictionary<int, int> m_DirNodeSuccessRate = new Dictionary<int, int>();

	private Dictionary<int, List<NodeAttriItemData>> m_DirAttri = new Dictionary<int, List<NodeAttriItemData>>();

	public Dictionary<int, List<WordEntryItem>> m_DirWordEntry = new Dictionary<int, List<WordEntryItem>>();

	private Dictionary<int, NodeBuffInfo> m_NodeBuff = new Dictionary<int, NodeBuffInfo>();

	public List<NodeAttriItemData> m_AttriList = new List<NodeAttriItemData>();

	public List<WordEntryItem> m_WordEntryList = new List<WordEntryItem>();

	public int curSelectedNodeGroup;

	private static List<NodeAttriItemData> upGrade_list = new List<NodeAttriItemData>();

	private static List<WordEntryItem> upGrade_wordEntryList = new List<WordEntryItem>();

	public JingJieGraphMgr(NpcEntity unitEntity)
	{
		m_UnitEntity = unitEntity;
	}

	public void ActiveByGangLevel(int jingjie = 0, bool mbInit = false)
	{
		if (jingjie == 0)
		{
			jingjie = m_UnitEntity.jingjieGangLevel;
		}
		JingJie_node infoByGangLevel = JingJie_node.GetInfoByGangLevel(jingjie);
		if (infoByGangLevel != null)
		{
			JingJie_graph.allNodeInfoList.TryGetValue(infoByGangLevel.group, out var value);
			if (value != null)
			{
				ActivateNode(value, bCheck: false, bForceUpdate: true, mbInit);
			}
		}
	}

	private void ActivateNode(JingJieNodeInfo curNodeInfo, bool bCheck = false, bool bForceUpdate = false, bool mbInit = false)
	{
		if (curNodeInfo.parentList.Count == 1)
		{
			JingJieNodeInfo curNodeInfo2 = JingJie_graph.allNodeInfoList[curNodeInfo.parentList[0].nodeGroupId];
			ActivateNode(curNodeInfo2, bCheck: false, bForceUpdate: true, mbInit);
		}
		UpGradeNode(curNodeInfo.nodeGroupId, bCheck: false, bForceUpdate: true, mbInit);
	}

	public int GetNeedXiuWei(int nodeId, bool mbCalConsumeReduce = true)
	{
		int result = 0;
		JingJie_node infoById = JingJie_node.GetInfoById(nodeId);
		if (infoById == null)
		{
			return result;
		}
		result = -infoById.needXiuWei;
		if (mbCalConsumeReduce)
		{
			WorldManager.Instance.m_PlayerEntity.m_UnitController.GetAttriConsumeReduceRand(69, ref result);
		}
		return -result;
	}

	public int GetNeedGanWu(int nodeId, bool mbCalConsumeReduce = true)
	{
		int result = 0;
		JingJie_node infoById = JingJie_node.GetInfoById(nodeId);
		if (infoById == null)
		{
			return result;
		}
		result = -infoById.needGanWu;
		if (mbCalConsumeReduce)
		{
			WorldManager.Instance.m_PlayerEntity.m_UnitController.GetAttriConsumeReduceRand(70, ref result);
		}
		return -result;
	}

	public int GetNodeSuccessRate(int nodeId)
	{
		JingJie_node infoById = JingJie_node.GetInfoById(nodeId);
		if (infoById == null)
		{
			return 0;
		}
		if (!m_DirNodeSuccessRate.ContainsKey(nodeId))
		{
			m_DirNodeSuccessRate.Add(nodeId, infoById.successRateMin);
		}
		return m_DirNodeSuccessRate[nodeId];
	}

	public List<WordEntryItem> CreateOrWashWordEntry(int nodeId)
	{
		List<WordEntryItem> list = new List<WordEntryItem>();
		JingJie_node infoById = JingJie_node.GetInfoById(nodeId);
		list = WordEntryLooter.Instance.LootEntryByGroup(m_UnitEntity, infoById.wordentrygroup, infoById.wordentrycount, WordEntryLooter.CreateHighWordEntryType.None, -1L);
		if (list.Count > 0)
		{
			if (m_UnitEntity == WorldManager.Instance.m_PlayerEntity)
			{
				if (PlayerController.Instance != null)
				{
					bool flag = false;
					foreach (SpellAura applyedAura in PlayerController.Instance.m_ApplyedAuras)
					{
						if (applyedAura.m_SpellEffect.effectSubType == 59)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						foreach (WordEntryItem item in list)
						{
							item.wvalue *= 2;
						}
					}
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("主角为空！境界突破异常！");
				}
			}
			m_DirWordEntry.TryAdd(nodeId, list);
		}
		return list;
	}

	public List<WordEntryItem> GetWordEntry(int nodeId)
	{
		if (m_DirWordEntry.ContainsKey(nodeId))
		{
			return m_DirWordEntry[nodeId];
		}
		if (IsNodeActive(nodeId))
		{
			return CreateOrWashWordEntry(nodeId);
		}
		return new List<WordEntryItem>();
	}

	public List<NodeAttriItemData> GetAttri(int nodeId, bool mbNeedCreateNew = true)
	{
		List<NodeAttriItemData> list = new List<NodeAttriItemData>();
		if (JingJie_node.GetInfoById(nodeId) == null)
		{
			return list;
		}
		if (m_DirAttri.ContainsKey(nodeId))
		{
			list = m_DirAttri[nodeId];
			if (list.Count == 0)
			{
				List<NodeAttriItemData> attriNew = GetAttriNew(nodeId);
				list.AddRange(attriNew);
			}
		}
		else if (mbNeedCreateNew)
		{
			list = GetAttriNew(nodeId);
			if (list.Count > 0)
			{
				m_DirAttri.TryAdd(nodeId, list);
			}
		}
		return list;
	}

	private List<NodeAttriItemData> GetAttriNew(int nodeId)
	{
		List<NodeAttriItemData> list = new List<NodeAttriItemData>();
		bool mbRandomMaxVaule;
		bool num = (mbRandomMaxVaule = !WorldManager.Instance.IsPlayer(m_UnitEntity.guid));
		float num2 = 1f;
		if (num)
		{
			NpcAttriDynamic info = NpcAttriDynamic.GetInfo(m_UnitEntity);
			if (info != null)
			{
				num2 = (float)info.dynamicInt / 10000f;
			}
		}
		Dictionary<AttriType, int> attriDicByGroupId = JingJie_node.GetAttriDicByGroupId(nodeId, mbRandomMaxVaule, WorldManager.Instance.IsPlayer(m_UnitEntity.guid));
		if (attriDicByGroupId != null)
		{
			foreach (KeyValuePair<AttriType, int> item in attriDicByGroupId)
			{
				NodeAttriItemData nodeAttriItemData = new NodeAttriItemData();
				nodeAttriItemData.attriType = item.Key;
				AttriType key = item.Key;
				if ((uint)key <= 1u)
				{
					nodeAttriItemData.value = (int)(num2 * (float)item.Value);
				}
				else
				{
					nodeAttriItemData.value = item.Value;
				}
				list.Add(nodeAttriItemData);
			}
		}
		return list;
	}

	public void RefreshNodeActiveByJingJieLevel()
	{
		m_UnitEntity.jingjieGangLevel = (sbyte)m_DirActiveNode.Count;
	}

	public bool IsNodeActive(int nodeId)
	{
		return m_DirActiveNode.Contains(nodeId);
	}

	public int GetNodeActiveCount()
	{
		return m_DirActiveNode.Count;
	}

	public bool IsNodeCanShow(int nodeId)
	{
		if (JingJie_node.GetInfoById(nodeId) != null)
		{
			if (!IsNodeActive(nodeId))
			{
				AddToHideNodeList(nodeId);
			}
			return false;
		}
		RemoveFormHideNodeList(nodeId);
		return true;
	}

	private void AddToHideNodeList(int nodeId)
	{
		if (!m_HideNode.Contains(nodeId))
		{
			m_HideNode.Add(nodeId);
		}
	}

	private void RemoveFormHideNodeList(int nodeId)
	{
		if (m_HideNode.Contains(nodeId))
		{
			m_HideNode.Remove(nodeId);
		}
	}

	private bool IsAllParentNodeActived(int nodeGroup)
	{
		foreach (KeyValuePair<int, JingJie_graph> mTemplate in JingJie_graph.mTemplateList)
		{
			if (mTemplate.Value.endNodeGroup == nodeGroup)
			{
				int nodeId = GetNodeId(mTemplate.Value.startNodeGroup);
				if (!m_DirActiveNode.Contains(nodeId))
				{
					return false;
				}
			}
		}
		return true;
	}

	public void DeActivateNode(int level)
	{
		JingJie_node infoByGangLevel = JingJie_node.GetInfoByGangLevel(level);
		if (infoByGangLevel != null)
		{
			int id = infoByGangLevel.id;
			if (m_DirActiveNode.Contains(id))
			{
				m_DirActiveNode.Remove(id);
			}
			if (m_ActiveYongLingNodeIds.Contains(id))
			{
				m_ActiveYongLingNodeIds.Remove(id);
			}
			if (m_DirWordEntry.ContainsKey(id))
			{
				m_DirWordEntry.Remove(id);
			}
			m_UnitEntity.m_AttriManager.SetDirty(16);
			MPEventArgs args = new MPEventArgs(MPETypes.UPDATE_JINGJIE_VIEW);
			MPEventManager.Instance.AddNewEvent(args);
		}
	}

	public bool UpGradeNode(int nodeGroup, bool bCheck = false, bool bForceUpdate = false, bool mbInit = false)
	{
		upGrade_list = new List<NodeAttriItemData>();
		upGrade_wordEntryList = new List<WordEntryItem>();
		if (!bForceUpdate && !IsAllParentNodeActived(nodeGroup))
		{
			return false;
		}
		int num = -1;
		int num2 = -1;
		int nodeId = GetNodeId(nodeGroup);
		bool flag = false;
		if (m_DirActiveNode.Contains(nodeId))
		{
			if (!bForceUpdate && !m_ActiveYongLingNodeIds.Contains(nodeId))
			{
				flag = true;
				num = -1;
				JingJie_node infoLevelOne = JingJie_node.GetInfoLevelOne(nodeGroup);
				if (infoLevelOne != null)
				{
					num2 = infoLevelOne.id;
				}
			}
			else
			{
				num = nodeId;
				JingJie_node infoById = JingJie_node.GetInfoById(num);
				if (infoById != null)
				{
					num2 = infoById.nextid;
				}
			}
		}
		else
		{
			num = -1;
			JingJie_node infoLevelOne2 = JingJie_node.GetInfoLevelOne(nodeGroup);
			if (infoLevelOne2 != null)
			{
				num2 = infoLevelOne2.id;
			}
		}
		JingJie_node.GetInfoById(num, mbshowlog: false);
		JingJie_node infoById2 = JingJie_node.GetInfoById(num2, mbshowlog: false);
		if (infoById2 == null)
		{
			return false;
		}
		if (!bForceUpdate && !flag)
		{
			ItemStorage itemStorage = PlayerController.Instance.m_PlayerEntity.m_itemStorage;
			if (GetNeedXiuWei(infoById2.id) > WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.XiuWei))
			{
				return false;
			}
			if (GetNeedGanWu(infoById2.id) > WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.GanWu))
			{
				return false;
			}
			foreach (KeyValuePair<int, int> item in infoById2.needItemDic)
			{
				if (itemStorage.GetItemCount(item.Key) < item.Value)
				{
					return false;
				}
			}
			if (infoById2.condJingmai > m_UnitEntity.m_JingMaiGraphMgr.m_totalActiveJingMaiList.Count)
			{
				return false;
			}
			if (infoById2.condWuZang > ((m_UnitEntity.m_JingMaiGraphMgr.m_DirActiveNodeWuZang != null) ? m_UnitEntity.m_JingMaiGraphMgr.m_DirActiveNodeWuZang.Count : 0))
			{
				return false;
			}
			string[] array = infoById2.condNeedAttri.Split('|');
			if (array.Length == 2)
			{
				AttriType attritype = (AttriType)int.Parse(array[0]);
				if (int.Parse(array[1]) > m_UnitEntity.m_AttriManager.GetAttriResult(attritype))
				{
					return false;
				}
			}
			if (infoById2.condMiji > 0 && !m_UnitEntity.m_MiJiMgr.HaveMiJi(infoById2.condMiji))
			{
				return false;
			}
		}
		if (bCheck)
		{
			return true;
		}
		DebugManager.ExDebugLog("willActiveNodeId " + num2);
		bool flag2 = false;
		if (!bForceUpdate)
		{
			flag2 = IsYongLingCanActive(infoById2);
			ItemStorage itemStorage2 = PlayerController.Instance.m_PlayerEntity.m_itemStorage;
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.GanWu, -GetNeedGanWu(num2, mbCalConsumeReduce: false), mbShowMsg: false);
			foreach (KeyValuePair<int, int> item2 in infoById2.needItemDic)
			{
				itemStorage2.RemoveItem(item2.Key, item2.Value);
			}
			if (flag2)
			{
				foreach (KeyValuePair<int, int> item3 in infoById2.needYLItemDic)
				{
					itemStorage2.RemoveItem(item3.Key, item3.Value);
				}
			}
		}
		if (bForceUpdate || Random.Range(0, 10000) <= GetNodeSuccessRate(num2))
		{
			if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
			{
				upGrade_list = GetAttri(num2);
			}
			else
			{
				upGrade_list = GetAttriNew(nodeId);
				foreach (NodeAttriItemData item4 in upGrade_list)
				{
					int num3 = -1;
					for (int i = 0; i < m_AttriList.Count; i++)
					{
						if (m_AttriList[i].attriType == item4.attriType)
						{
							num3 = i;
							break;
						}
					}
					if (num3 != -1)
					{
						m_AttriList[num3].value += item4.value;
					}
					else
					{
						m_AttriList.Add(item4);
					}
				}
				JingJie_node infoById3 = JingJie_node.GetInfoById(nodeId);
				upGrade_wordEntryList = WordEntryLooter.Instance.LootEntryByGroup(m_UnitEntity, infoById3.wordentrygroup, infoById3.wordentrycount, WordEntryLooter.CreateHighWordEntryType.None, -1L);
				foreach (WordEntryItem upGrade_wordEntry in upGrade_wordEntryList)
				{
					int num4 = -1;
					for (int j = 0; j < m_WordEntryList.Count; j++)
					{
						if (m_WordEntryList[j].id == upGrade_wordEntry.id)
						{
							num4 = j;
							break;
						}
					}
					if (num4 != -1)
					{
						m_WordEntryList[num4].wvalue += upGrade_wordEntry.wvalue;
					}
					else
					{
						m_WordEntryList.Add(upGrade_wordEntry);
					}
				}
			}
			if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid) || (LearnViewNew.Instance != null && LearnViewNew.Instance.npcEntity != null && m_UnitEntity.guid == LearnViewNew.Instance.npcEntity.guid))
			{
				if (bForceUpdate)
				{
					flag2 = true;
				}
				YongLingActive(infoById2, flag2);
				if (!flag)
				{
					m_UnitEntity.jingjieGangLevel = (sbyte)infoById2.ganglevel;
				}
			}
			if (!m_DirActiveNode.Contains(num2))
			{
				m_DirActiveNode.Add(num2);
				if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
				{
					Debug.LogError($"jingjieup entityid={m_UnitEntity.guid},nodeid={num2}");
				}
			}
			if (!mbInit)
			{
				m_UnitEntity.m_AttriManager.RefreshHpMpQingGongAttri(mbInit: false);
			}
			if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
			{
				MPEventArgs args = new MPEventArgs(MPETypes.UPDATE_JINGJIE_VIEW);
				MPEventManager.Instance.AddNewEvent(args);
			}
			return true;
		}
		if (!mbInit)
		{
			m_UnitEntity.m_AttriManager.SetDirty(16);
		}
		return false;
	}

	public bool CanNodeActiveExcludeXiuWei(int nodeGroup)
	{
		if (!IsAllParentNodeActived(nodeGroup))
		{
			return false;
		}
		GetNodeId(nodeGroup);
		JingJie_node infoLevelOne = JingJie_node.GetInfoLevelOne(nodeGroup);
		if (infoLevelOne == null)
		{
			return false;
		}
		ItemStorage itemStorage = PlayerController.Instance.m_PlayerEntity.m_itemStorage;
		if (GetNeedGanWu(infoLevelOne.id) > WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.GanWu))
		{
			return false;
		}
		foreach (KeyValuePair<int, int> item in infoLevelOne.needItemDic)
		{
			if (itemStorage.GetItemCount(item.Key) < item.Value)
			{
				return false;
			}
		}
		if (infoLevelOne.condJingmai > m_UnitEntity.m_JingMaiGraphMgr.m_totalActiveJingMaiList.Count)
		{
			return false;
		}
		if (infoLevelOne.condWuZang > ((m_UnitEntity.m_JingMaiGraphMgr.m_DirActiveNodeWuZang != null) ? m_UnitEntity.m_JingMaiGraphMgr.m_DirActiveNodeWuZang.Count : 0))
		{
			return false;
		}
		string[] array = infoLevelOne.condNeedAttri.Split('|');
		if (array.Length == 2)
		{
			AttriType attritype = (AttriType)int.Parse(array[0]);
			if (int.Parse(array[1]) > m_UnitEntity.m_AttriManager.GetAttriResult(attritype))
			{
				return false;
			}
		}
		if (infoLevelOne.condMiji > 0 && !m_UnitEntity.m_MiJiMgr.HaveMiJi(infoLevelOne.condMiji))
		{
			return false;
		}
		return true;
	}

	public bool CanNodeActive(int nodeGroup)
	{
		if (!IsAllParentNodeActived(nodeGroup))
		{
			return false;
		}
		GetNodeId(nodeGroup);
		JingJie_node infoLevelOne = JingJie_node.GetInfoLevelOne(nodeGroup);
		if (infoLevelOne == null)
		{
			return false;
		}
		if (GetNeedXiuWei(infoLevelOne.id) > WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.XiuWei))
		{
			return false;
		}
		return CanNodeActiveExcludeXiuWei(nodeGroup);
	}

	public bool UpgradeNode(int nodeGroup)
	{
		JingJie_node infoLevelOne = JingJie_node.GetInfoLevelOne(nodeGroup);
		if (infoLevelOne == null)
		{
			return false;
		}
		if (m_DirActiveNode.Contains(infoLevelOne.id))
		{
			return true;
		}
		upGrade_list = new List<NodeAttriItemData>();
		upGrade_wordEntryList = new List<WordEntryItem>();
		ItemStorage itemStorage = PlayerController.Instance.m_PlayerEntity.m_itemStorage;
		int change = -GetNeedXiuWei(infoLevelOne.id, mbCalConsumeReduce: false);
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.XiuWei, change, mbShowMsg: false);
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.GanWu, -GetNeedGanWu(infoLevelOne.id, mbCalConsumeReduce: false), mbShowMsg: false);
		foreach (KeyValuePair<int, int> item in infoLevelOne.needItemDic)
		{
			itemStorage.RemoveItem(item.Key, item.Value);
		}
		if (Random.Range(0, 10000) <= GetNodeSuccessRate(infoLevelOne.id))
		{
			if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
			{
				upGrade_list = GetAttri(infoLevelOne.id);
			}
			else
			{
				upGrade_list = GetAttriNew(infoLevelOne.id);
				foreach (NodeAttriItemData item2 in upGrade_list)
				{
					int num = -1;
					for (int i = 0; i < m_AttriList.Count; i++)
					{
						if (m_AttriList[i].attriType == item2.attriType)
						{
							num = i;
							break;
						}
					}
					if (num != -1)
					{
						m_AttriList[num].value += item2.value;
					}
					else
					{
						m_AttriList.Add(item2);
					}
				}
				upGrade_wordEntryList = WordEntryLooter.Instance.LootEntryByGroup(m_UnitEntity, infoLevelOne.wordentrygroup, infoLevelOne.wordentrycount, WordEntryLooter.CreateHighWordEntryType.None, -1L);
				foreach (WordEntryItem upGrade_wordEntry in upGrade_wordEntryList)
				{
					int num2 = -1;
					for (int j = 0; j < m_WordEntryList.Count; j++)
					{
						if (m_WordEntryList[j].id == upGrade_wordEntry.id)
						{
							num2 = j;
							break;
						}
					}
					if (num2 != -1)
					{
						m_WordEntryList[num2].wvalue += upGrade_wordEntry.wvalue;
					}
					else
					{
						m_WordEntryList.Add(upGrade_wordEntry);
					}
				}
			}
			if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid) || (LearnViewNew.Instance != null && LearnViewNew.Instance.npcEntity != null && m_UnitEntity.guid == LearnViewNew.Instance.npcEntity.guid))
			{
				m_UnitEntity.jingjieGangLevel = (sbyte)infoLevelOne.ganglevel;
			}
			if (!m_DirActiveNode.Contains(infoLevelOne.id))
			{
				m_DirActiveNode.Add(infoLevelOne.id);
				if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
				{
					Debug.LogError($"jingjieup entityid={m_UnitEntity.guid},nodeid={infoLevelOne.id}");
				}
			}
			m_UnitEntity.m_AttriManager.RefreshHpMpQingGongAttri(mbInit: false);
			if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
			{
				MPEventArgs args = new MPEventArgs(MPETypes.UPDATE_JINGJIE_VIEW);
				MPEventManager.Instance.AddNewEvent(args);
			}
			return true;
		}
		m_UnitEntity.m_AttriManager.SetDirty(16);
		return false;
	}

	public void YongLingActive(JingJie_node willActiveNode, bool yonglingCanActive)
	{
		if (!yonglingCanActive || IsNodeYongLingActive(willActiveNode.id))
		{
			return;
		}
		if (!m_UnitEntity.isPlayerTemplate)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("永灵道具foreach后");
			}
			int[] strYongling = willActiveNode.strYongling;
			if (strYongling != null)
			{
				int[] array = strYongling;
				foreach (int num in array)
				{
					WorldManager.Instance.m_PlayerEntity.m_SpellManager.LearnSpell(num);
				}
			}
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("永灵Spellforeach后");
			}
		}
		if (willActiveNode.wordentrygroup > 0)
		{
			GetWordEntry(willActiveNode.id);
		}
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("GetWordEntry");
		}
		m_ActiveYongLingNodeIds.Add(willActiveNode.id);
		m_UnitEntity.m_AttriManager.RefreshHpMpQingGongAttri(mbInit: false);
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("RefreshHpMpQingGongAttri");
		}
		if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("IsPlayer");
			}
			MPEventArgs args = new MPEventArgs(MPETypes.UPDATE_JINGJIE_VIEW);
			MPEventManager.Instance.AddNewEvent(args);
		}
	}

	public bool IsYongLingCanActive(JingJie_node willActiveNode)
	{
		ItemStorage itemStorage = PlayerController.Instance.m_PlayerEntity.m_itemStorage;
		foreach (KeyValuePair<int, int> item in willActiveNode.needYLItemDic)
		{
			if (itemStorage != null && itemStorage.GetItemCount(item.Key) < item.Value)
			{
				return false;
			}
		}
		if (willActiveNode.cond1Jingmai > 0 && willActiveNode.cond1Jingmai > m_UnitEntity.m_JingMaiGraphMgr.m_totalActiveJingMaiList.Count)
		{
			return false;
		}
		if (willActiveNode.cond1WuZang > 0 && willActiveNode.cond1WuZang > m_UnitEntity.m_JingMaiGraphMgr.m_totalActiveWuZangList.Count)
		{
			return false;
		}
		if (Tools.IsStrAvailable(willActiveNode.cond1NeedAttri))
		{
			string[] array = willActiveNode.cond1NeedAttri.Split("&");
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('|');
				if (array2.Length == 2)
				{
					AttriType attritype = (AttriType)int.Parse(array2[0]);
					if (int.Parse(array2[1]) > m_UnitEntity.m_AttriManager.GetAttriResult(attritype))
					{
						return false;
					}
				}
			}
		}
		if (willActiveNode.cond1Miji > 0 && !m_UnitEntity.m_MiJiMgr.HaveMiJi(willActiveNode.cond1Miji))
		{
			return false;
		}
		return true;
	}

	public bool IsNodeYongLingActive(int nodeId)
	{
		return m_ActiveYongLingNodeIds.Contains(nodeId);
	}

	public int GetNodeId(int nodeGroup)
	{
		return JingJie_node.GetInfoLevelOne(nodeGroup)?.id ?? (-1);
	}

	public bool TryGetNodeBuff(int nodeId, out NodeBuffInfo nodeBuffInfo)
	{
		bool result = true;
		if (m_NodeBuff.TryGetValue(nodeId, out nodeBuffInfo))
		{
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(nodeBuffInfo.spellPrototypeId);
			SpellEffect infoById = SpellEffect.GetInfoById(nodeBuffInfo.spellEffectId);
			if (spellProtype == null || infoById == null)
			{
				result = false;
				m_NodeBuff.Remove(nodeId);
				nodeBuffInfo = null;
			}
		}
		else
		{
			result = false;
		}
		return result;
	}

	public Dictionary<int, NodeBuffInfo> GetAllNodeBuff()
	{
		return m_NodeBuff;
	}

	public void SetNodeBuff(int nodeId, long spellPrototypeId, int spellEffectId)
	{
		m_NodeBuff[nodeId] = new NodeBuffInfo(spellPrototypeId, spellEffectId);
	}

	public void Save(JsonWriterWrap data)
	{
		if (m_DirActiveNode != null && m_DirActiveNode.Count != 0)
		{
			data.WritePropertyJson("j0", m_DirActiveNode);
		}
		if (!WorldManager.Instance.IsPlayer(m_UnitEntity.guid) && !m_UnitEntity.isTeamFlag)
		{
			if (m_AttriList != null && m_AttriList.Count != 0)
			{
				data.WritePropertyJson("j1", m_AttriList);
			}
			if (m_WordEntryList != null && m_WordEntryList.Count != 0)
			{
				data.WritePropertyJson("j2", m_WordEntryList);
			}
		}
		else
		{
			if (!WorldManager.Instance.IsPlayer(m_UnitEntity.guid) && m_UnitEntity.isTeamFlag)
			{
				if (m_AttriList != null && m_AttriList.Count != 0)
				{
					data.WritePropertyJson("j1", m_AttriList);
				}
				if (m_WordEntryList != null && m_WordEntryList.Count != 0)
				{
					data.WritePropertyJson("j2", m_WordEntryList);
				}
			}
			if (m_DirAttri != null && m_DirAttri.Count != 0)
			{
				data.WritePropertyJson("j3", m_DirAttri);
			}
			if (m_DirWordEntry != null && m_DirWordEntry.Count != 0)
			{
				data.WritePropertyJson("j4", m_DirWordEntry);
			}
			if (m_DirNodeSuccessRate != null && m_DirNodeSuccessRate.Count != 0)
			{
				data.WritePropertyJson("j5", m_DirNodeSuccessRate);
			}
			if (m_ActiveYongLingNodeIds != null && m_ActiveYongLingNodeIds.Count != 0)
			{
				data.WritePropertyJson("j6", m_ActiveYongLingNodeIds);
			}
		}
		if (m_NodeBuff.Count > 0)
		{
			data.WritePropertyJson("jingJieNodeBuff", m_NodeBuff);
		}
	}

	public void Load(JsonData data)
	{
		if (data.Keys.Contains("j0"))
		{
			m_DirActiveNode = JsonMapper.ToObject<List<int>>(data["j0"].ToString());
		}
		if (!WorldManager.Instance.IsPlayer(m_UnitEntity.guid) && !m_UnitEntity.isTeamFlag)
		{
			if (data.Keys.Contains("j1"))
			{
				m_AttriList = JsonMapper.ToObject<List<NodeAttriItemData>>(data["j1"].ToString());
			}
			if (data.Keys.Contains("j2"))
			{
				m_WordEntryList = JsonMapper.ToObject<List<WordEntryItem>>(data["j2"].ToString());
			}
		}
		else
		{
			if (!WorldManager.Instance.IsPlayer(m_UnitEntity.guid) && m_UnitEntity.isTeamFlag)
			{
				if (data.Keys.Contains("j1"))
				{
					m_AttriList = JsonMapper.ToObject<List<NodeAttriItemData>>(data["j1"].ToString());
				}
				if (data.Keys.Contains("j2"))
				{
					m_WordEntryList = JsonMapper.ToObject<List<WordEntryItem>>(data["j2"].ToString());
				}
			}
			if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid) && m_UnitEntity.jingjieGangLevel == 0)
			{
				m_UnitEntity.jingjieGangLevel = (sbyte)m_DirActiveNode.Count;
			}
			if (data.Keys.Contains("j3"))
			{
				m_DirAttri = JsonMapper.ToObject<Dictionary<int, List<NodeAttriItemData>>>(data["j3"].ToString());
			}
			if (data.Keys.Contains("j4"))
			{
				m_DirWordEntry = JsonMapper.ToObject<Dictionary<int, List<WordEntryItem>>>(data["j4"].ToString());
			}
			if (data.Keys.Contains("j5"))
			{
				m_DirNodeSuccessRate = JsonMapper.ToObject<Dictionary<int, int>>(data["j5"].ToString());
			}
			if (data.ContainsKey("j6"))
			{
				m_ActiveYongLingNodeIds = JsonMapper.ToObject<List<int>>(data["j6"].ToString());
			}
		}
		if (data.Keys.Contains("jingJieNodeBuff"))
		{
			m_NodeBuff = JsonMapper.ToObject<Dictionary<int, NodeBuffInfo>>(data["jingJieNodeBuff"].ToString());
		}
	}
}
