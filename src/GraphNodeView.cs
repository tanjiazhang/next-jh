using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GraphNodeView : MonoBehaviour
{
	public PageNameType curNodePageNameType;

	public PageNameType targerNodeInfoPageNameType;

	public MiJiSpellView miJiSpellViewLeftNext;

	public MiJiSpellView miJiSpellViewRight;

	public GameObject gbPartSpell;

	public UIItemGrid gridGraphNodeSpell;

	public UIItemGrid gridGulingSpell;

	public GameObject gbMask;

	public GameObject gbUpNodePart;

	public UIItemGrid gridCur;

	public UIItemGrid gridNext;

	public GameObject gbBtnFinishChongJi;

	public GameObject gbBtnFinishXiLian;

	public MiJiPage lastMiJiPage;

	public MiJiPage curMiJiPage;

	private SpellPrototype spellPrototype;

	private long curGraphGroupId;

	private NodeItmSlotNew curSelectedNodeSlot;

	private MiJi_node m_talent_node;

	private bool mbXiLian;

	public TextMeshProUGUI title;

	public UIItemGrid gridCondition;

	public Button btnChongJi;

	public Button btnXiLian;

	private List<CondResult> condResultsList = new List<CondResult>();

	public TextMeshProUGUI m_costGanWu;

	private MiJi_node miJi_Node;

	public Item[] assisantItemList = new Item[3];

	private NpcEntity m_Entity
	{
		get
		{
			if (LearnViewNew.Instance != null && LearnViewNew.Instance.isShowNpc)
			{
				return LearnViewNew.Instance.npcEntity;
			}
			return WorldManager.Instance.m_PlayerEntity;
		}
	}

	public void OnOpen(MiJiPage _lastMiJiPage, MiJiPage _curMiJiPage, PageNameType _curNodePageNameType = PageNameType.None, PageNameType _targerNodeInfoPageNameType = PageNameType.None, bool isFromNpc = false)
	{
		if (_lastMiJiPage == null || _curMiJiPage == null)
		{
			return;
		}
		curNodePageNameType = _curNodePageNameType;
		targerNodeInfoPageNameType = _targerNodeInfoPageNameType;
		lastMiJiPage = _lastMiJiPage;
		curMiJiPage = _curMiJiPage;
		List<UIItemData> list = new List<UIItemData>();
		if (isFromNpc)
		{
			m_costGanWu.SetActivate(active: false);
			btnXiLian.SetActivate(active: false);
			btnChongJi.SetActivate(active: false);
			VirtualSpellPlayerSteal virtualSpellPlayerStealBySpellId = m_Entity.m_SpellManager.GetVirtualSpellPlayerStealBySpellId(_lastMiJiPage.misvalue);
			if (virtualSpellPlayerStealBySpellId == null)
			{
				return;
			}
			foreach (WordEntryItem wordEntry in virtualSpellPlayerStealBySpellId.m_WordEntryList)
			{
				if (wordEntry != null)
				{
					list.Add(wordEntry);
				}
			}
			gridGulingSpell.DataProvider = list;
			gridGraphNodeSpell.DataProvider = null;
		}
		else
		{
			m_costGanWu.SetActivate(active: true);
			btnXiLian.SetActivate(active: true);
			btnChongJi.SetActivate(active: true);
			curGraphGroupId = _curMiJiPage.misvalue;
			spellPrototype = SpellPrototype.GetSpellProtype(curGraphGroupId);
			if (spellPrototype == null)
			{
				return;
			}
			if (MiJi_graph.allNodeInfoDic.ContainsKey(curGraphGroupId))
			{
				foreach (MiJiNodeInfo item in MiJi_graph.allNodeInfoDic[curGraphGroupId])
				{
					if (item != null)
					{
						list.Add(item);
					}
				}
			}
			gridGraphNodeSpell.DataProvider = list;
		}
		gbPartSpell.SetActive(value: true);
		gbMask.SetActive(value: false);
		gbUpNodePart.SetActive(value: false);
		gbBtnFinishChongJi.SetActive(value: false);
		gbBtnFinishChongJi.GetComponent<Button>().onClick.RemoveAllListeners();
		gbBtnFinishChongJi.GetComponent<Button>().onClick.AddListener(OnClickFinish);
		gbBtnFinishXiLian.SetActive(value: false);
		gbBtnFinishXiLian.GetComponent<Button>().onClick.RemoveAllListeners();
		gbBtnFinishXiLian.GetComponent<Button>().onClick.AddListener(OnClickFinish);
		mbXiLian = false;
		gridGraphNodeSpell._OnSelect = null;
		UIItemGrid uIItemGrid = gridGraphNodeSpell;
		uIItemGrid._OnSelect = (UIItemGrid.OnSelect)Delegate.Combine(uIItemGrid._OnSelect, new UIItemGrid.OnSelect(OnNodeSelected));
		OnRefresh();
		gridGraphNodeSpell.ChooseFirst();
	}

	private void Update()
	{
		if (gbUpNodePart.activeSelf && Input.GetKey(KeyCode.Space))
		{
			OnClickFinish();
		}
	}

	private void OnNodeSelected(UIItemSlot selected)
	{
		curSelectedNodeSlot = selected as NodeItmSlotNew;
	}

	public void OnClickFinish()
	{
		AudioController.PlayBtn("system_tongyongdj");
		gbBtnFinishChongJi.SetActive(value: false);
		gbBtnFinishXiLian.SetActive(value: false);
		gbUpNodePart.SetActive(value: false);
		gbMask.SetActive(value: false);
		if (mbXiLian)
		{
			curSelectedNodeSlot.OnClickXiLian();
		}
		else
		{
			curSelectedNodeSlot.OnClickChongJi();
		}
		mbXiLian = false;
		MainViewSettings.X_Instance?.SetDisableInput(dis: false);
	}

	public void OnClickChongJi()
	{
		if (!(curSelectedNodeSlot == null))
		{
			ShowUpNodePart(_mbXiLian: false);
			LearnViewNew.Instance?.m_spellEditView?.m_CurSelectMiJiItemSlot?.Refresh();
		}
	}

	public void OnClickXiLian()
	{
		if (!(curSelectedNodeSlot == null))
		{
			ShowUpNodePart(_mbXiLian: true);
		}
	}

	public void ShowUpNodePart(bool _mbXiLian)
	{
		if (curSelectedNodeSlot == null || curSelectedNodeSlot.m_NodePro == null)
		{
			return;
		}
		gbBtnFinishChongJi.GetComponent<Button>().interactable = false;
		gbBtnFinishChongJi.SetActive(!_mbXiLian);
		gbBtnFinishXiLian.GetComponent<Button>().interactable = false;
		gbBtnFinishXiLian.SetActive(_mbXiLian);
		gbUpNodePart.SetActive(value: true);
		mbXiLian = _mbXiLian;
		long id = curSelectedNodeSlot.m_NodePro.id;
		List<WordEntryItem> list = new List<WordEntryItem>();
		MiJiGraphMgr graphMgr = m_Entity.m_MiJiMgr.m_graphMgr;
		list = graphMgr.GetWordEntry(id, new List<Item>(), mbXiLian: false, mbIncludeEmpty: true);
		if (graphMgr.IsNodeActive(id))
		{
			gridCur.DataProvider = GetItemAttrDatas(list);
			LayoutRebuilder.ForceRebuildLayoutImmediate(gridCur.GetComponent<RectTransform>());
		}
		else
		{
			List<UIItemData> list2 = new List<UIItemData>();
			for (int i = 0; i < 4; i++)
			{
				list.Add(new WordEntryItem());
				UIItemData item = new UIItemData();
				list2.Add(item);
			}
			gridCur.DataProvider = list2;
			LayoutRebuilder.ForceRebuildLayoutImmediate(gridCur.GetComponent<RectTransform>());
		}
		List<WordEntryItem> list3 = new List<WordEntryItem>();
		list3 = graphMgr.GetWordEntry(id, assisantItemList.ToList(), mbXiLian: true, mbIncludeEmpty: true);
		gridNext.DataProvider = GetItemAttrDatas(list3);
		LayoutRebuilder.ForceRebuildLayoutImmediate(gridNext.GetComponent<RectTransform>());
		ShowUpNodePartAnim(list, list3);
	}

	private void ShowUpNodePartAnim(List<WordEntryItem> listGulingCur, List<WordEntryItem> listGulingNext)
	{
		MainViewSettings.X_Instance?.SetDisableInput(dis: true);
		List<JingMaiAttriItemSlot> list = new List<JingMaiAttriItemSlot>();
		Sequence m_SequenceTemp = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).AppendInterval(0.01f);
		if (listGulingCur.Count > 0 || listGulingNext.Count > 0)
		{
			List<UIItemSlot> itemSlots = gridCur.GetItemSlots();
			List<UIItemSlot> itemSlots2 = gridNext.GetItemSlots();
			UIItemSlot[] array = new UIItemSlot[itemSlots.Count + itemSlots2.Count];
			if (itemSlots.Count <= itemSlots2.Count)
			{
				int num = 0;
				int num2 = 0;
				for (int i = 0; i < itemSlots.Count; i++)
				{
					array[i * 2] = itemSlots[i];
					array[i * 2 + 1] = itemSlots2[i];
					num = i;
					num2 = i * 2 + 1;
				}
				for (int j = num2 + 1; j < array.Length; j++)
				{
					if (num >= itemSlots2.Count)
					{
						break;
					}
					array[j] = itemSlots2[num + 1];
					num++;
				}
			}
			else
			{
				int num3 = 0;
				int num4 = 0;
				for (int k = 0; k < itemSlots2.Count; k++)
				{
					array[k * 2] = itemSlots[k];
					array[k * 2 + 1] = itemSlots2[k];
					num3 = k;
					num4 = k * 2 + 1;
				}
				for (int l = num4 + 1; l < array.Length; l++)
				{
					if (num3 >= itemSlots.Count)
					{
						break;
					}
					array[l] = itemSlots[num3 + 1];
					num3++;
				}
			}
			UIItemSlot[] array2 = array;
			foreach (UIItemSlot uIItemSlot in array2)
			{
				if (uIItemSlot == null)
				{
					continue;
				}
				JingMaiAttriItemSlot jingMaiAttriItemSlot = uIItemSlot as JingMaiAttriItemSlot;
				if (!(jingMaiAttriItemSlot == null) && jingMaiAttriItemSlot.GetItemData<WordEntryItem>() != null)
				{
					list.Add(jingMaiAttriItemSlot);
					m_SequenceTemp.AppendCallback(delegate
					{
						jingMaiAttriItemSlot.ShowTextWithTypeWriter();
					}).AppendInterval(0.1f);
				}
			}
		}
		m_SequenceTemp.AppendCallback(delegate
		{
			m_SequenceTemp = null;
			gbBtnFinishChongJi.GetComponent<Button>().interactable = true;
			gbBtnFinishXiLian.GetComponent<Button>().interactable = true;
		});
		m_SequenceTemp.PlayForward();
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

	public void RefreshFuLingAndGuLing(MiJiNodeInfo nodeInfo)
	{
		miJi_Node = MiJi_node.GetInfoById(nodeInfo.nodeId);
		if (miJi_Node == null)
		{
			return;
		}
		for (int i = 0; i < assisantItemList.Length; i++)
		{
			if (assisantItemList[i] != null)
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(assisantItemList[i], 1);
				if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(assisantItemList[i].GetItemPro().itemId) == 0)
				{
					assisantItemList[i] = null;
				}
			}
		}
	}

	public void ShowNodeInfo(GraphNodeView graphNodeView, MiJiNodeInfo nodeInfo)
	{
		miJi_Node = MiJi_node.GetInfoById(nodeInfo.nodeId);
		if (miJi_Node == null)
		{
			return;
		}
		title.SetLocalText(MiJi_node.GetNameStr(miJi_Node.id));
		bool bForceUpdate = MiJi_node.IsOrignalForceActiveNode(nodeInfo.nodeId);
		MiJiGraphMgr graphMgr = m_Entity.m_MiJiMgr.m_graphMgr;
		bool interactable = graphMgr.UpGradeNode(nodeInfo.graphGroupId, nodeInfo.nodeGroupId, bCheck: true, bForceUpdate) && AnswerViewNew.IsMatchMultCondition(miJi_Node.activeJingMaiCondtion, 0);
		bool flag = graphMgr.IsNodeActive(nodeInfo.nodeId);
		MiJi_node_type type = (MiJi_node_type)miJi_Node.type;
		if (type != MiJi_node_type.None && type != MiJi_node_type.Buff)
		{
			return;
		}
		if (!flag)
		{
			List<UIItemData> list = new List<UIItemData>();
			string[] array = miJi_Node.activeJingJieCondition.Split('&');
			if (array.Length >= 2)
			{
				string[] array2 = array[1].Split(';');
				for (int i = 0; i < array2.Length; i++)
				{
					int num = int.Parse(array2[i].Split('|')[1]);
					MiJiActiveConditionItemData miJiActiveConditionItemData = new MiJiActiveConditionItemData();
					miJiActiveConditionItemData.jingJieNodeId = num;
					miJiActiveConditionItemData.tiaojianIcon = "cond_gengu";
					miJiActiveConditionItemData.mbMatch = m_Entity.m_JingJieGraphMgr.IsNodeActive(num);
					list.Add(miJiActiveConditionItemData);
				}
			}
			string[] array3 = miJi_Node.activeJingMaiCondtion.Split('&');
			if (array3.Length >= 2)
			{
				string[] array4 = array3[1].Split(';');
				for (int j = 0; j < array4.Length; j++)
				{
					int num2 = int.Parse(array4[j].Split('|')[1]);
					MiJiActiveConditionItemData miJiActiveConditionItemData2 = new MiJiActiveConditionItemData();
					miJiActiveConditionItemData2.jingMaiNodeId = num2;
					miJiActiveConditionItemData2.tiaojianIcon = "cond_jingmai";
					miJiActiveConditionItemData2.mbMatch = m_Entity.m_JingMaiGraphMgr.IsNodeActive(num2);
					list.Add(miJiActiveConditionItemData2);
				}
			}
			string[] array5 = miJi_Node.activeWuZangCondtion.Split('&');
			if (array5.Length >= 2)
			{
				string[] array6 = array5[1].Split(';');
				for (int k = 0; k < array6.Length; k++)
				{
					int num3 = int.Parse(array6[k].Split('|')[1]);
					MiJiActiveConditionItemData miJiActiveConditionItemData3 = new MiJiActiveConditionItemData();
					miJiActiveConditionItemData3.jingMaiNodeId = num3;
					miJiActiveConditionItemData3.tiaojianIcon = "cond_wuzang";
					miJiActiveConditionItemData3.mbMatch = m_Entity.m_JingMaiGraphMgr.IsNodeActive(num3);
					list.Add(miJiActiveConditionItemData3);
				}
			}
			string[] array7 = miJi_Node.strActiveCondition.Split('&');
			if (array7.Length >= 2)
			{
				string[] array8 = array7[1].Split(';');
				for (int l = 0; l < array8.Length; l++)
				{
					string[] array9 = array8[l].Split('|');
					MiJiActiveConditionItemData miJiActiveConditionItemData4 = new MiJiActiveConditionItemData();
					miJiActiveConditionItemData4.attriType = (AttriType)int.Parse(array9[0]);
					miJiActiveConditionItemData4.attriValue = int.Parse(array9[1]);
					miJiActiveConditionItemData4.tiaojianIcon = "cond_gengu";
					switch (int.Parse(array9[2]))
					{
					case 0:
						miJiActiveConditionItemData4.mbMatch = m_Entity.m_AttriManager.GetAttriResult(miJiActiveConditionItemData4.attriType) < miJiActiveConditionItemData4.attriValue;
						break;
					case 1:
						miJiActiveConditionItemData4.mbMatch = m_Entity.m_AttriManager.GetAttriResult(miJiActiveConditionItemData4.attriType) >= miJiActiveConditionItemData4.attriValue;
						break;
					}
					list.Add(miJiActiveConditionItemData4);
				}
			}
			foreach (KeyValuePair<long, int> item in miJi_Node.needItemDic)
			{
				MiJiActiveConditionItemData miJiActiveConditionItemData5 = new MiJiActiveConditionItemData();
				miJiActiveConditionItemData5.itemId = item.Key;
				miJiActiveConditionItemData5.itemCount = item.Value;
				miJiActiveConditionItemData5.tiaojianIcon = "cond_danyao";
				miJiActiveConditionItemData5.mbMatch = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(miJiActiveConditionItemData5.itemId) >= miJiActiveConditionItemData5.itemCount;
				list.Add(miJiActiveConditionItemData5);
			}
			gridCondition.DataProvider = list;
			btnChongJi.gameObject.SetActive(value: true);
			btnXiLian.gameObject.SetActive(value: false);
			btnChongJi.interactable = interactable;
			m_costGanWu.SetLocalText(LocalString.costganwu + MiJi_node.GetUpNodeNeedGanWu(miJi_Node.id));
			return;
		}
		List<UIItemData> list2 = new List<UIItemData>();
		string[] array10 = miJi_Node.strActiveConditionXiLian.Split('&');
		if (array10.Length >= 2)
		{
			string[] array11 = array10[1].Split(';');
			for (int m = 0; m < array11.Length; m++)
			{
				string[] array12 = array11[m].Split('|');
				MiJiActiveConditionItemData miJiActiveConditionItemData6 = new MiJiActiveConditionItemData();
				miJiActiveConditionItemData6.attriType = (AttriType)int.Parse(array12[1]);
				miJiActiveConditionItemData6.attriValue = int.Parse(array12[2]);
				miJiActiveConditionItemData6.tiaojianIcon = "cond_gengu";
				switch (int.Parse(array12[3]))
				{
				case 0:
					miJiActiveConditionItemData6.mbMatch = m_Entity.m_AttriManager.GetAttriResult(miJiActiveConditionItemData6.attriType) < miJiActiveConditionItemData6.attriValue;
					break;
				case 1:
					miJiActiveConditionItemData6.mbMatch = m_Entity.m_AttriManager.GetAttriResult(miJiActiveConditionItemData6.attriType) >= miJiActiveConditionItemData6.attriValue;
					break;
				}
				list2.Add(miJiActiveConditionItemData6);
			}
		}
		foreach (KeyValuePair<long, int> item2 in miJi_Node.needItemDicXiLian)
		{
			MiJiActiveConditionItemData miJiActiveConditionItemData7 = new MiJiActiveConditionItemData();
			miJiActiveConditionItemData7.itemId = item2.Key;
			miJiActiveConditionItemData7.itemCount = item2.Value;
			miJiActiveConditionItemData7.tiaojianIcon = "cond_danyao";
			miJiActiveConditionItemData7.mbMatch = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(miJiActiveConditionItemData7.itemId) >= miJiActiveConditionItemData7.itemCount;
			list2.Add(miJiActiveConditionItemData7);
		}
		gridCondition.DataProvider = list2;
		m_costGanWu.SetLocalText(LocalString.costganwu + MiJi_node.GetXiLianNeedGanWu(miJi_Node.id));
		btnChongJi.gameObject.SetActive(value: false);
		btnXiLian.gameObject.SetActive(value: true);
		bool flag2 = true;
		if (MiJi_node.GetXiLianNeedGanWu(miJi_Node.id) > WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.GanWu))
		{
			flag2 = false;
		}
		if (flag2)
		{
			foreach (KeyValuePair<long, int> item3 in miJi_Node.needItemDicXiLian)
			{
				if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(item3.Key) < item3.Value)
				{
					flag2 = false;
				}
			}
		}
		btnXiLian.interactable = flag2;
	}

	public void ChangeAndRefreshAssistantItem(Item item)
	{
		AssisantType assisantType = AssisantType.DAOJU;
		if (item == null)
		{
			ChooseItemSlot chooseItemSlot = curSelectedNodeSlot.grid_assisant.SelectItem as ChooseItemSlot;
			if (chooseItemSlot == null || chooseItemSlot.itemData == null)
			{
				return;
			}
			assisantType = chooseItemSlot.itemData.assisantType;
		}
		else
		{
			ItemPrototype itemPro = item.GetItemPro();
			if (itemPro == null || itemPro.type != 3)
			{
				return;
			}
			if (itemPro.subType == 18 || itemPro.miscvalue4 == "DAOJU")
			{
				assisantType = AssisantType.DAOJU;
			}
			else if (itemPro.subType == 19 || itemPro.miscvalue4 == "DANYAO")
			{
				assisantType = AssisantType.DANYAO;
			}
			else if (itemPro.subType == 20 || itemPro.miscvalue4 == "MIJUAN")
			{
				assisantType = AssisantType.MIJUAN;
			}
		}
		if ((int)assisantType < assisantItemList.Length)
		{
			assisantItemList[(int)assisantType] = item;
		}
		ChooseItemSlot obj = curSelectedNodeSlot.grid_assisant.GetSlot((int)assisantType) as ChooseItemSlot;
		obj.GetItemData<ChooseItemData>().item = item;
		obj.Dirty(isRightNow: true);
	}

	private void OnRefresh()
	{
		Array.Clear(assisantItemList, 0, assisantItemList.Length);
		MiJiSpellView miJiSpellView = null;
		if (curNodePageNameType == PageNameType.RightNext && targerNodeInfoPageNameType == PageNameType.LeftNext)
		{
			miJiSpellView = miJiSpellViewLeftNext;
		}
		else if (curNodePageNameType == PageNameType.Left && targerNodeInfoPageNameType == PageNameType.LeftNext)
		{
			miJiSpellView = miJiSpellViewLeftNext;
		}
		else if (curNodePageNameType == PageNameType.RightNext && targerNodeInfoPageNameType == PageNameType.Right)
		{
			miJiSpellView = miJiSpellViewRight;
		}
		if (miJiSpellView != null)
		{
			miJiSpellView.OnRefresh(curMiJiPage, spellPrototype);
		}
	}
}
