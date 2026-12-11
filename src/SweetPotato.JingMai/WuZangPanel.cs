using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.JingMai;

public class WuZangPanel : SelectablePanelHolder
{
	public Image img_ClickMask;

	public Canvas canvasMask;

	public GameObject go_CuiLianMask;

	public TextMeshProUGUI txt_ActiveCount;

	public UIItemGrid nodeGrid;

	public GameObject tip_EnterCuiLian;

	public GameObject tip_CuiLian;

	public RectTransform tip_Button;

	public Button btn_CuiLian;

	public Button btn_Back;

	public WuZangInfoPanel panel_Info;

	private bool m_IsCuiLian;

	public int SelectNodeId { get; private set; }

	public bool HasEquipedNode { get; private set; }

	private JingMaiGraphViewNew GraphView => JingMaiGraphViewNew.Instance;

	private new void Awake()
	{
		base.Awake();
		btn_CuiLian.onClick.AddListener(OnBtnCuiLianClick);
		btn_Back.onClick.AddListener(OnBtnBackClick);
		img_ClickMask.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
		{
			GraphView.CloseDetailPanel();
		};
	}

	private new void OnEnable()
	{
		base.OnEnable();
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
	}

	private new void OnDisable()
	{
		base.OnDisable();
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
	}

	public void OpenPanel()
	{
		base.gameObject.SetActive(value: true);
		if (canvasMask != null)
		{
			canvasMask.sortingOrder = LearnViewNew.Instance.CanvasSorting + 2;
		}
		go_CuiLianMask.SetActivate(active: false);
		SelectNodeId = 0;
		InitNodeMap();
		m_IsCuiLian = false;
		ChangeBtnAndTipState();
		panel_Info.InitPanel();
	}

	private void InitNodeMap()
	{
		List<UIItemData> list = new List<UIItemData>();
		JingMaiQiguanDetailItemData jingMaiQiguanDetailItemData = null;
		for (int i = 90000; i <= 130000; i += 10000)
		{
			jingMaiQiguanDetailItemData = new JingMaiQiguanDetailItemData();
			jingMaiQiguanDetailItemData.nodeId = i;
			list.Add(jingMaiQiguanDetailItemData);
		}
		nodeGrid.DataProvider = list;
		RefreshNodeCountText();
		RefreshNodeEquipState();
	}

	private void RefreshNodeCountText()
	{
		int num = 0;
		int num2 = 0;
		for (int i = 90000; i <= 130000; i += 10000)
		{
			if (GraphView.IsNodeActive(i))
			{
				num++;
			}
			num2++;
		}
		txt_ActiveCount.SetLocalText($"{num}/{num2}");
	}

	private void RefreshNodeEquipState()
	{
		for (int i = 90000; i <= 130000; i += 10000)
		{
			if (GraphView.IsWuZangNodeEquiped(i))
			{
				HasEquipedNode = true;
				return;
			}
		}
		HasEquipedNode = false;
	}

	public void OnNodeSelect(int nodeId)
	{
		SelectNodeId = nodeId;
		if (m_IsCuiLian)
		{
			if (GraphView.IsWuZangNodeEquiped(nodeId))
			{
				GraphView.UnequipWuZangNode(nodeId);
			}
			else if (!GraphView.IsNodeActive(nodeId))
			{
				Tools.ShowItemUsedPop(LocalString.cantactivatewuzang);
			}
			else if (CheckZhenLiEnough(nodeId))
			{
				GraphView.EquipWuZangNode(nodeId);
			}
			else
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.currentnozhenqi);
			}
			RefreshNodeEquipState();
			panel_Info.RefreshPanel();
		}
		else
		{
			GraphView.OpenDetailPanel(nodeId);
		}
	}

	private bool CheckZhenLiEnough(int nodeId)
	{
		JingMai_node infoById = JingMai_node.GetInfoById(nodeId);
		if (infoById == null)
		{
			return false;
		}
		if (GraphView.GetRemainZhenLiValue() < infoById.costzhenli)
		{
			return false;
		}
		return true;
	}

	private void OnBtnCuiLianClick()
	{
		GraphView.CloseDetailPanel();
		go_CuiLianMask.SetActivate(active: true);
		m_IsCuiLian = true;
		ChangeBtnAndTipState();
		SelectNodeId = 0;
		nodeGrid.RefreshSlots(nodeGrid.DataProvider.Count);
	}

	private void OnBtnBackClick()
	{
		m_IsCuiLian = false;
		go_CuiLianMask.SetActivate(active: false);
		ChangeBtnAndTipState();
		SelectNodeId = 0;
		nodeGrid.RefreshSlots(nodeGrid.DataProvider.Count);
	}

	private void ChangeBtnAndTipState()
	{
		tip_EnterCuiLian.SetActive(!m_IsCuiLian);
		tip_CuiLian.SetActive(m_IsCuiLian);
		btn_CuiLian.SetActivate(!m_IsCuiLian);
		btn_Back.SetActivate(m_IsCuiLian);
	}

	public void ClosePanel()
	{
		base.gameObject.SetActive(value: false);
	}

	private bool OnMPEvent(MPEventArgs args)
	{
		switch (args.Type)
		{
		case MPETypes.UPDATE_JINGMAI_VIEW:
			nodeGrid.RefreshSlots(nodeGrid.DataProvider.Count);
			RefreshNodeCountText();
			break;
		case MPETypes.Switch_Teammate:
			OpenPanel();
			break;
		}
		return true;
	}
}
