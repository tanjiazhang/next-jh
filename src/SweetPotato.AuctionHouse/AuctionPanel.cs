using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.AuctionHouse;

public class AuctionPanel : MonoBehaviour
{
	[SerializeField]
	private UIItemGrid itemGrid;

	[SerializeField]
	private GameObject tip_FinalItem;

	[SerializeField]
	private GameObject tip_Partial;

	[SerializeField]
	private GameObject go_FinalItemDetail;

	[SerializeField]
	private Button btn_Operate;

	[SerializeField]
	private TextMeshProUGUI txt_BtnName;

	[SerializeField]
	private GameObject mask_Button;

	private AuctionItemSlot m_CurItemSlot;

	private int m_NextItemIndex;

	private AuctionHouseView BaseView;

	public AuctionItemSlot CurItemSlot => m_CurItemSlot;

	public bool IsFinalAuction { get; private set; }

	public bool FinalAuctionItemShowed { get; private set; }

	public bool DisableItemClick { get; private set; }

	public bool IsItemAllAuctioned { get; private set; }

	private void Awake()
	{
		btn_Operate.onClick.AddListener(OnOperateBtnClick);
	}

	public void OpenPanel()
	{
		if (BaseView == null)
		{
			BaseView = GetComponentInParent<AuctionHouseView>();
		}
		base.gameObject.SetActivate(active: true);
		IsFinalAuction = false;
		FinalAuctionItemShowed = false;
		DisableItemClick = false;
		m_NextItemIndex = 0;
		InitItemList();
		InitButton();
		tip_Partial.SetActive(BaseView.AuctionType == BuYeJingManager.AuctionType.PARTIAL);
		tip_FinalItem.SetActive(BaseView.AuctionType != BuYeJingManager.AuctionType.ENTRUST);
		go_FinalItemDetail.SetActivate(active: false);
	}

	public void ClosePanel()
	{
		base.gameObject.SetActivate(active: false);
	}

	private void InitItemList()
	{
		List<UIItemData> list = new List<UIItemData>();
		AuctionItemData auctionItemData = null;
		foreach (Item auctionItem in BaseView.AuctionItemList)
		{
			auctionItemData = new AuctionItemData();
			auctionItemData.auctionItem = auctionItem;
			auctionItemData.isFinalItem = false;
			list.Add(auctionItemData);
		}
		if (list.Count < 5)
		{
			for (int i = 0; i < 5 - list.Count; i++)
			{
				auctionItemData = new AuctionItemData();
				list.Add(auctionItemData);
			}
		}
		auctionItemData = new AuctionItemData();
		auctionItemData.auctionItem = ((BaseView.AuctionType == BuYeJingManager.AuctionType.ENTRUST) ? null : BaseView.FinalAuctionItem);
		auctionItemData.isFinalItem = true;
		list.Add(auctionItemData);
		itemGrid.DataProvider = list;
	}

	private void InitButton()
	{
		string text = LocalString.kaishipaimai;
		if (BaseView.AuctionType == BuYeJingManager.AuctionType.ENTRUST)
		{
			text = LocalString.jingpai;
		}
		txt_BtnName.SetLocalText(text);
		mask_Button.SetActivate(active: false);
		RefreshButtonState();
	}

	private void RefreshButtonState()
	{
		if (BaseView.AuctionType == BuYeJingManager.AuctionType.FULL)
		{
			return;
		}
		bool flag = false;
		if (m_CurItemSlot != null)
		{
			if (m_CurItemSlot.IsFinalItem)
			{
				if (FinalAuctionItemShowed)
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
		}
		mask_Button.SetActivate(!flag);
		btn_Operate.interactable = flag;
	}

	public void OnAuctionItemSelect(AuctionItemSlot itemSlot)
	{
		if (!(m_CurItemSlot == itemSlot))
		{
			m_CurItemSlot?.ChangeSelectState(isSelect: false);
			m_CurItemSlot = itemSlot;
			m_CurItemSlot.ChangeSelectState(isSelect: true);
			if (itemSlot.IsFinalItem && !FinalAuctionItemShowed)
			{
				go_FinalItemDetail.SetActivate(active: true);
			}
			else
			{
				go_FinalItemDetail.SetActivate(active: false);
			}
			RefreshButtonState();
			BaseView.ShowItemDetail(itemSlot.AuctionItem, itemSlot.IsFinalItem);
		}
	}

	private void OnOperateBtnClick()
	{
		if (BaseView.AuctionType == BuYeJingManager.AuctionType.ENTRUST)
		{
			BaseView.ShowBidPricePanel(m_CurItemSlot.AuctionItem, OnItemBid);
			return;
		}
		DisableItemClick = true;
		if (BaseView.AuctionType == BuYeJingManager.AuctionType.FULL)
		{
			btn_Operate.SetActivate(active: false);
			FullAuctionNext();
		}
		else
		{
			BaseView.OneItemAuctionStart(m_CurItemSlot.AuctionItem);
		}
	}

	public void FullAuctionNext()
	{
		AuctionItemSlot auctionItemSlot = itemGrid.GetSlot(m_NextItemIndex) as AuctionItemSlot;
		if (auctionItemSlot != m_CurItemSlot)
		{
			m_CurItemSlot?.ChangeSelectState(isSelect: false);
			m_CurItemSlot = auctionItemSlot;
			m_CurItemSlot.ChangeSelectState(isSelect: true);
			BaseView.ShowItemDetail(auctionItemSlot.AuctionItem);
		}
		if (m_NextItemIndex == 0)
		{
			BaseView.OneItemAuctionStart(m_CurItemSlot.AuctionItem);
		}
		else
		{
			NextItemBeginTalk();
		}
	}

	public void AuctionFinalItem()
	{
		OnOperateBtnClick();
	}

	private void NextItemBeginTalk()
	{
		Dialoguelist auctionDialogue = Dialoguelist.GetAuctionDialogue(Dialoguelist.AuctionDialogueGroup.ITEM_NEW_BEGIN);
		if (auctionDialogue == null)
		{
			BaseView.OneItemAuctionFinished();
			return;
		}
		BaseView.ShowNpcTalk(auctionDialogue.id, BuYeJingManager.m_YunYanNpcId, delegate
		{
			BaseView.OneItemAuctionStart(m_CurItemSlot.AuctionItem);
		});
	}

	public void ShowFinalItem()
	{
		AuctionItemSlot auctionItemSlot = itemGrid.GetSlot(m_NextItemIndex) as AuctionItemSlot;
		if (BaseView.AuctionType == BuYeJingManager.AuctionType.PARTIAL)
		{
			List<UIItemSlot> itemSlots = itemGrid.GetItemSlots();
			auctionItemSlot = itemSlots[itemSlots.Count - 1] as AuctionItemSlot;
		}
		if (auctionItemSlot.IsFinalItem)
		{
			auctionItemSlot.ShowFinalItem();
			auctionItemSlot.ChangeSelectState(isSelect: true);
		}
		m_CurItemSlot = auctionItemSlot;
		FinalAuctionItemShowed = true;
		BaseView.FinalItemShowed();
		BaseView.ShowItemDetail(auctionItemSlot.AuctionItem, isFinal: true);
	}

	public void ItemAuctionFinished()
	{
		m_CurItemSlot.OnItemAuctioned();
		m_CurItemSlot = null;
		if (IsFinalAuction)
		{
			IsItemAllAuctioned = true;
			return;
		}
		switch (BaseView.AuctionType)
		{
		case BuYeJingManager.AuctionType.FULL:
			m_NextItemIndex++;
			if (m_NextItemIndex > BaseView.AuctionItemList.Count - 1)
			{
				IsFinalAuction = true;
			}
			break;
		case BuYeJingManager.AuctionType.PARTIAL:
			DisableItemClick = false;
			RefreshButtonState();
			foreach (UIItemSlot itemSlot in itemGrid.GetItemSlots())
			{
				AuctionItemSlot auctionItemSlot = itemSlot as AuctionItemSlot;
				if (!(auctionItemSlot == null) && !auctionItemSlot.IsFinalItem && !auctionItemSlot.IsAuctioned)
				{
					return;
				}
			}
			IsFinalAuction = true;
			break;
		}
	}

	private void OnItemBid(int price)
	{
		BaseView.ModPlayerMoney(-price);
		BuYeJingManager.HuaFeiMoney += price;
		m_CurItemSlot.OnItemBid(price);
		m_CurItemSlot = null;
		BaseView.ShowItemDetail(null);
		RefreshButtonState();
	}
}
