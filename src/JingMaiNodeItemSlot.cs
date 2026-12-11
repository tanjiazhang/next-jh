using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JingMaiNodeItemSlot : UIItemSlot
{
	public JingMaiGraphView m_JingMaiGraphView;

	public GameObject gb_1_liang;

	public GameObject gb_1_hui;

	public GameObject gb_2_liang;

	public GameObject gb_2_hui;

	public GameObject gb_3_liang;

	public GameObject gb_3_hui;

	public GameObject gb_line_hui;

	public GameObject gb_line_liang;

	public TextMeshProUGUI nameText;

	public Image highlight1;

	public Image highlight23;

	public JingMaiNodeInfo nodeInfo;

	public NpcEntity m_UnitEntity;

	private float widthHalfIcon23 = 35.2f;

	private float widthHalfIcon1 = 52f;

	private List<GameObject> lineHuiList = new List<GameObject>();

	private List<GameObject> lineLiangList = new List<GameObject>();

	private JingMaiGraphMgr targetJingMaiGraphMgr => targetNpcEntity.m_JingMaiGraphMgr;

	private NpcEntity targetNpcEntity => JingMaiGraphView.Instance.m_NpcEntity;

	protected override void Awake()
	{
		foreach (GameObject lineHui in lineHuiList)
		{
			Object.DestroyImmediate(lineHui);
		}
		foreach (GameObject lineLiang in lineLiangList)
		{
			Object.DestroyImmediate(lineLiang);
		}
		lineHuiList.Clear();
		lineLiangList.Clear();
		base.Awake();
	}

	protected override void OnReset()
	{
		base.OnReset();
		nodeInfo = GetItemData<JingMaiNodeInfo>();
		if (nodeInfo == null)
		{
			return;
		}
		gb_1_liang.SetActive(value: false);
		gb_1_hui.SetActive(value: false);
		gb_2_liang.SetActive(value: false);
		gb_2_hui.SetActive(value: false);
		gb_3_liang.SetActive(value: false);
		gb_3_hui.SetActive(value: false);
		if (gb_line_hui != null)
		{
			gb_line_hui.SetActive(value: false);
		}
		if (gb_line_liang != null)
		{
			gb_line_liang.SetActive(value: false);
		}
		highlight1.gameObject.SetActive(value: false);
		highlight23.gameObject.SetActive(value: false);
		if (nameText != null)
		{
			nameText.SetLocalText(JingMai_node.GetNameStr(nodeInfo.nodeId) + nodeInfo.nodeId);
			nameText.gameObject.SetActive(AppGame.Instance.mbShouJingMaiName);
		}
		base.gameObject.transform.localPosition = nodeInfo.pos;
		base.gameObject.name = nIndex + "_" + nodeInfo.nodeId + "_" + nodeInfo.nodeGroupId;
		base.gameObject.SetActive(value: true);
		foreach (GameObject lineHui in lineHuiList)
		{
			lineHui.SetActive(value: false);
		}
		foreach (GameObject lineLiang in lineLiangList)
		{
			lineLiang.SetActive(value: false);
		}
		bool flag = targetJingMaiGraphMgr.IsNodeActive(nodeInfo.nodeId);
		if (gb_line_hui != null && gb_line_liang != null)
		{
			List<JingMaiNodeInfo> childList = nodeInfo.childList;
			for (int i = 0; i < childList.Count; i++)
			{
				if (JingMai_graph.GetInfoById(nodeInfo.nodeGroupId, childList[i].nodeGroupId) != null)
				{
					int nodeId = targetJingMaiGraphMgr.GetNodeId(childList[i].nodeGroupId);
					bool flag2 = targetJingMaiGraphMgr.IsNodeActive(nodeId);
					bool flag3 = targetJingMaiGraphMgr.CheckCanUpGrade(childList[i].nodeGroupId, m_JingMaiGraphView.m_JingmaiGraphDetailView.activeXiLianUseXinfaId);
					if (i >= lineHuiList.Count)
					{
						GameObject gameObject = Object.Instantiate(gb_line_hui);
						gameObject.transform.SetParent(base.transform, worldPositionStays: true);
						gameObject.transform.localScale = Vector3.one;
						gameObject.transform.localPosition = Vector3.zero;
						lineHuiList.Add(gameObject);
					}
					if (i >= lineLiangList.Count)
					{
						GameObject gameObject2 = Object.Instantiate(gb_line_liang);
						gameObject2.transform.SetParent(base.transform, worldPositionStays: true);
						gameObject2.transform.localScale = Vector3.one;
						gameObject2.transform.localPosition = Vector3.zero;
						lineLiangList.Add(gameObject2);
					}
					GameObject gameObject3 = ((flag && (flag2 || flag3)) ? lineLiangList[i] : lineHuiList[i]);
					gameObject3.SetActive(value: true);
					Vector3 normalized = (childList[i].pos - nodeInfo.pos).normalized;
					gameObject3.transform.localPosition = normalized * widthHalfIcon23;
					float x = 0f;
					switch ((JingMaiNodeType)JingMai_node_pos.GetInfoById(childList[i].nodeGroupId).nodeType)
					{
					case JingMaiNodeType.JMNT_1:
						x = (childList[i].pos - nodeInfo.pos - normalized * widthHalfIcon1 - normalized * widthHalfIcon23).magnitude;
						break;
					case JingMaiNodeType.JMNT_2:
					case JingMaiNodeType.JMNT_3:
						x = (childList[i].pos - nodeInfo.pos - normalized * widthHalfIcon23 * 2f).magnitude;
						break;
					}
					gameObject3.GetComponent<RectTransform>().sizeDelta = new Vector2(x, gameObject3.GetComponent<RectTransform>().sizeDelta.y);
					gameObject3.transform.rotation = Quaternion.FromToRotation(Vector3.right, normalized);
					gameObject3.SetActive(value: true);
				}
			}
		}
		else if (flag && JingMaiRenDuView.Instance != null && JingMaiRenDuView.Instance.gameObject.activeInHierarchy)
		{
			JingMaiRenDuView.Instance.Showlineliang(nodeInfo.nodeId);
		}
		SetItemIcon(nodeInfo.nodeGroupId);
	}

	private void SetItemIcon(int groupId)
	{
		JingMai_node_pos infoById = JingMai_node_pos.GetInfoById(groupId);
		string text = "";
		switch ((JingMaiType)infoById.jingmaiType)
		{
		case JingMaiType.JMT_RenMai:
			text = "renmai_";
			break;
		case JingMaiType.JMT_DuMai:
			text = "dumai_";
			break;
		case JingMaiType.JMT_DaiMai:
			text = "daimai_";
			break;
		case JingMaiType.JMT_ChongMai:
			text = "chongmai_";
			break;
		case JingMaiType.JMT_YangWei:
			text = "yangwei_";
			break;
		case JingMaiType.JMT_YinWei:
			text = "yinwei_";
			break;
		case JingMaiType.JMT_YangQiao:
			text = "yangqiao_";
			break;
		case JingMaiType.JMT_YinQiao:
			text = "yinqiao_";
			break;
		}
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		switch ((JingMaiNodeType)infoById.nodeType)
		{
		case JingMaiNodeType.JMNT_1:
			mSelectSprite = highlight1;
			gameObject = gb_1_liang;
			gameObject2 = gb_1_hui;
			break;
		case JingMaiNodeType.JMNT_2:
			mSelectSprite = highlight23;
			gameObject = gb_2_liang;
			gameObject2 = gb_2_hui;
			break;
		case JingMaiNodeType.JMNT_3:
			mSelectSprite = highlight23;
			gameObject = gb_3_liang;
			gameObject2 = gb_3_hui;
			break;
		}
		gameObject.GetComponent<Image>().sprite = Tools.GetIconSprite(IconType.IT_JING_MAI_NEW, text + infoById.nodeType + "_liang");
		gameObject2.GetComponent<Image>().sprite = Tools.GetIconSprite(IconType.IT_JING_MAI_NEW, text + infoById.nodeType + "_hui");
		gameObject.GetComponent<Image>().SetNativeSize();
		gameObject2.GetComponent<Image>().SetNativeSize();
		nodeInfo.nodeId = targetJingMaiGraphMgr.GetNodeId(nodeInfo.nodeGroupId);
		bool flag = targetJingMaiGraphMgr.IsNodeCanShow(nodeInfo.nodeId);
		bool flag2 = targetJingMaiGraphMgr.IsNodeActive(nodeInfo.nodeId);
		gameObject.SetActive(flag && flag2);
		gameObject2.SetActive(flag && !flag2);
	}

	public void OnClickUpLv()
	{
		if (nodeInfo != null)
		{
			Dirty(isRightNow: true);
		}
	}

	public override void OnClickItem()
	{
		base.OnClickItem();
		if (nodeInfo == null)
		{
			return;
		}
		AudioController.PlayBtn("system_jingmaidian", mbOverlap: true);
		targetJingMaiGraphMgr.curSelectedNodeGroup = nodeInfo.nodeGroupId;
		if (!(m_JingMaiGraphView != null))
		{
			return;
		}
		if (mItemGrid.LastSelectItem != this)
		{
			m_JingMaiGraphView.CloseAllSmallUI();
		}
		m_JingMaiGraphView.m_JingmaiGraphDetailView.OnOpen(this);
		if (m_JingMaiGraphView.yindao)
		{
			m_JingMaiGraphView.yindaoView.OnNext(1, delegate
			{
				m_JingMaiGraphView.yindaoView.AddUICanvas(m_JingMaiGraphView.m_JingmaiGraphDetailView.btnAddXinfa);
			});
		}
	}

	protected override void OnSelected()
	{
		base.OnSelected();
	}
}
