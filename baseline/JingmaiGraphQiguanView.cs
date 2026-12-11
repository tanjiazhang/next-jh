using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JingmaiGraphQiguanView : SelectablePanelHolder
{
	public UIItemGrid grid_qiguan;

	public JingMaiGraphView m_JingMaiGraphView;

	public GameObject gbZanWeiDaTong;

	public GameObject gbDaTong;

	public UIItemGrid grid_attri;

	public UIItemGrid grid_wordEntry;

	public TextMeshProUGUI curZhenliText;

	public TextMeshProUGUI yijihuoText;

	public GameObject gbUnYunXingTip;

	public GameObject gbYunXingTip;

	public Button btnYunXing;

	public Button btnYunXingCancel;

	public bool mbEquipState;

	[HideInInspector]
	public JingMaiQiguanDetailItemSlot m_selectedNodeDetail;

	public JingMaiGraphMgr targetJingMaiGraphMgr => targetNpcEntity.m_JingMaiGraphMgr;

	public NpcEntity targetNpcEntity => JingMaiGraphView.Instance.m_NpcEntity;

	public void OnOpen()
	{
		mbEquipState = false;
		AudioController.PlayBtn("system_jingmaiqiehuan");
		base.gameObject.SetActive(value: true);
		if (m_JingMaiGraphView != null && m_JingMaiGraphView.m_JingmaiGraphDetailView != null)
		{
			m_JingMaiGraphView.m_JingmaiGraphDetailView.RefreshWuZangCuiLianDetail();
		}
		RefreshNode();
		Refresh();
		mbEquipState = false;
		gbUnYunXingTip.SetActive(value: true);
		gbYunXingTip.SetActive(value: false);
		btnYunXing.SetActivate(active: true);
		btnYunXingCancel.SetActivate(active: false);
		CheckSelectablePanel();
		RefreshResource();
	}

	public void RefreshResource()
	{
		Canvas component = GetComponent<Canvas>();
		if ((bool)component)
		{
			LearnViewNew.Instance.RefreshResourceNum(AttriType.XiuWei, component.sortingOrder);
		}
	}

	public void Refresh()
	{
		curZhenliText.SetLocalText(targetNpcEntity.m_GuanTongManager.GetEditZhenLiValueShowString());
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		for (int i = 90000; i <= 130000; i += 10000)
		{
			num3++;
			if (targetJingMaiGraphMgr.IsNodeActive(i))
			{
				num++;
			}
			if (targetJingMaiGraphMgr.IsWuZangNodeEquiped(i))
			{
				num2++;
			}
		}
		yijihuoText.SetLocalText(num + "/" + num3);
		gbZanWeiDaTong.SetActive(num2 <= 0);
		gbDaTong.SetActive(num2 > 0);
		if (num2 > 0)
		{
			List<NodeAttriItemData> playerWuZangEquipedAttri = targetJingMaiGraphMgr.GetPlayerWuZangEquipedAttri();
			grid_attri.DataProvider = GetItemAttrDatas(playerWuZangEquipedAttri);
			List<WordEntryItem> playerWuZangEquipedWordEntry = targetJingMaiGraphMgr.GetPlayerWuZangEquipedWordEntry();
			grid_wordEntry.DataProvider = GetItemAttrDatas(playerWuZangEquipedWordEntry);
			LayoutRebuilder.ForceRebuildLayoutImmediate(grid_attri.GetComponent<RectTransform>());
			LayoutRebuilder.ForceRebuildLayoutImmediate(grid_wordEntry.GetComponent<RectTransform>());
			LayoutRebuilder.ForceRebuildLayoutImmediate(grid_attri.transform.parent.GetComponent<RectTransform>());
		}
	}

	public void SelectNode()
	{
		if (!(m_selectedNodeDetail == null))
		{
			int nIndex = m_selectedNodeDetail.nIndex;
			m_selectedNodeDetail.Dirty(isRightNow: true);
			grid_qiguan.SelectItemSlot(nIndex);
		}
	}

	public void RefreshNode(bool mbAutoSelect = false)
	{
		List<UIItemData> list = new List<UIItemData>();
		for (int i = 90000; i <= 130000; i += 10000)
		{
			JingMaiQiguanDetailItemData jingMaiQiguanDetailItemData = new JingMaiQiguanDetailItemData();
			jingMaiQiguanDetailItemData.nodeId = i;
			list.Add(jingMaiQiguanDetailItemData);
		}
		grid_qiguan.AutoSelect = mbAutoSelect;
		grid_qiguan.DataProvider = list;
	}

	public void OnClose()
	{
		OnClickYunXingCancel();
		base.gameObject.SetActive(value: false);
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

	public void OnClickYunXing()
	{
		if (mbEquipState)
		{
			return;
		}
		gbUnYunXingTip.SetActive(value: false);
		gbYunXingTip.SetActive(value: true);
		btnYunXing.SetActivate(active: false);
		btnYunXingCancel.SetActivate(active: true);
		mbEquipState = true;
		if (m_JingMaiGraphView != null && m_JingMaiGraphView.m_JingmaiGraphDetailView != null)
		{
			m_JingMaiGraphView.m_JingmaiGraphDetailView.RefreshWuZangCuiLianDetail();
			if (m_JingMaiGraphView.m_JingmaiGraphDetailView.tihuanXinfaInfo.activeInHierarchy)
			{
				m_JingMaiGraphView.m_JingmaiGraphDetailView.tihuanXinfaInfo.gameObject.SetActive(value: false);
			}
			m_JingMaiGraphView.m_JingmaiGraphDetailView.CloseTiHuanHighlight();
			CommonTipView commonTipView = FormManager.Instance.FindStack("CommonTipView") as CommonTipView;
			if (commonTipView != null)
			{
				commonTipView.CloseAllTips();
				commonTipView.Close();
			}
		}
		RefreshNode();
	}

	public void OnClickYunXingCancel()
	{
		if (mbEquipState)
		{
			gbUnYunXingTip.SetActive(value: true);
			gbYunXingTip.SetActive(value: false);
			btnYunXing.SetActivate(active: true);
			btnYunXingCancel.SetActivate(active: false);
			mbEquipState = false;
			if (m_JingMaiGraphView != null && m_JingMaiGraphView.m_JingmaiGraphDetailView != null)
			{
				m_JingMaiGraphView.m_JingmaiGraphDetailView.RefreshWuZangCuiLianDetail();
			}
			RefreshNode();
		}
	}
}
