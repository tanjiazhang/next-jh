using System.Collections.Generic;
using System.Linq;
using LitJson;
using SweetPotato;
using UnityEngine;

public class QingGongGraphMgr
{
	[MemoryInclude(false)]
	private NpcEntity m_UnitEntity;

	public Dictionary<int, int> m_DirActiveNode = new Dictionary<int, int>();

	private List<int> m_HideNode = new List<int>();

	public Dictionary<int, List<WordEntryItem>> m_DirWordEntry = new Dictionary<int, List<WordEntryItem>>();

	public Dictionary<int, float> m_QingGongCd = new Dictionary<int, float>();

	private List<int> _needRemoveCdKeys = new List<int>();

	// 轻身功 CD 模式开关：false=原版每次使用都进 CD；true=累计 3 次才进 CD。
	public static bool s_QingShenGongCountMode = true;

	private const int QingShenGongGroup = 109;

	private const int QingShenGongMaxCount = 3;

	private int m_QingShenUseCount;

	// 当期累计窗口的起点（第一次使用时记录，后续使用不刷新）。
	private float m_QingShenWindowStart = -1f;

	public QingGongGraphMgr(NpcEntity unitEntity)
	{
		m_UnitEntity = unitEntity;
	}

	public void ManagerUpdate()
	{
		if (m_QingGongCd == null || m_QingGongCd.Count <= 0)
		{
			return;
		}
		_needRemoveCdKeys.Clear();
		foreach (int key in m_QingGongCd.Keys)
		{
			if (m_QingGongCd[key] <= Time.realtimeSinceStartup)
			{
				_needRemoveCdKeys.Add(key);
			}
		}
		if (_needRemoveCdKeys.Count <= 0)
		{
			return;
		}
		foreach (int needRemoveCdKey in _needRemoveCdKeys)
		{
			m_QingGongCd.Remove(needRemoveCdKey);
			QingGong_node infoById = QingGong_node.GetInfoById(needRemoveCdKey);
			if (infoById != null)
			{
				CommonTipView.Instance.ShowQingGongCDFinished(infoById);
			}
		}
		MPEventManager.Instance.AddNewEventSingle(MPETypes.UPDATE_HEADBUFF);
	}

	public float GetQingShenCD(int nodeId)
	{
		m_QingGongCd.TryGetValue(nodeId, out var value);
		return value - Time.realtimeSinceStartup;
	}

	private bool TryGetQingShenGongNode(int nodeId, out QingGong_node node)
	{
		node = QingGong_node.GetInfoById(nodeId);
		return node != null && node.groupId == QingShenGongGroup && node.cd > 0;
	}

	public bool IsInCoolDown(int nodeId)
	{
		if (s_QingShenGongCountMode && m_QingShenUseCount > 0)
		{
			QingGong_node node;
			if (TryGetQingShenGongNode(nodeId, out node) && Time.realtimeSinceStartup - m_QingShenWindowStart > (float)node.cd / 1000f)
			{
				m_QingShenUseCount = 0;
				m_QingShenWindowStart = -1f;
			}
		}
		if (m_QingGongCd.TryGetValue(nodeId, out var value) && value - Time.realtimeSinceStartup > 0f)
		{
			return true;
		}
		return false;
	}

	public void OnUseQingGong(int nodeId)
	{
		QingGong_node infoById = QingGong_node.GetInfoById(nodeId);
		if (infoById != null && infoById.cd > 0)
		{
			float cdSeconds = (float)infoById.cd / 1000f;
			float remaining = cdSeconds;
			if (s_QingShenGongCountMode && infoById.groupId == QingShenGongGroup)
			{
				if (m_QingShenUseCount == 0)
				{
					m_QingShenWindowStart = Time.realtimeSinceStartup;
				}
				m_QingShenUseCount++;
				if (m_QingShenUseCount < QingShenGongMaxCount)
				{
					return;
				}
				// 第 3 次只冷却本周期剩余时间，而不是重新计一个完整 CD
				remaining = cdSeconds - (Time.realtimeSinceStartup - m_QingShenWindowStart);
				m_QingShenUseCount = 0;
				m_QingShenWindowStart = -1f;
			}
			if (remaining < 0f)
			{
				remaining = 0f;
			}
			m_QingGongCd[infoById.id] = remaining + Time.realtimeSinceStartup;
			MPEventManager.Instance.AddNewEventSingle(MPETypes.UPDATE_HEADBUFF);
		}
	}

	public List<WordEntryItem> CreateOrWashWordEntry(int nodeId)
	{
		List<WordEntryItem> list = new List<WordEntryItem>();
		QingGong_node infoById = QingGong_node.GetInfoById(nodeId);
		list = WordEntryLooter.Instance.LootEntryByGroup(WorldManager.Instance.m_PlayerEntity, infoById.wordentrygroup, infoById.wordentrycount, WordEntryLooter.CreateHighWordEntryType.QingGong, -1L);
		m_DirWordEntry.Add(nodeId, list);
		return list;
	}

	public List<WordEntryItem> WashWordEntry(int nodeId)
	{
		QingGong_node infoById = QingGong_node.GetInfoById(nodeId);
		if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.GanWu) < infoById.refreshGanWu)
		{
			return new List<WordEntryItem>();
		}
		List<WordEntryItem> list = new List<WordEntryItem>();
		list = WordEntryLooter.Instance.LootEntryByGroup(WorldManager.Instance.m_PlayerEntity, infoById.wordentrygroup, infoById.wordentrycount, WordEntryLooter.CreateHighWordEntryType.QingGong, -1L);
		m_DirWordEntry.Remove(nodeId);
		m_DirWordEntry.Add(nodeId, list);
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.GanWu, -infoById.refreshGanWu, mbShowMsg: false);
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.SetDirty();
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

	public void RemoveWordEntry(int nodeId)
	{
		if (m_DirWordEntry.ContainsKey(nodeId))
		{
			m_DirWordEntry.Remove(nodeId);
		}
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

	public List<QingGong_graph> GetGraphProtoList(int group)
	{
		List<QingGong_graph> list = new List<QingGong_graph>();
		foreach (KeyValuePair<int, QingGong_graph> mTemplate in QingGong_graph.mTemplateList)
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
		foreach (KeyValuePair<int, QingGong_graph> mTemplate in QingGong_graph.mTemplateList)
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
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, QingGong_graph> mTemplate in QingGong_graph.mTemplateList)
		{
			if (mTemplate.Value.group == graphGroup)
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

	public bool UpGradeNode(int nodeGroup, bool bCheck = false, bool bForceUpdate = false, bool bForceFromScript = false, bool showTip = true)
	{
		if (!bForceUpdate && !IsAllParentNodeActived(nodeGroup))
		{
			if (!bCheck)
			{
				(HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.cantstudy);
			}
			return false;
		}
		int num = -1;
		int num2 = -1;
		if (m_DirActiveNode.ContainsKey(nodeGroup))
		{
			num = m_DirActiveNode[nodeGroup];
			QingGong_node infoById = QingGong_node.GetInfoById(num);
			if (infoById != null)
			{
				num2 = infoById.nextid;
			}
		}
		else
		{
			num = -1;
			QingGong_node infoLevelOne = QingGong_node.GetInfoLevelOne(nodeGroup);
			if (infoLevelOne != null)
			{
				num2 = infoLevelOne.id;
			}
		}
		QingGong_node infoById2 = QingGong_node.GetInfoById(num);
		QingGong_node infoById3 = QingGong_node.GetInfoById(num2);
		if (infoById3 == null)
		{
			return false;
		}
		if (!bForceUpdate || (bForceUpdate && !bForceFromScript))
		{
			if (infoById3.needGanWu > WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.GanWu))
			{
				if (!bCheck)
				{
					(HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.noganwu3);
				}
				return false;
			}
			foreach (KeyValuePair<int, int> item in infoById3.needItemDic)
			{
				if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(item.Key) < item.Value)
				{
					if (!bCheck)
					{
						(HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(string.Format(LocalString.noitem4, ItemPrototype.GetNameStr(item.Key)));
					}
					return false;
				}
			}
		}
		if (infoById3.strActiveCondition != null && !AnswerViewNew.IsMatchMultCondition(infoById3.strActiveCondition, null))
		{
			if (!bCheck)
			{
				(HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.noqinggong);
			}
			return false;
		}
		if (bCheck)
		{
			return true;
		}
		DebugManager.ExDebugLog("willActiveNodeId " + num2);
		m_DirActiveNode[nodeGroup] = num2;
		if (!bForceUpdate || (bForceUpdate && !bForceFromScript))
		{
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.GanWu, -infoById3.needGanWu, mbShowMsg: false);
			foreach (KeyValuePair<int, int> item2 in infoById3.needItemDic)
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(item2.Key, item2.Value);
			}
		}
		int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldQingGong);
		int num3 = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.QingGongMax) - attriResult;
		if (infoById2 != null && infoById2.nextid == infoById3.id)
		{
			RemoveWordEntry(infoById2.id);
		}
		if (m_DirActiveNode.ContainsKey(nodeGroup) && m_DirActiveNode[nodeGroup] == num2)
		{
			GetWordEntry(num2);
			WorldManager.Instance.m_PlayerEntity.m_WordEntryManager.ReCalWordEntry();
		}
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.SetDirty();
		int attriResult2 = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.QingGongMax);
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.SetAttriField(AttriType.FieldQingGong, attriResult2 - num3, 0, attriResult2);
		MPEventArgs args = new MPEventArgs(MPETypes.UPDATE_BAGPART_VIEW);
		MPEventManager.Instance.AddNewEvent(args);
		if (!bCheck && showTip)
		{
			CommonTipView commonTipView = HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView;
			if (num == -1)
			{
				commonTipView.ItemUseResultPop.ShowPop(string.Format(LocalString.learnt7, QingGong_node.GetNameStr(num2)));
			}
			else
			{
				commonTipView.ItemUseResultPop.ShowPop(LocalString.improcesuccess);
			}
		}
		return true;
	}

	public QingGong_node GetActiveNodeByType(int type)
	{
		int groupIdByType = QingGong_node.GetGroupIdByType(type);
		if (groupIdByType == -1)
		{
			return null;
		}
		if (groupIdByType < 10000)
		{
			if (m_DirActiveNode.ContainsKey(groupIdByType))
			{
				return QingGong_node.GetInfoById(m_DirActiveNode[groupIdByType]);
			}
			return null;
		}
		return QingGong_node.GetInfoById(groupIdByType);
	}

	public QingGong_node GetNodeByType(int type)
	{
		return (from e in QingGong_node.mTemplateList
			select e.Value into e
			where e.type == type || e.type2List.Contains(type)
			select e).FirstOrDefault();
	}

	public int GetNodeId(int nodeGroup)
	{
		if (m_DirActiveNode.ContainsKey(nodeGroup))
		{
			return m_DirActiveNode[nodeGroup];
		}
		return QingGong_node.GetInfoLevelOne(nodeGroup)?.id ?? (-1);
	}

	public List<QingGong_node> GetPreLevelNodeList(int graphGroup, int nodeGroupId)
	{
		List<QingGong_node> list = new List<QingGong_node>();
		if (!m_DirActiveNode.ContainsKey(nodeGroupId))
		{
			return list;
		}
		QingGong_node infoById = QingGong_node.GetInfoById(m_DirActiveNode[nodeGroupId]);
		if (infoById == null)
		{
			return list;
		}
		foreach (KeyValuePair<int, QingGong_node> mTemplate in QingGong_node.mTemplateList)
		{
			if (mTemplate.Key < 10000 && mTemplate.Value.groupId == nodeGroupId && mTemplate.Value.level <= infoById.level)
			{
				list.Add(mTemplate.Value);
			}
		}
		return list;
	}

	public List<QingGong_node> GetClassifyNodeList(int graphGroup)
	{
		List<QingGong_node> list = new List<QingGong_node>();
		if (QingGong_graph.allNodeInfoDic.ContainsKey(graphGroup))
		{
			List<int> list2 = new List<int>();
			foreach (QingGongNodeInfo item in QingGong_graph.allNodeInfoDic[graphGroup])
			{
				if (item != null && !list2.Contains(item.nodeGroupId))
				{
					list2.Add(item.nodeGroupId);
				}
			}
			foreach (int item2 in list2)
			{
				QingGong_node infoById = QingGong_node.GetInfoById(GetNodeId(item2));
				if (infoById != null)
				{
					list.Add(infoById);
				}
			}
		}
		return list;
	}

	public void Save(JsonWriterWrap data)
	{
		if (m_DirActiveNode != null && m_DirActiveNode.Count != 0)
		{
			data.WritePropertyJson("qgactive", m_DirActiveNode);
		}
		if (m_DirWordEntry != null && m_DirWordEntry.Count != 0)
		{
			data.WritePropertyJson("qgword", m_DirWordEntry);
		}
	}

	public void Load(JsonData data)
	{
		if (data.Keys.Contains("qgactive"))
		{
			m_DirActiveNode = JsonMapper.ToObject<Dictionary<int, int>>(data["qgactive"].ToString());
		}
		if (data.Keys.Contains("qgword"))
		{
			m_DirWordEntry = JsonMapper.ToObject<Dictionary<int, List<WordEntryItem>>>(data["qgword"].ToString());
		}
	}
}
