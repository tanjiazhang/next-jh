using System.Collections.Generic;
using LitJson;
using SweetPotato;
using UnityEngine;

public class MiJiGraphMgr
{
	private MiJiMgr _miJiMgr;

	public Dictionary<long, long> m_DirActiveNode = new Dictionary<long, long>();

	private List<long> m_HideNode = new List<long>();

	public Dictionary<long, List<NodeAttriItemData>> m_DirAttri = new Dictionary<long, List<NodeAttriItemData>>();

	public Dictionary<long, List<WordEntryItem>> m_DirWordEntry = new Dictionary<long, List<WordEntryItem>>();

	public Dictionary<long, Dictionary<int, List<int>>> m_DirSpellEffect = new Dictionary<long, Dictionary<int, List<int>>>();

	public List<StealMiJiPage> stealMiJiPages = new List<StealMiJiPage>();

	public List<long> forceShowNodeIdList = new List<long>();

	public NpcEntity m_Entity;

	public MiJiGraphMgr(MiJiMgr mijiMgr, NpcEntity unitEntity)
	{
		_miJiMgr = mijiMgr;
		m_Entity = unitEntity;
	}

	public void Save(JsonWriterWrap data)
	{
		if (m_DirActiveNode != null && m_DirActiveNode.Count != 0)
		{
			data.WritePropertyJson("b0", m_DirActiveNode);
		}
		if (m_DirWordEntry != null && m_DirWordEntry.Count != 0)
		{
			data.WritePropertyJson("b1", m_DirWordEntry);
		}
		if (WorldManager.Instance.IsPlayer(_miJiMgr.m_UnitEntity.guid))
		{
			data.WritePropertyJson("b2new", m_DirSpellEffect);
			data.WritePropertyJson("b3", stealMiJiPages);
			data.WriteProperty("b4", MiJiPage.virtualMiJiPageId);
			data.WriteProperty("b5", MiJiPage.virtualSpellPassivePage);
			data.WriteProperty("b6", MiJiPage.virtualXinfaStealPage);
			if (m_DirAttri != null && m_DirAttri.Count != 0)
			{
				data.WritePropertyJson("b8", m_DirAttri);
			}
		}
		if (forceShowNodeIdList != null && forceShowNodeIdList.Count > 0)
		{
			data.WritePropertyJson("b7", forceShowNodeIdList);
		}
	}

	public void Load(JsonData data)
	{
		if (data.Keys.Contains("b0"))
		{
			m_DirActiveNode = JsonMapper.ToObject<Dictionary<long, long>>(data["b0"].ToString());
		}
		if (data.Keys.Contains("b1"))
		{
			m_DirWordEntry = JsonMapper.ToObject<Dictionary<long, List<WordEntryItem>>>(data["b1"].ToString());
		}
		if (WorldManager.Instance.IsPlayer(_miJiMgr.m_UnitEntity.guid))
		{
			if (data.Keys.Contains("b2new"))
			{
				m_DirSpellEffect = JsonMapper.ToObject<Dictionary<long, Dictionary<int, List<int>>>>(data["b2new"].ToString());
			}
			if (data.Keys.Contains("b3"))
			{
				stealMiJiPages = JsonMapper.ToObject<List<StealMiJiPage>>(data["b3"].ToString());
			}
			data.Keys.Contains("b4");
			if (data.Keys.Contains("b5"))
			{
				MiJiPage.virtualSpellPassivePage = (ushort)(int)data["b5"];
			}
			if (data.Keys.Contains("b6"))
			{
				MiJiPage.virtualXinfaStealPage = (ushort)(int)data["b6"];
			}
			if (data.Keys.Contains("b8"))
			{
				m_DirAttri = JsonMapper.ToObject<Dictionary<long, List<NodeAttriItemData>>>(data["b8"].ToString());
			}
		}
		if (data.Keys.Contains("b7"))
		{
			forceShowNodeIdList = JsonMapper.ToObject<List<long>>(data["b7"].ToString());
		}
	}

	public void InitLoad()
	{
		foreach (StealMiJiPage stealMiJiPage in stealMiJiPages)
		{
			MiJiPage.AddStealMiJiPage(stealMiJiPage);
		}
	}

	public void RemoveStealMiJi(long mijiPageId)
	{
		for (int i = 0; i < stealMiJiPages.Count; i++)
		{
			if (stealMiJiPages[i].mijiPageId == mijiPageId)
			{
				stealMiJiPages.RemoveAt(i);
				break;
			}
		}
	}

	public List<NodeAttriItemData> GetAttri(long xinfaId, bool mbNeedCreateNew = false)
	{
		List<NodeAttriItemData> result = new List<NodeAttriItemData>();
		if (SpellPrototype.GetSpellProtype(xinfaId) == null)
		{
			return result;
		}
		if (m_DirAttri.ContainsKey(xinfaId))
		{
			if (mbNeedCreateNew)
			{
				result = GetAttriNew(xinfaId);
				if (result.Count > 0)
				{
					m_DirAttri[xinfaId] = result;
				}
			}
			else
			{
				result = m_DirAttri[xinfaId];
			}
			return result;
		}
		result = GetAttriNew(xinfaId);
		if (result.Count > 0)
		{
			m_DirAttri[xinfaId] = result;
		}
		return result;
	}

	private List<NodeAttriItemData> GetAttriNew(long xinfaId)
	{
		List<NodeAttriItemData> list = new List<NodeAttriItemData>();
		foreach (KeyValuePair<AttriType, int> item in GetAttriDicByGroupId(xinfaId))
		{
			NodeAttriItemData nodeAttriItemData = new NodeAttriItemData();
			nodeAttriItemData.attriType = item.Key;
			nodeAttriItemData.value = item.Value;
			list.Add(nodeAttriItemData);
		}
		return list;
	}

	private Dictionary<AttriType, int> GetAttriDicByGroupId(long xinfaId)
	{
		Dictionary<AttriType, int> result = new Dictionary<AttriType, int>();
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(xinfaId);
		if (spellProtype == null)
		{
			return result;
		}
		if (!Tools.IsStrAvailable(spellProtype.xinfaFormulaAttri))
		{
			return result;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		string[] array = spellProtype.xinfaFormulaAttri.Split('&');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('|');
			if (array2.Length == 2)
			{
				dictionary.Add(int.Parse(array2[0]), int.Parse(array2[1]));
			}
		}
		int num = 0;
		if (MiJi_graph.allNodeInfoDic.ContainsKey(xinfaId))
		{
			foreach (MiJiNodeInfo item in MiJi_graph.allNodeInfoDic[xinfaId])
			{
				long nodeId = m_Entity.m_MiJiMgr.m_graphMgr.GetNodeId(item.nodeGroupId);
				if (m_Entity.m_MiJiMgr.m_graphMgr.IsNodeActive(nodeId))
				{
					num++;
				}
			}
		}
		if (num == 0)
		{
			num = 1;
		}
		if (!dictionary.ContainsKey(num))
		{
			return result;
		}
		return FormulaBaseAttri.GetAttriDicByGroupId(dictionary[num]);
	}

	public List<WordEntryItem> GetWordEntry(long nodeId, List<Item> m_SrcItem, bool mbXiLian = false, bool mbIncludeEmpty = false)
	{
		bool flag = false;
		foreach (Item item in m_SrcItem)
		{
			if (item != null)
			{
				flag = true;
			}
		}
		List<WordEntryItem> list = new List<WordEntryItem>();
		if (!mbXiLian && m_DirWordEntry.ContainsKey(nodeId) && !flag)
		{
			list.AddRange(m_DirWordEntry[nodeId]);
		}
		else
		{
			list.AddRange(CreateOrWashWordEntry(nodeId, m_SrcItem, flag));
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].id == 0L && list[i].wvalue == 0 && !list[i].needhidevalue_NOS)
			{
				if (mbIncludeEmpty)
				{
					list[i] = null;
					continue;
				}
				list.RemoveAt(i);
				i--;
			}
		}
		return list;
	}

	private List<WordEntryItem> CreateOrWashWordEntry(long nodeId, List<Item> m_SrcItem, bool hasItem)
	{
		List<WordEntryItem> list = new List<WordEntryItem>();
		MiJi_node infoById = MiJi_node.GetInfoById(nodeId);
		if (infoById != null)
		{
			if (!hasItem)
			{
				if (m_DirWordEntry.ContainsKey(nodeId))
				{
					list = m_DirWordEntry[nodeId];
				}
				else
				{
					list.Add(new WordEntryItem());
				}
				long[] wordentryGroups = infoById.wordentryGroups;
				if (wordentryGroups != null && wordentryGroups.Length != 0)
				{
					long num = infoById.wordentryGroups[0];
					if (num != 0L)
					{
						List<WordEntryItem> list2 = WordEntryLooter.Instance.LootEntryByGroup(_miJiMgr.m_UnitEntity, num, 1, WordEntryLooter.CreateHighWordEntryType.MiJi, -1L);
						if (list2.Count == 0)
						{
							list[0] = new WordEntryItem();
						}
						else
						{
							list[0] = list2[0];
						}
					}
				}
			}
			else
			{
				List<long> list3 = new List<long>();
				if (infoById.wordentryGroups != null)
				{
					long[] wordentryGroups2 = infoById.wordentryGroups;
					foreach (long item in wordentryGroups2)
					{
						list3.Add(item);
					}
				}
				list = m_DirWordEntry[nodeId];
				for (int j = 0; j < m_SrcItem.Count; j++)
				{
					if (list.Count <= j + 1)
					{
						list.Add(new WordEntryItem());
					}
					if (m_SrcItem[j] == null || m_SrcItem[j].GetItemPro() == null)
					{
						continue;
					}
					string mijiNodeWordEntryWash = m_SrcItem[j].GetItemPro().mijiNodeWordEntryWash;
					if (!Tools.IsStrAvailable(mijiNodeWordEntryWash))
					{
						continue;
					}
					string[] array = mijiNodeWordEntryWash.Split('|');
					if (array.Length != 2)
					{
						continue;
					}
					List<WordEntryItem> list4 = new List<WordEntryItem>();
					switch (int.Parse(array[0]))
					{
					case 0:
					{
						Dictionary<long, int> dictionary = new Dictionary<long, int>();
						dictionary.Add(list[j + 1].id, list[j + 1].wvalue);
						list4 = WordEntryLooter.Instance.LootEntryByGroup(_miJiMgr.m_UnitEntity, list3[j + 1], 1, dictionary, WordEntryLooter.CreateHighWordEntryType.MiJi, -1L);
						break;
					}
					case 1:
						list4 = ((m_SrcItem[j].GetItemPro() == null || m_SrcItem[j].GetItemPro().type != 3 || m_SrcItem[j].GetItemPro().subType != 19) ? m_SrcItem[j].CreateOrWashWordEntry() : m_SrcItem[j].CreateOrWashWordEntry(infoById.controlPianXiang));
						break;
					}
					if (list4.Count > 0)
					{
						int index = Random.Range(0, list4.Count);
						list[j + 1] = list4[index];
						switch (j)
						{
						case 0:
							list[j + 1].assisantType_NOS = AssisantType.DAOJU;
							break;
						case 1:
							list[j + 1].assisantType_NOS = AssisantType.DANYAO;
							break;
						case 2:
							list[j + 1].assisantType_NOS = AssisantType.MIJUAN;
							break;
						}
					}
					else
					{
						list[j + 1] = new WordEntryItem();
					}
				}
			}
		}
		if (m_DirWordEntry.ContainsKey(nodeId))
		{
			m_DirWordEntry[nodeId] = list;
		}
		else
		{
			m_DirWordEntry.Add(nodeId, list);
		}
		return list;
	}

	public bool IsNodeGroupActive(long nodeGroup)
	{
		return m_DirActiveNode.ContainsKey(nodeGroup);
	}

	public bool IsNodeActive(long nodeId)
	{
		foreach (KeyValuePair<long, long> item in m_DirActiveNode)
		{
			if (item.Value == nodeId)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsNodeCanShow(long nodeId)
	{
		MiJi_node infoById = MiJi_node.GetInfoById(nodeId);
		if (infoById == null)
		{
			return false;
		}
		if (m_Entity.m_MiJiMgr.m_graphMgr.forceShowNodeIdList.Contains(nodeId))
		{
			return true;
		}
		if (!ConditionCheck.IsMatchConditions(infoById.strShowCondition) || (ConditionCheck.IsMatchConditions(infoById.strShowCondition) && infoById.mbActive != 1))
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

	private void AddToHideNodeList(long nodeId)
	{
		if (!m_HideNode.Contains(nodeId))
		{
			m_HideNode.Add(nodeId);
		}
	}

	private void RemoveFormHideNodeList(long nodeId)
	{
		if (m_HideNode.Contains(nodeId))
		{
			m_HideNode.Remove(nodeId);
		}
	}

	public List<MiJi_graph> GetGraphProtoList(int group)
	{
		List<MiJi_graph> list = new List<MiJi_graph>();
		foreach (KeyValuePair<long, MiJi_graph> mTemplate in MiJi_graph.mTemplateList)
		{
			if (mTemplate.Value.groupId == group)
			{
				list.Add(mTemplate.Value);
			}
		}
		return list;
	}

	private bool IsAllParentNodeActived(long nodeGroup)
	{
		foreach (KeyValuePair<long, MiJi_graph> mTemplate in MiJi_graph.mTemplateList)
		{
			if (mTemplate.Value.endNodeGroup == nodeGroup && !m_DirActiveNode.ContainsKey(mTemplate.Value.startNodeGroup))
			{
				return false;
			}
		}
		return true;
	}

	public bool ResetGraph(int graphGroup)
	{
		List<long> list = new List<long>();
		foreach (KeyValuePair<long, MiJi_graph> mTemplate in MiJi_graph.mTemplateList)
		{
			if (mTemplate.Value.groupId == graphGroup)
			{
				if (!list.Contains(mTemplate.Value.startNodeGroup))
				{
					list.Add(mTemplate.Value.startNodeGroup);
				}
				if (!list.Contains(mTemplate.Value.endNodeGroup))
				{
					list.Add(mTemplate.Value.endNodeGroup);
				}
			}
		}
		if (list.Count <= 0)
		{
			return false;
		}
		return true;
	}

	public bool UpGradeNode(long graphGroup, long nodeGroup, bool bCheck = false, bool bForceUpdate = false, bool bForceFromScript = false)
	{
		if (!bForceUpdate && !IsAllParentNodeActived(nodeGroup))
		{
			return false;
		}
		long num = -1L;
		long num2 = -1L;
		if (m_DirActiveNode.ContainsKey(nodeGroup))
		{
			num = m_DirActiveNode[nodeGroup];
			MiJi_node infoById = MiJi_node.GetInfoById(num);
			if (infoById != null)
			{
				num2 = infoById.nextid;
			}
		}
		else
		{
			num = -1L;
			MiJi_node infoLevelOne = MiJi_node.GetInfoLevelOne(nodeGroup);
			if (infoLevelOne != null)
			{
				num2 = infoLevelOne.id;
			}
		}
		MiJi_node.GetInfoById(num);
		MiJi_node infoById2 = MiJi_node.GetInfoById(num2);
		if (infoById2 == null)
		{
			return false;
		}
		if (!(bForceUpdate || bForceFromScript))
		{
			if (MiJi_node.GetUpNodeNeedGanWu(infoById2.id) > WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.GanWu))
			{
				return false;
			}
			foreach (KeyValuePair<long, int> item in infoById2.needItemDic)
			{
				if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(item.Key) < item.Value)
				{
					return false;
				}
			}
			if (!IsNodeCanShow(infoById2.id))
			{
				return false;
			}
			if (!AnswerViewNew.IsMatchMultCondition(infoById2.activeJingJieCondition, 0))
			{
				return false;
			}
			if (!AnswerViewNew.IsMatchMultCondition(infoById2.strActiveCondition, 0))
			{
				return false;
			}
			if (!AnswerViewNew.IsMatchMultCondition(infoById2.activeJingMaiCondtion, 0))
			{
				return false;
			}
			if (!AnswerViewNew.IsMatchMultCondition(infoById2.activeWuZangCondtion, 0))
			{
				return false;
			}
		}
		if (bCheck)
		{
			return true;
		}
		bool flag = true;
		if (!(bForceUpdate || bForceFromScript))
		{
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.GanWu, -MiJi_node.GetUpNodeNeedGanWu(infoById2.id, mbCalConsumeReduce: false), mbShowMsg: false);
			foreach (KeyValuePair<long, int> item2 in infoById2.needItemDic)
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(item2.Key, item2.Value);
			}
		}
		if (flag)
		{
			m_DirActiveNode[nodeGroup] = num2;
			if (m_DirActiveNode.ContainsKey(nodeGroup) && m_DirActiveNode[nodeGroup] == num2)
			{
				m_Entity.m_WordEntryManager.ReCalWordEntry();
			}
			m_Entity.m_AttriManager.SetDirty();
			MPEventArgs args = new MPEventArgs(MPETypes.UPDATE_BAGPART_VIEW);
			MPEventManager.Instance.AddNewEvent(args);
			return true;
		}
		m_Entity.m_AttriManager.SetDirty();
		return true;
	}

	public void UpGradeNodeAddEffect(long spellId, long nodeId)
	{
		if (SpellPrototype.GetSpellProtype(spellId) == null)
		{
			return;
		}
		new Dictionary<int, List<int>>();
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		Dictionary<int, List<int>> spellEffectIdDir = MiJi_node.GetSpellEffectIdDir(nodeId, MiJiBuffType.TeJi);
		dictionary = MiJi_node.GetSpellEffectIdDir(nodeId, MiJiBuffType.TiaoXi);
		foreach (KeyValuePair<int, List<int>> item in spellEffectIdDir)
		{
			foreach (int item2 in item.Value)
			{
				m_Entity.m_MiJiMgr.m_graphMgr.AddSpellEffectId(spellId, item.Key, item2);
			}
		}
		foreach (KeyValuePair<int, List<int>> item3 in dictionary)
		{
			foreach (int item4 in item3.Value)
			{
				m_Entity.m_MiJiMgr.m_graphMgr.AddSpellEffectId(spellId, item3.Key, item4);
			}
		}
	}

	public long GetNodeId(long nodeGroup)
	{
		if (m_DirActiveNode.ContainsKey(nodeGroup))
		{
			return m_DirActiveNode[nodeGroup];
		}
		return MiJi_node.GetInfoLevelOne(nodeGroup)?.id ?? (-1);
	}

	public List<MiJi_node> GetPreLevelNodeList(int graphGroup, int nodeGroupId)
	{
		List<MiJi_node> list = new List<MiJi_node>();
		if (!m_DirActiveNode.ContainsKey(nodeGroupId))
		{
			return list;
		}
		MiJi_node infoById = MiJi_node.GetInfoById(m_DirActiveNode[nodeGroupId]);
		if (infoById == null)
		{
			return list;
		}
		foreach (KeyValuePair<long, MiJi_node> mTemplate in MiJi_node.mTemplateList)
		{
			if (mTemplate.Value.groupId == nodeGroupId && mTemplate.Value.level <= infoById.level)
			{
				list.Add(mTemplate.Value);
			}
		}
		return list;
	}

	public void AddSpellEffectId(long spellId, int effectId, int delayTime)
	{
		if (!m_DirSpellEffect.ContainsKey(spellId))
		{
			m_DirSpellEffect.Add(spellId, new Dictionary<int, List<int>>());
		}
		if (!m_DirSpellEffect[spellId].ContainsKey(effectId))
		{
			m_DirSpellEffect[spellId].Add(effectId, new List<int>());
		}
		m_DirSpellEffect[spellId][effectId].Add(delayTime);
	}

	public void RemoveSpellEffectId(int spellId, int effectId)
	{
		if (m_DirSpellEffect.ContainsKey(spellId) && m_DirSpellEffect[spellId].ContainsKey(effectId))
		{
			m_DirSpellEffect[spellId].Remove(effectId);
		}
	}

	public List<long> GetPlayerCurUseSpellNodeIdList()
	{
		List<long> list = new List<long>();
		if (m_Entity == null || m_Entity.m_SpellManager == null)
		{
			return list;
		}
		List<long> list2 = new List<long>();
		List<long> equipSpell = m_Entity.m_SpellManager.GetEquipSpell(SpellType.ST_ZHAOSHI, m_Entity.m_SpellManager.curTaoluType, mbIncludeZero: false);
		List<long> equipSpell2 = m_Entity.m_SpellManager.GetEquipSpell(SpellType.ST_AOYI, m_Entity.m_SpellManager.curTaoluType, mbIncludeZero: false);
		List<long> equipSpell3 = m_Entity.m_SpellManager.GetEquipSpell(SpellType.ST_GONGTI, m_Entity.m_SpellManager.curTaoluType, mbIncludeZero: false);
		list2.AddRange(equipSpell);
		list2.AddRange(equipSpell2);
		list2.AddRange(equipSpell3);
		foreach (long item in list2)
		{
			if (SpellPrototype.GetSpellProtype(item) == null || !MiJi_graph.allNodeInfoDic.ContainsKey(item))
			{
				continue;
			}
			foreach (MiJiNodeInfo item2 in MiJi_graph.allNodeInfoDic[item])
			{
				if (item2 != null)
				{
					long nodeId = m_Entity.m_MiJiMgr.m_graphMgr.GetNodeId(item2.nodeGroupId);
					if (m_Entity.m_MiJiMgr.m_graphMgr.IsNodeActive(nodeId))
					{
						list.Add(nodeId);
					}
				}
			}
		}
		return list;
	}

	public void ForceShowNode(int mijiId, int nodeId)
	{
		if (m_Entity.m_MiJiMgr.HaveMiJi(mijiId) && !forceShowNodeIdList.Contains(nodeId))
		{
			forceShowNodeIdList.Add(nodeId);
		}
	}
}
