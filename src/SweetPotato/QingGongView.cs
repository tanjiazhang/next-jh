using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace SweetPotato;

public class QingGongView : Form
{
	public UIItemGrid gridGraphNode;

	public UIItemGrid gridSuolve;

	public GameObject gbDoubtDetail;

	public TextMeshProUGUI progressValue;

	public TextMeshProUGUI qinggongValue;

	public TextMeshProUGUI qinggongdesc;

	public TextMeshProUGUI textXiuWei;

	public TextMeshProUGUI textGanWu;

	protected override void OnOpen()
	{
		base.OnOpen();
		Refresh();
	}

	public void Refresh(int index = 0)
	{
		gbDoubtDetail.SetActive(value: false);
		List<UIItemData> list = new List<UIItemData>();
		foreach (QingGongNodeInfo item2 in QingGong_graph.allNodeInfoDic[1])
		{
			if (item2 != null)
			{
				list.Add(item2);
			}
		}
		gridGraphNode.AutoSelect = false;
		gridGraphNode.DataProvider = list;
		List<UIItemData> list2 = new List<UIItemData>();
		for (int i = 0; i < list.Count; i++)
		{
			QingGongSuolveItemData item = new QingGongSuolveItemData();
			list2.Add(item);
		}
		gridSuolve.AutoSelect = false;
		gridSuolve.DataProvider = list2;
		gridSuolve.SelectItemSlot(index);
		progressValue.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.m_DirActiveNode.Count + "/" + QingGong_graph.allNodeInfoDic[1].Count);
		textXiuWei.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.XiuWei).ToString());
		textGanWu.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.GanWu).ToString());
	}

	public void OnClickClose()
	{
		Form.SafeClose(FormType.FORM_TYPE_QINGGONG_VIEW);
	}

	public void OnClickDoubt()
	{
		gbDoubtDetail.SetActive(!gbDoubtDetail.activeInHierarchy);
	}

	public void OnShowIconDetail(QingGong_node qingGong_node)
	{
		if (qingGong_node != null)
		{
			qinggongValue.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.QingGongMax).ToString());
			qinggongdesc.SetLocalText(QingGong_node.GetDescStr(qingGong_node.id));
		}
	}

	public void SelectSlotNode(int index)
	{
		if (gridGraphNode.SelectIndex != index)
		{
			gridGraphNode.SelectItemSlot(index);
		}
	}

	public void SelectSlotSuolve(int index)
	{
		if (gridSuolve.SelectIndex != index)
		{
			gridSuolve.SelectItemSlot(index);
		}
	}

	public void OnShowProgress()
	{
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_QINGGONG_VIEW;
	}
}
