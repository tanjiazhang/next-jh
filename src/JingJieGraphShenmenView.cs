using System;
using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JingJieGraphShenmenView : JingJieGraphDetailView
{
	public UIItemGrid grid_guling;

	public UIItemGrid grid_yongling;

	public UIItemGrid grid_conditionJingmai;

	public TextMeshProUGUI m_nameTitle;

	public GameObject gbCostXiuWei;

	public TextMeshProUGUI m_CostXiuWei;

	public GameObject gbCostGanWu;

	public TextMeshProUGUI m_CostGanWu;

	public TextMeshProUGUI m_SuccessrateValue;

	public Button m_activationBtn;

	private JingJie_node jingJie_Node;

	public GameObject gbSuccess;

	public TextMeshProUGUI textSuccess;

	public GameObject gbNewestTitle;

	public Image bgNewestTitle;

	public Image newestTitle;

	public LearnViewNew m_LearnViewNew;

	private void Awake()
	{
		gbSuccess.SetActive(value: false);
	}

	public override void OnOpen(UIItemSlot selectedNode)
	{
		if (!mbOpen)
		{
			mbOpen = true;
		}
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		base.OnOpen(selectedNode);
	}

	public override void OnClose()
	{
		if (mbOpen)
		{
			mbOpen = false;
		}
		gbSuccess.SetActive(value: false);
		base.OnClose();
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
	}

	protected virtual bool OnMPEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.UPDATE_JINGJIE_VIEW)
		{
			ShowDetail();
		}
		return true;
	}

	private void ResetDetail()
	{
		m_activationBtn.interactable = false;
	}

	public override void ShowDetail()
	{
		ResetDetail();
		if (m_selectedNode == null || m_selectedNode.nodeInfo == null)
		{
			return;
		}
		jingJie_Node = JingJie_node.GetInfoByGroup(m_selectedNode.nodeInfo.nodeGroupId);
		if (jingJie_Node == null)
		{
			return;
		}
		JingJie_node infoById = JingJie_node.GetInfoById(WorldManager.Instance.m_PlayerEntity.m_JingJieGraphMgr.GetNodeId(m_selectedNode.nodeInfo.nodeGroupId));
		if (infoById == null)
		{
			gbNewestTitle.SetActive(value: false);
		}
		else
		{
			gbNewestTitle.SetActive(value: true);
			newestTitle.sprite = Tools.GetIconSprite(IconType.IT_JING_JIE, infoById.group + "_2");
			newestTitle.SetNativeSize();
		}
		bgNewestTitle.color = (isNodeActive ? Color.white : Color.gray);
		m_nameTitle.SetLocalText(JingJie_node.GetNameStr(jingJie_Node.id));
		List<NodeAttriItemData> attri = WorldManager.Instance.m_PlayerEntity.m_JingJieGraphMgr.GetAttri(jingJie_Node.id);
		grid_guling.DataProvider = GetItemAttrDatas(attri);
		List<UIItemData> list = new List<UIItemData>();
		if (WorldManager.Instance.m_PlayerEntity.m_JingJieGraphMgr.IsNodeActive(jingJie_Node.id))
		{
			grid_yongling.gameObject.SetActive(value: true);
			int[] strYongling = jingJie_Node.strYongling;
			if (strYongling != null)
			{
				int[] array = strYongling;
				foreach (int spellId in array)
				{
					YongLingItemData yongLingItemData = new YongLingItemData();
					yongLingItemData.spellId = spellId;
					list.Add(yongLingItemData);
				}
			}
			grid_yongling.DataProvider = list;
		}
		else
		{
			grid_yongling.gameObject.SetActive(value: false);
		}
		List<UIItemData> list2 = new List<UIItemData>();
		if (jingJie_Node.condJingmai != 0)
		{
			JingJieActiveConditionItemData jingJieActiveConditionItemData = new JingJieActiveConditionItemData();
			jingJieActiveConditionItemData.value = jingJie_Node.condJingmai;
			jingJieActiveConditionItemData.activeCondType = ActiveCondType.JingMai;
			list2.Add(jingJieActiveConditionItemData);
		}
		if (jingJie_Node.condWuZang != 0)
		{
			JingJieActiveConditionItemData jingJieActiveConditionItemData2 = new JingJieActiveConditionItemData();
			jingJieActiveConditionItemData2.value = jingJie_Node.condWuZang;
			jingJieActiveConditionItemData2.activeCondType = ActiveCondType.WuZang;
			list2.Add(jingJieActiveConditionItemData2);
		}
		if (Tools.IsStrAvailable(jingJie_Node.condNeedItem))
		{
			string[] array2 = jingJie_Node.condNeedItem.Split('|');
			if (array2.Length == 2)
			{
				JingJieActiveConditionItemData jingJieActiveConditionItemData3 = new JingJieActiveConditionItemData();
				jingJieActiveConditionItemData3.id = int.Parse(array2[0]);
				jingJieActiveConditionItemData3.value = int.Parse(array2[1]);
				jingJieActiveConditionItemData3.activeCondType = ActiveCondType.Item;
				list2.Add(jingJieActiveConditionItemData3);
			}
		}
		if (Tools.IsStrAvailable(jingJie_Node.condNeedAttri))
		{
			string[] array3 = jingJie_Node.condNeedAttri.Split('|');
			if (array3.Length == 2)
			{
				JingJieActiveConditionItemData jingJieActiveConditionItemData4 = new JingJieActiveConditionItemData();
				jingJieActiveConditionItemData4.id = int.Parse(array3[0]);
				jingJieActiveConditionItemData4.value = int.Parse(array3[1]);
				jingJieActiveConditionItemData4.activeCondType = ActiveCondType.Attri;
				list2.Add(jingJieActiveConditionItemData4);
			}
		}
		if (jingJie_Node.condMiji != 0)
		{
			JingJieActiveConditionItemData jingJieActiveConditionItemData5 = new JingJieActiveConditionItemData();
			jingJieActiveConditionItemData5.id = jingJie_Node.condMiji;
			jingJieActiveConditionItemData5.activeCondType = ActiveCondType.MiJi;
			list2.Add(jingJieActiveConditionItemData5);
		}
		grid_conditionJingmai.DataProvider = list2;
		m_SuccessrateValue.SetLocalText(string.Format("{0:F}{1}", (float)WorldManager.Instance.m_PlayerEntity.m_JingJieGraphMgr.GetNodeSuccessRate(jingJie_Node.id) / 100f, "%"));
		JingMai_node_pos.GetInfoById(jingJie_Node.group);
		gbCostXiuWei.SetActive(value: true);
		m_CostXiuWei.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_JingJieGraphMgr.GetNeedXiuWei(jingJie_Node.id).ToString());
		gbCostGanWu.SetActive(value: true);
		m_CostGanWu.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_JingJieGraphMgr.GetNeedGanWu(jingJie_Node.id).ToString());
		m_activationBtn.gameObject.SetActive(!isNodeActive);
		m_activationBtn.interactable = bUp;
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

	public void OnClickActive()
	{
		if (WorldManager.Instance.m_PlayerEntity.m_JingJieGraphMgr.UpGradeNode(jingJie_Node.group))
		{
			gbSuccess.SetActive(value: true);
			textSuccess.SetLocalText(JingJie_node.GetNameStr(jingJie_Node.id));
		}
	}

	public void OnClickSuccess()
	{
		gbSuccess.SetActive(value: false);
	}

	public void OnClickXiuLian()
	{
		if (m_LearnViewNew != null)
		{
			m_LearnViewNew.OnClickJingJie();
		}
	}
}
