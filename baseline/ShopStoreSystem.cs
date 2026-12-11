using System.Collections.Generic;
using Excalibur;
using LitJson;
using SweetPotato;
using UnityEngine;

public class ShopStoreSystem : Singleton<ShopStoreSystem>
{
	public static readonly int MAX_Item_Variety = 30;

	public static readonly int MAX_ItemForSellOnStart = 45;

	public static readonly int BaseWordPrice = 200;

	public static readonly float BuyBack_FreshTime = Tools.mDay * 2f;

	public static readonly float NormalShopItem_PriceVariationRange = 0.05f;

	public static readonly float EquipItem_QualityGradeRate = 0.15f;

	public static readonly float EquipItem_LevelGradeRate = 0.4f;

	public static readonly int CharacterBuyBackRate = 2;

	public static readonly int CharacterSellRate = 1;

	public static readonly float EquipStrengthGradeRate = 0.01f;

	public static readonly float EquipWordGradeRate = 0.15f;

	private List<ShopStoreData> shops = new List<ShopStoreData>();

	private List<ShopBuyBackData> buyBacks = new List<ShopBuyBackData>();

	private List<MenPaiShopStoreData> menpaiShops = new List<MenPaiShopStoreData>();

	private ShopStoreItemData _itemToBuy;

	private ShopBuyBackData _itemToSellOrBuyBack;

	public int MaxCount { get; set; }

	public ShopStoreData CurrentShop { get; set; }

	public ShopStoreView.ShopMode ShopMode { get; set; }

	public ShopStoreItemData ItemToBuy
	{
		get
		{
			return _itemToBuy;
		}
		set
		{
			_itemToBuy = value;
			MaxCount = _itemToBuy.GetMaxAmount();
		}
	}

	public ShopBuyBackData ItemToSellOrBuyBack
	{
		get
		{
			return _itemToSellOrBuyBack;
		}
		set
		{
			_itemToSellOrBuyBack = value;
			MaxCount = _itemToSellOrBuyBack.GetMaxAmount();
		}
	}

	public static int NormalShopItemPrice(int basePrice)
	{
		float num = Random.Range(0f - NormalShopItem_PriceVariationRange, NormalShopItem_PriceVariationRange);
		return Mathf.FloorToInt((float)basePrice * (1f + num));
	}

	public static int EquipShopItemPrice(int basePrice, long itemid, int quality, int level)
	{
		int equipQuaLvlPriceWithBase = GetEquipQuaLvlPriceWithBase(basePrice, quality, level);
		bool num = IsFixedItem(itemid);
		int num2 = BaseWordPrice;
		if (num)
		{
			List<WordEntry> groupWords = WordEntryLooter.Instance.GetGroupWords(ItemPrototype.GetItemPrototype(itemid).wordentrygroup);
			int num3 = 0;
			for (int i = 0; i < groupWords.Count; i++)
			{
				WordEntry wordEntry = groupWords[i];
				num3 += GetWordsPriceByQua(wordEntry.quality);
			}
			num2 += num3;
		}
		return num2 + equipQuaLvlPriceWithBase;
	}

	public static int GetWordsPriceByQua(int quality)
	{
		return Mathf.FloorToInt((float)BaseWordPrice * (1f + (float)quality * EquipWordGradeRate));
	}

	public static int GetEquipQuaLvlPriceWithBase(int basePrice, int quality, int level)
	{
		return Mathf.FloorToInt((float)basePrice * (1f + (float)quality * EquipItem_QualityGradeRate + (float)level * EquipItem_LevelGradeRate));
	}

	public static int GetEquipIntensifyPrice(int basePrice, int intensify)
	{
		return Mathf.FloorToInt((float)basePrice * (1f + (float)intensify * EquipStrengthGradeRate));
	}

	public static bool IsFixedItem(long itemid)
	{
		if (IsFormularFixed(itemid))
		{
			return IsWordFixed(itemid);
		}
		return false;
	}

	public static bool IsFormularFixed(long itemid)
	{
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(itemid);
		if (itemPrototype == null)
		{
			return false;
		}
		List<FormulaBaseAttri> infoListByGroupId = FormulaBaseAttri.GetInfoListByGroupId((int)itemPrototype.attributeId);
		if (infoListByGroupId != null && infoListByGroupId.Count > 0)
		{
			return infoListByGroupId[0].minRandom == infoListByGroupId[0].maxRandom;
		}
		return false;
	}

	public static bool IsWordFixed(long itemid)
	{
		if (ItemPrototype.GetItemPrototype(itemid) == null)
		{
			return false;
		}
		List<WordEntry> groupWords = WordEntryLooter.Instance.GetGroupWords(itemid);
		if (groupWords.Count > 0)
		{
			if (groupWords[0].ratetype == 1)
			{
				return groupWords[0].rate >= 10000;
			}
			return false;
		}
		return false;
	}

	protected override void Init()
	{
		base.Init();
	}

	public void Clear()
	{
		shops.Clear();
		buyBacks.Clear();
		ReGenerateInstance();
	}

	public List<ShopBuyBackData> OnEnterBuyBackMode()
	{
		ShopMode = ShopStoreView.ShopMode.BuyBack;
		List<ShopBuyBackData> list = new List<ShopBuyBackData>();
		List<ShopBuyBackData>.Enumerator enumerator = buyBacks.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.TimeOutToDelete())
			{
				list.Add(enumerator.Current);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (buyBacks.Contains(list[i]))
			{
				buyBacks.Remove(list[i]);
			}
		}
		return buyBacks;
	}

	public MenPaiShopStoreData RefreshStoreData(long shopId)
	{
		MenPaiShopStoreData menPaiShopStoreData = new MenPaiShopStoreData();
		for (int i = 0; i < menpaiShops.Count; i++)
		{
			if (menpaiShops[i].shopid == shopId)
			{
				menPaiShopStoreData = menpaiShops[i];
				break;
			}
		}
		menPaiShopStoreData.Init(shopId);
		return menPaiShopStoreData;
	}

	public MenPaiShopStoreData GetMenPaiStoreData(long shopId)
	{
		for (int i = 0; i < menpaiShops.Count; i++)
		{
			if (menpaiShops[i].shopid == shopId)
			{
				if (menpaiShops[i].CheckFresh())
				{
					menpaiShops[i].Init(shopId);
				}
				return menpaiShops[i];
			}
		}
		MenPaiShopStoreData menPaiShopStoreData = new MenPaiShopStoreData();
		menPaiShopStoreData.Init(shopId);
		menpaiShops.Add(menPaiShopStoreData);
		return menPaiShopStoreData;
	}

	public ShopStoreData GetShopStoreData(long shopNpcId, long shopid)
	{
		for (int i = 0; i < shops.Count; i++)
		{
			if ((shopNpcId <= 0 || shops[i].shopNpcId == shopNpcId) && shops[i].ShopID == shopid)
			{
				CurrentShop = shops[i];
				if (CurrentShop.TimeOutToRefresh())
				{
					CurrentShop.Refresh();
				}
				return CurrentShop;
			}
		}
		ShopProto fisrtShopProtoBuyGroup = ShopProto.GetFisrtShopProtoBuyGroup(shopid);
		ShopStoreData shopStoreData = new ShopStoreData(shopNpcId, shopid, fisrtShopProtoBuyGroup.refreshtime);
		shops.Add(shopStoreData);
		CurrentShop = shopStoreData;
		return CurrentShop;
	}

	public List<ShopStoreItemData> OnEnterShopMode(long shopNpcId, long shopid)
	{
		List<ShopStoreItemData> list = new List<ShopStoreItemData>();
		ShopMode = ShopStoreView.ShopMode.Shop;
		for (int i = 0; i < shops.Count; i++)
		{
			if ((shopNpcId <= 0 || shops[i].shopNpcId == shopNpcId) && shops[i].ShopID == shopid)
			{
				CurrentShop = shops[i];
				if (CurrentShop.TimeOutToRefresh())
				{
					CurrentShop.Refresh();
				}
				CurrentShop.CheckConditionItemAndRefresh();
				list.AddRange(CurrentShop.Commodities);
				list.AddRange(CurrentShop.CommoditiesExtral);
				list.AddRange(CurrentShop.CommoditiesHuiGou);
				return list;
			}
		}
		ShopProto fisrtShopProtoBuyGroup = ShopProto.GetFisrtShopProtoBuyGroup(shopid);
		if (fisrtShopProtoBuyGroup != null)
		{
			CurrentShop = null;
			ShopStoreData shopStoreData = new ShopStoreData(shopNpcId, shopid, fisrtShopProtoBuyGroup.refreshtime);
			shops.Add(shopStoreData);
			CurrentShop = shopStoreData;
			list.AddRange(CurrentShop.Commodities);
			list.AddRange(CurrentShop.CommoditiesExtral);
			list.AddRange(CurrentShop.CommoditiesHuiGou);
		}
		else
		{
			DebugManager.ExDebugLogErrorFormat("ShopProto.GetFisrtShopProtoBuyGroup(shopid)获得的ShopProto个数为0，shopid：{0}", shopid);
		}
		return list;
	}

	public void OnPlayerSellItemToShop(int shopNpcId, int shopid, Item item, int costitemid, int costamount)
	{
		ShopStoreData shopStoreData = null;
		for (int i = 0; i < shops.Count; i++)
		{
			if (shops[i].ShopID == shopid)
			{
				shopStoreData = shops[i];
				break;
			}
		}
		shopStoreData?.OnPlayerSellToShop(item, costitemid, costamount);
	}

	public void AddCommoditiesExtral(long shopNpcId, long shopid, long itemId)
	{
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(itemId);
		if (itemPrototype == null)
		{
			return;
		}
		ShopStoreData shopStoreData = null;
		new List<ShopStoreItemData>();
		ShopMode = ShopStoreView.ShopMode.Shop;
		for (int i = 0; i < shops.Count; i++)
		{
			if (shops[i].ShopID == shopid)
			{
				shopStoreData = shops[i];
			}
		}
		if (shopStoreData == null)
		{
			ShopProto fisrtShopProtoBuyGroup = ShopProto.GetFisrtShopProtoBuyGroup(shopid);
			ShopStoreData shopStoreData2 = new ShopStoreData(shopNpcId, shopid, fisrtShopProtoBuyGroup.refreshtime);
			shops.Add(shopStoreData2);
			shopStoreData = shopStoreData2;
		}
		ShopStoreItemData item = new ShopStoreItemData(itemPrototype);
		shopStoreData.CommoditiesExtral.Add(item);
	}

	public List<UIItemData> OnEnterSellMode()
	{
		ShopMode = ShopStoreView.ShopMode.Sell;
		List<UIItemData> list = new List<UIItemData>();
		List<UIItemData> allItems = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetAllItems(IncEqu: false);
		for (int i = 0; i < allItems.Count; i++)
		{
			if ((allItems[i] as Item).GetItemPro().type != 2)
			{
				list.Add(new ShopBuyBackData(allItems[i], ShopMode));
			}
		}
		return list;
	}

	public void OnBuyFormShop(int count)
	{
		if (count > 0 && GetPlayerMoney() >= count * _itemToBuy.Price)
		{
			CurrentShop.OnBuyItem(ItemToBuy, count);
		}
	}

	public void OnBuyFromBuyBack(int count)
	{
		if (count > 0 && GetPlayerMoney() >= count * _itemToSellOrBuyBack.Price)
		{
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(ItemToSellOrBuyBack.Item.m_pProtoId, count)?.CreateData(ItemToSellOrBuyBack.Item);
			if (ItemToSellOrBuyBack.OnBuyToDelete(count))
			{
				buyBacks.Remove(ItemToSellOrBuyBack);
			}
			int num = count * ItemToSellOrBuyBack.Price;
			num -= (int)WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.ShangDianBuyJiaGeFoXue, num);
			ModPlayerMoney(-num);
		}
	}

	public void OnSellToShop(int count)
	{
		if (count <= 0)
		{
			return;
		}
		Item item = null;
		ShopBuyBackData shopBuyBackData = null;
		if (!ItemToSellOrBuyBack.Item.IsEquip_NOS)
		{
			shopBuyBackData = buyBacks.Find((ShopBuyBackData value) => value.Item.m_pProtoId == ItemToSellOrBuyBack.Item.m_pProtoId);
			if (shopBuyBackData != null)
			{
				shopBuyBackData.Item.SetOverlap(shopBuyBackData.Item.GetOverlap() + count);
				item = ItemToSellOrBuyBack.Item;
			}
		}
		if (item == null)
		{
			item = new Item();
			item.CreateData(ItemToSellOrBuyBack.Item);
			item.SetOverlap(count);
			buyBacks.Add(new ShopBuyBackData(item, ShopStoreView.ShopMode.BuyBack));
		}
		WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(ItemToSellOrBuyBack.Item, count);
		ModPlayerMoney(count * ItemToSellOrBuyBack.Price);
	}

	public int GetPlayerMoney()
	{
		return WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money);
	}

	public void ModPlayerMoney(int value)
	{
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, value);
	}

	public void OpenNpcShopNew(long shopNpcId)
	{
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(shopNpcId) as NpcEntity;
		if (npcEntity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_MENPAI_GONGNENG)
		{
			if (AppGame.Instance.m_MobileTest)
			{
				(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MenPai_SHOP_STORE_VIEW, "MenPaiShopStoreView") as MenPaiShopStoreView_mobile).OpenShop(npcEntity, npcEntity.m_NpcPrototype.shopID);
			}
			else
			{
				(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MenPai_SHOP_STORE_VIEW, "MenPaiShopStoreView") as MenPaiShopStoreView).OpenShop(npcEntity, npcEntity.m_NpcPrototype.shopID);
			}
			return;
		}
		if (AppGame.Instance.useOldShop)
		{
			(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_SHOP_STORE_VIEW_NEW, "ShopStoreViewNew") as ShopStoreViewNew).OpenFromShopId(npcEntity, npcEntity.m_NpcPrototype.shopID);
		}
		else
		{
			(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_SHOP_STORE_VIEW_NEW, "ShopViewNew") as ShopViewNew).OpenFromShopId(npcEntity, npcEntity.m_NpcPrototype.shopID);
		}
		List<int> list = new List<int> { 5001901, 5001902 };
		(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView).ShowNpcTalk(list[Random.Range(0, list.Count)], npcEntity.guid, showInteract: false, useNpcName: true);
	}

	public Item CreateItemByShopPrototype(ShopProto shopProto)
	{
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(shopProto.itemid);
		if (itemPrototype == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("ItemPrototype {0} 不存在 请检查", shopProto.itemid);
			}
			return null;
		}
		int overlap = ((shopProto.itemcount > MAX_ItemForSellOnStart) ? MAX_ItemForSellOnStart : shopProto.itemcount);
		int probabilityById = BaseProbability.GetProbabilityById(itemPrototype.quality);
		int probabilityById2 = BaseProbability.GetProbabilityById(itemPrototype.levelPro);
		Item item = new Item();
		item.Create(itemPrototype);
		item.CreateData(probabilityById, probabilityById2);
		item.SetOverlap(overlap);
		return item;
	}

	public void Save(JsonWriterWrap data)
	{
		JsonWriterWrap jsonWriterWrap = data.NewJsonData("shops");
		jsonWriterWrap.WriteObjectStart();
		for (int i = 0; i < shops.Count; i++)
		{
			JsonWriterWrap jsonWriterWrap2 = jsonWriterWrap.NewJsonData(i.ToString());
			jsonWriterWrap2.WriteObjectStart();
			shops[i].Save(jsonWriterWrap2);
			jsonWriterWrap2.WriteEndObject();
		}
		jsonWriterWrap.WriteEndObject();
		JsonWriterWrap jsonWriterWrap3 = data.NewJsonData("buyBacks");
		jsonWriterWrap3.WriteObjectStart();
		for (int j = 0; j < buyBacks.Count; j++)
		{
			JsonWriterWrap jsonWriterWrap4 = jsonWriterWrap3.NewJsonData(j.ToString());
			jsonWriterWrap4.WriteObjectStart();
			buyBacks[j].Save(jsonWriterWrap4);
			jsonWriterWrap4.WriteEndObject();
		}
		jsonWriterWrap3.WriteEndObject();
		JsonWriterWrap jsonWriterWrap5 = data.NewJsonData("menpaiShops");
		jsonWriterWrap5.WriteObjectStart();
		for (int k = 0; k < menpaiShops.Count; k++)
		{
			JsonWriterWrap jsonWriterWrap6 = jsonWriterWrap5.NewJsonData(k.ToString());
			jsonWriterWrap6.WriteObjectStart();
			menpaiShops[k].Save(jsonWriterWrap6);
			jsonWriterWrap6.WriteEndObject();
		}
		jsonWriterWrap5.WriteEndObject();
	}

	public void Load(JsonData data)
	{
		if (data.Keys.Contains("shops"))
		{
			shops.Clear();
			foreach (string key in data["shops"].Keys)
			{
				if (!(key == "keys"))
				{
					ShopStoreData shopStoreData = new ShopStoreData();
					shopStoreData.Load(data["shops"][key]);
					shops.Add(shopStoreData);
				}
			}
		}
		if (data.Keys.Contains("buyBacks"))
		{
			buyBacks.Clear();
			foreach (string key2 in data["buyBacks"].Keys)
			{
				if (!(key2 == "keys"))
				{
					ShopBuyBackData shopBuyBackData = new ShopBuyBackData();
					shopBuyBackData.Load(data["buyBacks"][key2]);
					buyBacks.Add(shopBuyBackData);
				}
			}
		}
		if (!data.Keys.Contains("menpaiShops"))
		{
			return;
		}
		menpaiShops.Clear();
		foreach (string key3 in data["menpaiShops"].Keys)
		{
			if (!(key3 == "keys"))
			{
				MenPaiShopStoreData menPaiShopStoreData = new MenPaiShopStoreData();
				menPaiShopStoreData.Load(data["menpaiShops"][key3]);
				menpaiShops.Add(menPaiShopStoreData);
			}
		}
	}
}
