using System.Collections.Generic;
using System.Linq;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LianZhaoItemSlot : UIItemSlot, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	public LianZhaoEditView lianZhaoEditView;

	public Image bgActive;

	public Image bgUnactive;

	public Image icon;

	public LianZhaoNodeInfo nodeInfo;

	private LianZhao_node m_NodePro;

	private bool mbEquip;

	private RectTransform rectTransform;

	private GameObject iconDrag;

	public int logicIndex;

	public new void Awake()
	{
	}

	protected override void OnReset()
	{
		base.OnReset();
		logicIndex = -1;
		rectTransform = GetComponent<RectTransform>();
		Refresh(GetItemData<LianZhaoNodeInfo>(), mbChangeMbEquip: true);
	}

	public void Refresh(LianZhaoNodeInfo newNodeInfo, bool mbChangeMbEquip = false)
	{
		if (WorldManager.Instance?.m_PlayerEntity?.m_LianZhaoGraphMgr == null)
		{
			return;
		}
		nodeInfo = newNodeInfo;
		icon.gameObject.SetActive(value: false);
		bgActive.gameObject.SetActive(value: false);
		bgUnactive.gameObject.SetActive(value: true);
		if (nodeInfo != null)
		{
			if (mbChangeMbEquip)
			{
				mbEquip = nodeInfo.mbEquip;
			}
			if (!mbEquip)
			{
				nodeInfo.nodeId = WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.GetNodeId(nodeInfo.nodeGroupId);
			}
			m_NodePro = LianZhao_node.GetInfoById(nodeInfo.nodeId);
			if (mbEquip)
			{
				logicIndex = nIndex;
			}
			else if (m_NodePro != null)
			{
				logicIndex = m_NodePro.type;
			}
			bgUnactive.sprite = Tools.GetIconSprite(IconType.IT_LIANZHAO, "bg" + logicIndex + "_unactive");
			bgActive.sprite = Tools.GetIconSprite(IconType.IT_LIANZHAO, "bg" + logicIndex + "_active");
			bgUnactive.gameObject.SetActive(value: true);
			base.gameObject.SetActive(value: true);
			icon.gameObject.SetActive(m_NodePro != null);
			if (m_NodePro != null)
			{
				icon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, m_NodePro.icon);
			}
			if (!mbEquip)
			{
				base.gameObject.transform.localPosition = nodeInfo.pos;
				base.gameObject.name = nIndex + "_" + nodeInfo.nodeId + "_" + nodeInfo.nodeGroupId;
				bool flag = WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.IsNodeActive(nodeInfo.nodeId);
				bgActive.gameObject.SetActive(flag);
				icon.color = (flag ? Color.white : Color.gray);
			}
			else
			{
				bgActive.gameObject.SetActive(m_NodePro != null);
			}
		}
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		if (lianZhaoEditView == null || m_NodePro == null)
		{
			return;
		}
		lianZhaoEditView.ShowNodeInfo(this);
		if (!(lianZhaoEditView != null) || !(lianZhaoEditView.btnXiuLian != null))
		{
			return;
		}
		bool flag = WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.IsNodeActive(nodeInfo.nodeId);
		if (!mbEquip)
		{
			lianZhaoEditView.btnXiuLian.gameObject.SetActive(value: true);
			if (flag)
			{
				lianZhaoEditView.btnXiuLian.gameObject.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(LocalString.tags_xiulian);
			}
			else
			{
				lianZhaoEditView.btnXiuLian.gameObject.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(LocalString.lingwu3);
			}
		}
	}

	public void OnClickXiuLian()
	{
		if (nodeInfo == null)
		{
			return;
		}
		if (WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.IsNodeActive(nodeInfo.nodeId))
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log("修炼 " + nodeInfo.nodeId);
			}
			WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.Xiulian(nodeInfo.nodeGroupId, showTip: true, lianZhaoEditView.assisantItemList.ToList(), delegate(List<Item> newAssisantItemList)
			{
				lianZhaoEditView.assisantItemList = newAssisantItemList.ToArray();
			});
		}
		else
		{
			WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.UpGradeNode(nodeInfo.nodeGroupId, bCheck: false, bForceUpdate: false, bCost: true, showTip: true);
		}
		Dirty(isRightNow: true);
		OnSelected();
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (mbEquip)
		{
			return;
		}
		RectTransformUtility.ScreenPointToWorldPointInRectangle(rectTransform, eventData.position, eventData.enterEventCamera, out var worldPoint);
		if (lianZhaoEditView != null)
		{
			if (iconDrag == null)
			{
				iconDrag = UnityHelper.AddChild(lianZhaoEditView.gameObject, icon.gameObject);
			}
			iconDrag.gameObject.SetActive(value: true);
			iconDrag.transform.position = worldPoint;
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		LianZhaoItemSlot lianZhaoItemSlot = null;
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.position = new Vector2(eventData.position.x, eventData.position.y);
		List<RaycastResult> list = new List<RaycastResult>();
		if (EventSystem.current != null)
		{
			EventSystem.current.RaycastAll(pointerEventData, list);
			foreach (RaycastResult item in list)
			{
				lianZhaoItemSlot = item.gameObject.GetComponent<LianZhaoItemSlot>();
				if (!(lianZhaoItemSlot != null) || !lianZhaoItemSlot.mbEquip)
				{
					continue;
				}
				if (!WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.IsNodeActive(m_NodePro.id))
				{
					lianZhaoItemSlot = null;
				}
				else if (m_NodePro.type != lianZhaoItemSlot.nIndex)
				{
					lianZhaoItemSlot = null;
				}
				else if (m_NodePro.taoluType != (int)lianZhaoEditView.curEditTaoluType)
				{
					lianZhaoItemSlot = null;
				}
				else if (lianZhaoItemSlot.nodeInfo != null)
				{
					LianZhao_node infoById = LianZhao_node.GetInfoById(lianZhaoItemSlot.nodeInfo.nodeId);
					if (infoById != null && infoById.id == m_NodePro.id)
					{
						lianZhaoItemSlot = null;
					}
				}
				if (!(lianZhaoItemSlot != null) || m_NodePro.type <= 0)
				{
					break;
				}
				List<UIItemSlot> itemSlots = lianZhaoEditView.gridZhaoShi.GetItemSlots();
				LianZhaoItemSlot lianZhaoItemSlot2 = itemSlots[m_NodePro.type - 1] as LianZhaoItemSlot;
				int? preNodeId = lianZhaoItemSlot2.nodeInfo?.nodeId;
				if (preNodeId.HasValue && preNodeId.Value > 0)
				{
					int groupId = LianZhao_node.mTemplateList[preNodeId.Value].groupId;
					if (nodeInfo.parentList.Count > 0 && nodeInfo.parentList.Where((LianZhaoNodeInfo e) => e.nodeGroupId == groupId || e.nodeId == preNodeId.Value).Count() <= 0)
					{
						lianZhaoItemSlot = null;
						if (Debuger.EnableLog)
						{
							Debuger.Log("当前技能的前式不匹配");
						}
						Tools.ShowItemUsedPop(LocalString.zhaoshiunmatch);
					}
				}
				else
				{
					lianZhaoItemSlot = null;
					if (Debuger.EnableLog)
					{
						Debuger.Log("当前技能的前式不匹配");
					}
					Tools.ShowItemUsedPop(LocalString.zhaoshiunmatch);
				}
				if (m_NodePro.type + 1 >= itemSlots.Count)
				{
					break;
				}
				lianZhaoItemSlot2 = itemSlots[m_NodePro.type + 1] as LianZhaoItemSlot;
				if (lianZhaoItemSlot2.nodeInfo != null && lianZhaoItemSlot2.nodeInfo.parentList.Where((LianZhaoNodeInfo e) => e.nodeGroupId == nodeInfo.nodeGroupId || e.nodeId == nodeInfo.nodeId).Count() <= 0)
				{
					for (int num = m_NodePro.type + 1; num < itemSlots.Count; num++)
					{
						(itemSlots[num] as LianZhaoItemSlot).Refresh(null);
					}
				}
				break;
			}
		}
		if (lianZhaoItemSlot != null && m_NodePro != null)
		{
			lianZhaoItemSlot.Refresh(nodeInfo);
		}
		Object.DestroyImmediate(iconDrag);
	}
}
