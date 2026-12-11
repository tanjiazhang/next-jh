using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class JingMaiRenDuView : SelectablePanelHolder
{
	public static JingMaiRenDuView Instance;

	public UIItemGrid gridJingMaiGraph;

	public JingMaiGraphDetailView m_JingmaiGraphDetailView;

	public TextMeshProUGUI textXiuWei;

	public TextMeshProUGUI textGanWu;

	public GameObject[] renmailineliang = new GameObject[8];

	public GameObject[] dumailineliang = new GameObject[8];

	public ToggleEx taolu1Toggle;

	public UIItemGrid gridSelectedXinfa;

	public GameObject xinfaSelectPanel;

	public ToggleEx allToggle;

	public ToggleEx jianToggle;

	public ToggleEx daoToggle;

	public ToggleEx qiangToggle;

	public ToggleEx quanToggle;

	public ToggleEx tongyongToggle;

	public UIItemGrid gridXinfaSelect;

	public ScrollRect scrollRect_xinfaSelect;

	public TextMeshProUGUI textZhenLiZhi;

	public UIItemGrid gridEffect;

	public GameObject tip;

	public GameObject centerXinFa;

	public Button backBtn;

	private long curSelectedXinfaId;

	public int curSelectedXinfaIndex = -1;

	private long curSelectXinfaId;

	private JingMaiGraphMgr targetJingMaiGraphMgr => targetNpcEntity.m_JingMaiGraphMgr;

	public NpcEntity targetNpcEntity => JingMaiGraphView.Instance?.m_NpcEntity;

	private new void Awake()
	{
		base.Awake();
		Instance = this;
	}

	public void OnOpen()
	{
		curSelectedXinfaId = 0L;
		curSelectXinfaId = 0L;
		curSelectedXinfaIndex = -1;
		base.gameObject.SetActive(value: true);
		xinfaSelectPanel.SetActive(value: false);
		tip.SetActive(value: false);
		RefreshRenDuPart(mbEventRefresh: false, mbFirstOpen: true);
		int num = 0;
		int num2 = 0;
		for (int i = 10000; i <= 10080 && targetJingMaiGraphMgr.IsNodeActive(i); i += 10)
		{
			num = i;
		}
		for (int j = 20000; j <= 20080 && targetJingMaiGraphMgr.IsNodeActive(j); j += 10)
		{
			num2 = j;
		}
		if (num != 0)
		{
			Showlineliang(num);
		}
		if (num2 != 0)
		{
			Showlineliang(num2);
		}
		taolu1Toggle.isOn = true;
		OnClickTaoLu0();
	}

	public void OnClose()
	{
		base.gameObject.SetActive(value: false);
		curSelectedXinfaId = 0L;
		curSelectedXinfaIndex = -1;
		curSelectXinfaId = 0L;
	}

	public void OnClickTaoLu0()
	{
		if (taolu1Toggle.isOn)
		{
			RefreshGuanTongPart();
		}
	}

	public bool ProcessEscKey()
	{
		if (xinfaSelectPanel.gameObject.activeInHierarchy)
		{
			OnClickHideXinfaSelectPanel();
			return true;
		}
		JingMaiGraphView.Instance.OnCloseRenDu();
		return true;
	}

	public void RefreshRenDuPart(bool mbEventRefresh = false, bool mbFirstOpen = false)
	{
		if (!base.gameObject.activeInHierarchy || gridJingMaiGraph == null)
		{
			return;
		}
		if (mbEventRefresh)
		{
			m_JingmaiGraphDetailView.OnOpen(gridJingMaiGraph.SelectItem);
		}
		List<UIItemData> list = new List<UIItemData>();
		int itemSlotIndex = 0;
		bool flag = false;
		int num = 0;
		int nodeId = targetJingMaiGraphMgr.GetNodeId(targetJingMaiGraphMgr.curSelectedNodeGroup);
		foreach (JingMaiNodeInfo value in JingMai_graph.renduNodeInfoList.Values)
		{
			list.Add(value);
			if (!flag)
			{
				if (value.nodeId == nodeId)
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
		if (mbFirstOpen)
		{
			gridJingMaiGraph.AutoSelect = false;
		}
		gridJingMaiGraph.DataProvider = list;
		if (!mbFirstOpen)
		{
			gridJingMaiGraph.SelectItemSlot(itemSlotIndex);
		}
		m_SelectablePanel.ReCalcSelectables();
		m_SelectablePanel.CurrentSelection(null);
		if (gridJingMaiGraph.SelectItem == null)
		{
			gridJingMaiGraph.SelectItemSlot(0);
		}
		if (gridJingMaiGraph.SelectItem != null)
		{
			m_SelectablePanel.FirstSelectable = gridJingMaiGraph.SelectItem.gameObject.GetComponent<Selectable>();
		}
		textXiuWei.SetLocalText(LocalString.xiuwei2 + targetNpcEntity.m_AttriManager.GetAttriResult(AttriType.XiuWei));
		textGanWu.SetLocalText(LocalString.ganwu + targetNpcEntity.m_AttriManager.GetAttriResult(AttriType.GanWu));
	}

	public void Showlineliang(int lastActiveNodeId)
	{
		if (lastActiveNodeId / 10000 == 1)
		{
			for (int i = 0; i < renmailineliang.Length; i++)
			{
				renmailineliang[i].SetActive(i == lastActiveNodeId % 10000 / 10);
			}
		}
		else
		{
			for (int j = 0; j < dumailineliang.Length; j++)
			{
				dumailineliang[j].SetActive(j == lastActiveNodeId % 10000 / 10);
			}
		}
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

	public void RefreshView()
	{
		List<UIItemData> list = new List<UIItemData>();
		int itemSlotIndex = 0;
		bool flag = false;
		int num = 0;
		int nodeId = targetNpcEntity.m_JingMaiGraphMgr.GetNodeId(targetNpcEntity.m_JingMaiGraphMgr.curSelectedNodeGroup);
		foreach (JingMaiNodeInfo value in JingMai_graph.renduNodeInfoList.Values)
		{
			list.Add(value);
			if (!flag)
			{
				if (value.nodeId == nodeId)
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
		gridJingMaiGraph.AutoSelect = false;
		gridJingMaiGraph.DataProvider = list;
		if (flag)
		{
			gridJingMaiGraph.SelectItemSlot(itemSlotIndex);
		}
		RefreshGuanTongPart();
	}

	public void RefreshGuanTongPart()
	{
		List<long> equipSpell = targetNpcEntity.m_GuanTongManager.GetEquipSpell(targetNpcEntity.m_GuanTongManager.curEditPlanId);
		List<UIItemData> list = new List<UIItemData>();
		foreach (long item in equipSpell)
		{
			JingMaiGuantongXinfaItemData jingMaiGuantongXinfaItemData = new JingMaiGuantongXinfaItemData();
			jingMaiGuantongXinfaItemData.xinfaId = item;
			list.Add(jingMaiGuantongXinfaItemData);
		}
		gridSelectedXinfa.DataProvider = list;
		textZhenLiZhi.SetLocalText(targetNpcEntity.m_GuanTongManager.GetEditZhenLiValueShowString());
		List<UIItemData> list2 = new List<UIItemData>();
		foreach (long newEffectId in targetNpcEntity.m_GuanTongManager.newEffectIdList)
		{
			JingMaiGuanTongEffectItemData jingMaiGuanTongEffectItemData = new JingMaiGuanTongEffectItemData();
			jingMaiGuanTongEffectItemData.effectId = newEffectId;
			list2.Add(jingMaiGuanTongEffectItemData);
		}
		gridEffect.DataProvider = list2;
		xinfaSelectPanel.gameObject.SetActive(value: false);
	}

	public void ShowXinfaSelectPanel(long curXinfaId, int index)
	{
		curSelectedXinfaId = curXinfaId;
		curSelectedXinfaIndex = index;
		xinfaSelectPanel.SetActive(value: true);
		allToggle.isOn = false;
		jianToggle.isOn = false;
		daoToggle.isOn = false;
		qiangToggle.isOn = false;
		quanToggle.isOn = false;
		tongyongToggle.isOn = false;
		switch (targetNpcEntity.m_SpellManager.curTaoluType)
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
		case TAOLU_TYPE.TAOLU_TONGYONG:
			tongyongToggle.isOn = true;
			break;
		case TAOLU_TYPE.TAOLU_ANQI:
			allToggle.isOn = true;
			break;
		case TAOLU_TYPE.TAOLU_NULL:
			break;
		}
	}

	public void OnClickAll()
	{
		if (allToggle.isOn)
		{
			ShowSelectXinfa(TAOLU_TYPE.TAOLU_ANQI);
		}
	}

	public void OnClickJian()
	{
		if (jianToggle.isOn)
		{
			ShowSelectXinfa(TAOLU_TYPE.TAOLU_JIAN);
		}
	}

	public void OnClickDao()
	{
		if (daoToggle.isOn)
		{
			ShowSelectXinfa(TAOLU_TYPE.TAOLU_DAO);
		}
	}

	public void OnClickQiang()
	{
		if (qiangToggle.isOn)
		{
			ShowSelectXinfa(TAOLU_TYPE.TAOLU_QIANG);
		}
	}

	public void OnClickQuan()
	{
		if (quanToggle.isOn)
		{
			ShowSelectXinfa(TAOLU_TYPE.TAOLU_QUAN);
		}
	}

	public void OnClickTongYong()
	{
		if (tongyongToggle.isOn)
		{
			ShowSelectXinfa(TAOLU_TYPE.TAOLU_TONGYONG);
		}
	}

	private void ShowSelectXinfa(TAOLU_TYPE _taoluType)
	{
		if (targetNpcEntity == null)
		{
			return;
		}
		List<long> learntSpellByType = targetNpcEntity.GetLearntSpellByType(SpellType.ST_GONGTI, _taoluType);
		List<UIItemData> list = new List<UIItemData>();
		foreach (long item in learntSpellByType)
		{
			JingMaiGuantongXinfaItemData jingMaiGuantongXinfaItemData = new JingMaiGuantongXinfaItemData();
			jingMaiGuantongXinfaItemData.xinfaId = item;
			list.Add(jingMaiGuantongXinfaItemData);
		}
		gridXinfaSelect.DataProvider = list;
		scrollRect_xinfaSelect.verticalNormalizedPosition = 1f;
		SelectablePanel component = xinfaSelectPanel.GetComponent<SelectablePanel>();
		if (component != null && list.Count > 0)
		{
			gridXinfaSelect.SelectItemSlot(0);
			component.ReCalcSelectables();
			component.CurrentSelection(null);
			component.FirstSelectable = gridXinfaSelect.SelectItem.gameObject.GetComponent<Selectable>();
		}
	}

	public void SelectedXinfa(long xinfaId)
	{
		xinfaSelectPanel.SetActive(value: false);
		if (SpellPrototype.GetSpellProtype(xinfaId) == null)
		{
			return;
		}
		if (targetNpcEntity.m_JingMaiEditManager.HasData() || targetJingMaiGraphMgr.m_DirEquipedNodeWuZang.Count > 0)
		{
			tip.SetActive(value: true);
			curSelectXinfaId = xinfaId;
			return;
		}
		if (curSelectedXinfaId == xinfaId)
		{
			targetNpcEntity.m_GuanTongManager.UnEquipSpell(xinfaId, 0);
		}
		else
		{
			targetNpcEntity.m_GuanTongManager.EquipSpell(curSelectedXinfaIndex, xinfaId, 0);
		}
		targetNpcEntity.m_JingMaiEditManager.ResetAllActiveZhouTian();
		targetJingMaiGraphMgr.UnEquipWuZangNodeAll();
		ResetZhenLiValue();
	}

	public void OnClickHideXinfaSelectPanel()
	{
		if (!JingMaiGraphView.Instance.yindao)
		{
			xinfaSelectPanel.SetActive(value: false);
		}
	}

	public void OnClickTipSure()
	{
		tip.SetActive(value: false);
		if (curSelectXinfaId != 0L)
		{
			if (curSelectedXinfaId == curSelectXinfaId)
			{
				targetNpcEntity.m_GuanTongManager.UnEquipSpell(curSelectXinfaId, 0);
			}
			else
			{
				targetNpcEntity.m_GuanTongManager.EquipSpell(curSelectedXinfaIndex, curSelectXinfaId, 0);
			}
			targetNpcEntity.m_JingMaiEditManager.ResetAllActiveZhouTian();
			targetJingMaiGraphMgr.UnEquipWuZangNodeAll();
			ResetZhenLiValue();
		}
	}

	public void OnClickTipCancel()
	{
		tip.SetActive(value: false);
		curSelectXinfaId = 0L;
	}

	private void ResetZhenLiValue()
	{
		List<long> equipSpell = targetNpcEntity.m_GuanTongManager.GetEquipSpell(targetNpcEntity.m_GuanTongManager.curEditPlanId);
		int num = 0;
		for (int i = 0; i < equipSpell.Count; i++)
		{
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(equipSpell[i]);
			if (spellProtype != null)
			{
				int num2 = ((i == 0) ? spellProtype.equipaddzhenli : ((int)((float)spellProtype.equipaddzhenli * 0.3f)));
				num += num2;
			}
		}
		targetNpcEntity.m_GuanTongManager.SetZhenLiValue(num);
		textZhenLiZhi.SetLocalText(targetNpcEntity.m_GuanTongManager.GetEditZhenLiValueShowString());
	}
}
