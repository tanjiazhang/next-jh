using System;
using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;

public class JingJieGraphView : MonoBehaviour
{
	public UIItemGrid gridJingJieGraph;

	public JingJieGraphShenmenView m_JingJieGraphShenmenView;

	public TextMeshProUGUI textXiuWei;

	public TextMeshProUGUI textGanWu;

	private JingJieNodeItemSlot m_selectedNode;

	public void OnOpen()
	{
		UIItemGrid uIItemGrid = gridJingJieGraph;
		uIItemGrid._OnSelect = (UIItemGrid.OnSelect)Delegate.Remove(uIItemGrid._OnSelect, new UIItemGrid.OnSelect(GraphChangeSelect));
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		UIItemGrid uIItemGrid2 = gridJingJieGraph;
		uIItemGrid2._OnSelect = (UIItemGrid.OnSelect)Delegate.Combine(uIItemGrid2._OnSelect, new UIItemGrid.OnSelect(GraphChangeSelect));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		base.gameObject.SetActive(value: true);
		RefreshView();
	}

	public void RefreshView()
	{
		if (gridJingJieGraph == null)
		{
			return;
		}
		List<UIItemData> list = new List<UIItemData>();
		int itemSlotIndex = 0;
		bool flag = false;
		int num = 0;
		foreach (JingJieNodeInfo value in JingJie_graph.allNodeInfoList.Values)
		{
			list.Add(value);
			if (!flag)
			{
				if (value.nodeGroupId == WorldManager.Instance.m_PlayerEntity.m_JingJieGraphMgr.curSelectedNodeGroup)
				{
					itemSlotIndex = num;
					flag = true;
				}
				else
				{
					num++;
				}
			}
		}
		gridJingJieGraph.DataProvider = list;
		gridJingJieGraph.SelectItemSlot(itemSlotIndex);
		textXiuWei.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.XiuWei).ToString());
		textGanWu.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.GanWu).ToString());
	}

	public void OnClose()
	{
		UIItemGrid uIItemGrid = gridJingJieGraph;
		uIItemGrid._OnSelect = (UIItemGrid.OnSelect)Delegate.Remove(uIItemGrid._OnSelect, new UIItemGrid.OnSelect(GraphChangeSelect));
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		base.gameObject.SetActive(value: false);
		m_JingJieGraphShenmenView.OnClose();
	}

	protected bool OnMPEventHandler(MPEventArgs args)
	{
		MPETypes type = args.Type;
		if (type != MPETypes.ATT_CHANGE && type == MPETypes.UPDATE_JINGJIE_VIEW)
		{
			RefreshView();
		}
		return true;
	}

	public void GraphChangeSelect(UIItemSlot selected)
	{
		JingJieNodeItemSlot jingJieNodeItemSlot = selected as JingJieNodeItemSlot;
		if (!(jingJieNodeItemSlot == null))
		{
			m_selectedNode = jingJieNodeItemSlot;
			WorldManager.Instance.m_PlayerEntity.m_JingJieGraphMgr.curSelectedNodeGroup = jingJieNodeItemSlot.nodeInfo.nodeGroupId;
			m_JingJieGraphShenmenView.OnOpen(m_selectedNode);
		}
	}
}
