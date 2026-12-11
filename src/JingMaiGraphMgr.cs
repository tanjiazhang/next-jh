using System;
using System.Collections.Generic;
using System.Linq;
using LitJson;
using SweetPotato;
using Unity.Profiling;
using UnityEngine;

public class JingMaiGraphMgr
{
	[MemoryInclude(false)]
	private NpcEntity m_UnitEntity;

	private static System.Random rand = new System.Random();

	private JingMaiNodeStateData m_NodeStateData;

	private JingMaiNodeAttributeData m_AttributeData;

	private JingMaiWordEntryData m_WordEntryData;

	private JingMaiNpcAttrData m_NpcAttrData;

	private static readonly ProfilerMarker sGetAttri = new ProfilerMarker("JingMai.GetAttri");

	private static List<AttriTypePair> STATICTEMP = new List<AttriTypePair>();

	private static HashSet<int> TEMStaticList = new HashSet<int>();

	public List<int> m_DirActiveNodeNormal
	{
		get
		{
			if (m_NpcAttrData != null)
			{
				return m_NpcAttrData.m_DirActiveNodeNormal;
			}
			return null;
		}
		set
		{
			EnsureNpcAttrData();
			m_NpcAttrData.m_DirActiveNodeNormal = value;
		}
	}

	public List<int> m_DirActiveNodeWuZang
	{
		get
		{
			if (m_NpcAttrData != null)
			{
				return m_NpcAttrData.m_DirActiveNodeWuZang;
			}
			return null;
		}
		set
		{
			EnsureNpcAttrData();
			m_NpcAttrData.m_DirActiveNodeWuZang = value;
		}
	}

	public List<int> m_DirEquipedNodeWuZang
	{
		get
		{
			EnsureNodeStateData();
			return m_NodeStateData.m_DirEquipedNodeWuZang;
		}
		set
		{
			EnsureNodeStateData();
			m_NodeStateData.m_DirEquipedNodeWuZang = value;
		}
	}

	public List<int> m_totalActiveJingMaiList
	{
		get
		{
			EnsureNodeStateData();
			return m_NodeStateData.m_totalActiveJingMaiList;
		}
		set
		{
			EnsureNodeStateData();
			m_NodeStateData.m_totalActiveJingMaiList = value;
		}
	}

	public List<int> m_totalActiveWuZangList
	{
		get
		{
			EnsureNodeStateData();
			return m_NodeStateData.m_totalActiveWuZangList;
		}
		set
		{
			EnsureNodeStateData();
			m_NodeStateData.m_totalActiveWuZangList = value;
		}
	}

	public List<int> m_DirNodeForbid
	{
		get
		{
			EnsureNodeStateData();
			return m_NodeStateData.m_DirNodeForbid;
		}
		set
		{
			EnsureNodeStateData();
			m_NodeStateData.m_DirNodeForbid = value;
		}
	}

	private List<int> m_HideNode
	{
		get
		{
			EnsureNodeStateData();
			return m_NodeStateData.m_HideNode;
		}
		set
		{
			EnsureNodeStateData();
			m_NodeStateData.m_HideNode = value;
		}
	}

	public int curSelectedNodeGroup
	{
		get
		{
			return m_NodeStateData?.curSelectedNodeGroup ?? 0;
		}
		set
		{
			EnsureNodeStateData();
			m_NodeStateData.curSelectedNodeGroup = value;
		}
	}

	private Dictionary<int, List<NodeAttriItemData>> m_DirAttri
	{
		get
		{
			EnsureAttributeData();
			return m_AttributeData.m_DirAttri;
		}
		set
		{
			EnsureAttributeData();
			m_AttributeData.m_DirAttri = value;
		}
	}

	public List<NodeAttriItemData> m_AttriList
	{
		get
		{
			if (m_NpcAttrData == null)
			{
				return null;
			}
			return m_NpcAttrData.m_AttriList;
		}
		set
		{
			EnsureNpcAttrData();
			m_NpcAttrData.m_AttriList = value;
		}
	}

	public Dictionary<int, int> m_ExtraAttriPointUseDict
	{
		get
		{
			EnsureAttributeData();
			return m_AttributeData.m_ExtraAttriPointUseDict;
		}
		set
		{
			EnsureAttributeData();
			m_AttributeData.m_ExtraAttriPointUseDict = value;
		}
	}

	public Dictionary<int, List<WordEntryItem>> m_DirWordEntry
	{
		get
		{
			EnsureWordEntryData();
			return m_WordEntryData.m_DirWordEntry;
		}
		set
		{
			EnsureWordEntryData();
			m_WordEntryData.m_DirWordEntry = value;
		}
	}

	public Dictionary<int, List<WordEntryItem>> m_DirWordEntryAddition
	{
		get
		{
			EnsureWordEntryData();
			return m_WordEntryData.m_DirWordEntryAddition;
		}
		set
		{
			EnsureWordEntryData();
			m_WordEntryData.m_DirWordEntryAddition = value;
		}
	}

	public Dictionary<int, List<WordEntryItem>> m_DirWordEntryAdditionXinfa
	{
		get
		{
			EnsureWordEntryData();
			return m_WordEntryData.m_DirWordEntryAdditionXinfa;
		}
		set
		{
			EnsureWordEntryData();
			m_WordEntryData.m_DirWordEntryAdditionXinfa = value;
		}
	}

	public List<WordEntryItem> m_WordEntryList
	{
		get
		{
			if (m_NpcAttrData != null)
			{
				return m_NpcAttrData.m_WordEntryList;
			}
			return null;
		}
		set
		{
			EnsureNpcAttrData();
			m_NpcAttrData.m_WordEntryList = value;
		}
	}

	private void EnsureNpcAttrData()
	{
		if (m_NpcAttrData == null)
		{
			m_NpcAttrData = new JingMaiNpcAttrData();
		}
	}

	private void EnsureNodeStateData()
	{
		if (m_NodeStateData == null)
		{
			m_NodeStateData = new JingMaiNodeStateData();
		}
	}

	private void EnsureAttributeData()
	{
		if (m_AttributeData == null)
		{
			m_AttributeData = new JingMaiNodeAttributeData();
		}
	}

	private void EnsureWordEntryData()
	{
		if (m_WordEntryData == null)
		{
			m_WordEntryData = new JingMaiWordEntryData();
		}
	}

	public JingMaiGraphMgr(NpcEntity unitEntity)
	{
		m_UnitEntity = unitEntity;
	}

	public void Save(JsonWriterWrap data)
	{
		if (m_DirActiveNodeNormal != null && m_DirActiveNodeNormal.Count != 0)
		{
			data.WritePropertyJson("m0", m_DirActiveNodeNormal);
		}
		if (m_DirActiveNodeWuZang != null && m_DirActiveNodeWuZang.Count != 0)
		{
			data.WritePropertyJson("m1", m_DirActiveNodeWuZang);
		}
		if (!WorldManager.Instance.IsPlayer(m_UnitEntity.guid) && !m_UnitEntity.isTeamFlag)
		{
			if (m_AttriList != null && m_AttriList.Count != 0)
			{
				data.WritePropertyJson("m2", m_AttriList);
			}
			if (m_WordEntryList != null && m_WordEntryList.Count != 0)
			{
				data.WritePropertyJson("m3", m_WordEntryList);
			}
		}
		else
		{
			if (!WorldManager.Instance.IsPlayer(m_UnitEntity.guid) && m_UnitEntity.isTeamFlag)
			{
				if (m_AttriList != null && m_AttriList.Count != 0)
				{
					data.WritePropertyJson("m2", m_AttriList);
				}
				if (m_WordEntryList != null && m_WordEntryList.Count != 0)
				{
					data.WritePropertyJson("m3", m_WordEntryList);
				}
			}
			if (m_DirAttri != null && m_DirAttri.Count != 0)
			{
				data.WritePropertyJson("m4", m_DirAttri);
			}
			if (m_DirWordEntry.Count != 0)
			{
				data.WritePropertyJson("m5", m_DirWordEntry);
			}
			if (m_DirNodeForbid != null && m_DirNodeForbid.Count != 0)
			{
				data.WritePropertyJson("m6", m_DirNodeForbid);
			}
			if (m_totalActiveJingMaiList != null && m_totalActiveJingMaiList.Count != 0)
			{
				data.WritePropertyJson("m8", m_totalActiveJingMaiList);
			}
			if (m_totalActiveWuZangList != null && m_totalActiveWuZangList.Count != 0)
			{
				data.WritePropertyJson("m9", m_totalActiveWuZangList);
			}
			if (m_DirWordEntryAddition != null && m_DirWordEntryAddition.Count != 0)
			{
				data.WritePropertyJson("m10", m_DirWordEntryAddition);
			}
			if (m_DirWordEntryAdditionXinfa != null && m_DirWordEntryAdditionXinfa.Count != 0)
			{
				data.WritePropertyJson("m11", m_DirWordEntryAdditionXinfa);
			}
			if (m_DirEquipedNodeWuZang != null && m_DirEquipedNodeWuZang.Count != 0)
			{
				data.WritePropertyJson("m_DirEquipedNodeWuZang", m_DirEquipedNodeWuZang);
			}
		}
		if (m_ExtraAttriPointUseDict.Count > 0)
		{
			data.WritePropertyJson("attriPointUseDict", m_ExtraAttriPointUseDict);
		}
	}

	public void Load(JsonData data)
	{
		if (data.Keys.Contains("m0"))
		{
			m_DirActiveNodeNormal = JsonMapper.ToObject<List<int>>(data["m0"].ToString());
		}
		if (data.Keys.Contains("m1"))
		{
			m_DirActiveNodeWuZang = JsonMapper.ToObject<List<int>>(data["m1"].ToString());
		}
		if (!WorldManager.Instance.IsPlayer(m_UnitEntity.guid) && !m_UnitEntity.isTeamFlag)
		{
			if (data.Keys.Contains("m2"))
			{
				m_AttriList = JsonMapper.ToObject<List<NodeAttriItemData>>(data["m2"].ToString());
			}
			if (data.Keys.Contains("m3"))
			{
				m_WordEntryList = JsonMapper.ToObject<List<WordEntryItem>>(data["m3"].ToString());
			}
		}
		else
		{
			if (!WorldManager.Instance.IsPlayer(m_UnitEntity.guid) && m_UnitEntity.isTeamFlag)
			{
				if (data.Keys.Contains("m2"))
				{
					m_AttriList = JsonMapper.ToObject<List<NodeAttriItemData>>(data["m2"].ToString());
				}
				if (data.Keys.Contains("m3"))
				{
					m_WordEntryList = JsonMapper.ToObject<List<WordEntryItem>>(data["m3"].ToString());
				}
			}
			if (data.Keys.Contains("m4"))
			{
				m_DirAttri = JsonMapper.ToObject<Dictionary<int, List<NodeAttriItemData>>>(data["m4"].ToString());
			}
			if (data.Keys.Contains("m5"))
			{
				m_DirWordEntry = JsonMapper.ToObject<Dictionary<int, List<WordEntryItem>>>(data["m5"].ToString());
			}
			if (data.Keys.Contains("m6"))
			{
				m_DirNodeForbid = JsonMapper.ToObject<List<int>>(data["m6"].ToString());
			}
			if (data.Keys.Contains("m8"))
			{
				m_totalActiveJingMaiList = JsonMapper.ToObject<List<int>>(data["m8"].ToString());
			}
			if (data.Keys.Contains("m9"))
			{
				m_totalActiveWuZangList = JsonMapper.ToObject<List<int>>(data["m9"].ToString());
			}
			if (data.Keys.Contains("m10"))
			{
				m_DirWordEntryAddition = JsonMapper.ToObject<Dictionary<int, List<WordEntryItem>>>(data["m10"].ToString());
			}
			if (data.Keys.Contains("m11"))
			{
				m_DirWordEntryAdditionXinfa = JsonMapper.ToObject<Dictionary<int, List<WordEntryItem>>>(data["m11"].ToString());
			}
			if (data.Keys.Contains("m_DirEquipedNodeWuZang"))
			{
				m_DirEquipedNodeWuZang = JsonMapper.ToObject<List<int>>(data["m_DirEquipedNodeWuZang"].ToString());
			}
		}
		if ((m_NodeStateData == null || m_totalActiveWuZangList.Count == 0 || m_NodeStateData == null || m_totalActiveJingMaiList.Count == 0) && m_DirActiveNodeNormal != null)
		{
			foreach (int item in m_DirActiveNodeNormal)
			{
				JingMai_node infoById = JingMai_node.GetInfoById(item);
				if (infoById == null)
				{
					continue;
				}
				switch ((JingMaiBigType)infoById.type)
				{
				case JingMaiBigType.JINGMAI_NORMAl:
				{
					JingMai_node_pos infoById2 = JingMai_node_pos.GetInfoById(infoById.group);
					if (infoById2 != null && infoById.group == infoById2.jingmaiType * 100 + 8 && !m_totalActiveJingMaiList.Contains(infoById2.jingmaiType))
					{
						m_totalActiveJingMaiList.Add(infoById2.jingmaiType);
					}
					break;
				}
				case JingMaiBigType.JINGMAI_WUZANG:
					if (!m_totalActiveWuZangList.Contains(infoById.subType))
					{
						m_totalActiveWuZangList.Add(infoById.subType);
					}
					break;
				}
			}
		}
		if (data.ContainsKey("attriPointUseDict"))
		{
			m_ExtraAttriPointUseDict = JsonMapper.ToObject<Dictionary<int, int>>(data["attriPointUseDict"].ToString());
		}
	}

	public int GetNeedXiuWei(int nodeId, long xinfaId, bool mbCalConsumeReduce = true)
	{
		int result = 0;
		JingMai_node infoById = JingMai_node.GetInfoById(nodeId);
		if (infoById == null)
		{
			return result;
		}
		result = -infoById.needXiuWeiActive;
		if (mbCalConsumeReduce)
		{
			WorldManager.Instance.m_PlayerEntity.m_UnitController.GetAttriConsumeReduceRand(69, ref result);
		}
		switch ((JingMaiBigType)infoById.type)
		{
		case JingMaiBigType.JINGMAI_NORMAl:
			result += (int)(0.045f * (float)((m_DirActiveNodeNormal != null) ? m_DirActiveNodeNormal.Count : 0) * (float)result);
			break;
		case JingMaiBigType.JINGMAI_WUZANG:
			result += (int)(0.12f * (float)((m_DirActiveNodeWuZang != null) ? m_DirActiveNodeWuZang.Count : 0) * (float)result);
			break;
		}
		if (SpellPrototype.GetSpellProtype(xinfaId) != null)
		{
			result -= JingMai_node.GetXiLianNeedXiuWei(nodeId, xinfaId, mbCalConsumeReduce);
		}
		return -result;
	}

	public bool IsRenDuNode(int nodeId)
	{
		JingMai_node infoById = JingMai_node.GetInfoById(nodeId);
		if (infoById == null)
		{
			return false;
		}
		if (infoById.group / 100 == 1 || infoById.group / 100 == 2)
		{
			return true;
		}
		return false;
	}

	public List<WordEntryItem> CreateOrWashWordEntry(int nodeId)
	{
		List<WordEntryItem> list = new List<WordEntryItem>();
		new List<WordEntryItem>();
		JingMai_node infoById = JingMai_node.GetInfoById(nodeId);
		int count = rand.Next(infoById.wordentrycountMin, infoById.wordentrycountMax);
		List<WordEntryItem> list2 = WordEntryLooter.Instance.LootEntryByGroup(WorldManager.Instance.m_PlayerEntity, infoById.wordentrygroup, count, WordEntryLooter.CreateHighWordEntryType.JingMai, -1L);
		int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.HuaDao, reCal: false);
		int num = Mathf.RoundToInt(10000f * WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.JingMaiFuLingShuXinJiaCheng, attriResult));
		foreach (WordEntryItem item in list2)
		{
			WordEntryItem wordEntryItem = new WordEntryItem();
			wordEntryItem.id = item.id;
			wordEntryItem.wvalue = (int)((float)item.wvalue * (1f + (float)num / 10000f));
			list.Add(wordEntryItem);
		}
		if (list.Count > 0)
		{
			m_DirWordEntry.Add(nodeId, list);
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
			return new List<WordEntryItem>();
		}
		return CreateOrWashWordEntry(nodeId);
	}

	public void CleanWordEntry(int nodeId)
	{
		if (m_DirWordEntry.ContainsKey(nodeId))
		{
			m_DirWordEntry.Remove(nodeId);
		}
	}

	public void CleanWordEntryAddition(int nodeId)
	{
		if (m_DirWordEntryAddition.ContainsKey(nodeId))
		{
			m_DirWordEntryAddition.Remove(nodeId);
		}
	}

	public void CreateWordEntryAddition(int nodeId, List<Item> m_SrcItem)
	{
		List<WordEntryItem> list = new List<WordEntryItem>();
		int num = 0;
		if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
		{
			int attriResult = m_UnitEntity.m_AttriManager.GetAttriResult(AttriType.HuaDao, reCal: false);
			num = Mathf.RoundToInt(10000f * m_UnitEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.JingMaiFuLingShuXinJiaCheng, attriResult));
		}
		foreach (Item item in m_SrcItem)
		{
			if (item == null)
			{
				continue;
			}
			foreach (WordEntryItem wordEntry in item.m_WordEntryList)
			{
				WordEntryItem wordEntryItem = new WordEntryItem();
				wordEntryItem.id = wordEntry.id;
				wordEntryItem.wvalue = (int)((float)wordEntry.wvalue * (1f + (float)num / 10000f));
				list.Add(wordEntryItem);
			}
		}
		if (list.Count > 0)
		{
			if (m_DirWordEntryAddition.ContainsKey(nodeId))
			{
				m_DirWordEntryAddition[nodeId] = list;
			}
			else
			{
				m_DirWordEntryAddition.Add(nodeId, list);
			}
		}
	}

	public List<WordEntryItem> GetWordEntryAddition(int nodeId)
	{
		if (m_DirWordEntryAddition.ContainsKey(nodeId))
		{
			return m_DirWordEntryAddition[nodeId];
		}
		return new List<WordEntryItem>();
	}

	public void CreateWordEntryAdditionFromXinfa(int nodeId, long xinfaId)
	{
		m_DirWordEntryAdditionXinfa.Remove(nodeId);
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(xinfaId);
		List<WordEntryItem> list = new List<WordEntryItem>();
		if (spellProtype != null)
		{
			list = WordEntryLooter.Instance.LootEntryByGroup(m_UnitEntity, spellProtype.wordentrygroup, 1, WordEntryLooter.CreateHighWordEntryType.JingMai, xinfaId);
		}
		if (list.Count > 0)
		{
			if (m_DirWordEntryAdditionXinfa.ContainsKey(nodeId))
			{
				m_DirWordEntryAdditionXinfa[nodeId] = list;
			}
			else
			{
				m_DirWordEntryAdditionXinfa.Add(nodeId, list);
			}
		}
	}

	public List<WordEntryItem> GetWordEntryAdditionFromXinfa(int nodeId)
	{
		if (m_DirWordEntryAdditionXinfa.ContainsKey(nodeId))
		{
			return m_DirWordEntryAdditionXinfa[nodeId];
		}
		return new List<WordEntryItem>();
	}

	public void GetAttri(int nodeId, Dictionary<int, int> attrMap, bool mbNeedCreateNew = true, int oldMofaxue = 0)
	{
		using (sGetAttri.Auto())
		{
			List<NodeAttriItemData> list = null;
			if (JingMai_node.GetInfoById(nodeId) == null)
			{
				return;
			}
			if (m_DirAttri.ContainsKey(nodeId))
			{
				list = m_DirAttri[nodeId];
			}
			int num = ((oldMofaxue == 0) ? WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.MoFaXue, reCal: false) : oldMofaxue);
			int num2 = Mathf.RoundToInt(10000f * WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.JingMaiGuLingJiaCheng, num));
			if (list == null)
			{
				return;
			}
			foreach (NodeAttriItemData item in list)
			{
				if (attrMap.ContainsKey((int)item.attriType))
				{
					attrMap[(int)item.attriType] += (int)((float)item.value * (1f + (float)num2 / 10000f));
				}
				else
				{
					attrMap.Add((int)item.attriType, (int)((float)item.value * (1f + (float)num2 / 10000f)));
				}
			}
		}
	}

	public List<NodeAttriItemData> GetAttri(int nodeId, bool mbNeedCreateNew = true, int oldMofaxue = 0)
	{
		List<NodeAttriItemData> list = new List<NodeAttriItemData>();
		List<NodeAttriItemData> list2 = new List<NodeAttriItemData>();
		if (JingMai_node.GetInfoById(nodeId) == null)
		{
			return list2;
		}
		if (m_DirAttri.ContainsKey(nodeId))
		{
			list2 = m_DirAttri[nodeId];
		}
		else if (mbNeedCreateNew)
		{
			foreach (AttriTypePair item in GetAttriNew(nodeId))
			{
				NodeAttriItemData nodeAttriItemData = new NodeAttriItemData();
				nodeAttriItemData.attriType = item.attriType;
				nodeAttriItemData.value = item.value;
				list2.Add(nodeAttriItemData);
			}
			if (list2.Count > 0)
			{
				m_DirAttri.Add(nodeId, list2);
			}
		}
		int num = ((oldMofaxue == 0) ? WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.MoFaXue, reCal: false) : oldMofaxue);
		int num2 = Mathf.RoundToInt(10000f * WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.JingMaiGuLingJiaCheng, num));
		foreach (NodeAttriItemData item2 in list2)
		{
			NodeAttriItemData nodeAttriItemData2 = new NodeAttriItemData();
			nodeAttriItemData2.attriType = item2.attriType;
			nodeAttriItemData2.value = (int)((float)item2.value * (1f + (float)num2 / 10000f));
			list.Add(nodeAttriItemData2);
		}
		return list;
	}

	private List<AttriTypePair> GetAttriNew(int nodeId)
	{
		STATICTEMP.Clear();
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
		Dictionary<AttriType, int> attriDicByGroupId = JingMai_node.GetAttriDicByGroupId(nodeId, mbRandomMaxVaule, WorldManager.Instance.IsPlayer(m_UnitEntity.guid));
		if (attriDicByGroupId != null)
		{
			foreach (KeyValuePair<AttriType, int> item2 in attriDicByGroupId)
			{
				AttriTypePair item = new AttriTypePair
				{
					attriType = item2.Key
				};
				AttriType key = item2.Key;
				if ((uint)key <= 1u)
				{
					item.value = (int)(num2 * (float)item2.Value);
				}
				else
				{
					item.value = item2.Value;
				}
				STATICTEMP.Add(item);
			}
		}
		return STATICTEMP;
	}

	public bool IsNodeCanActive(int nodeId)
	{
		JingMai_node infoById = JingMai_node.GetInfoById(nodeId);
		if (infoById == null)
		{
			return false;
		}
		return IsAllParentNodeActived(infoById.group);
	}

	public bool IsNodeActive(int nodeId)
	{
		if (m_DirActiveNodeNormal == null || !m_DirActiveNodeNormal.Contains(nodeId))
		{
			if (m_DirActiveNodeWuZang != null)
			{
				return m_DirActiveNodeWuZang.Contains(nodeId);
			}
			return false;
		}
		return true;
	}

	public bool IsWuZangNodeEquiped(int nodeId)
	{
		return m_DirEquipedNodeWuZang.Contains(nodeId);
	}

	public void EquipWuZangNode(int nodeId)
	{
		if (!m_DirEquipedNodeWuZang.Contains(nodeId))
		{
			m_DirEquipedNodeWuZang.Add(nodeId);
		}
		JingMai_node infoById = JingMai_node.GetInfoById(nodeId);
		m_UnitEntity.m_GuanTongManager.ChangeZhenLiValue(-infoById.costzhenli);
		m_UnitEntity.m_WordEntryManager.ReCalWordEntry();
	}

	public void UnEquipWuZangNode(int nodeId)
	{
		if (m_DirEquipedNodeWuZang.Contains(nodeId))
		{
			m_DirEquipedNodeWuZang.Remove(nodeId);
		}
		JingMai_node infoById = JingMai_node.GetInfoById(nodeId);
		m_UnitEntity.m_GuanTongManager.ChangeZhenLiValue(infoById.costzhenli);
		m_UnitEntity.m_WordEntryManager.ReCalWordEntry();
	}

	public void UnEquipWuZangNodeAll()
	{
		foreach (int item in m_DirEquipedNodeWuZang)
		{
			JingMai_node infoById = JingMai_node.GetInfoById(item);
			m_UnitEntity.m_GuanTongManager.ChangeZhenLiValue(-infoById.costzhenli);
		}
		m_DirEquipedNodeWuZang.Clear();
		m_UnitEntity.m_WordEntryManager.ReCalWordEntry();
	}

	public int GetNodeActiveCount(JingMaiBigType jingMaiType)
	{
		switch (jingMaiType)
		{
		case JingMaiBigType.JINGMAI_NORMAl:
			if (m_DirActiveNodeNormal != null)
			{
				return m_DirActiveNodeNormal.Count;
			}
			return 0;
		case JingMaiBigType.JINGMAI_WUZANG:
			if (m_DirActiveNodeNormal != null)
			{
				return m_DirActiveNodeWuZang.Count;
			}
			return 0;
		default:
			return 0;
		}
	}

	public bool IsNodeCanShow(int nodeId)
	{
		JingMai_node infoById = JingMai_node.GetInfoById(nodeId);
		if (infoById != null && !ConditionCheck.IsMatchConditions(infoById.strShowCondition))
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
		if (AppGame.Instance.UseNewJingMaiSystem)
		{
			JingMai_node infoByGroup = JingMai_node.GetInfoByGroup(nodeGroup);
			switch ((JingMaiBigType)infoByGroup.type)
			{
			case JingMaiBigType.JINGMAI_NORMAl:
				if (nodeGroup % 100 == 0)
				{
					return true;
				}
				if (nodeGroup % 100 == 8)
				{
					int num = nodeGroup / 100;
					for (int i = 0; i < 8; i++)
					{
						infoByGroup = JingMai_node.GetInfoByGroup(num * 100 + i);
						if (!IsNodeActive(infoByGroup.id))
						{
							return false;
						}
					}
					return true;
				}
				infoByGroup = JingMai_node.GetInfoByGroup(nodeGroup);
				return IsNodeActive(infoByGroup.prevId);
			case JingMaiBigType.JINGMAI_WUZANG:
				return m_totalActiveJingMaiList.Count == 8;
			}
		}
		foreach (KeyValuePair<int, JingMai_graph> mTemplate in JingMai_graph.mTemplateList)
		{
			if (mTemplate.Value.endNodeGroup == nodeGroup)
			{
				int nodeId = GetNodeId(mTemplate.Value.startNodeGroup);
				if ((m_DirActiveNodeNormal == null || !m_DirActiveNodeNormal.Contains(nodeId)) && (m_DirActiveNodeWuZang == null || !m_DirActiveNodeWuZang.Contains(nodeId)))
				{
					return false;
				}
			}
		}
		return true;
	}

	public bool CheckCanUpGrade(int nodeGroup, long activeXiLianUseXinfaId = 0L)
	{
		new List<WordEntryItem>();
		if (!IsAllParentNodeActived(nodeGroup))
		{
			return false;
		}
		int id = -1;
		int nodeId = GetNodeId(nodeGroup);
		if (m_DirActiveNodeNormal != null && m_DirActiveNodeNormal.Contains(nodeId))
		{
			JingMai_node infoById = JingMai_node.GetInfoById(nodeId);
			if (infoById != null)
			{
				id = infoById.nextid;
			}
		}
		else if (m_DirActiveNodeWuZang != null && m_DirActiveNodeWuZang.Contains(nodeId))
		{
			JingMai_node infoById2 = JingMai_node.GetInfoById(nodeId);
			if (infoById2 != null)
			{
				id = infoById2.nextid;
			}
		}
		else
		{
			JingMai_node infoLevelOne = JingMai_node.GetInfoLevelOne(nodeGroup);
			if (infoLevelOne != null)
			{
				id = infoLevelOne.id;
			}
		}
		JingMai_node infoById3 = JingMai_node.GetInfoById(id);
		if (infoById3 == null)
		{
			return false;
		}
		if (GetNeedXiuWei(infoById3.id, activeXiLianUseXinfaId) > WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.XiuWei))
		{
			return false;
		}
		foreach (KeyValuePair<int, int> item in infoById3.needItemDic)
		{
			if (m_UnitEntity.m_itemStorage.GetItemCount(item.Key) < item.Value)
			{
				return false;
			}
		}
		if (!ConditionCheck.IsMatchConditions(infoById3.strShowCondition))
		{
			return false;
		}
		if (!ConditionCheck.IsMatchConditions(infoById3.strActiveCondition))
		{
			return false;
		}
		return true;
	}

	public bool UpGradeNode(int nodeGroup, bool bForceUpdate = false, bool mbInit = false, long activeXiLianUseXinfaId = 0L)
	{
		if (JingMaiGraphView.Instance != null && JingMaiGraphView.Instance.yindao)
		{
			bForceUpdate = true;
		}
		if (!bForceUpdate && !IsAllParentNodeActived(nodeGroup))
		{
			return false;
		}
		if (m_DirActiveNodeWuZang == null)
		{
			m_DirActiveNodeWuZang = new List<int>();
		}
		if (m_DirActiveNodeNormal == null)
		{
			m_DirActiveNodeNormal = new List<int>();
		}
		int num = -1;
		int nodeId = GetNodeId(nodeGroup);
		if (m_DirActiveNodeNormal.Contains(nodeId))
		{
			JingMai_node infoById = JingMai_node.GetInfoById(nodeId);
			if (infoById != null)
			{
				num = infoById.nextid;
			}
		}
		else if (m_DirActiveNodeWuZang.Contains(nodeId))
		{
			JingMai_node infoById2 = JingMai_node.GetInfoById(nodeId);
			if (infoById2 != null)
			{
				num = infoById2.nextid;
			}
		}
		else
		{
			JingMai_node infoLevelOne = JingMai_node.GetInfoLevelOne(nodeGroup);
			if (infoLevelOne != null)
			{
				num = infoLevelOne.id;
			}
		}
		JingMai_node infoById3 = JingMai_node.GetInfoById(num);
		if (infoById3 == null)
		{
			return false;
		}
		if (!bForceUpdate)
		{
			int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.MoFaXue, reCal: false);
			int num2 = Mathf.RoundToInt(10000f * WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.JingMaiNotXiuWei, attriResult));
			if (rand.Next(0, 10000) > num2)
			{
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.XiuWei, -GetNeedXiuWei(infoById3.id, activeXiLianUseXinfaId, mbCalConsumeReduce: false), mbShowMsg: false);
			}
			foreach (KeyValuePair<int, int> item in infoById3.needItemDic)
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(item.Key, item.Value);
			}
		}
		switch ((JingMaiBigType)infoById3.type)
		{
		case JingMaiBigType.JINGMAI_NORMAl:
		{
			m_DirActiveNodeNormal.Add(num);
			JingMai_node_pos infoById4 = JingMai_node_pos.GetInfoById(nodeGroup);
			if (infoById4 != null && nodeGroup == infoById4.jingmaiType * 100 + 8 && !m_totalActiveJingMaiList.Contains(infoById4.jingmaiType))
			{
				m_totalActiveJingMaiList.Add(infoById4.jingmaiType);
			}
			break;
		}
		case JingMaiBigType.JINGMAI_WUZANG:
			m_DirActiveNodeWuZang.Add(num);
			if (!m_totalActiveWuZangList.Contains(infoById3.subType))
			{
				m_totalActiveWuZangList.Add(infoById3.subType);
			}
			break;
		}
		switch ((JingMaiBigType)infoById3.type)
		{
		case JingMaiBigType.JINGMAI_NORMAl:
			if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
			{
				GetAttri(num);
				break;
			}
			UpAttri(nodeId);
			UpNode(nodeId);
			break;
		case JingMaiBigType.JINGMAI_WUZANG:
			if (!WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
			{
				UpNode(nodeId);
			}
			break;
		}
		if (!mbInit)
		{
			m_UnitEntity.m_AttriManager.RefreshHpMpQingGongAttri(mbInit: false);
		}
		return true;
	}

	private void UpAttri(int nodeId)
	{
		List<AttriTypePair> attriNew = GetAttriNew(nodeId);
		if (m_AttriList == null)
		{
			m_AttriList = new List<NodeAttriItemData>();
		}
		foreach (AttriTypePair item in attriNew)
		{
			int num = -1;
			for (int i = 0; i < m_AttriList.Count; i++)
			{
				if (m_AttriList[i].attriType == item.attriType)
				{
					num = i;
					break;
				}
			}
			if (num != -1)
			{
				m_AttriList[num].value += item.value;
				continue;
			}
			NodeAttriItemData nodeAttriItemData = new NodeAttriItemData();
			nodeAttriItemData.attriType = item.attriType;
			nodeAttriItemData.value = item.value;
			m_AttriList.Add(nodeAttriItemData);
		}
	}

	private void UpNode(int nodeId)
	{
		JingMai_node infoById = JingMai_node.GetInfoById(nodeId);
		int count = rand.Next(infoById.wordentrycountMin, infoById.wordentrycountMax);
		if (m_WordEntryList == null)
		{
			m_WordEntryList = new List<WordEntryItem>();
		}
		foreach (WordEntryItem item in WordEntryLooter.Instance.LootEntryByGroup(m_UnitEntity, infoById.wordentrygroup, count, WordEntryLooter.CreateHighWordEntryType.JingMai, -1L))
		{
			int num = -1;
			for (int i = 0; i < m_WordEntryList.Count; i++)
			{
				if (m_WordEntryList[i].id == item.id)
				{
					num = i;
					break;
				}
			}
			if (num != -1)
			{
				m_WordEntryList[num].wvalue += item.wvalue;
			}
			else
			{
				m_WordEntryList.Add(item);
			}
		}
	}

	public int GetNodeId(int nodeGroup)
	{
		return JingMai_node.GetInfoLevelOne(nodeGroup)?.id ?? (-1);
	}

	public List<long> ForbidNode(int randomCount)
	{
		List<long> list = new List<long>();
		if (m_DirActiveNodeNormal == null || m_DirActiveNodeNormal.Count == 0)
		{
			return list;
		}
		randomCount = ((m_DirActiveNodeNormal.Count > randomCount) ? randomCount : m_DirActiveNodeNormal.Count);
		List<int> list2 = m_DirActiveNodeNormal.ToList();
		while (list.Count < randomCount)
		{
			int index = rand.Next(0, list2.Count);
			int num = list2[index];
			int nodeId = GetNodeId(num);
			if (nodeId != -1 && !m_DirNodeForbid.Contains(nodeId))
			{
				m_DirNodeForbid.Add(nodeId);
			}
			list.Add(num);
			list2.RemoveAt(index);
		}
		m_UnitEntity.m_WordEntryManager.ReCalWordEntry();
		return list;
	}

	public void PermitNode(List<int> nodeGroupIdList)
	{
		foreach (int nodeGroupId in nodeGroupIdList)
		{
			int nodeId = GetNodeId(nodeGroupId);
			m_DirNodeForbid.Remove(nodeId);
		}
		m_UnitEntity.m_WordEntryManager.ReCalWordEntry();
	}

	public void PermitNode(List<long> nodeGroupIdList)
	{
		foreach (long nodeGroupId in nodeGroupIdList)
		{
			int nodeId = GetNodeId((int)nodeGroupId);
			m_DirNodeForbid.Remove(nodeId);
		}
		m_UnitEntity.m_WordEntryManager.ReCalWordEntry();
	}

	public void ForceActiveJingMaiTiaoRandomCount(int randomCount, bool mbInit)
	{
		randomCount = Mathf.Min(randomCount, JingMai_node_pos.singleJingMaiDic.Count);
		TEMStaticList.Clear();
		while (randomCount > 0)
		{
			int num = Tools.RandomInt(0, JingMai_node_pos.singleJingMaiDic.Count);
			if (!TEMStaticList.Contains(num))
			{
				ForceActiveJingMaiTiao(JingMai_node_pos.singleJingMaiDic.ElementAt(num).Key, mbInit);
				randomCount--;
				TEMStaticList.Add(num);
			}
		}
	}

	public void ForceActiveJingMaiTiao(int graphGroupId, bool mbInit)
	{
		UpGradeNode(graphGroupId, bForceUpdate: true, mbInit, 0L);
		if (!JingMai_node_pos.singleJingMaiDic.TryGetValue(graphGroupId, out var value))
		{
			return;
		}
		foreach (int item in value)
		{
			UpGradeNode(item, bForceUpdate: true, mbInit, 0L);
		}
	}

	public void ForceActiveWuZangTiaoRandomCount(int randomCount, bool mbInit)
	{
		if (randomCount > JingMai_node.mWuZangNodeDir.Count)
		{
			randomCount = JingMai_node.mWuZangNodeDir.Count;
		}
		List<int> list = new List<int>();
		if (randomCount > JingMai_node.mWuZangNodeDir.Count)
		{
			Debug.LogError("配置错误！");
			randomCount = 0;
		}
		while (randomCount > 0)
		{
			int num = Tools.RandomInt(0, JingMai_node.mWuZangNodeDir.Count);
			if (!list.Contains(num))
			{
				ForceActiveWuZangTiao(JingMai_node.mWuZangNodeDir.ElementAt(num).Key, mbInit);
				randomCount--;
				list.Add(num);
			}
		}
	}

	public void ForceActiveWuZangTiao(int graphGroupId, bool mbInit)
	{
		if (!JingMai_node.mWuZangNodeDir.TryGetValue(graphGroupId, out var value))
		{
			return;
		}
		foreach (JingMai_node item in value)
		{
			UpGradeNode(item.group, bForceUpdate: true, mbInit, 0L);
		}
	}

	public List<NodeAttriItemData> GetPlayerWuZangEquipedAttri()
	{
		List<NodeAttriItemData> list = new List<NodeAttriItemData>();
		if (m_UnitEntity.m_JingMaiGraphMgr.m_DirActiveNodeWuZang != null)
		{
			foreach (int item in m_UnitEntity.m_JingMaiGraphMgr.m_DirActiveNodeWuZang)
			{
				if (!m_UnitEntity.m_JingMaiGraphMgr.m_DirNodeForbid.Contains(item) && m_UnitEntity.m_JingMaiGraphMgr.m_DirEquipedNodeWuZang.Contains(item))
				{
					List<NodeAttriItemData> attri = m_UnitEntity.m_JingMaiGraphMgr.GetAttri(item, mbNeedCreateNew: false);
					if (attri.Count > 0)
					{
						list.AddRange(attri);
					}
				}
			}
		}
		return list;
	}

	public List<WordEntryItem> GetPlayerWuZangEquipedWordEntry()
	{
		List<WordEntryItem> list = new List<WordEntryItem>();
		if (m_UnitEntity.m_JingMaiGraphMgr.m_DirActiveNodeWuZang != null)
		{
			foreach (int item in m_UnitEntity.m_JingMaiGraphMgr.m_DirActiveNodeWuZang)
			{
				List<WordEntryItem> value = null;
				if (!m_UnitEntity.m_JingMaiGraphMgr.m_DirNodeForbid.Contains(item) && m_UnitEntity.m_JingMaiGraphMgr.m_DirEquipedNodeWuZang.Contains(item))
				{
					if (m_UnitEntity.m_JingMaiGraphMgr.m_DirWordEntry.TryGetValue(item, out value) && value.Count > 0)
					{
						list.AddRange(value);
					}
					if (m_UnitEntity.m_JingMaiGraphMgr.m_DirWordEntryAddition.TryGetValue(item, out value) && value.Count > 0)
					{
						list.AddRange(value);
					}
					if (m_UnitEntity.m_JingMaiGraphMgr.m_DirWordEntryAdditionXinfa.TryGetValue(item, out value) && value.Count > 0)
					{
						list.AddRange(value);
					}
				}
			}
		}
		return list;
	}

	public int GetAttriPointCount()
	{
		int num = 0;
		JingMai_node jingMai_node = null;
		if (m_DirActiveNodeNormal != null)
		{
			foreach (int item in m_DirActiveNodeNormal)
			{
				jingMai_node = JingMai_node.GetInfoById(item);
				if (jingMai_node != null)
				{
					num += jingMai_node.attriPoint;
				}
			}
		}
		return num;
	}

	public int GetUsedAttriPointCount()
	{
		int num = 0;
		foreach (KeyValuePair<int, int> item in m_ExtraAttriPointUseDict)
		{
			num += item.Value;
		}
		return num;
	}

	public void UseAttriPoint(int type, int count)
	{
		if (!m_ExtraAttriPointUseDict.ContainsKey(type))
		{
			m_ExtraAttriPointUseDict[type] = 0;
		}
		m_ExtraAttriPointUseDict[type] += count;
		m_UnitEntity.m_AttriManager.SetDirty(5);
	}

	public int GetUsedPointByType(int type)
	{
		if (m_ExtraAttriPointUseDict.TryGetValue(type, out var value))
		{
			return value;
		}
		return 0;
	}

	public int GetWuZangUsedZhenLiValue()
	{
		int num = 0;
		JingMai_node jingMai_node = null;
		foreach (int item in m_DirEquipedNodeWuZang)
		{
			jingMai_node = JingMai_node.GetInfoById(item);
			if (jingMai_node != null)
			{
				num += jingMai_node.costzhenli;
			}
		}
		return num;
	}
}
