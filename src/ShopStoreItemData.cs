using Excalibur;
using LitJson;
using SweetPotato;
using UnityEngine;

public class ShopStoreItemData : UIItemData
{
	public long itemid;

	public ItemPrototype itemPrototype;

	public int amount;

	public int price;

	public int costItemId;

	public int costItemCount;

	public int quality;

	public int level;

	public string condition = "";

	public Item item;

	public long ItemID => itemid;

	public int Amount => amount;

	public int Price => price;

	public int Quality => quality;

	public int Level => level;

	public string Condition => condition;

	public ShopStoreItemData()
	{
	}

	public ShopStoreItemData(Item item, int costitemid, int costamount)
	{
		itemid = item.Proto_NOS().itemId;
		itemPrototype = item.Proto_NOS();
		costItemId = costitemid;
		price = item.GetSellPrice();
		costItemCount = costamount;
		quality = item.m_Quality;
		level = item.m_Level;
		this.item = item;
		amount = item.GetOverlap();
	}

	public void SetDoublePrice()
	{
		price *= 2;
		costItemCount *= 2;
	}

	public ShopStoreItemData(ShopProto proto)
	{
		itemid = proto.itemid;
		itemPrototype = ItemPrototype.GetItemPrototype(itemid);
		if (itemPrototype == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("ItemPrototype {0} 不存在 请检查", itemid);
			}
			return;
		}
		amount = ((proto.itemcount > ShopStoreSystem.MAX_ItemForSellOnStart) ? ShopStoreSystem.MAX_ItemForSellOnStart : proto.itemcount);
		condition = proto.condition;
		quality = BaseProbability.GetProbabilityById(itemPrototype.quality);
		level = BaseProbability.GetProbabilityById(itemPrototype.levelPro);
		costItemId = proto.costItem;
		costItemCount = proto.costItemCount;
		item = new Item();
		item.Create(itemPrototype);
		item.CreateData(quality, level);
		price = GetPrice(proto, null);
		if (Singleton<ShopStoreSystem>.Instance.CurrentShop != null && Singleton<ShopStoreSystem>.Instance.CurrentShop.Commodities != null)
		{
			ShopProto infoByShopAndItem = ShopProto.GetInfoByShopAndItem(Singleton<ShopStoreSystem>.Instance.CurrentShop.ShopID, itemid);
			if (infoByShopAndItem != null && infoByShopAndItem.isQuota == 1)
			{
				ShopStoreItemData shopStoreItemData = Singleton<ShopStoreSystem>.Instance.CurrentShop.Commodities.Find((ShopStoreItemData data) => data.itemid == itemid);
				if (shopStoreItemData != null)
				{
					amount = shopStoreItemData.item.GetOverlap();
				}
			}
		}
		item.SetOverlap(amount);
	}

	public ShopStoreItemData(ItemPrototype itemPro)
	{
		itemid = itemPro.itemId;
		itemPrototype = itemPro;
		amount = 1;
		quality = BaseProbability.GetProbabilityById(itemPrototype.quality);
		level = BaseProbability.GetProbabilityById(itemPrototype.levelPro);
		item = new Item();
		item.Create(itemPrototype);
		item.CreateData(quality, level);
		price = GetPrice(null, item);
		if (Singleton<ShopStoreSystem>.Instance.CurrentShop != null && Singleton<ShopStoreSystem>.Instance.CurrentShop.Commodities != null)
		{
			ShopProto infoByShopAndItem = ShopProto.GetInfoByShopAndItem(Singleton<ShopStoreSystem>.Instance.CurrentShop.ShopID, itemid);
			if (infoByShopAndItem != null && infoByShopAndItem.isQuota == 1)
			{
				ShopStoreItemData shopStoreItemData = Singleton<ShopStoreSystem>.Instance.CurrentShop.Commodities.Find((ShopStoreItemData data) => data.itemid == itemid);
				if (shopStoreItemData != null)
				{
					amount = shopStoreItemData.item.GetOverlap();
				}
			}
		}
		item.SetOverlap(amount);
	}

	public bool BuyCtnSuccess(int buyCtn)
	{
		if (buyCtn < 1)
		{
			return false;
		}
		bool num = amount >= buyCtn;
		bool flag = buyCtn * price >= Singleton<ShopStoreSystem>.Instance.GetPlayerMoney();
		return num && flag;
	}

	public int GetMaxAmount()
	{
		int a = 0;
		if (price > 0)
		{
			a = Mathf.FloorToInt(Singleton<ShopStoreSystem>.Instance.GetPlayerMoney() / price);
		}
		if (costItemId > 0 && costItemCount > 0)
		{
			a = Mathf.FloorToInt(WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(costItemId) / costItemCount);
		}
		return Mathf.Min(a, amount);
	}

	public bool OnBuyToDelete(ShopStoreItemData item, int buyCtn)
	{
		amount -= buyCtn;
		int num = price * buyCtn;
		num -= (int)WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.ShangDianBuyJiaGeFoXue, num);
		Singleton<ShopStoreSystem>.Instance.ModPlayerMoney(-num);
		if (item.costItemId > 0 && item.costItemCount > 0)
		{
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(item.costItemId, item.costItemCount * buyCtn);
		}
		return amount <= 0;
	}

	private int GetPrice(ShopProto shopProto, Item item)
	{
		if (shopProto != null)
		{
			int costMoney = shopProto.costMoney;
			int value = -costMoney;
			PlayerController.Instance?.GetAttriConsumeReduceRand(68, ref value);
			costMoney = -value;
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(shopProto.itemid);
			CalStuntEffectedPrice(itemPrototype, costMoney);
			return costMoney;
		}
		if (item != null)
		{
			int cost = item.Proto_NOS().cost;
			cost = (int)((float)cost * (2f + ItemPrototype.GetGouMaiFactor(item.m_pProtoId)));
			int value2 = -cost;
			PlayerController.Instance?.GetAttriConsumeReduceRand(68, ref value2);
			cost = -value2;
			CalStuntEffectedPrice(this.itemPrototype, cost);
			return cost;
		}
		return 0;
	}

	private int CalStuntEffectedPrice(ItemPrototype itemPrototype, int price)
	{
		if (itemPrototype != null && itemPrototype.type == 4 && itemPrototype.subType == 4)
		{
			price -= (int)WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.YuErShouXiaJiangDi, price);
		}
		return price;
	}

	public Item ToItem()
	{
		return item;
	}

	public void Save(JsonWriterWrap jsonData)
	{
		jsonData.WriteProperty("itemid", itemid);
		jsonData.WriteProperty("amount", amount);
		jsonData.WriteProperty("price", price);
		jsonData.WriteProperty("quality", quality);
		jsonData.WriteProperty("level", level);
		jsonData.WriteProperty("costItemId", costItemId);
		jsonData.WriteProperty("costItemCount", costItemCount);
		if (item != null)
		{
			JsonWriterWrap jsonWriterWrap = jsonData.NewJsonData("itemdata");
			jsonWriterWrap.WriteObjectStart();
			item?.Save(jsonWriterWrap);
			jsonWriterWrap.WriteEndObject();
		}
		if (Tools.IsStrAvailable(condition))
		{
			jsonData.WriteProperty("condition", condition);
		}
	}

	public void Load(JsonData jsonData)
	{
		itemid = (int)jsonData["itemid"];
		amount = (int)jsonData["amount"];
		price = (int)jsonData["price"];
		quality = (int)jsonData["quality"];
		level = (int)jsonData["level"];
		if (jsonData.ContainsKey("costItemId"))
		{
			costItemId = (int)jsonData["costItemId"];
		}
		if (jsonData.ContainsKey("costItemCount"))
		{
			costItemCount = (int)jsonData["costItemCount"];
		}
		if (jsonData.ContainsKey("condition"))
		{
			condition = jsonData["condition"].ToString();
		}
		item = new Item();
		if (jsonData.ContainsKey("itemdata"))
		{
			item.Load(jsonData["itemdata"]);
		}
		itemPrototype = ItemPrototype.GetItemPrototype(itemid);
	}
}
