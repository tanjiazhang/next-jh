using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class JingMaiEditZhouTianCircleSlot : UIItemSlot, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public JingMaiEditView m_jingMaiEditView;

	public JingMaiEditZhouTianCircleItemData itemData;

	public UIItemGrid grid_attri;

	public UIItemGrid grid_subSmall;

	public UIItemGrid grid_subBig;

	public GameObject gb_Hover;

	private JingMai_node_zhoutian jingMai_Node_Zhoutian;

	public Image attribg_unactive;

	public Image attribg_active;

	public Image subbg_unactive;

	public Image subbg_active;

	protected override void Awake()
	{
		base.Awake();
		gb_Hover.SetActive(value: false);
	}

	public void ShowTip(bool mbShow)
	{
		if (jingMai_Node_Zhoutian == null)
		{
			return;
		}
		foreach (int nodeGroup in jingMai_Node_Zhoutian.nodeGroupList)
		{
			JingMai_node_pos infoById = JingMai_node_pos.GetInfoById(nodeGroup);
			if (infoById != null)
			{
				NormalGridMap.Instance.GetTileBySerialNum(new Vector2Int(infoById.tileX, infoById.tileY))?.ShowTip(mbShow);
			}
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (gb_Hover != null)
		{
			gb_Hover.SetActive(value: true);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (gb_Hover != null)
		{
			gb_Hover.SetActive(value: false);
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<JingMaiEditZhouTianCircleItemData>();
		if (itemData != null)
		{
			jingMai_Node_Zhoutian = JingMai_node_zhoutian.GetInfoById(itemData.zhoutianId);
			if (jingMai_Node_Zhoutian != null)
			{
				grid_attri.DataProvider = GetItemAttrDatas(WorldManager.Instance.m_PlayerEntity.m_JingMaiEditManager.GetWordEntry(WorldManager.Instance.m_PlayerEntity.m_GuanTongManager.curEditPlanId, itemData.zhoutianId));
				List<UIItemData> list = new List<UIItemData>();
				List<UIItemData> list2 = new List<UIItemData>();
				foreach (int nodeGroup in jingMai_Node_Zhoutian.nodeGroupList)
				{
					JingMaiEditZhouTianCircleSubItemData jingMaiEditZhouTianCircleSubItemData = new JingMaiEditZhouTianCircleSubItemData();
					jingMaiEditZhouTianCircleSubItemData.nodeGroupId = nodeGroup;
					if (jingMaiEditZhouTianCircleSubItemData.nodeGroupId.ToString().EndsWith("8"))
					{
						list2.Add(jingMaiEditZhouTianCircleSubItemData);
					}
					else
					{
						list.Add(jingMaiEditZhouTianCircleSubItemData);
					}
				}
				grid_subSmall.DataProvider = list;
				grid_subBig.DataProvider = list2;
			}
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());
		LayoutRebuilder.ForceRebuildLayoutImmediate(base.transform.parent.GetComponent<RectTransform>());
		Vector2 sizeDelta = gb_Hover.GetComponent<RectTransform>().sizeDelta;
		Vector2 sizeDelta2 = mSelectSprite.GetComponent<RectTransform>().sizeDelta;
		if (GetComponent<RectTransform>().sizeDelta.y > 200f)
		{
			gb_Hover.GetComponent<RectTransform>().sizeDelta = new Vector2(sizeDelta.x, GetComponent<RectTransform>().sizeDelta.y + 24f);
			mSelectSprite.GetComponent<RectTransform>().sizeDelta = new Vector2(sizeDelta2.x, GetComponent<RectTransform>().sizeDelta.y + 24f);
		}
		else
		{
			gb_Hover.GetComponent<RectTransform>().sizeDelta = new Vector2(sizeDelta.x, GetComponent<RectTransform>().sizeDelta.y);
			mSelectSprite.GetComponent<RectTransform>().sizeDelta = new Vector2(sizeDelta2.x, GetComponent<RectTransform>().sizeDelta.y);
		}
		_ = attribg_unactive.GetComponent<RectTransform>().sizeDelta;
		Vector2 sizeDelta3 = subbg_unactive.GetComponent<RectTransform>().sizeDelta;
		if (GetComponent<RectTransform>().sizeDelta.y > 200f)
		{
			subbg_unactive.GetComponent<RectTransform>().sizeDelta = new Vector2(sizeDelta3.x, GetComponent<RectTransform>().sizeDelta.y + 24f);
			subbg_active.GetComponent<RectTransform>().sizeDelta = new Vector2(sizeDelta3.x, GetComponent<RectTransform>().sizeDelta.y + 24f);
		}
		else
		{
			subbg_unactive.GetComponent<RectTransform>().sizeDelta = new Vector2(sizeDelta3.x, GetComponent<RectTransform>().sizeDelta.y);
			subbg_active.GetComponent<RectTransform>().sizeDelta = new Vector2(sizeDelta3.x, GetComponent<RectTransform>().sizeDelta.y);
		}
		List<int> equipedActiveZhouTianList = WorldManager.Instance.m_PlayerEntity.m_JingMaiEditManager.GetEquipedActiveZhouTianList();
		attribg_unactive.gameObject.SetActive(value: true);
		attribg_unactive.transform.SetAsFirstSibling();
		subbg_unactive.gameObject.SetActive(value: true);
		subbg_unactive.transform.SetAsFirstSibling();
		attribg_active.gameObject.SetActive(equipedActiveZhouTianList.Contains(itemData.zhoutianId));
		subbg_active.gameObject.SetActive(equipedActiveZhouTianList.Contains(itemData.zhoutianId));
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

	protected override void OnSelected()
	{
		if (itemData != null)
		{
			JingMaiEditZhouTianCircleSlot jingMaiEditZhouTianCircleSlot = mItemGrid.LastSelectItem as JingMaiEditZhouTianCircleSlot;
			if (jingMaiEditZhouTianCircleSlot != null)
			{
				jingMaiEditZhouTianCircleSlot.ShowTip(mbShow: false);
			}
			ShowTip(mbShow: true);
			base.OnSelected();
			if (m_jingMaiEditView != null)
			{
				m_jingMaiEditView.curSelectedSlot = this;
			}
		}
	}
}
