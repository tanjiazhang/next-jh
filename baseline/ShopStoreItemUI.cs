using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopStoreItemUI : UIItemSlot
{
	public Image img_Quality;

	public Image img_Item;

	public TextMeshProUGUI txt_Name;

	public TextMeshProUGUI txt_Price;

	public TextMeshProUGUI txt_Amount;

	public Button btn_Self;

	public Image img_Cost;

	private ShopStoreItemData shopData;

	private ShopBuyBackData unShopData;

	public Sprite m_OriginCostImgSprite;

	protected override void Awake()
	{
		btn_Self.onClick.AddListener(OnBtnClick);
	}

	protected override void OnReset()
	{
		base.OnReset();
		switch (Singleton<ShopStoreSystem>.Instance.ShopMode)
		{
		case ShopStoreView.ShopMode.BuyBack:
		case ShopStoreView.ShopMode.Sell:
			unShopData = GetItemData<ShopBuyBackData>();
			if (unShopData != null)
			{
				SetUnShopData();
			}
			break;
		case ShopStoreView.ShopMode.Shop:
			shopData = GetItemData<ShopStoreItemData>();
			if (shopData != null)
			{
				SetShopData();
			}
			break;
		}
	}

	private void OnBtnClick()
	{
		switch (Singleton<ShopStoreSystem>.Instance.ShopMode)
		{
		case ShopStoreView.ShopMode.BuyBack:
		case ShopStoreView.ShopMode.Sell:
			Singleton<ShopStoreSystem>.Instance.ItemToSellOrBuyBack = unShopData;
			break;
		case ShopStoreView.ShopMode.Shop:
			Singleton<ShopStoreSystem>.Instance.ItemToBuy = shopData;
			break;
		}
		Singleton<EventManager>.Instance.DispatchEvent(EventName.OnSelectShopItem);
	}

	protected override void OnSelected()
	{
		base.OnSelected();
	}

	private void SetShopData()
	{
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(shopData.ItemID);
		img_Quality.sprite = Tools.GetIconByQua(shopData.Quality);
		img_Item.sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemPrototype.icon);
		txt_Name.SetLocalText(Stringlang.GetStr(itemPrototype.nameId));
		txt_Amount.SetLocalText(shopData.Amount.ToString());
		txt_Price.SetLocalText(shopData.Price.ToString());
		if (shopData.costItemId > 0 && shopData.costItemCount > 0)
		{
			ItemPrototype itemPrototype2 = ItemPrototype.GetItemPrototype(shopData.costItemId);
			if (itemPrototype2 != null)
			{
				img_Cost.sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemPrototype2.icon);
				txt_Price.SetLocalText(shopData.costItemCount.ToString());
			}
		}
		else
		{
			img_Cost.sprite = m_OriginCostImgSprite;
		}
	}

	private void SetUnShopData()
	{
		Item item = unShopData.Item;
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(item.m_pProtoId);
		img_Quality.sprite = Tools.GetIconByQua(item.m_Quality);
		img_Item.sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemPrototype.icon);
		txt_Name.SetLocalText(Stringlang.GetStr(itemPrototype.nameId));
		txt_Amount.SetLocalText(item.GetOverlap().ToString());
		txt_Price.SetLocalText(unShopData.Price.ToString());
		img_Cost.sprite = m_OriginCostImgSprite;
	}
}
