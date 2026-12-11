using System.Collections.Generic;
using DG.Tweening;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class NodeItmSlotNew : UIItemSlot
{
	public MiJiBookView miJiBookView;

	public GraphNodeView graphNodeView;

	public Image icon;

	public GameObject line;

	public GameObject lineliang;

	public MiJiNodeInfo nodeInfo;

	public MiJi_node m_NodePro;

	private List<GameObject> lstLine = new List<GameObject>();

	private List<GameObject> lstLineLiang = new List<GameObject>();

	private float widhtSpell = 31f;

	private List<CondResult> condResultsList = new List<CondResult>();

	public GameObject gbAssisant;

	public UIItemGrid grid_assisant;

	private NpcEntity m_Entity;

	private MiJiGraphMgr m_MiJiGraph;

	protected override void OnReset()
	{
		base.OnReset();
		nodeInfo = GetItemData<MiJiNodeInfo>();
		if (LearnViewNew.Instance.isShowNpc)
		{
			m_Entity = LearnViewNew.Instance.npcEntity;
			m_MiJiGraph = LearnViewNew.Instance.npcEntity.m_MiJiMgr.m_graphMgr;
		}
		else
		{
			m_Entity = WorldManager.Instance.m_PlayerEntity;
			m_MiJiGraph = WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr;
		}
		if (nodeInfo != null)
		{
			base.gameObject.transform.localPosition = nodeInfo.pos;
			nodeInfo.nodeId = m_MiJiGraph.GetNodeId(nodeInfo.nodeGroupId);
			base.gameObject.name = nIndex + "_" + nodeInfo.nodeId + "_" + nodeInfo.nodeGroupId;
			bool active = m_MiJiGraph.IsNodeCanShow(nodeInfo.nodeId);
			base.gameObject.SetActive(active);
			m_NodePro = MiJi_node.GetInfoById(nodeInfo.nodeId);
			if (m_NodePro == null)
			{
				return;
			}
			bool active2 = m_MiJiGraph.IsNodeActive(nodeInfo.nodeId);
			MiJi_node_type type = (MiJi_node_type)m_NodePro.type;
			if (type == MiJi_node_type.None || type == MiJi_node_type.Buff)
			{
				icon.gameObject.SetActive(active2);
			}
			line.gameObject.SetActive(value: false);
			lineliang.gameObject.SetActive(value: false);
			for (int i = 0; i < lstLine.Count; i++)
			{
				Object.Destroy(lstLine[i].gameObject);
			}
			lstLine.Clear();
			for (int j = 0; j < lstLineLiang.Count; j++)
			{
				Object.Destroy(lstLineLiang[j].gameObject);
			}
			lstLineLiang.Clear();
			List<MiJiNodeInfo> childList = nodeInfo.childList;
			for (int k = 0; k < childList.Count; k++)
			{
				childList[k].nodeId = m_MiJiGraph.GetNodeId(childList[k].nodeGroupId);
				if (m_MiJiGraph.IsNodeCanShow(childList[k].nodeId))
				{
					bool active3 = m_MiJiGraph.IsNodeActive(childList[k].nodeId);
					GameObject prefab = line;
					GameObject prefab2 = lineliang;
					GameObject gameObject = UnityHelper.AddChild(base.gameObject, prefab);
					GameObject gameObject2 = UnityHelper.AddChild(base.gameObject, prefab2);
					Vector3 normalized = (childList[k].pos - nodeInfo.pos).normalized;
					gameObject.transform.localPosition = normalized * widhtSpell;
					gameObject2.transform.localPosition = normalized * widhtSpell;
					float num = (base.transform.localPosition - childList[k].pos).magnitude;
					gameObject.transform.localRotation = Quaternion.FromToRotation(Vector3.right, normalized);
					gameObject2.transform.localRotation = Quaternion.FromToRotation(Vector3.right, normalized);
					gameObject.transform.SetAsFirstSibling();
					gameObject2.transform.SetAsFirstSibling();
					gameObject.SetActive(value: true);
					gameObject2.SetActive(active3);
					MiJi_node infoById = MiJi_node.GetInfoById(m_MiJiGraph.GetNodeId(childList[k].nodeGroupId));
					if (infoById != null && infoById.type != 2)
					{
						num = num - widhtSpell - gameObject.transform.localPosition.magnitude;
					}
					gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(num, 12f);
					lstLine.Add(gameObject);
					gameObject2.GetComponent<RectTransform>().sizeDelta = new Vector2(num, 12f);
					lstLineLiang.Add(gameObject2);
				}
			}
		}
		gbAssisant.SetActive(value: false);
		gbAssisant.GetComponent<RectTransform>().localScale = Vector3.zero;
	}

	protected override void OnSelected()
	{
		if (base.IsSelected)
		{
			return;
		}
		base.OnSelected();
		if (!(graphNodeView == null) && m_NodePro != null)
		{
			RefreshAssistant();
			if (graphNodeView != null)
			{
				graphNodeView.ShowNodeInfo(graphNodeView, nodeInfo);
			}
			DoTweenAssiant(mbShow: true);
			NodeItmSlotNew nodeItmSlotNew = mItemGrid.LastSelectItem as NodeItmSlotNew;
			if (nodeItmSlotNew != null && nodeItmSlotNew != this)
			{
				nodeItmSlotNew.DoTweenAssiant(mbShow: false);
			}
		}
	}

	private void RefreshAssistant()
	{
		bool flag = m_MiJiGraph.IsNodeActive(nodeInfo.nodeId);
		MiJi_node_type type = (MiJi_node_type)m_NodePro.type;
		if ((type != MiJi_node_type.None && type != MiJi_node_type.Buff) || !(graphNodeView != null))
		{
			return;
		}
		List<WordEntryItem> wordEntry = m_MiJiGraph.GetWordEntry(m_NodePro.id, new List<Item>());
		MiJiSpellView miJiSpellView = GetMiJiSpellView();
		if (!flag)
		{
			List<UIItemData> list = new List<UIItemData>();
			for (int i = 0; i < 4; i++)
			{
				UIItemData item = new UIItemData();
				list.Add(item);
			}
			graphNodeView.gridGulingSpell.DataProvider = list;
			LayoutRebuilder.ForceRebuildLayoutImmediate(graphNodeView.gridGulingSpell.GetComponent<RectTransform>());
			List<UIItemData> list2 = new List<UIItemData>();
			for (int j = 0; j < graphNodeView.assisantItemList.Length; j++)
			{
				ChooseItemData chooseItemData = new ChooseItemData();
				chooseItemData.item = graphNodeView.assisantItemList[j];
				chooseItemData.assisantType = (AssisantType)j;
				chooseItemData.chooseItemFromType = ChooseItemFromType.MiJi;
				chooseItemData.misValue1 = m_NodePro.id;
				if (miJiSpellView != null && miJiSpellView.spellPrototype != null)
				{
					chooseItemData.qianliMax = miJiSpellView.spellPrototype.m_QianLi;
				}
				list2.Add(chooseItemData);
			}
			grid_assisant.DataProvider = list2;
			return;
		}
		graphNodeView.gridGulingSpell.DataProvider = GetItemAttrDatas(wordEntry);
		LayoutRebuilder.ForceRebuildLayoutImmediate(graphNodeView.gridGulingSpell.GetComponent<RectTransform>());
		List<UIItemData> list3 = new List<UIItemData>();
		for (int k = 0; k < graphNodeView.assisantItemList.Length; k++)
		{
			ChooseItemData chooseItemData2 = new ChooseItemData();
			chooseItemData2.item = graphNodeView.assisantItemList[k];
			chooseItemData2.assisantType = (AssisantType)k;
			chooseItemData2.chooseItemFromType = ChooseItemFromType.MiJi;
			chooseItemData2.misValue1 = m_NodePro.id;
			if (miJiSpellView != null && miJiSpellView.spellPrototype != null)
			{
				chooseItemData2.qianliMax = miJiSpellView.spellPrototype.m_QianLi;
			}
			list3.Add(chooseItemData2);
		}
		grid_assisant.DataProvider = list3;
	}

	public void DoTweenAssiant(bool mbShow)
	{
		if (!(gbAssisant == null))
		{
			Sequence s = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
			Tweener t;
			if (mbShow)
			{
				gbAssisant.SetActive(value: true);
				t = gbAssisant.GetComponent<RectTransform>().DOScale(1f, 0.8f);
			}
			else
			{
				t = gbAssisant.GetComponent<RectTransform>().DOScale(0f, 0.8f);
			}
			s.Append(t);
		}
	}

	public void OnClickChongJi()
	{
		if (nodeInfo == null)
		{
			return;
		}
		bool num = m_MiJiGraph.UpGradeNode(nodeInfo.graphGroupId, nodeInfo.nodeGroupId);
		graphNodeView.RefreshFuLingAndGuLing(nodeInfo);
		if (!num)
		{
			return;
		}
		long nodeId = m_MiJiGraph.GetNodeId(nodeInfo.nodeGroupId);
		MiJiSpellView miJiSpellView = GetMiJiSpellView();
		if (miJiSpellView != null)
		{
			if (nIndex == 0)
			{
				miJiSpellView.OnClickLingWu();
			}
			long id = miJiSpellView.spellPrototype.id;
			m_MiJiGraph.UpGradeNodeAddEffect(id, nodeId);
			if (miJiSpellView.curMiJiPage.type == 3)
			{
				m_MiJiGraph.GetAttri(id, mbNeedCreateNew: true);
				m_Entity.m_AttriManager.SetDirty();
			}
			if (m_Entity.m_SpellManager.GetEquipSpellIndex(m_Entity.m_SpellManager.curTaoluType, miJiSpellView.spellPrototype) != -1 && miJiSpellView.spellPrototype.spellType == 2)
			{
				m_Entity.m_SpellManager.OnCurUseXinfaChange(new List<long> { id }, new List<long> { id });
				m_Entity.m_SpellManager.EventNotifyEquipSpell(SpellType.ST_GONGTI, m_Entity.m_SpellManager.curTaoluType);
			}
		}
		Dirty(isRightNow: true);
		OnSelected();
		RefreshAssistant();
		MPEventArgs e = new MPEventArgs(MPETypes.MJ_REFRESH_LEFTNEXT);
		e.Params.Add((int)graphNodeView.curNodePageNameType);
		e.Params.Add((int)graphNodeView.targerNodeInfoPageNameType);
		MPEventManager.Instance.AddNewEvent(e);
	}

	private MiJiSpellView GetMiJiSpellView()
	{
		MiJiSpellView result = null;
		if (graphNodeView != null)
		{
			if (graphNodeView.curNodePageNameType == PageNameType.RightNext && graphNodeView.targerNodeInfoPageNameType == PageNameType.LeftNext)
			{
				result = graphNodeView.miJiSpellViewLeftNext;
			}
			else if (graphNodeView.curNodePageNameType == PageNameType.Left && graphNodeView.targerNodeInfoPageNameType == PageNameType.LeftNext)
			{
				result = graphNodeView.miJiSpellViewLeftNext;
			}
			else if (graphNodeView.curNodePageNameType == PageNameType.RightNext && graphNodeView.targerNodeInfoPageNameType == PageNameType.Right)
			{
				result = graphNodeView.miJiSpellViewRight;
			}
		}
		return result;
	}

	public void OnClickXiLian()
	{
		if (m_NodePro == null)
		{
			return;
		}
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.GanWu, -MiJi_node.GetXiLianNeedGanWu(m_NodePro.id, mbCalConsumeReduce: false), mbShowMsg: false);
		foreach (KeyValuePair<long, int> item in m_NodePro.needItemDicXiLian)
		{
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(item.Key, item.Value);
		}
		m_Entity.m_WordEntryManager.ReCalWordEntry();
		if (graphNodeView != null)
		{
			if (graphNodeView.curNodePageNameType == PageNameType.RightNext && graphNodeView.targerNodeInfoPageNameType == PageNameType.LeftNext)
			{
				graphNodeView.ShowNodeInfo(graphNodeView, nodeInfo);
			}
			else if (graphNodeView.curNodePageNameType == PageNameType.Left && graphNodeView.targerNodeInfoPageNameType == PageNameType.LeftNext)
			{
				graphNodeView.ShowNodeInfo(graphNodeView, nodeInfo);
			}
			else if (graphNodeView.curNodePageNameType == PageNameType.RightNext && graphNodeView.targerNodeInfoPageNameType == PageNameType.Right)
			{
				graphNodeView.ShowNodeInfo(graphNodeView, nodeInfo);
			}
			graphNodeView.RefreshFuLingAndGuLing(nodeInfo);
		}
		List<WordEntryItem> list = new List<WordEntryItem>();
		list = m_MiJiGraph.GetWordEntry(m_NodePro.id, new List<Item>());
		graphNodeView.gridGulingSpell.DataProvider = GetItemAttrDatas(list);
		LayoutRebuilder.ForceRebuildLayoutImmediate(graphNodeView.gridGulingSpell.GetComponent<RectTransform>());
		MPEventArgs args = new MPEventArgs(MPETypes.UPDATE_BAGPART_VIEW);
		MPEventManager.Instance.AddNewEvent(args);
		OnSelected();
		RefreshAssistant();
	}

	private List<UIItemData> GetItemAttrDatas(List<WordEntryItem> JingMaiAttriItemDatas)
	{
		List<UIItemData> list = new List<UIItemData>();
		foreach (WordEntryItem JingMaiAttriItemData in JingMaiAttriItemDatas)
		{
			list.Add(JingMaiAttriItemData);
		}
		return list;
	}
}
