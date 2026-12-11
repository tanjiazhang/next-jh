using System;
using System.Collections.Generic;
using System.Linq;

namespace SweetPotato;

public class ShopProto : UIItemData
{
	public static Dictionary<long, ShopProto> mTemplateList = new Dictionary<long, ShopProto>();

	public static Dictionary<long, List<ShopProto>> mTemplateGroupList = new Dictionary<long, List<ShopProto>>();

	public static Dictionary<long, NewCondEx> newCondExDir = new Dictionary<long, NewCondEx>();

	public long id;

	public long itemid;

	public int itemcount;

	public long groupId;

	public int refreshtime;

	public string condition;

	public int costItem;

	public int costItemCount;

	public int costMoney;

	public int type;

	public int level;

	public int moneyType;

	public int isQuota;

	public static DataMgr.ConditionCheck IsModReserve = (long id) => id >= 300000000;

	public static DataStructLoadFunc loadFunc = new DataStructLoadFunc(CreateFromCsvRow, preLoad);

	public int ModId => DataMgr.GetModId(id);

	public static bool IsModGroupReserve(long id)
	{
		return id >= 300000;
	}

	public static void ClearModData()
	{
		DataMgr.ForeachClearDictionary(mTemplateList);
		DataMgr.ForeachClearDictionary(mTemplateGroupList);
		DataMgr.ForeachClearDictionary(newCondExDir);
	}

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length != 0)
		{
			ShopProto shopProto = new ShopProto();
			int num = 0;
			long.TryParse(array[num++], out shopProto.id);
			long.TryParse(array[num++], out shopProto.itemid);
			DataMgr.ConditionMakeInt64(modId, ref shopProto.itemid, ItemPrototype.IsModReserve);
			ItemPrototype.mTemplateList.ContainsKey(shopProto.itemid);
			int.TryParse(array[num++], out shopProto.itemcount);
			long.TryParse(array[num++], out shopProto.groupId);
			int.TryParse(array[num++], out shopProto.refreshtime);
			shopProto.condition = StringPool.InternZero(array[num++]);
			int.TryParse(array[num++], out shopProto.costItem);
			int.TryParse(array[num++], out shopProto.costItemCount);
			int.TryParse(array[num++], out shopProto.costMoney);
			int.TryParse(array[num++], out shopProto.type);
			int.TryParse(array[num++], out shopProto.level);
			int.TryParse(array[num++], out shopProto.moneyType);
			int.TryParse(array[num++], out shopProto.isQuota);
			if (IsModReserve(shopProto.id))
			{
				DataMgr.ConditionMakeInt64(modId, ref shopProto.id, IsModReserve);
				DataMgr.MakeInt64(modId, ref shopProto.groupId);
			}
			mTemplateList.Add(shopProto.id, shopProto);
			if (!mTemplateGroupList.TryGetValue(shopProto.groupId, out var _))
			{
				mTemplateGroupList[shopProto.groupId] = new List<ShopProto>();
			}
			mTemplateGroupList[shopProto.groupId].Add(shopProto);
			shopProto.ParseCondition();
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static ShopProto GetInfoById(long id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static ShopProto GetInfoByShopAndItem(long shopId, long itemId)
	{
		ShopProto result = null;
		foreach (ShopProto item in GetByGroupId(shopId))
		{
			if (item != null && item.itemid == itemId)
			{
				result = item;
				break;
			}
		}
		return result;
	}

	public static ShopProto GetInfoByItemId(long itemId)
	{
		ShopProto result = null;
		foreach (KeyValuePair<long, ShopProto> mTemplate in mTemplateList)
		{
			if (mTemplate.Value != null && mTemplate.Value.itemid == itemId)
			{
				result = mTemplate.Value;
				break;
			}
		}
		return result;
	}

	public static List<ShopProto> GetInfoListByItemId(long itemId)
	{
		List<ShopProto> list = new List<ShopProto>();
		foreach (KeyValuePair<long, ShopProto> mTemplate in mTemplateList)
		{
			if (mTemplate.Value != null && mTemplate.Value.itemid == itemId)
			{
				list.Add(mTemplate.Value);
			}
		}
		return list;
	}

	public static List<ShopProto> GetByGroupId(long groupId)
	{
		if (mTemplateGroupList.TryGetValue(groupId, out var value))
		{
			return value;
		}
		return new List<ShopProto>();
	}

	public static List<ShopStoreItemData> GetRandomShopDatas(long shopid)
	{
		List<ShopProto> byGroupId = GetByGroupId(shopid);
		byGroupId = byGroupId.Where(delegate(ShopProto e)
		{
			if (newCondExDir.ContainsKey(e.id) && newCondExDir[e.id].m_NewCondCheckType > 0)
			{
				bool flag = true;
				foreach (NewCondDef activeCondition in newCondExDir[e.id].m_ActiveConditions)
				{
					bool flag2 = false;
					try
					{
						flag2 = ConditionPrototype.CheckOneNewCondDef(activeCondition);
					}
					catch (Exception message)
					{
						if (Debuger.EnableLog)
						{
							Debuger.LogError("ShopProto id=" + e.id + " 配置错误");
						}
						if (Debuger.EnableLog)
						{
							Debuger.LogError(message);
						}
					}
					flag = flag2;
					if (newCondExDir[e.id].m_NewConditionTag == 1)
					{
						if (flag)
						{
							break;
						}
					}
					else if (newCondExDir[e.id].m_NewConditionTag == 0 && !flag)
					{
						break;
					}
				}
				return flag;
			}
			return true;
		}).ToList();
		List<ShopStoreItemData> list = new List<ShopStoreItemData>();
		if (byGroupId.Count >= ShopStoreSystem.MAX_Item_Variety)
		{
			for (int num = 0; num < ShopStoreSystem.MAX_Item_Variety; num++)
			{
				int index = new Random().Next(0, byGroupId.Count);
				ShopProto proto = byGroupId[index];
				list.Add(new ShopStoreItemData(proto));
				byGroupId.RemoveAt(index);
			}
		}
		else
		{
			for (int num2 = 0; num2 < byGroupId.Count; num2++)
			{
				ShopProto proto2 = byGroupId[num2];
				list.Add(new ShopStoreItemData(proto2));
			}
		}
		return list;
	}

	public static ShopProto GetFisrtShopProtoBuyGroup(long shopid)
	{
		return GetByGroupId(shopid).FirstOrDefault();
	}

	public static void preLoad(int allCnt)
	{
		DataMgr.EnsureCapacityictionary(ref mTemplateList, allCnt);
	}

	public static string GetTableName()
	{
		return string.Format("{0}{1}", "shop", AppGame.Instance.IsXiaNeJianHu ? "_xianejianghu" : (AppGame.Instance.IsZhenShiJiangHu ? "_zhenshijianghu" : ""));
	}

	public void ParseCondition()
	{
		if (!Tools.IsStrAvailable(condition))
		{
			return;
		}
		string[] array = condition.Split("&");
		if (array.Length < 2)
		{
			return;
		}
		NewCondEx newCondEx = new NewCondEx();
		newCondEx.m_NewConditionTag = int.Parse(array[0]);
		string[] array2 = array[1].Split(";");
		List<int> list = new List<int>();
		string[] array3 = array2;
		for (int i = 0; i < array3.Length; i++)
		{
			string text = array3[i];
			NewCondDef newCondDef = new NewCondDef();
			newCondDef.m_Negation = text.EndsWith("!");
			if (newCondDef.m_Negation)
			{
				text = text.Substring(0, text.Length - 1);
			}
			string[] array4 = text.Split("|");
			if (array4.Length != 0)
			{
				newCondDef.m_NewConditionType = (NewConditionType)(1 << int.Parse(array4[0]));
				if (ModId > 0)
				{
					newCondDef.m_NewConditionType = ConditionPrototype.GetNewConditionType(int.Parse(array4[0]));
				}
				List<string> param = array4.ToList();
				newCondDef.ParseParam(param);
				newCondDef.ModId = ModId;
				if (!list.Contains((int)newCondDef.m_NewConditionType))
				{
					list.Add((int)newCondDef.m_NewConditionType);
				}
				newCondEx.m_ActiveConditions.Add(newCondDef);
			}
		}
		newCondEx.m_NewCondCheckType = list.Sum();
		newCondExDir.Add(id, newCondEx);
	}
}
