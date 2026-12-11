using System;
using System.Collections.Generic;
using System.Linq;
using LitJson;
using SweetPotato;
using UnityEngine;

public class LianZhaoGraphMgr
{
	[MemoryInclude(false)]
	private NpcEntity m_UnitEntity;

	public Dictionary<int, int> m_DirActiveNode = new Dictionary<int, int>();

	private List<int> m_HideNode = new List<int>();

	private Dictionary<int, List<NodeAttriItemData>> m_DirAttri = new Dictionary<int, List<NodeAttriItemData>>();

	public Dictionary<int, List<WordEntryItem>> m_DirWordEntry = new Dictionary<int, List<WordEntryItem>>();

	private Dictionary<int, int[]> equipLianZhaoDic = new Dictionary<int, int[]>();

	public LianZhaoGraphMgr(NpcEntity unitEntity)
	{
		m_UnitEntity = unitEntity;
		for (int i = 0; i <= 5; i++)
		{
			if (i != 4)
			{
				equipLianZhaoDic.Add(i, new int[6]);
			}
		}
	}

	public void EquipLianZhao(TAOLU_TYPE _taoluType, int _slotIndex, int _newNodeId)
	{
		if (_slotIndex == -1)
		{
			return;
		}
		LianZhao_node infoById = LianZhao_node.GetInfoById(_newNodeId);
		if (infoById == null)
		{
			LianZhao_node.GetInfoById(GetEquipLianZhao(_taoluType, _slotIndex));
			equipLianZhaoDic[(int)_taoluType][_slotIndex] = 0;
		}
		else
		{
			if (infoById.type != _slotIndex || infoById.taoluType != (int)_taoluType)
			{
				return;
			}
			int equipLianZhaoIndex = GetEquipLianZhaoIndex(_newNodeId);
			if (equipLianZhaoIndex == _slotIndex)
			{
				return;
			}
			if (equipLianZhaoIndex != -1)
			{
				equipLianZhaoDic[(int)_taoluType][equipLianZhaoIndex] = 0;
			}
			LianZhao_node.GetInfoById(GetEquipLianZhao(_taoluType, _slotIndex));
			equipLianZhaoDic[(int)_taoluType][_slotIndex] = _newNodeId;
		}
		MPEventArgs e = new MPEventArgs(MPETypes.EQUIP_LIANZHAO, (ulong)m_UnitEntity.guid);
		e.Params.Add(_taoluType);
		MPEventManager.Instance.AddNewEvent(e);
	}

	public void UnEquipLianZhao(TAOLU_TYPE _taoluType, int _slotIndex)
	{
		if (equipLianZhaoDic.ContainsKey((int)_taoluType) && equipLianZhaoDic[(int)_taoluType] != null && equipLianZhaoDic[(int)_taoluType].Length > _slotIndex)
		{
			equipLianZhaoDic[(int)_taoluType][_slotIndex] = 0;
		}
	}

	public TAOLU_TYPE GetEquipedTaoluType()
	{
		foreach (KeyValuePair<int, int[]> item in equipLianZhaoDic)
		{
			int[] value = item.Value;
			for (int i = 0; i < value.Length; i++)
			{
				if (value[i] > 0)
				{
					return (TAOLU_TYPE)item.Key;
				}
			}
		}
		return TAOLU_TYPE.TAOLU_JIAN;
	}

	public List<int> GetEquipLianZhao(TAOLU_TYPE _taoluType)
	{
		return equipLianZhaoDic[(int)_taoluType].ToList();
	}

	public void ClearEquipLianZhao(TAOLU_TYPE _taoluType)
	{
		for (int i = 0; i < equipLianZhaoDic[(int)_taoluType].Length; i++)
		{
			equipLianZhaoDic[(int)_taoluType][i] = 0;
		}
	}

	public void CheckAndInitCurTaoLuZu()
	{
		if (!(m_UnitEntity is PlayerEntity))
		{
			return;
		}
		SpellManager spellManager = m_UnitEntity.m_SpellManager;
		for (int i = 0; i <= 5; i++)
		{
			if (i != 4 && spellManager.m_CurTaoLuZu.TryAdd(i, 0))
			{
				EquipTaoLuZu((TAOLU_TYPE)i);
			}
		}
	}

	public void EquipTaoLuZu(TAOLU_TYPE taoluType)
	{
		ClearEquipLianZhao(taoluType);
		List<LianZhaoNodeInfo> value = null;
		if (!LianZhao_graph.allNodeInfoDic.TryGetValue((int)taoluType, out value))
		{
			return;
		}
		foreach (LianZhaoNodeInfo item in value)
		{
			item.nodeId = GetOriginNodeId(item.nodeGroupId);
			item.isActive = IsNodeActive(item.nodeId);
			if (!item.isActive)
			{
				continue;
			}
			int num = item.nodeId % 10 - 1;
			if (num >= 0)
			{
				if (num <= 4)
				{
					EquipLianZhao(taoluType, num, item.nodeId);
				}
				else if (PlayerController.Instance.m_Entity.m_SpellManager.m_CurTaoLuZu[(int)taoluType] == 1)
				{
					EquipLianZhao(taoluType, num - 2, item.nodeId);
				}
			}
			else if (Debuger.EnableLog)
			{
				Debuger.LogError("slotIndex < 0");
			}
		}
	}

	private int GetEquipLianZhao(TAOLU_TYPE _taoluType, int _slotIndex)
	{
		return equipLianZhaoDic[(int)_taoluType][_slotIndex];
	}

	public int GetEquipLianZhaoIndex(int nodeId)
	{
		int result = -1;
		LianZhao_node infoById = LianZhao_node.GetInfoById(nodeId);
		if (infoById == null)
		{
			return result;
		}
		if (equipLianZhaoDic[infoById.taoluType].Contains(nodeId))
		{
			result = equipLianZhaoDic[infoById.taoluType].ToList().IndexOf(nodeId);
		}
		return result;
	}

	public List<WordEntryItem> CreateOrWashWordEntry(int nodeId)
	{
		List<WordEntryItem> list = new List<WordEntryItem>();
		LianZhao_node infoById = LianZhao_node.GetInfoById(nodeId);
		list = WordEntryLooter.Instance.LootEntryByGroup(WorldManager.Instance.m_PlayerEntity, infoById.wordentrygroup, infoById.wordentrycount, WordEntryLooter.CreateHighWordEntryType.LianZhao, -1L);
		m_DirWordEntry[nodeId] = list;
		return list;
	}

	public List<WordEntryItem> GetWordEntry(int nodeId)
	{
		if (m_DirWordEntry.ContainsKey(nodeId))
		{
			return m_DirWordEntry[nodeId];
		}
		return CreateOrWashWordEntry(nodeId);
	}

	public List<NodeAttriItemData> GetAttri(int nodeId, bool mbXiLian, bool mbNeedCreateNew = true)
	{
		List<NodeAttriItemData> list = new List<NodeAttriItemData>();
		if (LianZhao_node.GetInfoById(nodeId) == null)
		{
			return list;
		}
		if (!m_DirAttri.ContainsKey(nodeId))
		{
			if (mbNeedCreateNew)
			{
				list = GetAttriNew(nodeId, mbXiLian);
				m_DirAttri.Add(nodeId, list);
			}
			return list;
		}
		return m_DirAttri[nodeId];
	}

	private List<NodeAttriItemData> GetAttriNew(int nodeId, bool mbXiLian)
	{
		List<NodeAttriItemData> list = new List<NodeAttriItemData>();
		Dictionary<AttriType, int> attriDicByGroupId = LianZhao_node.GetAttriDicByGroupId(nodeId, mbXiLian, WorldManager.Instance.IsPlayer(m_UnitEntity.guid));
		if (attriDicByGroupId != null)
		{
			foreach (KeyValuePair<AttriType, int> item in attriDicByGroupId)
			{
				NodeAttriItemData nodeAttriItemData = new NodeAttriItemData();
				nodeAttriItemData.attriType = item.Key;
				nodeAttriItemData.value = item.Value;
				list.Add(nodeAttriItemData);
			}
		}
		return list;
	}

	public bool IsNodeGroupActive(int nodeGroup)
	{
		return m_DirActiveNode.ContainsKey(nodeGroup);
	}

	public bool IsNodeActive(int nodeId)
	{
		foreach (KeyValuePair<int, int> item in m_DirActiveNode)
		{
			if (item.Value == nodeId)
			{
				return true;
			}
		}
		return false;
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

	public List<LianZhao_graph> GetGraphProtoList(int group)
	{
		List<LianZhao_graph> list = new List<LianZhao_graph>();
		foreach (KeyValuePair<int, LianZhao_graph> mTemplate in LianZhao_graph.mTemplateList)
		{
			if (mTemplate.Value.group == group)
			{
				list.Add(mTemplate.Value);
			}
		}
		return list;
	}

	private bool IsAllParentNodeActived(int nodeGroup)
	{
		foreach (KeyValuePair<int, LianZhao_graph> mTemplate in LianZhao_graph.mTemplateList)
		{
			if (mTemplate.Value.endNodeGroup == nodeGroup && !m_DirActiveNode.ContainsKey(mTemplate.Value.startNodeGroup))
			{
				return false;
			}
		}
		return true;
	}

	public bool UpGradeNode(int nodeGroup, bool bCheck = false, bool bForceUpdate = false, bool bCost = true, bool showTip = false)
	{
		if (!bForceUpdate && !IsAllParentNodeActived(nodeGroup))
		{
			return false;
		}
		int num = -1;
		int num2 = -1;
		if (m_DirActiveNode.ContainsKey(nodeGroup))
		{
			return true;
		}
		num = -1;
		LianZhao_node infoLevelOne = LianZhao_node.GetInfoLevelOne(nodeGroup);
		if (infoLevelOne != null)
		{
			num2 = infoLevelOne.id;
		}
		LianZhao_node.GetInfoById(num);
		LianZhao_node infoById = LianZhao_node.GetInfoById(num2);
		if (infoById == null)
		{
			return false;
		}
		if (!bForceUpdate || (bForceUpdate && bCost))
		{
			if (infoById.needActiveGanWu > WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.GanWu))
			{
				if (showTip)
				{
					Tools.ShowItemUsedPop(LocalString.noganwu);
				}
				return false;
			}
			foreach (KeyValuePair<int, int> item in infoById.needActiveItemDic)
			{
				if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(item.Key) < item.Value)
				{
					if (showTip)
					{
						Tools.ShowItemUsedPop(LocalString.noitem2);
					}
					return false;
				}
			}
			if (infoById.strActiveCondition != null && !AnswerViewNew.IsMatchMultCondition(infoById.strActiveCondition, null))
			{
				if (showTip)
				{
					Tools.ShowItemUsedPop(LocalString.nocondition);
				}
				return false;
			}
		}
		if (bCheck)
		{
			return true;
		}
		DebugManager.ExDebugLog("willActiveNodeId " + num2);
		m_DirActiveNode[nodeGroup] = num2;
		if (!bForceUpdate || (bForceUpdate && bCost))
		{
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.GanWu, -infoById.needActiveGanWu, mbShowMsg: false);
			foreach (KeyValuePair<int, int> item2 in infoById.needActiveItemDic)
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(item2.Key, item2.Value);
			}
		}
		if (m_DirActiveNode.ContainsKey(nodeGroup) && m_DirActiveNode[nodeGroup] == num2)
		{
			WorldManager.Instance.m_PlayerEntity.m_WordEntryManager.ReCalWordEntry();
		}
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.SetDirty();
		MPEventArgs args = new MPEventArgs(MPETypes.UPDATE_BAGPART_VIEW);
		MPEventManager.Instance.AddNewEvent(args);
		if (showTip)
		{
			Tools.ShowItemUsedPop(LocalString.xiuliansuccess);
		}
		return true;
	}

	public bool XiuLianNew(int nodeGroup, bool isCheck = false, bool isForce = false)
	{
		int num = m_DirActiveNode[nodeGroup];
		LianZhao_node infoById = LianZhao_node.GetInfoById(num);
		if (!isForce)
		{
			if (infoById.needXiulianGanWu > WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.GanWu))
			{
				if (isCheck)
				{
					return false;
				}
				Tools.ShowItemUsedPop(LocalString.noganwu2);
				return false;
			}
			if (infoById.strXiuLianCondition != null && !AnswerViewNew.IsMatchMultCondition(infoById.strXiuLianCondition, null))
			{
				if (isCheck)
				{
					return false;
				}
				Tools.ShowItemUsedPop(LocalString.nocondition2);
				return false;
			}
		}
		if (isCheck)
		{
			return true;
		}
		int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.QiYi);
		int num2 = Mathf.RoundToInt(WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.WanZhongXiLianXiaoHaoReduce, attriResult) * (float)infoById.needXiulianGanWu);
		int num3 = infoById.needXiulianGanWu - num2;
		if (num3 <= 0)
		{
			num3 = 0;
		}
		if (num3 > 0)
		{
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.GanWu, -num3, mbShowMsg: false);
		}
		if (UnityEngine.Random.Range(0, 100) <= GetNodeSuccessRate(num, new List<Item>()))
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log("洗练成功 " + num);
			}
			CreateOrWashWordEntry(num);
			WorldManager.Instance.m_PlayerEntity.m_WordEntryManager.ReCalWordEntry();
			Tools.ShowItemUsedPop(LocalString.xiliansuccess);
			return true;
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("洗练失败 " + num);
		}
		Tools.ShowItemUsedPop(LocalString.xilianfail);
		return false;
	}

	public bool Xiulian(int nodeGroup, bool showTip, List<Item> assisantItemList, Action<List<Item>> onRemoveItem)
	{
		int num = -1;
		if (m_DirActiveNode.ContainsKey(nodeGroup))
		{
			num = m_DirActiveNode[nodeGroup];
			_ = LianZhao_node.GetInfoById(num)?.nextid;
		}
		else
		{
			num = -1;
			_ = LianZhao_node.GetInfoLevelOne(nodeGroup)?.id;
		}
		ItemStorage itemStorage = WorldManager.Instance.m_PlayerEntity.m_itemStorage;
		if (UnityEngine.Random.Range(0, 100) <= GetNodeSuccessRate(num, assisantItemList))
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log("修炼 成功 " + num);
			}
			CreateOrWashWordEntry(num);
			List<Item> list = new List<Item>();
			for (int i = 0; i < assisantItemList.Count; i++)
			{
				Item item = assisantItemList[i];
				if (item != null)
				{
					itemStorage.RemoveItem(item.m_pProtoId, 1);
					if (itemStorage.GetItemCount(item.m_pProtoId) <= 0)
					{
						list.Add(null);
					}
					else
					{
						list.Add(item);
					}
				}
				else
				{
					list.Add(null);
				}
			}
			onRemoveItem?.Invoke(list);
			if (showTip)
			{
				Tools.ShowItemUsedPop(LocalString.xiuliansuccess);
			}
		}
		else if (showTip)
		{
			Tools.ShowItemUsedPop(LocalString.xiulianfail);
		}
		return true;
	}

	public int GetNodeId(int nodeGroup)
	{
		if (m_DirActiveNode.ContainsKey(nodeGroup))
		{
			return m_DirActiveNode[nodeGroup];
		}
		return LianZhao_node.GetInfoLevelOne(nodeGroup)?.id ?? (-1);
	}

	public int GetOriginNodeId(int nodeGroup)
	{
		return LianZhao_node.GetInfoLevelOne(nodeGroup)?.id ?? (-1);
	}

	public List<LianZhao_node> GetPreLevelNodeList(int graphGroup, int nodeGroupId)
	{
		List<LianZhao_node> list = new List<LianZhao_node>();
		if (!m_DirActiveNode.ContainsKey(nodeGroupId))
		{
			return list;
		}
		LianZhao_node infoById = LianZhao_node.GetInfoById(m_DirActiveNode[nodeGroupId]);
		if (infoById == null)
		{
			return list;
		}
		foreach (KeyValuePair<int, LianZhao_node> mTemplate in LianZhao_node.mTemplateList)
		{
			if (mTemplate.Value.groupId == nodeGroupId && mTemplate.Value.level <= infoById.level)
			{
				list.Add(mTemplate.Value);
			}
		}
		return list;
	}

	public List<LianZhao_node> GetClassifyNodeList(int graphGroup)
	{
		List<LianZhao_node> list = new List<LianZhao_node>();
		if (LianZhao_graph.allNodeInfoDic.ContainsKey(graphGroup))
		{
			List<int> list2 = new List<int>();
			foreach (LianZhaoNodeInfo item in LianZhao_graph.allNodeInfoDic[graphGroup])
			{
				if (item != null && !list2.Contains(item.nodeGroupId))
				{
					list2.Add(item.nodeGroupId);
				}
			}
			foreach (int item2 in list2)
			{
				LianZhao_node infoById = LianZhao_node.GetInfoById(GetNodeId(item2));
				if (infoById != null)
				{
					list.Add(infoById);
				}
			}
		}
		return list;
	}

	public List<NodeAttriItemData> GetZhaoshiQianShiNameDatas(int lianzhaoNodeId)
	{
		List<NodeAttriItemData> list = new List<NodeAttriItemData>();
		LianZhaoNodeInfo lianZhaoNodeInfo = null;
		foreach (KeyValuePair<int, List<LianZhaoNodeInfo>> item in LianZhao_graph.allNodeInfoDic)
		{
			lianZhaoNodeInfo = item.Value.Where((LianZhaoNodeInfo e) => e.nodeId == lianzhaoNodeId).FirstOrDefault();
			if (lianZhaoNodeInfo != null)
			{
				break;
			}
		}
		if (lianZhaoNodeInfo == null)
		{
			return new List<NodeAttriItemData>();
		}
		foreach (LianZhaoNodeInfo parent in lianZhaoNodeInfo.parentList)
		{
			int? num = LianZhao_node.GetInfoLevelOne(parent.nodeGroupId)?.nameId;
			if (num.HasValue)
			{
				list.Add(new NodeAttriItemData
				{
					name_NOS = Stringlang.GetStr(num.Value)
				});
			}
		}
		return list;
	}

	public int GetNodeSuccessRate(int nodeId, List<Item> itemList)
	{
		int result = 0;
		LianZhao_node infoById = LianZhao_node.GetInfoById(nodeId);
		if (infoById == null)
		{
			return result;
		}
		result = infoById.xiulianrate;
		for (int i = 0; i < itemList.Count; i++)
		{
			if (itemList[i] != null)
			{
				Item item = itemList[i];
				result += Tools.GetItemMiscvalue2Int(item.GetItemPro().miscvalue2);
			}
		}
		return Mathf.Clamp(result, 0, 100);
	}

	public void Save(JsonWriterWrap data)
	{
		if (m_DirActiveNode != null && m_DirActiveNode.Count != 0)
		{
			data.WritePropertyJson("lzactive", m_DirActiveNode);
		}
		if (m_DirAttri != null && m_DirAttri.Count != 0)
		{
			data.WritePropertyJson("lzatt", m_DirAttri);
		}
		if (m_DirWordEntry != null && m_DirWordEntry.Count != 0)
		{
			data.WritePropertyJson("lzword", m_DirWordEntry);
		}
		if (equipLianZhaoDic != null && equipLianZhaoDic.Count != 0)
		{
			data.WritePropertyJson("lzequip", equipLianZhaoDic);
		}
	}

	public void Load(JsonData data)
	{
		if (data.Keys.Contains("lzactive"))
		{
			m_DirActiveNode = JsonMapper.ToObject<Dictionary<int, int>>(data["lzactive"].ToString());
		}
		if (data.Keys.Contains("lzatt"))
		{
			m_DirAttri = JsonMapper.ToObject<Dictionary<int, List<NodeAttriItemData>>>(data["lzatt"].ToString());
		}
		if (data.Keys.Contains("lzword"))
		{
			m_DirWordEntry = JsonMapper.ToObject<Dictionary<int, List<WordEntryItem>>>(data["lzword"].ToString());
		}
		if (!data.Keys.Contains("lzequip"))
		{
			return;
		}
		foreach (KeyValuePair<int, int[]> item in JsonMapper.ToObject<Dictionary<int, int[]>>(data["lzequip"].ToString()))
		{
			if (equipLianZhaoDic.ContainsKey(item.Key))
			{
				equipLianZhaoDic[item.Key] = item.Value;
			}
		}
	}
}
