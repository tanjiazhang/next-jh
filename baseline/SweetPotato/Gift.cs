using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace SweetPotato;

public class Gift
{
	public enum GIFT_TYPE
	{
		GT_ATTRI = 0,
		GT_SPECIAL_LIKE = 1,
		GT_SPECIAL_HATE = 2,
		GT_NPCHAOGAN = 3,
		GT_SUIJINPCHAOGAN = 4,
		GT_QINGFEN_LIKE = 5,
		GT_QINGFEN_HATE = 6,
		GT_QINGFEN_ATTRI = 7,
		GT_QINGFEN_ADDHAOGAN = 8,
		GT_QINGFEN_GetPrice = 9,
		GT_COUNT = 10,
		GT_MAIL_INCOME_SONGLI = 100,
		GT_MAIL_INCOME_SUOYAOLIWU = 101,
		GT_MAIL_INCOME_SPECIAL = 102
	}

	public static Dictionary<int, Gift> mTemplateList = new Dictionary<int, Gift>();

	public int id;

	public GIFT_TYPE giftType;

	public AttriType attriType;

	public string like;

	public string hate;

	public string npc;

	public int value;

	public static Dictionary<long, Dictionary<long, int>> dic_ItemTendencyHaoGan = new Dictionary<long, Dictionary<long, int>>();

	public static Dictionary<AttriType, Dictionary<int, List<int>>> dic_AttriTendecyHaoGan = new Dictionary<AttriType, Dictionary<int, List<int>>>();

	public static Dictionary<long, Dictionary<long, int>> dic_ItemTendencyQingFen = new Dictionary<long, Dictionary<long, int>>();

	public static Dictionary<AttriType, Dictionary<int, List<int>>> dic_AttriTendecyQingFen = new Dictionary<AttriType, Dictionary<int, List<int>>>();

	public static Dictionary<int, Dictionary<int, int>> dic_mail = new Dictionary<int, Dictionary<int, int>>();

	public static Gift GetInfoById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var result))
		{
			return result;
		}
		return null;
	}

	public static Gift GetInfoByAttriType(AttriType attriType, GIFT_TYPE giftType)
	{
		foreach (Gift value in mTemplateList.Values)
		{
			if (value.giftType == giftType && value.attriType == attriType)
			{
				return value;
			}
		}
		return null;
	}

	public static Gift GetInfoByItemType(Item item, GIFT_TYPE giftType)
	{
		foreach (Gift value in mTemplateList.Values)
		{
			if (value.giftType == giftType && IsHaveItemType(item, value))
			{
				return value;
			}
		}
		return null;
	}

	public static bool IsHaveItemType(Item item, Gift gift)
	{
		string[] array = gift.like.Split("|");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(item.Proto_NOS().type + "&" + item.Proto_NOS().subType);
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (stringBuilder.Equals(text))
			{
				return true;
			}
		}
		return false;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		Gift gift = new Gift();
		int num = 0;
		int.TryParse(array[num++], out gift.id);
		if (int.TryParse(array[num++], out var result))
		{
			gift.giftType = (GIFT_TYPE)result;
		}
		if (int.TryParse(array[num++], out var result2))
		{
			gift.attriType = (AttriType)result2;
		}
		gift.like = array[num++];
		gift.hate = array[num++];
		gift.npc = array[num++];
		int.TryParse(array[num++], out gift.value);
		mTemplateList[gift.id] = gift;
		GIFT_TYPE gIFT_TYPE = gift.giftType;
		if ((uint)(gIFT_TYPE - 100) <= 1u)
		{
			if (!dic_mail.ContainsKey((int)gift.giftType))
			{
				dic_mail.Add((int)gift.giftType, new Dictionary<int, int>());
			}
			if (!dic_mail[(int)gift.giftType].ContainsKey((int)gift.attriType))
			{
				dic_mail[(int)gift.giftType][(int)gift.attriType] = gift.id;
			}
		}
	}

	public static void InitItemTendency(GIFT_TYPE giftType, Dictionary<long, Dictionary<long, int>> dic_ItemTendency)
	{
		foreach (Gift value in mTemplateList.Values)
		{
			if (value.giftType != giftType)
			{
				continue;
			}
			string[] array = value.npc.Split("|");
			List<int> list = new List<int>();
			if (array.Length == 0)
			{
				continue;
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result))
				{
					if (!list.Contains(result))
					{
						list.Add(result);
					}
					if (!dic_ItemTendency.ContainsKey(result))
					{
						dic_ItemTendency.Add(result, new Dictionary<long, int>());
					}
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				int num = list[j];
				if (!dic_ItemTendency.TryGetValue(num, out var dictionary))
				{
					continue;
				}
				if (value.giftType == giftType)
				{
					bool flag = giftType == GIFT_TYPE.GT_SPECIAL_LIKE || giftType == GIFT_TYPE.GT_QINGFEN_LIKE;
					string[] array2 = (flag ? value.like.Split('|') : value.hate.Split('|'));
					if (array2.Length == 0)
					{
						continue;
					}
					for (int k = 0; k < array2.Length; k++)
					{
						if (!int.TryParse(array2[k], out var result2))
						{
							continue;
						}
						if (ItemPrototype.GetItemPrototype(result2) == null)
						{
							DebugManager.ExDebugLogErrorFormat("gift表第{0}行喜欢类型中填了个item_base里面不存在的id：{1}", value.id, result2);
							continue;
						}
						int num2 = (flag ? result2 : (-result2));
						int num3 = (flag ? value.value : (-value.value));
						if (!dictionary.ContainsKey(num2))
						{
							dictionary.Add(num2, num3);
						}
					}
				}
				dic_ItemTendency[num] = dictionary;
			}
		}
	}

	public static void InitAttriTendency(GIFT_TYPE giftType, Dictionary<AttriType, Dictionary<int, List<int>>> dic_AttriTendecy)
	{
		foreach (Gift value in mTemplateList.Values)
		{
			if (value.giftType != giftType || dic_AttriTendecy.ContainsKey(value.attriType))
			{
				continue;
			}
			string[] array = value.like.Split('|');
			if (array.Length == 0)
			{
				continue;
			}
			Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('&');
				if (int.TryParse(array2[0], out var result))
				{
					if (!dictionary.ContainsKey(result))
					{
						dictionary.Add(result, new List<int>());
					}
					if (int.TryParse(array2[1], out var result2) && !dictionary[result].Contains(result2))
					{
						dictionary[result].Add(result2);
					}
				}
			}
			string[] array3 = value.hate.Split('|');
			if (array3.Length == 0)
			{
				continue;
			}
			for (int j = 0; j < array3.Length; j++)
			{
				string[] array4 = array3[j].Split('&');
				if (int.TryParse(array4[0], out var result3))
				{
					result3 = -result3;
					if (!dictionary.ContainsKey(result3))
					{
						dictionary.Add(result3, new List<int>());
					}
					if (int.TryParse(array4[1], out var result4) && !dictionary[result3].Contains(result4))
					{
						dictionary[result3].Add(result4);
					}
				}
			}
			dic_AttriTendecy.Add(value.attriType, dictionary);
		}
	}

	public static void InitTendency()
	{
		dic_AttriTendecyHaoGan.Clear();
		dic_ItemTendencyHaoGan.Clear();
		dic_ItemTendencyQingFen.Clear();
		dic_AttriTendecyQingFen.Clear();
		for (GIFT_TYPE gIFT_TYPE = GIFT_TYPE.GT_ATTRI; gIFT_TYPE < GIFT_TYPE.GT_COUNT; gIFT_TYPE++)
		{
			switch (gIFT_TYPE)
			{
			case GIFT_TYPE.GT_ATTRI:
				InitAttriTendency(gIFT_TYPE, dic_AttriTendecyHaoGan);
				break;
			case GIFT_TYPE.GT_SPECIAL_LIKE:
			case GIFT_TYPE.GT_SPECIAL_HATE:
				InitItemTendency(gIFT_TYPE, dic_ItemTendencyHaoGan);
				break;
			case GIFT_TYPE.GT_QINGFEN_LIKE:
			case GIFT_TYPE.GT_QINGFEN_HATE:
				InitItemTendency(gIFT_TYPE, dic_ItemTendencyQingFen);
				break;
			case GIFT_TYPE.GT_QINGFEN_ATTRI:
				InitAttriTendency(gIFT_TYPE, dic_AttriTendecyQingFen);
				break;
			}
		}
	}

	public static int GetGiftPointToHaogan(long npcid, long itemid, bool isHaogan)
	{
		AttriType npcTendencyAttri = GetNpcTendencyAttri(npcid);
		if ((isHaogan ? dic_ItemTendencyHaoGan : dic_ItemTendencyQingFen).TryGetValue(npcid, out var dictionary))
		{
			if (dictionary.ContainsKey(itemid))
			{
				return dictionary[itemid];
			}
			if (dictionary.ContainsKey(-itemid))
			{
				return dictionary[-itemid];
			}
		}
		Dictionary<AttriType, Dictionary<int, List<int>>> obj = (isHaogan ? dic_AttriTendecyHaoGan : dic_AttriTendecyQingFen);
		GIFT_TYPE gIFT_TYPE = ((!isHaogan) ? GIFT_TYPE.GT_QINGFEN_ATTRI : GIFT_TYPE.GT_ATTRI);
		Gift infoByAttriType = GetInfoByAttriType(npcTendencyAttri, gIFT_TYPE);
		if (obj.TryGetValue(npcTendencyAttri, out var dictionary2))
		{
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(itemid);
			if (itemPrototype == null)
			{
				return 0;
			}
			int type = itemPrototype.type;
			int subType = itemPrototype.subType;
			if (dictionary2.ContainsKey(type) && dictionary2[type].Contains(subType))
			{
				return infoByAttriType?.value ?? 5;
			}
			if (dictionary2.ContainsKey(-type) && dictionary2[-type].Contains(subType))
			{
				if (infoByAttriType != null)
				{
					return -infoByAttriType.value;
				}
				return -5;
			}
		}
		if (isHaogan)
		{
			return 0;
		}
		if (infoByAttriType != null)
		{
			return Mathf.CeilToInt((float)infoByAttriType.value / 3f);
		}
		return 0;
	}

	public static List<string> NpcFeelItemTypeDes(long npcid)
	{
		List<string> list = new List<string>();
		AttriType npcTendencyAttri = GetNpcTendencyAttri(npcid);
		if (dic_AttriTendecyHaoGan.TryGetValue(npcTendencyAttri, out var dictionary))
		{
			foreach (KeyValuePair<int, List<int>> item in dictionary)
			{
				if (item.Key > 0)
				{
					int key = item.Key;
					for (int i = 0; i < item.Value.Count; i++)
					{
						int subtype = item.Value[i];
						list.Add(ItemPrototype.GetItemTypeDes(key, subtype));
					}
				}
			}
		}
		return list;
	}

	public static Dictionary<int, List<int>> NpcFeelItemTypeDesNew(int npcid)
	{
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		AttriType npcTendencyAttri = GetNpcTendencyAttri(npcid);
		if (dic_AttriTendecyHaoGan.TryGetValue(npcTendencyAttri, out var dictionary2))
		{
			foreach (KeyValuePair<int, List<int>> item2 in dictionary2)
			{
				if (item2.Key <= 0)
				{
					continue;
				}
				int key = item2.Key;
				for (int i = 0; i < item2.Value.Count; i++)
				{
					int item = item2.Value[i];
					if (dictionary.TryGetValue(key, out var list))
					{
						list.Add(item);
						continue;
					}
					dictionary[key] = new List<int> { item };
				}
			}
		}
		return dictionary;
	}

	public static List<string> NpcFeelSpecialItemTypeDes(long npcid)
	{
		List<string> list = new List<string>();
		dic_ItemTendencyHaoGan.TryGetValue(npcid, out var dictionary);
		if (dictionary == null || dictionary.Count == 0)
		{
			return list;
		}
		foreach (KeyValuePair<long, int> item in dictionary)
		{
			if (item.Key > 0)
			{
				string nameStr = ItemPrototype.GetNameStr(item.Key);
				list.Add(nameStr);
			}
		}
		return list;
	}

	public static List<long> NpcFeelSpecialItemTypeDesNew(int npcid)
	{
		List<long> list = new List<long>();
		dic_ItemTendencyHaoGan.TryGetValue(npcid, out var dictionary);
		if (dictionary == null || dictionary.Count == 0)
		{
			return list;
		}
		foreach (KeyValuePair<long, int> item in dictionary)
		{
			if (item.Key > 0)
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	public static int NpcFeelPresent(long npcid, long itemid)
	{
		if (dic_ItemTendencyHaoGan.TryGetValue(npcid, out var dictionary))
		{
			if (dictionary.ContainsKey(itemid))
			{
				return 1;
			}
			if (dictionary.ContainsKey(-itemid))
			{
				return -1;
			}
		}
		AttriType npcTendencyAttri = GetNpcTendencyAttri(npcid);
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(itemid);
		int type = itemPrototype.type;
		int subType = itemPrototype.subType;
		if (dic_AttriTendecyHaoGan.TryGetValue(npcTendencyAttri, out var dictionary2))
		{
			if (dictionary2.ContainsKey(type) && dictionary2[type].Contains(subType))
			{
				return 1;
			}
			if (dictionary2.ContainsKey(-type) && dictionary2[-type].Contains(subType))
			{
				return -1;
			}
		}
		return 0;
	}

	public static int NpcFeelToItem(long npcid, long itemid)
	{
		if (dic_ItemTendencyHaoGan.TryGetValue(npcid, out var dictionary))
		{
			if (dictionary.ContainsKey(itemid) && dictionary.ContainsKey(-itemid))
			{
				DebugManager.ExDebugLogErrorFormat("{0}这个npc对{1}这物品既喜欢又讨厌，这就有问题！", npcid, itemid);
			}
			if (dictionary.ContainsKey(itemid))
			{
				return 1;
			}
			if (dictionary.ContainsKey(-itemid))
			{
				return -1;
			}
		}
		else
		{
			AttriType npcTendencyAttri = GetNpcTendencyAttri(npcid);
			if (dic_AttriTendecyHaoGan.TryGetValue(npcTendencyAttri, out var dictionary2))
			{
				ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(itemid);
				if (dictionary2.TryGetValue(itemPrototype.type, out var list))
				{
					if (list.Contains(itemPrototype.subType))
					{
						return 1;
					}
				}
				else if (dictionary2.TryGetValue(-itemPrototype.type, out list) && list.Contains(itemPrototype.subType))
				{
					return -1;
				}
			}
		}
		return 0;
	}

	public static AttriType GetNpcTendencyAttri(long npcid)
	{
		if (!(WorldManager.Instance.GetEntity(npcid) is NpcEntity npcEntity))
		{
			return AttriType.ATT_COUNT;
		}
		AttriType attriType = AttriType.ATT_COUNT;
		AttriManager attriManager = npcEntity.m_AttriManager;
		int num = 0;
		foreach (AttriType key in dic_AttriTendecyHaoGan.Keys)
		{
			int attriResult = attriManager.GetAttriResult(key);
			if (attriResult > num)
			{
				attriType = key;
				num = attriResult;
			}
			else if (attriResult == num && key < attriType)
			{
				attriType = key;
			}
		}
		return attriType;
	}

	public static void InitNpcDefaultHaogan()
	{
		foreach (Gift value in mTemplateList.Values)
		{
			if (value.giftType != GIFT_TYPE.GT_NPCHAOGAN)
			{
				continue;
			}
			string[] array = value.npc.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result))
				{
					RelationShipManager.Instance.ModifyHaoganValue(WorldManager.Instance.m_PlayerEntity.guid, result, value.value, modifyDirectly: false, showmsg: false);
				}
			}
		}
	}

	public static List<long> GetNpcLikeItemid(long npcid, bool getLike = true)
	{
		List<long> list = new List<long>();
		if (dic_ItemTendencyHaoGan.TryGetValue(npcid, out var dictionary))
		{
			foreach (long key in dictionary.Keys)
			{
				if (getLike && key > 0)
				{
					list.Add(key);
				}
				if (!getLike && key < 0)
				{
					list.Add(key);
				}
			}
		}
		return list;
	}

	public static List<long> GetMailGiftItemIdList(int giftId)
	{
		List<long> list = new List<long>();
		Gift infoById = GetInfoById(giftId);
		if (infoById != null)
		{
			List<long> list2 = new List<long>();
			if (infoById != null && Tools.IsStrAvailable(infoById.like))
			{
				string[] array = infoById.like.Split('|');
				switch (infoById.giftType)
				{
				case GIFT_TYPE.GT_MAIL_INCOME_SONGLI:
				case GIFT_TYPE.GT_MAIL_INCOME_SUOYAOLIWU:
				{
					for (int j = 0; j < array.Length; j++)
					{
						string[] array2 = array[j].Split('&');
						sbyte key = sbyte.Parse(array2[0]);
						sbyte key2 = sbyte.Parse(array2[1]);
						foreach (long item in ItemPrototype.mTemplateMailDic[key][key2])
						{
							list2.Add(item);
						}
					}
					break;
				}
				case GIFT_TYPE.GT_MAIL_INCOME_SPECIAL:
				{
					for (int i = 0; i < array.Length; i++)
					{
						int num = int.Parse(array[i]);
						list2.Add(num);
					}
					break;
				}
				}
			}
			if (list2.Count > 0)
			{
				int num2 = Mathf.Min(3, list2.Count);
				for (int k = 0; k < num2; k++)
				{
					int index = Random.Range(0, list2.Count);
					list.Add(list2[index]);
					list2.RemoveAt(index);
				}
			}
		}
		return list;
	}

	public static Gift GetMailGiftByAttriAtendency(long npcGuid, List<int> giftIdList)
	{
		Gift result = null;
		if (!(WorldManager.Instance.GetEntity(npcGuid) is NpcEntity npcEntity))
		{
			return result;
		}
		AttriType attriType = AttriType.ATT_COUNT;
		int num = 0;
		for (int i = 12; i <= 19; i++)
		{
			int attriResult = npcEntity.m_AttriManager.GetAttriResult((AttriType)i);
			if (attriResult > num)
			{
				attriType = (AttriType)i;
				num = attriResult;
			}
			else if (attriResult == num && i < (int)attriType)
			{
				attriType = (AttriType)i;
			}
		}
		foreach (int giftId in giftIdList)
		{
			Gift infoById = GetInfoById(giftId);
			if (infoById != null && infoById.attriType == attriType)
			{
				result = infoById;
				break;
			}
		}
		return result;
	}

	public static string GetTableName()
	{
		return "gift";
	}
}
