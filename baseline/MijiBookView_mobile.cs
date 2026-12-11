using System;
using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MijiBookView_mobile : Form
{
	public SpellHoverTipMain tipMain;

	public RectTransform firstRoot;

	public Button improveBtn;

	public TextMeshProUGUI improveText;

	public TextMeshProUGUI costText;

	public MijiBookImprovePart secondRoot;

	public List<RectTransform> nodes;

	public List<Button> nodeBtns;

	public RectTransform nodeParent;

	public RectTransform conditionParent;

	public UIItemGrid grid_conditionJingmai;

	private MiJi_node m_NodePro;

	public MiJiPage curMiJiPage;

	public RectTransform levelParent;

	public TextMeshProUGUI oldText;

	public TextMeshProUGUI newText;

	public UpNodePart nodePart;

	private bool isFromNpc;

	private int nIndex;

	public Item[] assisantItemList = new Item[3];

	private bool isXilian;

	private List<MiJiNodeInfo> nodeInfos = new List<MiJiNodeInfo>();

	private Action action;

	private MiJiPage curMijiPage;

	private NpcEntity m_Entity
	{
		get
		{
			if (LearnViewNew.Instance.isShowNpc)
			{
				return LearnViewNew.Instance.npcEntity;
			}
			return WorldManager.Instance.m_PlayerEntity;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		improveBtn.onClick.AddListener(OnClickImprove);
		for (int i = 0; i < nodeBtns.Count; i++)
		{
			int index = i;
			nodeBtns[i].onClick.AddListener(delegate
			{
				OnClickNode(index);
			});
		}
	}

	private new void OnEnable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandler));
	}

	private new void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandler));
	}

	private bool OnEventHandler(MPEventArgs args)
	{
		return true;
	}

	private void OnClickImprove()
	{
		if (curMiJiPage.type == 2 || curMiJiPage.type == 4)
		{
			if (nodeInfos == null || nodeInfos.Count == 0)
			{
				return;
			}
		}
		else
		{
			_ = curMiJiPage.type;
			_ = 5;
		}
		action?.Invoke();
		levelParent.SetActivate(active: false);
	}

	public void ActivateBtns(bool active)
	{
		for (int i = 0; i < nodeBtns.Count; i++)
		{
			nodeBtns[i].enabled = active;
		}
	}

	public void Open(MiJiPage page, long guid)
	{
		curMiJiPage = page;
		firstRoot.SetActivate(active: true);
		secondRoot.SetActivate(active: false);
		nodeParent.SetActivate(active: false);
		ShowInfo(page.misvalue, guid);
		switch ((MiJiPageType)curMiJiPage.type)
		{
		case MiJiPageType.PT_GraphNodeSpell:
		case MiJiPageType.PT_GraphNodeSpellXinfa:
			nodeParent.SetActivate(active: true);
			RefreshNodes();
			MoveNodes(isOpen: true);
			break;
		}
		ActivateBtns(active: false);
		LearnViewNew.Instance.ShowCloseBtn(isShow: false);
	}

	private void MoveNodes(bool isOpen)
	{
		nodeParent.SetActivate(!isOpen);
		nodeParent.localPosition = ((!isOpen) ? new Vector2(-757f, 370f) : new Vector2(609f, 192f));
	}

	public void ShowInfo(long spellid, long guid)
	{
		tipMain.SpellOnHoverBySelf(spellid, guid);
	}

	public void RefreshNodes(bool refreshHighlight = true)
	{
		nodeInfos.Clear();
		long misvalue = curMiJiPage.misvalue;
		if (SpellPrototype.GetSpellProtype(misvalue) == null)
		{
			return;
		}
		List<MiJiNodeInfo> list = new List<MiJiNodeInfo>();
		if (MiJi_graph.allNodeInfoDic.ContainsKey(misvalue))
		{
			foreach (MiJiNodeInfo item in MiJi_graph.allNodeInfoDic[misvalue])
			{
				if (item != null)
				{
					list.Add(item);
				}
			}
		}
		for (int i = 0; i < nodes.Count; i++)
		{
			nodes[i].FindChildCustom<RectTransform>("iconbg");
			RectTransform component = nodes[i].FindChildCustom<RectTransform>("icon");
			RectTransform component2 = nodes[i].FindChildCustom<RectTransform>("lock");
			TextMeshProUGUI textMeshProUGUI = nodes[i].FindChildCustom<TextMeshProUGUI>("Text");
			RectTransform component3 = nodes[i].FindChildCustom<RectTransform>("line");
			RectTransform component4 = nodes[i].FindChildCustom<RectTransform>("lineliang");
			RectTransform component5 = nodes[i].FindChildCustom<RectTransform>("highlight");
			component3.SetActivate(active: false);
			component4.SetActivate(active: false);
			component2.SetActivate(active: false);
			component.SetActivate(active: false);
			if (refreshHighlight)
			{
				component5.SetActivate(active: false);
			}
			if (i < list.Count)
			{
				nodeInfos.Add(list[i]);
				MiJiGraphMgr graphMgr = m_Entity.m_MiJiMgr.m_graphMgr;
				bool flag = graphMgr.IsNodeCanShow(list[i].nodeId);
				nodes[i].SetActivate(flag);
				if (IsActive(list[i]))
				{
					component.SetActivate(active: true);
					if (ColorUtility.TryParseHtmlString("#e3b55e", out var color))
					{
						textMeshProUGUI.color = color;
					}
					foreach (MiJiNodeInfo child in list[i].childList)
					{
						child.nodeId = graphMgr.GetNodeId(child.nodeGroupId);
						if (graphMgr.IsNodeCanShow(child.nodeId))
						{
							component4.SetActivate(active: true);
						}
					}
				}
				else
				{
					component2.SetActivate(active: true);
					if (ColorUtility.TryParseHtmlString("#b2a58c", out var color2))
					{
						textMeshProUGUI.color = color2;
					}
					foreach (MiJiNodeInfo child2 in list[i].childList)
					{
						child2.nodeId = graphMgr.GetNodeId(child2.nodeGroupId);
						if (graphMgr.IsNodeCanShow(child2.nodeId))
						{
							component3.SetActivate(active: true);
						}
					}
				}
				if (i == list.Count - 1 || !flag)
				{
					component3.SetActivate(active: false);
					component4.SetActivate(active: false);
				}
			}
			else
			{
				nodeInfos.Add(new MiJiNodeInfo());
				component2.SetActivate(active: true);
				if (ColorUtility.TryParseHtmlString("#b2a58c", out var color3))
				{
					textMeshProUGUI.color = color3;
				}
			}
		}
	}

	private void OnClickNode(int index)
	{
		nIndex = index;
		for (int i = 0; i < nodes.Count; i++)
		{
			RectTransform component = nodes[i].FindChildCustom<RectTransform>("highlight");
			if (i == index)
			{
				component.SetActivate(active: true);
			}
			else
			{
				component.SetActivate(active: false);
			}
		}
		secondRoot.RefreshMidInfo(nodeInfos[index], (index == 0) ? null : nodeInfos[index - 1], index);
	}

	private bool IsActive(MiJiNodeInfo nodeInfo)
	{
		return m_Entity.m_MiJiMgr.m_graphMgr.IsNodeActive(nodeInfo.nodeId);
	}

	public void OnClickClose()
	{
		if (secondRoot.gameObject.activeSelf)
		{
			MPEventManager.Instance.AddNewEvent(MPETypes.MijibookCloseSecondRoot);
		}
		else
		{
			SafeClose();
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		MPEventManager.Instance.AddNewEvent(MPETypes.MIjibookClose);
	}

	public void ShowBook(MiJiPage miJiPage, bool isFromNpc = false)
	{
		curMijiPage = miJiPage;
		RefreshByPageNum(curMijiPage, isFromNpc);
		nodePart.Hide();
	}

	private void RefreshByPageNum(MiJiPage miJiPage, bool isFromNpc = false)
	{
		nodeParent.SetActivate(active: false);
		RefreshConditon();
		this.isFromNpc = isFromNpc;
		improveBtn.SetActivate(!isFromNpc);
		improveBtn.enabled = true;
		improveText.SetLocalText(LocalString.lingwu3);
		costText.SetActivate(active: false);
		firstRoot.SetActivate(active: true);
		secondRoot.SetActivate(active: false);
		nodeParent.SetActivate(active: false);
		MiJiPage miJiPage2 = (curMiJiPage = miJiPage);
		switch ((MiJiPageType)miJiPage2.type)
		{
		case MiJiPageType.PT_Spell:
		case MiJiPageType.PT_GraphNodeSpell:
		case MiJiPageType.PT_SpellXinfa:
		case MiJiPageType.PT_GraphNodeSpellXinfa:
		{
			Open(curMiJiPage, m_Entity.guid);
			ShowInfo(curMiJiPage.misvalue, m_Entity.guid);
			nodeParent.SetActivate(active: true);
			improveText.SetLocalText(LocalString.improvejingjie);
			RefreshNodes();
			MoveNodes(isOpen: true);
			FindNode();
			ActivateBtns(active: false);
			costText.SetLocalText("");
			action = delegate
			{
				firstRoot.SetActivate(active: false);
				secondRoot.SetActivate(active: true);
				MoveNodes(isOpen: false);
				ActivateBtns(active: true);
				nodeBtns[0].onClick?.Invoke();
			};
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(curMiJiPage.misvalue);
			if (!m_Entity.m_SpellManager.IsLearntSpell(spellProtype.id))
			{
				improveText.SetLocalText(LocalString.lingwu3);
			}
			break;
		}
		case MiJiPageType.PT_SpellPassive:
		{
			long misvalue = curMiJiPage.misvalue;
			SpellPrototype spellPrototype = SpellPrototype.GetSpellProtype(misvalue);
			bool flag = m_Entity.m_SpellManager.IsLearntSpell(spellPrototype.id);
			Open(miJiPage2, m_Entity.guid);
			levelParent.SetActivate(active: false);
			improveBtn.SetActivate(!flag);
			bool mbCanLearn = true;
			if (!flag)
			{
				List<UIItemData> list = new List<UIItemData>();
				if (!MiJiPage.IsVirtualMiJiPage(curMiJiPage.id))
				{
					if (spellPrototype.condJingmai != 0)
					{
						MiJiSpellPassiveConditionItemData miJiSpellPassiveConditionItemData = new MiJiSpellPassiveConditionItemData();
						miJiSpellPassiveConditionItemData.value = spellPrototype.condJingmai;
						miJiSpellPassiveConditionItemData.activeCondType = ActiveCondType.JingMai;
						list.Add(miJiSpellPassiveConditionItemData);
						if (mbCanLearn && m_Entity.m_JingMaiGraphMgr.m_totalActiveJingMaiList.Count < spellPrototype.condJingmai)
						{
							mbCanLearn = false;
						}
					}
					if (Tools.IsStrAvailable(spellPrototype.condJingMaiNode))
					{
						string[] array = spellPrototype.condJingMaiNode.Split('&');
						if (array.Length >= 2)
						{
							string[] array2 = array[1].Split(';');
							for (int i = 0; i < array2.Length; i++)
							{
								int num = int.Parse(array2[i].Split('|')[1]);
								MiJiSpellPassiveConditionItemData miJiSpellPassiveConditionItemData2 = new MiJiSpellPassiveConditionItemData();
								miJiSpellPassiveConditionItemData2.value = num;
								miJiSpellPassiveConditionItemData2.activeCondType = ActiveCondType.JingMaiNode;
								list.Add(miJiSpellPassiveConditionItemData2);
								if (mbCanLearn && !m_Entity.m_JingMaiGraphMgr.IsNodeActive(num))
								{
									mbCanLearn = false;
								}
							}
						}
					}
					if (spellPrototype.condWuZang != 0)
					{
						MiJiSpellPassiveConditionItemData miJiSpellPassiveConditionItemData3 = new MiJiSpellPassiveConditionItemData();
						miJiSpellPassiveConditionItemData3.value = spellPrototype.condWuZang;
						miJiSpellPassiveConditionItemData3.activeCondType = ActiveCondType.WuZang;
						list.Add(miJiSpellPassiveConditionItemData3);
						if (mbCanLearn && m_Entity.m_JingMaiGraphMgr.m_totalActiveWuZangList.Count < spellPrototype.condWuZang)
						{
							mbCanLearn = false;
						}
					}
					if (Tools.IsStrAvailable(spellPrototype.condNeedItem))
					{
						string[] array3 = spellPrototype.condNeedItem.Split('|');
						if (array3.Length == 2)
						{
							MiJiSpellPassiveConditionItemData miJiSpellPassiveConditionItemData4 = new MiJiSpellPassiveConditionItemData();
							miJiSpellPassiveConditionItemData4.id = int.Parse(array3[0]);
							miJiSpellPassiveConditionItemData4.value = int.Parse(array3[1]);
							miJiSpellPassiveConditionItemData4.activeCondType = ActiveCondType.Item;
							list.Add(miJiSpellPassiveConditionItemData4);
							if (mbCanLearn && WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(miJiSpellPassiveConditionItemData4.id) < miJiSpellPassiveConditionItemData4.value)
							{
								mbCanLearn = false;
							}
						}
					}
					if (Tools.IsStrAvailable(spellPrototype.condNeedAttri))
					{
						string[] array4 = spellPrototype.condNeedAttri.Split(';');
						for (int j = 0; j < array4.Length; j++)
						{
							string[] array5 = array4[j].Split('|');
							if (array5.Length == 2)
							{
								MiJiSpellPassiveConditionItemData miJiSpellPassiveConditionItemData5 = new MiJiSpellPassiveConditionItemData();
								miJiSpellPassiveConditionItemData5.id = int.Parse(array5[0]);
								miJiSpellPassiveConditionItemData5.value = int.Parse(array5[1]);
								miJiSpellPassiveConditionItemData5.activeCondType = ActiveCondType.Attri;
								list.Add(miJiSpellPassiveConditionItemData5);
								if (mbCanLearn && m_Entity.m_AttriManager.GetAttriResult((AttriType)miJiSpellPassiveConditionItemData5.id) < miJiSpellPassiveConditionItemData5.value)
								{
									mbCanLearn = false;
								}
							}
						}
					}
					if (mbCanLearn && WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.GanWu) < spellPrototype.needGanWu)
					{
						mbCanLearn = false;
					}
				}
				RefreshConditon(list);
				improveText.SetLocalText(LocalString.lingwu3);
				costText.SetLocalText(string.Format(LocalString.cost3, spellPrototype.needGanWu));
				costText.SetActivate(active: true);
			}
			action = delegate
			{
				if (spellPrototype != null)
				{
					if (!mbCanLearn)
					{
						Tools.ShowItemUsedPop(LocalString.nomaterial);
					}
					else
					{
						m_Entity.m_SpellManager.LearnSpell(spellPrototype.id);
						improveBtn.SetActivate(active: false);
						WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.GanWu, -spellPrototype.needGanWu, mbShowMsg: false);
						tipMain.img_Lock.SetActivate(active: false);
					}
				}
			};
			break;
		}
		default:
			Open(miJiPage2, m_Entity.guid);
			break;
		}
	}

	private void FindNode()
	{
		long misvalue = curMiJiPage.misvalue;
		if (SpellPrototype.GetSpellProtype(misvalue) == null)
		{
			return;
		}
		List<MiJiNodeInfo> list = new List<MiJiNodeInfo>();
		if (MiJi_graph.allNodeInfoDic.ContainsKey(misvalue))
		{
			foreach (MiJiNodeInfo item in MiJi_graph.allNodeInfoDic[misvalue])
			{
				if (item != null)
				{
					list.Add(item);
				}
			}
		}
		MiJiNodeInfo miJiNodeInfo = null;
		MiJiNodeInfo miJiNodeInfo2 = null;
		for (int i = 0; i < nodeInfos.Count; i++)
		{
			MiJiGraphMgr graphMgr = m_Entity.m_MiJiMgr.m_graphMgr;
			bool active = graphMgr.IsNodeCanShow(nodeInfos[i].nodeId);
			nodes[i].SetActivate(active);
			if (IsActive(nodeInfos[i]))
			{
				miJiNodeInfo = nodeInfos[i];
				continue;
			}
			List<MiJiNodeInfo> childList = nodeInfos[i].childList;
			bool flag = false;
			foreach (MiJiNodeInfo item2 in childList)
			{
				item2.nodeId = graphMgr.GetNodeId(item2.nodeGroupId);
				flag = graphMgr.IsNodeCanShow(item2.nodeId);
				if (!flag)
				{
					break;
				}
			}
			miJiNodeInfo2 = (flag ? nodeInfos[i] : null);
			break;
		}
		if (miJiNodeInfo2 == null)
		{
			levelParent.SetActivate(active: false);
			improveText.SetLocalText(LocalString.livingType_9);
			return;
		}
		levelParent.SetActivate(active: true);
		newText.SetLocalText(MiJi_node.GetNameStr(miJiNodeInfo2.nodeId));
		ShowNodeInfo(miJiNodeInfo2);
		if (miJiNodeInfo != null)
		{
			oldText.SetLocalText(MiJi_node.GetNameStr(miJiNodeInfo.nodeId));
		}
		else
		{
			oldText.SetLocalText(LocalString.weilingwu);
		}
	}

	public void RefreshConditon(List<UIItemData> datas = null)
	{
		if (datas == null || datas.Count == 0)
		{
			conditionParent.SetActivate(active: false);
			return;
		}
		conditionParent.SetActivate(active: true);
		grid_conditionJingmai.DataProvider = datas;
	}

	public void ShowNodeInfo(MiJiNodeInfo nodeInfo)
	{
		MiJi_node infoById = MiJi_node.GetInfoById(nodeInfo.nodeId);
		if (infoById == null)
		{
			return;
		}
		bool bForceUpdate = MiJi_node.IsOrignalForceActiveNode(nodeInfo.nodeId);
		MiJiGraphMgr graphMgr = m_Entity.m_MiJiMgr.m_graphMgr;
		if (graphMgr.UpGradeNode(nodeInfo.graphGroupId, nodeInfo.nodeGroupId, bCheck: true, bForceUpdate))
		{
			AnswerViewNew.IsMatchMultCondition(infoById.activeJingMaiCondtion, 0);
		}
		else
			_ = 0;
		bool flag = graphMgr.IsNodeActive(nodeInfo.nodeId);
		List<UIItemData> list = new List<UIItemData>();
		MiJi_node_type type = (MiJi_node_type)infoById.type;
		if (type == MiJi_node_type.None || type == MiJi_node_type.Buff)
		{
			if (!flag)
			{
				string[] array = infoById.activeJingJieCondition.Split('&');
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
				string[] array3 = infoById.activeJingMaiCondtion.Split('&');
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
				string[] array5 = infoById.activeWuZangCondtion.Split('&');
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
				string[] array7 = infoById.strActiveCondition.Split('&');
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
				foreach (KeyValuePair<long, int> item in infoById.needItemDic)
				{
					MiJiActiveConditionItemData miJiActiveConditionItemData5 = new MiJiActiveConditionItemData();
					miJiActiveConditionItemData5.itemId = item.Key;
					miJiActiveConditionItemData5.itemCount = item.Value;
					miJiActiveConditionItemData5.tiaojianIcon = "cond_danyao";
					miJiActiveConditionItemData5.mbMatch = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(miJiActiveConditionItemData5.itemId) >= miJiActiveConditionItemData5.itemCount;
					list.Add(miJiActiveConditionItemData5);
				}
			}
			else
			{
				string[] array10 = infoById.strActiveConditionXiLian.Split('&');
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
						list.Add(miJiActiveConditionItemData6);
					}
				}
				foreach (KeyValuePair<long, int> item2 in infoById.needItemDicXiLian)
				{
					MiJiActiveConditionItemData miJiActiveConditionItemData7 = new MiJiActiveConditionItemData();
					miJiActiveConditionItemData7.itemId = item2.Key;
					miJiActiveConditionItemData7.itemCount = item2.Value;
					miJiActiveConditionItemData7.tiaojianIcon = "cond_danyao";
					miJiActiveConditionItemData7.mbMatch = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(miJiActiveConditionItemData7.itemId) >= miJiActiveConditionItemData7.itemCount;
					list.Add(miJiActiveConditionItemData7);
				}
			}
		}
		RefreshConditon(list);
	}
}
