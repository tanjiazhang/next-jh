using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.AuctionHouse;

public class ListingPanel : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI txt_ItemCount;

	[SerializeField]
	private UIItemGrid itemGrid;

	[SerializeField]
	private Button btn_Record;

	[SerializeField]
	private GameObject go_NewRecord;

	[SerializeField]
	private Button btn_Operate;

	[SerializeField]
	private TextMeshProUGUI txt_OperateName;

	private Item m_SelectItem;

	private ListingItemSlot m_CurItemSlot;

	private AuctionHouseView BaseView;

	public int NpcHaoGan => BaseView.GetNpcHaoGan();

	public int PlayerPoint => BaseView.GetPlayerBuYeJingPoint();

	public Item CurItem => m_SelectItem;

	public ListingItemSlot CurItemSlot => m_CurItemSlot;

	private void Awake()
	{
		btn_Record.onClick.AddListener(OnRecordBtnClick);
		btn_Operate.onClick.AddListener(OnOpereteBtnClick);
	}

	public void OpenPanel()
	{
		base.gameObject.SetActivate(active: true);
		if (BaseView == null)
		{
			BaseView = GetComponentInParent<AuctionHouseView>();
		}
		RefreshPanel();
	}

	public void ClosePanel()
	{
		base.gameObject.SetActivate(active: false);
	}

	private void RefreshPanel()
	{
		BaseView.ShowItemDetail(null);
		m_SelectItem = null;
		m_CurItemSlot = null;
		go_NewRecord.SetActivate(!BaseView.IsPlayerCheckedRecord);
		RefreshOperateBtnState();
		List<UIItemData> list = new List<UIItemData>();
		List<Item> listingItem = BaseView.ListingItem;
		for (int i = 0; i < BuYeJingManager.MAX_LISTING_COUNT; i++)
		{
			ListingItemData listingItemData = new ListingItemData();
			listingItemData.index = i;
			listingItemData.listingItem = ((i < listingItem.Count) ? listingItem[i] : null);
			list.Add(listingItemData);
		}
		itemGrid.DataProvider = list;
		txt_ItemCount.SetLocalText(string.Format(LocalString.mytanwei, listingItem.Count, BuYeJingManager.MAX_LISTING_COUNT));
	}

	private void OnRecordBtnClick()
	{
		BaseView.ShowListingRecordPanel();
		go_NewRecord.SetActivate(active: false);
	}

	private void RefreshOperateBtnState()
	{
		if (m_CurItemSlot == null || m_CurItemSlot.IsItemDeal || (m_CurItemSlot.ListingItem == null && m_SelectItem == null))
		{
			btn_Operate.SetActivate(active: false);
			return;
		}
		btn_Operate.SetActivate(active: true);
		txt_OperateName.SetLocalText((m_CurItemSlot.ListingItem == null) ? LocalString.shangjia : LocalString.xiajia);
	}

	private void OnOpereteBtnClick()
	{
		if (m_CurItemSlot.ListingItem == null)
		{
			BaseView.ShowListingPricePanel(m_SelectItem, OnItemListed);
			return;
		}
		BaseView.OnListingItemChange(m_CurItemSlot.ListingItem, isAdd: false);
		RefreshPanel();
	}

	private void OnItemListed(int price)
	{
		m_SelectItem.m_GuaPaiJiaGe = price;
		BaseView.OnListingItemChange(m_SelectItem, isAdd: true);
		RefreshPanel();
	}

	public void OnListingItemSlotClick(ListingItemSlot itemSlot)
	{
		m_CurItemSlot = itemSlot;
		RefreshOperateBtnState();
		BaseView.ShowItemDetail(m_CurItemSlot.ListingItem);
		if (!m_CurItemSlot.IsLocked())
		{
			if (m_CurItemSlot.ListingItem == null)
			{
				BaseView.ShowBagView();
			}
			else if (m_CurItemSlot.IsItemDeal)
			{
				BaseView.DealListingItem(m_CurItemSlot.ListingItem);
				RefreshPanel();
			}
		}
	}

	public void OnListingItemChoose(Item item)
	{
		m_SelectItem = item;
		BaseView.ShowItemDetail(item);
		RefreshOperateBtnState();
	}
}
