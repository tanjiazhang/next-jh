using System.Collections.Generic;
using System.IO;

namespace SweetPotato;

public class ShopMgr
{
	public class tcShopLog
	{
		public long shopId;

		public long shopItemId;

		public int count;

		public float firstShopTime;

		public tcShopLog(long _shopId, long _shopItemId, int _count, float _firstShopTime)
		{
			shopId = _shopId;
			shopItemId = _shopItemId;
			count = _count;
			firstShopTime = _firstShopTime;
		}
	}

	private Dictionary<long, List<UIItemData>> m_shop = new Dictionary<long, List<UIItemData>>();

	private List<tcShopLog> shopLogList = new List<tcShopLog>();

	private tcShopLog GetShopLog(long _shopId, long _shopItemId)
	{
		foreach (tcShopLog shopLog in shopLogList)
		{
			if (shopLog.shopId == _shopId && shopLog.shopItemId == _shopItemId)
			{
				return shopLog;
			}
		}
		return null;
	}

	private void AddToShopLog(long _shopId, long _shopItemId, int _count, float _firstShopTime)
	{
		tcShopLog shopLog = GetShopLog(_shopId, _shopItemId);
		if (shopLog == null)
		{
			shopLog = new tcShopLog(_shopId, _shopItemId, _count, _firstShopTime);
			shopLogList.Add(shopLog);
		}
	}

	public void Load(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			int num2 = reader.ReadInt32();
			int num3 = reader.ReadInt32();
			int count = reader.ReadInt32();
			float firstShopTime = reader.ReadSingle();
			AddToShopLog(num2, num3, count, firstShopTime);
		}
	}

	public void Save(BinaryWriter writer)
	{
		writer.Write(shopLogList.Count);
		for (int i = 0; i < shopLogList.Count; i++)
		{
			writer.Write(shopLogList[i].shopId);
			writer.Write(shopLogList[i].shopItemId);
			writer.Write(shopLogList[i].count);
			writer.Write(shopLogList[i].firstShopTime);
		}
	}

	public void RefreshShop()
	{
		m_shop.Clear();
		for (int i = 0; i < shopLogList.Count; i++)
		{
			if (shopLogList[i] != null)
			{
				ShopProto infoById = ShopProto.GetInfoById(shopLogList[i].shopItemId);
				if (infoById != null && AppGame.Instance.GetRealGamePassTime() - shopLogList[i].firstShopTime >= (float)infoById.refreshtime && infoById.refreshtime > 0)
				{
					shopLogList.RemoveAt(i);
					i--;
				}
			}
		}
		foreach (KeyValuePair<long, ShopProto> mTemplate in ShopProto.mTemplateList)
		{
			if (mTemplate.Value.condition == null || AnswerViewNew.IsMatchMultCondition(mTemplate.Value.condition, null))
			{
				List<UIItemData> value = null;
				if (!m_shop.TryGetValue(mTemplate.Value.groupId, out value))
				{
					value = new List<UIItemData>();
					m_shop[mTemplate.Value.groupId] = value;
				}
				tcShopLog shopLog = GetShopLog(mTemplate.Value.groupId, mTemplate.Value.id);
				ShopItemData shopItemData = new ShopItemData();
				shopItemData.id = mTemplate.Value.id;
				if (shopLog == null)
				{
					shopItemData.count = mTemplate.Value.itemcount;
				}
				else
				{
					shopItemData.count = mTemplate.Value.itemcount - shopLog.count;
				}
				value.Add(shopItemData);
			}
		}
	}

	public List<UIItemData> GetShop(int group)
	{
		List<UIItemData> list = new List<UIItemData>();
		List<UIItemData> value = new List<UIItemData>();
		new List<UIItemData>();
		if (m_shop.TryGetValue(group, out value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				ShopItemData shopItemData = value[i] as ShopItemData;
				if (shopItemData.count > 0)
				{
					list.Add(shopItemData);
				}
			}
		}
		return Tools.SortItemList(list, _mbItem: false);
	}

	public ItemPrototype GetItem(int group, long shopItemId)
	{
		ItemPrototype result = null;
		List<UIItemData> list = m_shop[group];
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] is ShopItemData shopItemData)
			{
				ShopProto infoById = ShopProto.GetInfoById(shopItemData.id);
				if (infoById.id == shopItemId)
				{
					result = ItemPrototype.mTemplateList[infoById.itemid];
					break;
				}
			}
		}
		return result;
	}

	public bool BuyItem(int group, long shopItemId, int num)
	{
		List<UIItemData> list = m_shop[group];
		for (int i = 0; i < list.Count; i++)
		{
			if (!(list[i] is ShopItemData shopItemData))
			{
				continue;
			}
			ShopProto infoById = ShopProto.GetInfoById(shopItemData.id);
			if (infoById.id != shopItemId)
			{
				continue;
			}
			if (shopItemData.count < num)
			{
				return false;
			}
			if (infoById.costItemCount != 0 && infoById.costItem != 0)
			{
				if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(infoById.costItem) < infoById.costItemCount)
				{
					HintUILayer.Instance.PopMsgBox(LocalString.noitem6);
					return false;
				}
			}
			else if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money) < ItemPrototype.GetCost(infoById.itemid) * num)
			{
				HintUILayer.Instance.PopMsgBox(LocalString.noag);
				return false;
			}
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(infoById.itemid, num);
			if (infoById.costItemCount != 0 && infoById.costItem != 0)
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(infoById.costItem, infoById.costItemCount);
			}
			else
			{
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, -(ItemPrototype.GetCost(infoById.itemid) * num));
			}
			tcShopLog shopLog = GetShopLog(group, infoById.id);
			if (shopLog == null)
			{
				AddToShopLog(group, shopItemId, num, AppGame.Instance.GetRealGamePassTime());
			}
			else
			{
				shopLog.count += num;
			}
			return true;
		}
		return false;
	}
}
