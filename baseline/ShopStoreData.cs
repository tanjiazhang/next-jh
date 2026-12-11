using System.Collections.Generic;
using System.Linq;
using LitJson;
using SweetPotato;
using UnityEngine;

public class ShopStoreData
{
	public long shopid;

	public long shopNpcId;

	public int shopMoney;

	public int shopItemMoney;

	public float freshTime;

	public double initTime;

	public int refreshCost;

	public int forceFrefreshTime;

	public List<ShopStoreItemData> commodities;

	public List<ShopStoreItemData> CommoditiesExtral = new List<ShopStoreItemData>();

	public List<ShopStoreItemData> CommoditiesHuiGou = new List<ShopStoreItemData>();

	public long ShopID => shopid;

	public List<ShopStoreItemData> Commodities => commodities;

	public ShopStoreData()
	{
	}

	public ShopStoreData(long shopNpcId, long shopid, int freshTime)
	{
		this.shopid = shopid;
		this.shopNpcId = shopNpcId;
		shopMoney = 0;
		shopItemMoney = 0;
		this.freshTime = freshTime;
		Refresh();
	}

	public bool TimeOutToRefresh()
	{
		return (float)(PlayerQuest.mainQuestTimeSecond - initTime) >= freshTime;
	}

	public float GetRefreshRemainTime()
	{
		float num = (float)(PlayerQuest.mainQuestTimeSecond - initTime);
		return Mathf.Max(freshTime - num, 0f);
	}

	public void CheckConditionItemAndRefresh()
	{
		List<long> list = commodities.Select((ShopStoreItemData e) => e.itemid).ToList();
		foreach (ShopProto item in (from e in ShopProto.GetByGroupId(shopid)
			where Tools.IsStrAvailable(e.condition)
			select e).ToList())
		{
			if (!list.Contains(item.itemid) && AnswerViewNew.IsMatchAnswerExtraConditions(item.condition, item.ModId))
			{
				commodities.Add(new ShopStoreItemData(item));
			}
		}
	}

	public void Refresh(bool isForce = false)
	{
		NpcPrototype npcPrototype = NpcPrototype.GetInfoById(shopNpcId);
		if (npcPrototype == null && WorldManager.Instance.GetEntity(shopNpcId) is NpcEntity npcEntity)
		{
			npcPrototype = npcEntity.m_NpcPrototype;
		}
		if (npcPrototype != null)
		{
			shopItemMoney = (shopMoney = npcPrototype.shopInitMoney);
		}
		commodities = ShopProto.GetRandomShopDatas(shopid);
		initTime = PlayerQuest.mainQuestTimeSecond;
		if (isForce)
		{
			forceFrefreshTime++;
		}
		else
		{
			forceFrefreshTime = 1;
		}
		refreshCost = 300 * forceFrefreshTime;
	}

	public void OnBuyItem(ShopStoreItemData item, int count)
	{
		AddToStorage(item, count);
		if (item.OnBuyToDelete(item, count) && commodities.Contains(item))
		{
			commodities.Remove(item);
		}
	}

	public void OnPlayerSellToShop(Item item, int costitemid, int costamount)
	{
		if (CommoditiesHuiGou == null)
		{
			CommoditiesHuiGou = new List<ShopStoreItemData>();
		}
		if (item.Proto_NOS().overlapMax > 1 && !item.IsEquip_NOS)
		{
			ShopStoreItemData shopStoreItemData = CommoditiesHuiGou.Where((ShopStoreItemData e) => e.itemid == item.m_pProtoId).FirstOrDefault();
			if (shopStoreItemData != null)
			{
				shopStoreItemData.amount += item.GetOverlap();
				return;
			}
			shopStoreItemData = new ShopStoreItemData(item, costitemid, costamount);
			shopStoreItemData.SetDoublePrice();
			CommoditiesHuiGou.Add(shopStoreItemData);
		}
		else
		{
			ShopStoreItemData shopStoreItemData2 = new ShopStoreItemData(item, costitemid, costamount);
			shopStoreItemData2.SetDoublePrice();
			CommoditiesHuiGou.Add(shopStoreItemData2);
		}
	}

	private void AddToStorage(ShopStoreItemData shopItem, int count)
	{
		Item item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(shopItem.ItemID, count);
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(shopItem.ItemID);
		Dictionary<AttriType, int> attriDicByGroupId = FormulaBaseAttri.GetAttriDicByGroupId((int)itemPrototype.attributeId);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<AttriType, int> item2 in attriDicByGroupId)
		{
			dictionary.Add((int)item2.Key, item2.Value);
		}
		int count2 = Random.Range(itemPrototype.wordentrycountMin, itemPrototype.wordentrycountMax);
		List<WordEntryItem> words = WordEntryLooter.Instance.LootEntryByGroup(WorldManager.Instance.m_PlayerEntity, itemPrototype.wordentrygroup, count2, WordEntryLooter.CreateHighWordEntryType.None, -1L, null, (WordEntryType.PARTTYPE)itemPrototype.partType);
		item?.CreateData(shopItem.Quality, shopItem.Level, dictionary, words, new Dictionary<int, int>());
	}

	public void Save(JsonWriterWrap jsonData)
	{
		jsonData.WriteProperty("shopid", shopid);
		jsonData.WriteProperty("shopNpcId", shopNpcId);
		jsonData.WriteProperty("shopMoney", shopMoney);
		jsonData.WriteProperty("freshTime", freshTime);
		jsonData.WriteProperty("initTime", initTime);
		jsonData.WriteProperty("refreshCost", refreshCost);
		jsonData.WriteProperty("forceFrefreshTime", forceFrefreshTime);
		if (commodities != null && commodities.Count > 0)
		{
			JsonWriterWrap jsonWriterWrap = jsonData.NewJsonData("commodities");
			jsonWriterWrap.WriteObjectStart();
			for (int i = 0; i < commodities.Count; i++)
			{
				JsonWriterWrap jsonWriterWrap2 = jsonWriterWrap.NewJsonData(i.ToString());
				jsonWriterWrap2.WriteObjectStart();
				commodities[i].Save(jsonWriterWrap2);
				jsonWriterWrap2.WriteEndObject();
			}
			jsonWriterWrap.WriteEndObject();
		}
		if (CommoditiesExtral.Count > 0)
		{
			JsonWriterWrap jsonWriterWrap3 = jsonData.NewJsonData("CommoditiesExtral");
			jsonWriterWrap3.WriteObjectStart();
			for (int j = 0; j < CommoditiesExtral.Count; j++)
			{
				JsonWriterWrap jsonWriterWrap4 = jsonWriterWrap3.NewJsonData(j.ToString());
				jsonWriterWrap4.WriteObjectStart();
				CommoditiesExtral[j].Save(jsonWriterWrap4);
				jsonWriterWrap4.WriteEndObject();
			}
			jsonWriterWrap3.WriteEndObject();
		}
	}

	public void Load(JsonData jsonData)
	{
		shopid = (int)jsonData["shopid"];
		if (jsonData.ContainsKey("shopNpcId"))
		{
			shopNpcId = (int)jsonData["shopNpcId"];
		}
		if (jsonData.ContainsKey("shopMoney"))
		{
			shopMoney = (int)jsonData["shopMoney"];
		}
		freshTime = float.Parse(jsonData["freshTime"].ToString());
		initTime = double.Parse(jsonData["initTime"].ToString());
		if (jsonData.ContainsKey("refreshCost"))
		{
			refreshCost = (int)jsonData["refreshCost"];
		}
		if (jsonData.ContainsKey("forceFrefreshTime"))
		{
			forceFrefreshTime = (int)jsonData["forceFrefreshTime"];
		}
		if (jsonData.ContainsKey("commodities"))
		{
			if (commodities == null)
			{
				commodities = new List<ShopStoreItemData>();
			}
			foreach (string key in jsonData["commodities"].Keys)
			{
				if (!(key == "keys"))
				{
					ShopStoreItemData shopStoreItemData = new ShopStoreItemData();
					shopStoreItemData.Load(jsonData["commodities"][key]);
					commodities.Add(shopStoreItemData);
				}
			}
		}
		CommoditiesExtral.Clear();
		if (!jsonData.ContainsKey("CommoditiesExtral"))
		{
			return;
		}
		foreach (string key2 in jsonData["CommoditiesExtral"].Keys)
		{
			if (!(key2 == "keys"))
			{
				ShopStoreItemData shopStoreItemData2 = new ShopStoreItemData();
				shopStoreItemData2.Load(jsonData["CommoditiesExtral"][key2]);
				CommoditiesExtral.Add(shopStoreItemData2);
			}
		}
	}
}
