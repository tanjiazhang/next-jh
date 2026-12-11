using System.Collections.Generic;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QingGongNodeItemSlot : UIItemSlot
{
	public QingGongView qingGongView;

	public Image icon;

	public TextMeshProUGUI textName;

	public GameObject gbUpHigh;

	public GameObject gbUpLow;

	public TextMeshProUGUI textUp;

	public TextMeshProUGUI textSpeed;

	public TextMeshProUGUI textHeight;

	public TextMeshProUGUI textDistance;

	public TextMeshProUGUI textUseCost;

	public UIItemGrid gridCost;

	public TextMeshProUGUI textXiuWei;

	public GameObject gbCost;

	public GameObject gbJingTong;

	public GameObject gblevelweixuexi;

	public GameObject gblevellow;

	public GameObject gblevelhigh;

	public GameObject gbScale;

	public Image bg;

	public GameObject gbCenterparent;

	public GameObject gbLinePart;

	public QingGongNodeInfo nodeInfo;

	public List<GameObject> lstLineHui = new List<GameObject>();

	public List<GameObject> lstLineLiang = new List<GameObject>();

	public List<GameObject> lstParentLineHui = new List<GameObject>();

	public List<GameObject> lstParentLineLiang = new List<GameObject>();

	private QingGong_node qingGong_node;

	private DOTweenAnimation m_tweenGb;

	protected override void OnReset()
	{
		base.OnReset();
		m_tweenGb = gbCenterparent.GetComponent<DOTweenAnimation>();
		nodeInfo = GetItemData<QingGongNodeInfo>();
		gbScale.transform.localScale = ((mItemGrid.SelectIndex == nIndex) ? new Vector3(1f, 1f, 1f) : new Vector3(0.68f, 0.68f, 0.68f));
		foreach (GameObject item in lstParentLineHui)
		{
			item.transform.localScale = ((mItemGrid.SelectIndex == nIndex) ? new Vector3(0.8f, 1f, 1f) : new Vector3(1f, 1f, 1f));
		}
		foreach (GameObject item2 in lstParentLineLiang)
		{
			item2.transform.localScale = ((mItemGrid.SelectIndex == nIndex) ? new Vector3(0.8f, 1f, 1f) : new Vector3(1f, 1f, 1f));
		}
		if (nodeInfo != null)
		{
			nodeInfo.nodeId = WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.GetNodeId(nodeInfo.nodeGroupId);
			qingGong_node = QingGong_node.GetInfoById(nodeInfo.nodeId);
			base.gameObject.name = nIndex + "_" + nodeInfo.nodeId + "_" + nodeInfo.nodeGroupId;
			base.gameObject.SetActive(value: true);
			List<QingGongNodeInfo> childList = nodeInfo.childList;
			for (int i = 0; i < childList.Count; i++)
			{
				childList[i].nodeId = WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.GetNodeId(childList[i].nodeGroupId);
				bool flag = WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.UpGradeNode(childList[i].nodeGroupId, bCheck: true);
				int nodeId = WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.GetNodeId(childList[i].nodeGroupId);
				bool flag2 = WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.IsNodeActive(nodeId);
				lstLineHui[i].SetActive(!flag2 && !flag);
				lstLineLiang[i].SetActive(flag2 || flag);
			}
			bool flag3 = WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.IsNodeActive(nodeInfo.nodeId);
			if (QingGong_node.GetInfoById(qingGong_node.nextid) == null)
			{
				gbUpHigh.SetActive(value: false);
				gbUpLow.SetActive(value: false);
				gbCost.SetActive(value: false);
				gbJingTong.SetActive(value: true);
			}
			else
			{
				gbUpHigh.SetActive(value: true);
				bool flag4 = WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.UpGradeNode(nodeInfo.nodeGroupId, bCheck: true);
				gbUpLow.SetActive(!flag4);
				if (qingGong_node.level <= 1)
				{
					textUp.SetLocalText(flag3 ? LocalString.improve : LocalString.study);
				}
				else
				{
					textUp.SetLocalText(LocalString.improve);
				}
				gbCost.SetActive(value: true);
				gbJingTong.SetActive(value: false);
				List<UIItemData> list = new List<UIItemData>();
				foreach (KeyValuePair<int, int> item3 in qingGong_node.needItemDic)
				{
					SimpleItemData simpleItemData = new SimpleItemData();
					simpleItemData.textStr = LocalString.item3;
					simpleItemData.valueStr = ItemPrototype.GetNameStr(item3.Key, mbUseQuaColor: false) + "*" + item3.Value;
					list.Add(simpleItemData);
				}
				gridCost.DataProvider = list;
				textXiuWei.SetLocalText(qingGong_node.needGanWu.ToString());
			}
			gblevelweixuexi.SetActive(qingGong_node.level <= 1 && !flag3);
			gblevellow.SetActive(qingGong_node.level <= 1 && flag3);
			gblevelhigh.SetActive(qingGong_node.level > 1);
			bg.color = ((!flag3 && qingGong_node.level <= 1) ? Color.gray : Color.white);
			icon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, qingGong_node.icon);
			icon.color = ((!flag3 && qingGong_node.level <= 1) ? Color.gray : Color.white);
			textName.SetLocalText(QingGong_node.GetNameStr(qingGong_node.id));
			textSpeed.SetLocalText(qingGong_node.speed.ToString());
			textHeight.SetLocalText(qingGong_node.height.ToString());
			textDistance.SetLocalText(qingGong_node.distance.ToString());
			if (qingGong_node.useCostPerSecond != 0)
			{
				textUseCost.SetLocalText(LocalString.second2, qingGong_node.useCostPerSecond.ToString());
			}
			else if (qingGong_node.useCostPerCount != 0)
			{
				textUseCost.SetLocalText(LocalString.times, qingGong_node.useCostPerCount.ToString());
			}
			else
			{
				textUseCost.SetLocalText("");
			}
		}
		gbLinePart.transform.SetAsFirstSibling();
	}

	public void OnClickUpLv()
	{
		if (nodeInfo != null && WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.UpGradeNode(nodeInfo.nodeGroupId) && qingGongView != null)
		{
			qingGongView.Refresh(nIndex);
		}
	}

	protected override void OnSelected()
	{
		if (nodeInfo == null)
		{
			return;
		}
		QingGongNodeItemSlot qingGongNodeItemSlot = mItemGrid.GetSlot(mItemGrid.LastSelectIndex) as QingGongNodeItemSlot;
		if (qingGongNodeItemSlot != null)
		{
			qingGongNodeItemSlot.gbScale.transform.localScale = new Vector3(0.68f, 0.68f, 0.68f);
			foreach (GameObject item in qingGongNodeItemSlot.lstParentLineHui)
			{
				item.transform.localScale = new Vector3(1f, 1f, 1f);
			}
			foreach (GameObject item2 in qingGongNodeItemSlot.lstParentLineLiang)
			{
				item2.transform.localScale = new Vector3(1f, 1f, 1f);
			}
		}
		base.OnSelected();
		m_tweenGb.CreateTween();
		m_tweenGb.DOPlayForward();
		gbScale.transform.localScale = new Vector3(1f, 1f, 1f);
		foreach (GameObject item3 in lstParentLineHui)
		{
			item3.transform.localScale = new Vector3(0.8f, 1f, 1f);
		}
		foreach (GameObject item4 in lstParentLineLiang)
		{
			item4.transform.localScale = new Vector3(0.8f, 1f, 1f);
		}
		if (qingGongView != null)
		{
			qingGongView.OnShowIconDetail(qingGong_node);
			qingGongView.SelectSlotSuolve(nIndex);
		}
	}
}
