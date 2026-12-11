using System;
using System.Collections.Generic;
using System.Linq;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MijiBookImprovePart : MonoBehaviour
{
	public MijiBookView_mobile mijibook;

	public Button improveBtn;

	public TextMeshProUGUI improveText;

	public TextMeshProUGUI costText;

	public List<RectTransform> conditions;

	public UIItemGrid grid_conditionJingmai;

	public RectTransform oneRoot;

	public RectTransform twoRoot;

	public TextMeshProUGUI oldLevelText;

	public TextMeshProUGUI newLevelText;

	public TextMeshProUGUI curLevelText;

	public List<RectTransform> materials;

	public UIItemFixGrid gridMaterial;

	public RectTransform propParent;

	public UIItemGrid gridEffect;

	public UIItemGrid gridBuff;

	public UIItemGrid gridCiTiao;

	public XOtherTool gbYunDong;

	public GameObject buffTitle;

	public GameObject citiaoTitle;

	public GameObject gbUpNodePart;

	public RectTransform scrollview;

	public RectTransform content;

	public RectTransform arrow;

	private MiJi_node m_NodePro;

	private MiJiPage curMiJiPage;

	public MiJiNodeInfo curMijiNodeInfo;

	private long spellId;

	private bool isFromNpc;

	private int nIndex;

	public Item[] assisantItemList = new Item[3];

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

	private void Awake()
	{
		improveBtn.onClick.AddListener(OnClickImprove2);
	}

	private void OnEnable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandler));
	}

	private void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandler));
	}

	private void RefreshScroll()
	{
		if (AppGame.Instance.m_MobileTest && !(scrollview == null) && !(content == null))
		{
			bool flag = scrollview.sizeDelta.y < content.sizeDelta.y;
			scrollview.GetComponent<ScrollRect>().vertical = flag;
			arrow.SetActivate(flag);
		}
	}

	private bool OnEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.SelectItem)
		{
			Item item = args.Params[0] as Item;
			ChangeAndRefreshAssistantItem(item);
			RefreshJingjieAttri(fromImprove: false);
		}
		else if (args.Type == MPETypes.OnClickRemoveItem)
		{
			AssisantType assisantType = (AssisantType)args.Params[0];
			assisantItemList[(int)assisantType] = null;
			ChooseItemSlot_mobile obj = gridMaterial.GetSlot((int)assisantType) as ChooseItemSlot_mobile;
			obj.GetItemData<ChooseItemData>().item = null;
			obj.Dirty(isRightNow: true);
			RefreshJingjieAttri(fromImprove: false);
		}
		return true;
	}

	private void RefreshJingjieAttri(bool fromImprove)
	{
		if (fromImprove)
		{
			List<WordEntryItem> list = new List<WordEntryItem>();
			list = m_Entity.m_MiJiMgr.m_graphMgr.GetWordEntry(m_NodePro.id, new List<Item>(), mbXiLian: false, mbIncludeEmpty: true);
			gridCiTiao.DataProvider = GetItemAttrDatas(list);
			return;
		}
		for (int i = 0; i < assisantItemList.Length; i++)
		{
			JingMaiAttriItemSlot_mobile jingMaiAttriItemSlot_mobile = gridCiTiao.GetSlot(i + 1) as JingMaiAttriItemSlot_mobile;
			if (jingMaiAttriItemSlot_mobile != null)
			{
				jingMaiAttriItemSlot_mobile.RefreshDesc(assisantItemList[i] != null);
			}
		}
	}

	public void ChangeAndRefreshAssistantItem(Item item)
	{
		AssisantType assisantType = AssisantType.DAOJU;
		ItemPrototype itemPro = item.GetItemPro();
		if (itemPro != null && itemPro.type == 3)
		{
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
			if ((int)assisantType < assisantItemList.Length)
			{
				assisantItemList[(int)assisantType] = item;
			}
			ChooseItemSlot_mobile obj = gridMaterial.GetSlot((int)assisantType) as ChooseItemSlot_mobile;
			obj.GetItemData<ChooseItemData>().item = item;
			obj.Dirty(isRightNow: true);
		}
	}

	private void OnClickImprove2()
	{
		m_Entity.m_WordEntryManager.ReCalWordEntry();
		bool flag = IsActive(curMijiNodeInfo);
		long nodeId = curMijiNodeInfo.nodeId;
		List<WordEntryItem> list = new List<WordEntryItem>();
		MiJiGraphMgr graphMgr = m_Entity.m_MiJiMgr.m_graphMgr;
		if (IsActive(curMijiNodeInfo))
		{
			list = graphMgr.GetWordEntry(nodeId, new List<Item>(), mbXiLian: false, mbIncludeEmpty: true);
		}
		else
		{
			WordEntryItem item = null;
			list.Add(item);
		}
		List<WordEntryItem> list2 = new List<WordEntryItem>();
		list2 = graphMgr.GetWordEntry(nodeId, assisantItemList.ToList(), mbXiLian: true, mbIncludeEmpty: true);
		gridCiTiao.DataProvider = GetItemAttrDatas(list2);
		LayoutRebuilder.ForceRebuildLayoutImmediate(gridCiTiao.GetComponent<RectTransform>());
		for (int i = 0; i < assisantItemList.Length; i++)
		{
			if (assisantItemList[i] != null)
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(assisantItemList[i], 1);
				if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(assisantItemList[i].GetItemPro().itemId) <= 0)
				{
					assisantItemList[i] = null;
				}
			}
		}
		ImproveFinish(flag);
		RefreshJingjieAttri(fromImprove: true);
		mijibook.RefreshNodes(refreshHighlight: false);
		RefreshProperty();
		RefreshMaterials();
		mijibook.nodePart.ShowUpNodePart(flag, list, list2);
		CommonTipView.Instance?.CloseSpellHoverTipMain();
	}

	private void ImproveFinish(bool isXilian)
	{
		MiJiGraphMgr graphMgr = m_Entity.m_MiJiMgr.m_graphMgr;
		if (isXilian)
		{
			m_NodePro = MiJi_node.GetInfoById(curMijiNodeInfo.nodeId);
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
			List<WordEntryItem> list = new List<WordEntryItem>();
			list = graphMgr.GetWordEntry(m_NodePro.id, new List<Item>(), mbXiLian: false, mbIncludeEmpty: true);
			gridCiTiao.DataProvider = GetItemAttrDatas(list);
			LayoutRebuilder.ForceRebuildLayoutImmediate(gridCiTiao.GetComponent<RectTransform>());
			MPEventArgs args = new MPEventArgs(MPETypes.UPDATE_BAGPART_VIEW);
			MPEventManager.Instance.AddNewEvent(args);
		}
		else
		{
			if (curMijiNodeInfo == null)
			{
				return;
			}
			if (graphMgr.UpGradeNode(curMijiNodeInfo.graphGroupId, curMijiNodeInfo.nodeGroupId))
			{
				long nodeId = graphMgr.GetNodeId(curMijiNodeInfo.nodeGroupId);
				SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(spellId);
				if (nIndex == 0)
				{
					if (spellProtype == null)
					{
						return;
					}
					m_Entity.m_SpellManager.LearnSpell(spellProtype.id);
				}
				graphMgr.UpGradeNodeAddEffect(spellId, nodeId);
				if (curMiJiPage.type == 3)
				{
					graphMgr.GetAttri(spellId, mbNeedCreateNew: true);
					m_Entity.m_AttriManager.SetDirty();
				}
				if (m_Entity.m_SpellManager.GetEquipSpellIndex(m_Entity.m_SpellManager.curTaoluType, spellProtype) != -1 && spellProtype.spellType == 2)
				{
					m_Entity.m_SpellManager.OnCurUseXinfaChange(new List<long> { spellId }, new List<long> { spellId });
					m_Entity.m_SpellManager.EventNotifyEquipSpell(SpellType.ST_GONGTI, m_Entity.m_SpellManager.curTaoluType);
				}
			}
			MPEventArgs args2 = new MPEventArgs(MPETypes.MJ_REFRESH_LEFTNEXT);
			MPEventManager.Instance.AddNewEvent(args2);
		}
	}

	public void Open(MiJiPage page, long guid)
	{
		curMiJiPage = page;
		spellId = page.misvalue;
		mijibook.RefreshConditon();
		ShowInfo(page.misvalue, guid);
		switch ((MiJiPageType)curMiJiPage.type)
		{
		}
		MiJi_node infoById = MiJi_node.GetInfoById(curMijiNodeInfo.nodeId);
		costText.SetLocalText($"{MiJi_node.GetUpNodeNeedGanWu(infoById.id)}");
		RefreshConditions();
	}

	public void ShowInfo(long spellid, long guid)
	{
		if (m_Entity is PlayerEntity)
		{
			isFromNpc = false;
		}
		else
		{
			isFromNpc = true;
		}
		improveBtn.SetActivate(!isFromNpc);
	}

	private bool IsActive(MiJiNodeInfo nodeInfo)
	{
		return m_Entity.m_MiJiMgr.m_graphMgr.IsNodeActive(nodeInfo.nodeId);
	}

	public void RefreshMidInfo(MiJiNodeInfo curMiJiNodeInfo, MiJiNodeInfo preMiJiNodeInfo, int index)
	{
		curMijiNodeInfo = curMiJiNodeInfo;
		nIndex = index;
		bool flag = IsActive(curMiJiNodeInfo);
		oneRoot.SetActivate(!flag);
		twoRoot.SetActivate(flag);
		if (flag)
		{
			curLevelText.SetLocalText(MiJi_node.GetNameStr(curMiJiNodeInfo.nodeId));
			improveText.SetLocalText(LocalString.livingType_9);
		}
		else
		{
			if (preMiJiNodeInfo == null)
			{
				oldLevelText.SetLocalText(LocalString.weilingwu);
				improveText.SetLocalText(LocalString.improvejingjie);
			}
			else
			{
				oldLevelText.SetLocalText(MiJi_node.GetNameStr(preMiJiNodeInfo.nodeId));
				improveText.SetLocalText(LocalString.improvejingjie);
			}
			newLevelText.SetLocalText(MiJi_node.GetNameStr(curMiJiNodeInfo.nodeId));
		}
		RefreshProperty();
		Array.Clear(assisantItemList, 0, assisantItemList.Length);
		RefreshMaterials();
		MiJi_node infoById = MiJi_node.GetInfoById(curMijiNodeInfo.nodeId);
		int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.GanWu);
		int upNodeNeedGanWu = MiJi_node.GetUpNodeNeedGanWu(infoById.id);
		string arg = ((attriResult >= upNodeNeedGanWu) ? "79be6e" : "d65b5b");
		costText.SetLocalText(string.Format(LocalString.cost2, arg, Tools.FormatString(attriResult), upNodeNeedGanWu));
		RefreshConditions();
	}

	private void RefreshEffect()
	{
		curMiJiPage = mijibook.curMiJiPage;
		spellId = curMiJiPage.misvalue;
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(spellId);
		if (spellProtype == null)
		{
			return;
		}
		List<UIItemData> list = new List<UIItemData>();
		List<UIItemData> list2 = new List<UIItemData>();
		List<MiJi_node> classifyNodeList = MiJi_graph.GetClassifyNodeList(m_Entity.guid, spellProtype.id);
		if (isFromNpc)
		{
			SpellPrototype spellProtype2 = SpellPrototype.GetSpellProtype(spellProtype.xinfaSpell);
			if (spellProtype2 != null)
			{
				long[] effectValue = spellProtype2.effectValue;
				foreach (long num in effectValue)
				{
					SpellEffect infoById = SpellEffect.GetInfoById(num);
					if (infoById != null && Tools.IsStrAvailable(infoById.bufficon))
					{
						SimpleItemData simpleItemData = new SimpleItemData();
						SpellEffect infoById2 = SpellEffect.GetInfoById(num);
						simpleItemData.textStr = SpellEffect.GetNameStr(num) + "   " + SpellEffect.GetDescStr(num);
						simpleItemData.valueStr = SpellEffect.GetNameStr(num, mbUseQualityColor: false);
						simpleItemData.mbMiJiActive = true;
						simpleItemData.mbMiJiBuffActiveSelf = infoById2.effectTargetType == 0;
						list.Add(simpleItemData);
					}
				}
			}
			else
			{
				long[] effectValue = spellProtype.effectValue;
				foreach (long num2 in effectValue)
				{
					SpellEffect infoById3 = SpellEffect.GetInfoById(num2);
					if (infoById3 != null && Tools.IsStrAvailable(infoById3.bufficon))
					{
						SimpleItemData simpleItemData2 = new SimpleItemData();
						SpellEffect infoById4 = SpellEffect.GetInfoById(num2);
						simpleItemData2.textStr = SpellEffect.GetNameStr(num2) + "   " + SpellEffect.GetDescStr(num2);
						simpleItemData2.valueStr = SpellEffect.GetNameStr(num2, mbUseQualityColor: false);
						simpleItemData2.mbMiJiActive = true;
						simpleItemData2.mbMiJiBuffActiveSelf = infoById4.effectTargetType == 0;
						list.Add(simpleItemData2);
					}
				}
			}
		}
		else
		{
			foreach (MiJi_node item in classifyNodeList)
			{
				if (item.type != 5)
				{
					continue;
				}
				SimpleItemData simpleItemData3 = new SimpleItemData();
				if (m_Entity.m_MiJiMgr.m_graphMgr.IsNodeActive(item.id))
				{
					List<int> spellEffectIdList = MiJi_node.GetSpellEffectIdList(item.id, MiJiBuffType.TeJi);
					if (spellEffectIdList.Count >= 1)
					{
						SpellEffect infoById5 = SpellEffect.GetInfoById(spellEffectIdList[0]);
						if (infoById5 != null)
						{
							simpleItemData3.textStr = SpellEffect.GetNameStr(spellEffectIdList[0]) + "   " + SpellEffect.GetDescStr(spellEffectIdList[0]);
							simpleItemData3.valueStr = SpellEffect.GetNameStr(spellEffectIdList[0], mbUseQualityColor: false);
							simpleItemData3.mbMiJiActive = true;
							simpleItemData3.mbMiJiBuffActiveSelf = infoById5.effectTargetType == 0;
							list.Add(simpleItemData3);
						}
					}
				}
				else
				{
					List<int> spellEffectIdList2 = MiJi_node.GetSpellEffectIdList(item.id, MiJiBuffType.TeJi);
					if (spellEffectIdList2.Count >= 1 && SpellEffect.GetInfoById(spellEffectIdList2[0]) != null)
					{
						simpleItemData3.mbMiJiActive = false;
						simpleItemData3.textStr = string.Format(LocalString.chongji, MiJi_node.GetNameStr(item.id));
						simpleItemData3.valueStr = "";
						list2.Add(simpleItemData3);
					}
				}
			}
		}
		MiJiPageType type = (MiJiPageType)curMiJiPage.type;
		if ((uint)(type - 1) > 1u)
		{
			_ = type - 3;
			_ = 1;
		}
		else
		{
			gridBuff.gameObject.SetActive(list.Count > 0);
			gridBuff.DataProvider = list;
		}
	}

	private void RefreshChongling()
	{
		if (!IsActive(curMijiNodeInfo))
		{
			List<UIItemData> list = new List<UIItemData>();
			for (int i = 0; i < 4; i++)
			{
				UIItemData item = new UIItemData();
				list.Add(item);
			}
			gridCiTiao.DataProvider = list;
		}
		else
		{
			MiJiGraphMgr graphMgr = m_Entity.m_MiJiMgr.m_graphMgr;
			m_NodePro = MiJi_node.GetInfoById(curMijiNodeInfo.nodeId);
			List<WordEntryItem> wordEntry = graphMgr.GetWordEntry(m_NodePro.id, new List<Item>(), mbXiLian: false, mbIncludeEmpty: true);
			gridCiTiao.DataProvider = GetItemAttrDatas(wordEntry);
		}
		for (int j = 0; j < assisantItemList.Length; j++)
		{
			JingMaiAttriItemSlot_mobile jingMaiAttriItemSlot_mobile = gridCiTiao.GetSlot(j + 1) as JingMaiAttriItemSlot_mobile;
			if (jingMaiAttriItemSlot_mobile != null)
			{
				jingMaiAttriItemSlot_mobile.RefreshDesc(assisantItemList[j] != null);
			}
		}
	}

	private void RefreshProperty()
	{
		RefreshEffect();
		RefreshChongling();
		LayoutRebuilder.ForceRebuildLayoutImmediate(propParent);
		AppGame.Instance.WaitFrameDo(2, delegate
		{
			RefreshScroll();
		});
	}

	private List<UIItemData> GetItemAttrDatas(List<WordEntryItem> JingMaiAttriItemDatas)
	{
		List<UIItemData> list = new List<UIItemData>();
		if (JingMaiAttriItemDatas != null)
		{
			foreach (WordEntryItem JingMaiAttriItemData in JingMaiAttriItemDatas)
			{
				list.Add(JingMaiAttriItemData);
			}
		}
		for (int i = list.Count; i < 4; i++)
		{
			list.Add(new UIItemData());
		}
		return list;
	}

	private void RefreshMaterials()
	{
		m_NodePro = MiJi_node.GetInfoById(curMijiNodeInfo.nodeId);
		m_Entity.m_MiJiMgr.m_graphMgr.GetWordEntry(m_NodePro.id, new List<Item>());
		List<UIItemData> list = new List<UIItemData>();
		for (int i = 0; i < assisantItemList.Length; i++)
		{
			ChooseItemData chooseItemData = new ChooseItemData();
			chooseItemData.item = assisantItemList[i];
			chooseItemData.assisantType = (AssisantType)i;
			chooseItemData.chooseItemFromType = ChooseItemFromType.MiJi;
			chooseItemData.misValue1 = m_NodePro.id;
			list.Add(chooseItemData);
		}
		gridMaterial.DataProvider = list;
	}

	private void OnClickAddMaterial(int index)
	{
		for (int i = 0; i < materials.Count; i++)
		{
			RectTransform component = materials[i].FindChildCustom<RectTransform>("select");
			if (index == i)
			{
				component.SetActivate(active: true);
			}
			else
			{
				component.SetActivate(active: false);
			}
		}
	}

	private void OnClickSubMaterial(int index)
	{
		assisantItemList[index] = null;
		RefreshMaterials();
	}

	private void RefreshConditions()
	{
		ShowNodeInfo(curMijiNodeInfo);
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
		bool interactable = graphMgr.UpGradeNode(nodeInfo.graphGroupId, nodeInfo.nodeGroupId, bCheck: true, bForceUpdate) && AnswerViewNew.IsMatchMultCondition(infoById.activeJingMaiCondtion, 0);
		bool flag = graphMgr.IsNodeActive(nodeInfo.nodeId);
		List<UIItemData> list = new List<UIItemData>();
		MiJi_node_type type = (MiJi_node_type)infoById.type;
		if (type != MiJi_node_type.None && type != MiJi_node_type.Buff)
		{
			return;
		}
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
			mijibook.RefreshConditon(list);
			improveBtn.interactable = interactable;
			return;
		}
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
		mijibook.RefreshConditon(list);
		improveBtn.interactable = true;
	}
}
