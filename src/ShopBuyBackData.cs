using Excalibur;
using LitJson;
using SweetPotato;
using UnityEngine;

public class ShopBuyBackData : UIItemData
{
	private Item item;

	private float sellTime;

	private ShopStoreView.ShopMode mode;

	private int price;

	public Item Item => item;

	public int Price => price;

	public ShopBuyBackData()
	{
	}

	public ShopBuyBackData(Item item, ShopStoreView.ShopMode mode)
	{
		this.item = item;
		this.mode = mode;
		SetPrice();
		sellTime = AppGame.Instance.GetGamePassTime();
	}

	public ShopBuyBackData(UIItemData item, ShopStoreView.ShopMode mode)
	{
		this.item = item as Item;
		this.mode = mode;
		SetPrice();
	}

	public bool TimeOutToDelete()
	{
		return AppGame.Instance.GetGamePassTime() - sellTime >= ShopStoreSystem.BuyBack_FreshTime;
	}

	private int GetAmount()
	{
		return item.GetOverlap();
	}

	public void SetItemCtn(int count)
	{
		if (mode != ShopStoreView.ShopMode.BuyBack)
		{
			_ = 1;
		}
		else
		{
			item.SetOverlap(item.GetOverlap() - count);
		}
	}

	public bool BuyCtnSuccess(int buyCtn)
	{
		if (buyCtn < 1)
		{
			return false;
		}
		bool num = item.GetOverlap() >= buyCtn;
		bool flag = price * buyCtn >= Singleton<ShopStoreSystem>.Instance.GetPlayerMoney();
		return num && flag;
	}

	public int GetMaxAmount()
	{
		int a = item.GetOverlap();
		switch (Singleton<ShopStoreSystem>.Instance.ShopMode)
		{
		case ShopStoreView.ShopMode.BuyBack:
			if (price > 0)
			{
				a = Mathf.FloorToInt(Singleton<ShopStoreSystem>.Instance.GetPlayerMoney() / price);
			}
			break;
		}
		return Mathf.Min(a, item.GetOverlap());
	}

	public bool OnBuyToDelete(int buyCtn)
	{
		item.SetOverlap(GetAmount() - buyCtn);
		return item.GetOverlap() <= 0;
	}

	private void SetPrice()
	{
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(item.m_pProtoId);
		_ = itemPrototype.cost;
		switch ((ItemPrototype._CLASS)itemPrototype.type)
		{
		case ItemPrototype._CLASS.C_EQUIP:
			switch (mode)
			{
			case ShopStoreView.ShopMode.BuyBack:
				price = item.GetPrice() * ShopStoreSystem.CharacterBuyBackRate;
				break;
			case ShopStoreView.ShopMode.Sell:
			{
				price += item.GetPrice() + Mathf.CeilToInt(WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.Item_Sell_PriceAdd, item.GetPrice()));
				int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.KouCai);
				price += Mathf.CeilToInt(WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.ShangDianSellJiaGe, attriResult));
				break;
			}
			}
			break;
		case ItemPrototype._CLASS.C_QUEST:
		case ItemPrototype._CLASS.C_MATERIAL:
		case ItemPrototype._CLASS.C_USEABLE:
			switch (mode)
			{
			case ShopStoreView.ShopMode.BuyBack:
				price = item.GetPrice() * ShopStoreSystem.CharacterBuyBackRate;
				break;
			case ShopStoreView.ShopMode.Sell:
				price = item.GetPrice();
				break;
			}
			break;
		}
	}

	public void Save(JsonWriterWrap jsonData)
	{
		item.Save(jsonData);
		jsonData.WriteProperty("sellTime", sellTime);
	}

	public void Load(JsonData jsonData)
	{
		item = new Item();
		item.Load(jsonData);
		sellTime = float.Parse(jsonData["sellTime"].ToString());
		mode = ShopStoreView.ShopMode.BuyBack;
		SetPrice();
	}
}
