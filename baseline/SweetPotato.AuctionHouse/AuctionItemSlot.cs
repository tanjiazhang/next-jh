using Excalibur;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.AuctionHouse;

public class AuctionItemSlot : UIItemSlot
{
	[SerializeField]
	private TextMeshProUGUI txt_Name;

	[SerializeField]
	private Image img_Icon;

	[SerializeField]
	private TextMeshProUGUI txt_BasePrice;

	[SerializeField]
	private GameObject go_Auctioned;

	[SerializeField]
	private GameObject go_Bid;

	[SerializeField]
	private TextMeshProUGUI txt_BidPrice;

	[SerializeField]
	private Image img_Select;

	[SerializeField]
	private Button btn_Select;

	private AuctionItemData m_ItemData;

	private AuctionPanel BasePanel;

	public bool IsFinalItem => m_ItemData.isFinalItem;

	public Item AuctionItem => m_ItemData.auctionItem;

	public bool IsAuctioned => m_ItemData.isAuctioned;

	private new void Awake()
	{
		btn_Select.onClick.AddListener(OnClickItem);
		PointerInOutComponnet orAddComponent = btn_Select.GetOrAddComponent<PointerInOutComponnet>();
		orAddComponent.On_MouseIn = delegate
		{
			if (!BasePanel.DisableItemClick && !(BasePanel.CurItemSlot == this))
			{
				ChangeSelectState(isSelect: true);
			}
		};
		orAddComponent.On_MouseOut = delegate
		{
			if (!BasePanel.DisableItemClick && !(BasePanel.CurItemSlot == this))
			{
				ChangeSelectState(isSelect: false);
			}
		};
	}

	protected override void OnReset()
	{
		base.OnReset();
		if (BasePanel == null)
		{
			BasePanel = GetComponentInParent<AuctionPanel>();
		}
		m_ItemData = GetItemData<AuctionItemData>();
		if (m_ItemData == null || AuctionItem == null)
		{
			base.gameObject.SetActive(value: false);
		}
		else
		{
			InitItem();
		}
	}

	public void InitByFocusePanel(Item auctionItem)
	{
		m_ItemData = new AuctionItemData();
		m_ItemData.auctionItem = auctionItem;
		if (auctionItem == Singleton<BuYeJingManager>.Instance.finalAuctionItem)
		{
			m_ItemData.isFinalItem = true;
		}
		txt_Name.SetLocalText(auctionItem.NameDesWithIntensify_NOS);
		img_Icon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, auctionItem.GetItemPro().icon);
		txt_BasePrice.SetLocalText(auctionItem.GetPrice().ToString());
		go_Auctioned.SetActivate(active: false);
		go_Bid.SetActivate(active: false);
		img_Select.SetActivate(active: false);
		mDirty = false;
	}

	private void InitItem()
	{
		if (m_ItemData.isFinalItem && !BasePanel.IsFinalAuction)
		{
			txt_Name.SetLocalText("<color=#e15757>" + LocalString.yazhoubaowu + "</color>");
			img_Icon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, "finalauctionitem");
			txt_BasePrice.SetLocalText("???");
		}
		else
		{
			txt_Name.SetLocalText(AuctionItem.NameDesWithIntensify_NOS);
			img_Icon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, AuctionItem.GetItemPro().icon);
			txt_BasePrice.SetLocalText(AuctionItem.GetPrice().ToString());
		}
		RefreshItemState();
	}

	public void ShowFinalItem()
	{
		InitItem();
	}

	private void RefreshItemState()
	{
		if (m_ItemData.isFinalItem && !BasePanel.IsFinalAuction)
		{
			go_Auctioned.SetActive(value: false);
			go_Bid.SetActivate(active: false);
		}
		else
		{
			go_Auctioned.SetActivate(m_ItemData.isAuctioned);
			go_Bid.SetActive(value: false);
			if (AuctionItem.m_YiChuJia)
			{
				go_Bid.SetActivate(active: true);
				txt_BidPrice.SetLocalText(AuctionItem.m_ChuJiaPrice.ToString());
			}
		}
		if (m_ItemData.isAuctioned || AuctionItem.m_YiChuJia)
		{
			img_Select.SetActivate(active: false);
		}
		else
		{
			img_Select.SetActivate(BasePanel.CurItemSlot == this);
		}
		btn_Select.interactable = !m_ItemData.isAuctioned && !AuctionItem.m_YiChuJia;
	}

	public override void OnClickItem()
	{
		if (!BasePanel.DisableItemClick)
		{
			base.OnClickItem();
			BasePanel.OnAuctionItemSelect(this);
		}
	}

	public void ChangeSelectState(bool isSelect)
	{
		img_Select.SetActivate(isSelect);
	}

	public void OnItemAuctioned()
	{
		m_ItemData.isAuctioned = true;
		RefreshItemState();
	}

	public void OnItemBid(int price)
	{
		AuctionItem.m_YiChuJia = true;
		AuctionItem.m_ChuJiaPrice = price;
		RefreshItemState();
	}
}
