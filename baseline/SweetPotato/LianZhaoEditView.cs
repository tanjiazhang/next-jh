using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class LianZhaoEditView : MonoBehaviour
{
	public ToggleEx jianToggle;

	public ToggleEx daoToggle;

	public ToggleEx qiangToggle;

	public ToggleEx quanToggle;

	public Image jianActive;

	public Image daoActive;

	public Image qiangActive;

	public Image quanActive;

	public UIItemGrid gridGraphNode;

	public UIItemGrid gridZhaoShi;

	public TAOLU_TYPE curEditTaoluType;

	private SpellEditView SpellEditView;

	public RectTransform xiulianitems;

	public TextMeshProUGUI xiuliancgl;

	public Item[] assisantItemList = new Item[3];

	public TextMeshProUGUI qianshiname;

	public RectTransform qianshiObj;

	public TextMeshProUGUI jinengname;

	public TextMeshProUGUI title;

	public Image iconIndex;

	public TextMeshProUGUI neigong;

	public TextMeshProUGUI waigong;

	public TextMeshProUGUI range;

	public TextMeshProUGUI desc;

	public UIItemGrid gridQianshi;

	public UIItemGrid gridGuling;

	public UIItemGrid gridCiTiao;

	public GameObject gbCost;

	public TextMeshProUGUI gbCostTitle;

	public UIItemGrid gridCost;

	public Button btnXiuLian;

	private List<CondResult> condResultsList = new List<CondResult>();

	private LianZhao_node miJi_Node;

	private LianZhaoItemSlot curSelectedNodeSlot;

	private void Awake()
	{
	}

	public void OnOpen()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		SpellEditView = base.transform.GetComponentInParent<LearnViewNew>().m_spellEditView;
		base.gameObject.SetActive(value: true);
		UpdateToggle();
		UpdateActiveTaoluToggleIcon();
		RefreshGridGraphNode(WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType);
		RefreshGridZhaoShi(WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType);
	}

	public void UpdateToggle()
	{
		jianToggle.isOn = false;
		daoToggle.isOn = false;
		qiangToggle.isOn = false;
		quanToggle.isOn = false;
		switch (WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType)
		{
		case TAOLU_TYPE.TAOLU_JIAN:
			jianToggle.isOn = true;
			break;
		case TAOLU_TYPE.TAOLU_DAO:
			daoToggle.isOn = true;
			break;
		case TAOLU_TYPE.TAOLU_QIANG:
			qiangToggle.isOn = true;
			break;
		case TAOLU_TYPE.TAOLU_QUAN:
			quanToggle.isOn = true;
			break;
		}
	}

	private void UpdateActiveTaoluToggleIcon()
	{
		jianActive.gameObject.SetActive(value: false);
		daoActive.gameObject.SetActive(value: false);
		qiangActive.gameObject.SetActive(value: false);
		quanActive.gameObject.SetActive(value: false);
		switch (WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType)
		{
		case TAOLU_TYPE.TAOLU_JIAN:
			jianActive.gameObject.SetActive(value: true);
			break;
		case TAOLU_TYPE.TAOLU_DAO:
			daoActive.gameObject.SetActive(value: true);
			break;
		case TAOLU_TYPE.TAOLU_QIANG:
			qiangActive.gameObject.SetActive(value: true);
			break;
		case TAOLU_TYPE.TAOLU_QUAN:
			quanActive.gameObject.SetActive(value: true);
			break;
		}
	}

	public void OnClose()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		(HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView).CommonButtonGroup.Close();
	}

	private bool OnMPEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.EQUIP_LIANZHAO)
		{
			TAOLU_TYPE taoluType = (TAOLU_TYPE)args.Params[0];
			RefreshGridGraphNode(taoluType);
			RefreshGridZhaoShi(taoluType);
			UpdateToggle();
			UpdateActiveTaoluToggleIcon();
		}
		return true;
	}

	public void OnClickJian()
	{
		if (jianToggle.isOn)
		{
			RefreshGridGraphNode(TAOLU_TYPE.TAOLU_JIAN);
			RefreshGridZhaoShi(TAOLU_TYPE.TAOLU_JIAN);
			SpellEditView?.ShowChangeTaoLu(TAOLU_TYPE.TAOLU_JIAN, jianToggle);
		}
	}

	public void OnClickDao()
	{
		if (daoToggle.isOn)
		{
			RefreshGridGraphNode(TAOLU_TYPE.TAOLU_DAO);
			RefreshGridZhaoShi(TAOLU_TYPE.TAOLU_DAO);
			SpellEditView?.ShowChangeTaoLu(TAOLU_TYPE.TAOLU_DAO, daoToggle);
		}
	}

	public void OnClickQiang()
	{
		if (qiangToggle.isOn)
		{
			RefreshGridGraphNode(TAOLU_TYPE.TAOLU_QIANG);
			RefreshGridZhaoShi(TAOLU_TYPE.TAOLU_QIANG);
			SpellEditView?.ShowChangeTaoLu(TAOLU_TYPE.TAOLU_QIANG, qiangToggle);
		}
	}

	public void OnClickQuan()
	{
		if (quanToggle.isOn)
		{
			RefreshGridGraphNode(TAOLU_TYPE.TAOLU_QUAN);
			RefreshGridZhaoShi(TAOLU_TYPE.TAOLU_QUAN);
			SpellEditView?.ShowChangeTaoLu(TAOLU_TYPE.TAOLU_QUAN, quanToggle);
		}
	}

	private void RefreshGridGraphNode(TAOLU_TYPE taoluType)
	{
		curEditTaoluType = taoluType;
		List<UIItemData> list = new List<UIItemData>();
		if (LianZhao_graph.allNodeInfoDic.ContainsKey((int)taoluType))
		{
			foreach (LianZhaoNodeInfo item in LianZhao_graph.allNodeInfoDic[(int)taoluType])
			{
				if (item != null)
				{
					list.Add(item);
				}
			}
		}
		gridGraphNode.DataProvider = list;
		gridGraphNode.ChooseFirst();
	}

	private void RefreshGridZhaoShi(TAOLU_TYPE taoluType)
	{
		if (WorldManager.Instance?.m_PlayerEntity?.m_LianZhaoGraphMgr == null)
		{
			return;
		}
		List<int> equipLianZhao = WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.GetEquipLianZhao(taoluType);
		List<UIItemData> list = new List<UIItemData>();
		foreach (int item in equipLianZhao)
		{
			LianZhaoNodeInfo lianZhaoNodeInfo = new LianZhaoNodeInfo();
			lianZhaoNodeInfo.nodeId = item;
			lianZhaoNodeInfo.mbEquip = true;
			list.Add(lianZhaoNodeInfo);
		}
		gridZhaoShi.DataProvider = list;
	}

	public void OnClickUse()
	{
		foreach (UIItemSlot itemSlot in gridZhaoShi.GetItemSlots())
		{
			LianZhaoItemSlot lianZhaoItemSlot = itemSlot as LianZhaoItemSlot;
			if (lianZhaoItemSlot == null || lianZhaoItemSlot.nodeInfo == null)
			{
				WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.UnEquipLianZhao(curEditTaoluType, lianZhaoItemSlot.nIndex);
			}
			else
			{
				WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.EquipLianZhao(curEditTaoluType, lianZhaoItemSlot.nIndex, lianZhaoItemSlot.nodeInfo.nodeId);
			}
		}
	}

	public void ChangeAndRefreshAssistantItem(ChooseItemSlot chooseItemSlot)
	{
		if (!(chooseItemSlot == null) && chooseItemSlot.itemData != null)
		{
			if (chooseItemSlot.nIndex < assisantItemList.Length)
			{
				assisantItemList[chooseItemSlot.nIndex] = chooseItemSlot.itemData.item;
			}
			xiuliancgl.SetLocalText(string.Format("{0}{1:F}{2}", LocalString.successratio, WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.GetNodeSuccessRate(curSelectedNodeSlot.nodeInfo.nodeId, assisantItemList.ToList()), "%"));
		}
	}

	public void ShowNodeInfo(LianZhaoItemSlot slot)
	{
		if (slot == null || slot.nodeInfo == null)
		{
			return;
		}
		curSelectedNodeSlot = slot;
		LianZhaoNodeInfo nodeInfo = slot.nodeInfo;
		LianZhao_node infoById = LianZhao_node.GetInfoById(nodeInfo.nodeId);
		if (infoById == null)
		{
			return;
		}
		title.SetLocalText(LianZhao_node.GetNameStr(infoById.id));
		jinengname.SetLocalText(LianZhao_node.GetNameStr(infoById.id));
		iconIndex.sprite = Tools.GetIconSprite(IconType.IT_LIANZHAO, slot.logicIndex.ToString());
		desc.SetLocalText(LianZhao_node.GetDescStr(infoById.id));
		neigong.SetLocalText(infoById.neigongValue.ToString());
		waigong.SetLocalText(infoById.waigongValue.ToString());
		range.SetLocalText(LianZhao_node.GetRangeStr(infoById.id));
		LianZhao_node.IsOrignalForceActiveNode(nodeInfo.nodeId);
		bool flag = WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.IsNodeActive(nodeInfo.nodeId);
		List<NodeAttriItemData> zhaoshiQianShiNameDatas = WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.GetZhaoshiQianShiNameDatas(infoById.id);
		if (zhaoshiQianShiNameDatas.Count > 0)
		{
			qianshiObj.gameObject.SetActive(value: true);
			qianshiname.SetLocalText(string.Format(LocalString.qianshi, zhaoshiQianShiNameDatas.First().name_NOS));
		}
		else
		{
			qianshiObj.gameObject.SetActive(value: false);
		}
		List<NodeAttriItemData> attri = WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.GetAttri(infoById.id, mbXiLian: true);
		gridGuling.DataProvider = GetItemAttrDatas(attri);
		List<WordEntryItem> wordEntry = WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.GetWordEntry(infoById.id);
		gridCiTiao.DataProvider = GetItemAttrDatas(wordEntry);
		gbCost.SetActive(value: true);
		xiulianitems.gameObject.SetActive(flag);
		if (flag)
		{
			gbCostTitle.SetLocalText(LocalString.xiulian);
			List<UIItemData> dataProvider = new List<UIItemData>();
			gridCost.DataProvider = dataProvider;
		}
		else
		{
			gbCostTitle.SetLocalText(LocalString.lingwu2);
			List<UIItemData> list = new List<UIItemData>();
			foreach (KeyValuePair<int, int> item in infoById.needActiveItemDic)
			{
				SimpleItemData simpleItemData = new SimpleItemData();
				simpleItemData.textStr = ItemPrototype.GetNameStr(item.Key, mbUseQuaColor: false);
				simpleItemData.valueStr = "*" + item.Value;
				list.Add(simpleItemData);
			}
			gridCost.DataProvider = list;
		}
		List<UIItemData> list2 = new List<UIItemData>();
		for (int i = 0; i < assisantItemList.Length; i++)
		{
			ChooseItemData chooseItemData = new ChooseItemData();
			chooseItemData.item = assisantItemList[i];
			chooseItemData.assisantType = (AssisantType)i;
			chooseItemData.chooseItemFromType = ChooseItemFromType.LianZhao;
			chooseItemData.misValue1 = infoById.taoluType;
			chooseItemData.misValue2 = infoById.id;
			list2.Add(chooseItemData);
		}
		xiulianitems.GetComponent<UIItemGrid>().DataProvider = list2;
		xiuliancgl.SetLocalText(string.Format("{0}{1:F}{2}", LocalString.successratio, WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.GetNodeSuccessRate(curSelectedNodeSlot.nodeInfo.nodeId, assisantItemList.ToList()), "%"));
	}

	private List<UIItemData> GetItemAttrDatas(List<NodeAttriItemData> JingMaiAttriItemDatas)
	{
		List<UIItemData> list = new List<UIItemData>();
		foreach (NodeAttriItemData JingMaiAttriItemData in JingMaiAttriItemDatas)
		{
			list.Add(JingMaiAttriItemData);
		}
		return list;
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

	public void OnClickXiuLian()
	{
		if (!(curSelectedNodeSlot == null))
		{
			curSelectedNodeSlot.OnClickXiuLian();
		}
	}
}
