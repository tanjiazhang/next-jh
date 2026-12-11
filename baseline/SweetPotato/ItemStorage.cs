using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using UnityEngine;

namespace SweetPotato;

public class ItemStorage
{
	public enum ItemSlot
	{
		SubSlotInvalid = -1,
		SlotInvalid = -1,
		SlotBegin = 0,
		SlotEquipmentBegin = 0,
		SlotEquipmentWeapon = 0,
		SlotEquipmentArmor = 1,
		SlotEquipmentBelt = 2,
		SlotEquipmentShoe = 3,
		SlotEquipmentRing = 4,
		SlotEquipmentNecklace = 5,
		SlotEquipmentPendant = 6,
		SlotEquipmentTreasure = 7,
		SlotEquipmentSpecial = 8,
		SlotEquipmentMa = 9,
		SlotEquipmentChengHao = 10,
		SlotEquipmentShiZhuang = 11,
		SlotEquipmentEnd = 12
	}

	public const int MAX_BAG_SLOT_SIZE = 99999;

	[MemoryInclude(false)]
	public NpcEntity m_NpcEntity;

	public List<Item> m_ItemLocker = new List<Item>();

	public static Dictionary<long, int> m_itemRandomCreateCount = new Dictionary<long, int>();

	private float m_LastAddRefreshBagEventTime;

	public JsonData jsonData;

	public int SlotBegin => 0;

	public int SubSlotBagBegin => 12;

	public int SubSlotBagEnd => SubSlotBagBegin + BagSlotSize;

	public int SlotEnd => SubSlotBagEnd;

	public int SlotCount => SlotEnd;

	public int BagSlotSize
	{
		get
		{
			if (m_ItemLocker.Count - 12 <= 0)
			{
				return 0;
			}
			return m_ItemLocker.Count - 12;
		}
	}

	public int BagSlotMaxSize => SubSlotBagBegin + 99999;

	public ItemStorage(NpcEntity npcEntity)
	{
		m_ItemLocker = new Item[SlotCount].ToList();
		m_NpcEntity = npcEntity;
	}

	public void CreateRandomNpcItems()
	{
		int maxCount = 10;
		int normalZhongLeiCount = 0;
		int specialZhongLeiCount = 0;
		if (ItemPrototype.mTemplateListRandomSpecial.ContainsKey(m_NpcEntity.protoGuid))
		{
			CreateRandomNpcItems(ItemPrototype.mTemplateListRandomSpecial[m_NpcEntity.protoGuid], ref maxCount, ref normalZhongLeiCount, ref specialZhongLeiCount, isFromSepcial: true);
		}
		if (ItemPrototype.mTemplateListRandomGenreid.ContainsKey(m_NpcEntity.genreid))
		{
			CreateRandomNpcItems(ItemPrototype.mTemplateListRandomGenreid[m_NpcEntity.genreid], ref maxCount, ref normalZhongLeiCount, ref specialZhongLeiCount);
		}
		int num = ((UnityEngine.Random.Range(0, 10000) < 8000) ? m_NpcEntity.jingjieGangLevel : (m_NpcEntity.jingjieGangLevel + 1));
		if (maxCount > 0)
		{
			int key = 0;
			if (num == 0)
			{
				key = 1;
			}
			else if (num < 13)
			{
				key = (num + 1) / 2;
			}
			else if (num >= 13)
			{
				key = 7;
			}
			if (ItemPrototype.mTemplateListRandomGang.ContainsKey(m_NpcEntity.sectid) && ItemPrototype.mTemplateListRandomGang[m_NpcEntity.sectid].ContainsKey(key))
			{
				CreateRandomNpcItems(ItemPrototype.mTemplateListRandomGang[m_NpcEntity.sectid][key], ref maxCount, ref normalZhongLeiCount, ref specialZhongLeiCount);
			}
		}
	}

	public void CreateRandomNpcItems(Dictionary<long, int> rdmSource, ref int maxCount, ref int normalZhongLeiCount, ref int specialZhongLeiCount, bool isFromSepcial = false)
	{
		if (maxCount <= 0)
		{
			return;
		}
		List<long> list = new List<long>();
		Dictionary<long, int> dictionary = new Dictionary<long, int>();
		foreach (KeyValuePair<long, int> item in rdmSource)
		{
			if (maxCount <= 0)
			{
				break;
			}
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(item.Key);
			if (itemPrototype == null || (AppGame.Instance.IsZhenShiJiangHu && itemPrototype.type == 3 && itemPrototype.subType == 12))
			{
				continue;
			}
			int randomCreateMaxCount = itemPrototype.randomCreateMaxCount;
			if (randomCreateMaxCount == 0 || !m_itemRandomCreateCount.ContainsKey(item.Key) || m_itemRandomCreateCount[item.Key] < randomCreateMaxCount)
			{
				if (item.Value >= 10000)
				{
					list.Add(item.Key);
					maxCount--;
				}
				else
				{
					dictionary.Add(item.Key, item.Value);
				}
			}
		}
		int num = Mathf.Min(maxCount, dictionary.Count);
		if (num > 0)
		{
			int num2 = 1 + UnityEngine.Random.Range(0, num);
			if (num2 > 0)
			{
				list.AddRange(Tools.RandomMuti(dictionary, num2));
			}
		}
		foreach (long item2 in list)
		{
			ItemPrototype itemPrototype2 = ItemPrototype.GetItemPrototype(item2);
			if (itemPrototype2 == null)
			{
				continue;
			}
			int num3 = 0;
			if (!IsSpecialType(itemPrototype2))
			{
				maxCount--;
				normalZhongLeiCount++;
				num3 = new System.Random().Next(1, 6);
				num3 = Mathf.Min(num3, itemPrototype2.overlapMax);
				if (isFromSepcial)
				{
					num3 = 1;
				}
				CreateAndAddByItemId(item2, num3);
				if (itemPrototype2.randomCreateMaxCount != 0)
				{
					if (m_itemRandomCreateCount.ContainsKey(item2))
					{
						m_itemRandomCreateCount[item2]++;
					}
					else
					{
						m_itemRandomCreateCount.Add(item2, 1);
					}
				}
			}
			else
			{
				if (specialZhongLeiCount >= 4)
				{
					continue;
				}
				maxCount--;
				specialZhongLeiCount++;
				num3 = 1;
				num3 = Mathf.Min(num3, itemPrototype2.overlapMax);
				CreateAndAddByItemId(item2, num3);
				if (itemPrototype2.randomCreateMaxCount != 0)
				{
					if (m_itemRandomCreateCount.ContainsKey(item2))
					{
						m_itemRandomCreateCount[item2]++;
					}
					else
					{
						m_itemRandomCreateCount.Add(item2, 1);
					}
				}
			}
		}
	}

	private bool IsSpecialType(ItemPrototype itemPrototype)
	{
		if (itemPrototype == null)
		{
			return false;
		}
		if (itemPrototype.type == 4)
		{
			ItemPrototype._SUB_CLASS subType = (ItemPrototype._SUB_CLASS)itemPrototype.subType;
			if ((uint)(subType - 7) <= 1u || (uint)(subType - 15) <= 1u || (uint)(subType - 19) <= 3u)
			{
				return true;
			}
			return false;
		}
		return false;
	}

	public ItemSlot GetEquipSlotByPart(ItemEquip.EQUIP_PART part)
	{
		ItemSlot result = ItemSlot.SubSlotInvalid;
		switch (part)
		{
		case ItemEquip.EQUIP_PART.EP_WEAPON:
			result = ItemSlot.SlotBegin;
			break;
		case ItemEquip.EQUIP_PART.EP_ARMOR:
			if (m_ItemLocker[4] != null)
			{
				result = ItemSlot.SlotEquipmentRing;
			}
			break;
		case ItemEquip.EQUIP_PART.EP_JEWELRY:
			if (m_ItemLocker[3] != null)
			{
				result = ItemSlot.SlotEquipmentShoe;
			}
			break;
		case ItemEquip.EQUIP_PART.EP_SPECIAL:
			result = ItemSlot.SlotEquipmentSpecial;
			break;
		}
		return result;
	}

	public static ItemSlot GetEquipSlotByPart(int part, int subpart)
	{
		ItemSlot result = ItemSlot.SubSlotInvalid;
		switch ((ItemEquip.EQUIP_PART)part)
		{
		case ItemEquip.EQUIP_PART.EP_WEAPON:
			result = ItemSlot.SlotBegin;
			break;
		case ItemEquip.EQUIP_PART.EP_ARMOR:
			switch ((ItemEquip.EQUIP_SUBTYPE)subpart)
			{
			case ItemEquip.EQUIP_SUBTYPE.ES_ARMOR_START:
				result = ItemSlot.SlotEquipmentArmor;
				break;
			case ItemEquip.EQUIP_SUBTYPE.ES_ARMOR_Belt:
				result = ItemSlot.SlotEquipmentBelt;
				break;
			case ItemEquip.EQUIP_SUBTYPE.ES_ARMOR_Shoe:
				result = ItemSlot.SlotEquipmentShoe;
				break;
			}
			break;
		case ItemEquip.EQUIP_PART.EP_JEWELRY:
			switch ((ItemEquip.EQUIP_SUBTYPE)subpart)
			{
			case ItemEquip.EQUIP_SUBTYPE.ES_SHOU_SHI_START:
				result = ItemSlot.SlotEquipmentRing;
				break;
			case ItemEquip.EQUIP_SUBTYPE.ES_SHOU_SHI_Necklace:
				result = ItemSlot.SlotEquipmentNecklace;
				break;
			case ItemEquip.EQUIP_SUBTYPE.ES_SHOU_SHI_Pendant:
				result = ItemSlot.SlotEquipmentPendant;
				break;
			case ItemEquip.EQUIP_SUBTYPE.ES_SHOU_SHI_Treasure:
				result = ItemSlot.SlotEquipmentTreasure;
				break;
			}
			break;
		case ItemEquip.EQUIP_PART.EP_MA:
			if (subpart == 80)
			{
				result = ItemSlot.SlotEquipmentMa;
			}
			break;
		case ItemEquip.EQUIP_PART.EP_CHENGHAO:
			if (subpart == 90)
			{
				result = ItemSlot.SlotEquipmentChengHao;
			}
			break;
		case ItemEquip.EQUIP_PART.EP_SHIZHUANG:
			if (subpart == 100)
			{
				result = ItemSlot.SlotEquipmentShiZhuang;
			}
			break;
		}
		return result;
	}

	public void InitCurSavedEquipItem()
	{
		for (int i = 0; i < 12; i++)
		{
			GetItem(i)?.GetEquip();
		}
	}

	private int FindFreeSlot()
	{
		for (int i = SubSlotBagBegin; i < BagSlotMaxSize; i++)
		{
			if (i >= m_ItemLocker.Count)
			{
				int num = i + 1 - m_ItemLocker.Count;
				for (int j = 0; j < num; j++)
				{
					m_ItemLocker.Add(null);
				}
				return i;
			}
			if (m_ItemLocker[i] == null)
			{
				return i;
			}
		}
		return -1;
	}

	public Item GetFirstItem(long itemid, bool IncEqu = true)
	{
		Item item = null;
		if (IncEqu)
		{
			for (int i = 0; i < 12; i++)
			{
				Item item2 = m_ItemLocker[i];
				if (item2 != null && item2.GetItemPro() != null && item2.GetItemPro().itemId == itemid)
				{
					item = item2;
					break;
				}
			}
		}
		if (item == null)
		{
			for (int i = SubSlotBagBegin; i < SubSlotBagEnd; i++)
			{
				Item item3 = m_ItemLocker[i];
				if (item3 != null && item3.GetItemPro() != null && item3.GetItemPro().itemId == itemid)
				{
					item = item3;
					break;
				}
			}
		}
		return item;
	}

	public int GetItemCount(long itemid, bool IncEqu = true)
	{
		int num = 0;
		if (IncEqu)
		{
			for (int i = 0; i < 12; i++)
			{
				if (i < m_ItemLocker.Count)
				{
					Item item = m_ItemLocker[i];
					if (item != null && item.GetItemPro() != null && item.GetItemPro().itemId == itemid)
					{
						num += ((item.GetOverlap() <= 0) ? 1 : item.GetOverlap());
					}
				}
			}
		}
		for (int j = SubSlotBagBegin; j < SubSlotBagEnd; j++)
		{
			Item item2 = m_ItemLocker[j];
			if (item2 != null && item2.GetItemPro() != null && item2.GetItemPro().itemId == itemid)
			{
				num += ((item2.GetOverlap() <= 0) ? 1 : item2.GetOverlap());
			}
		}
		return num;
	}

	public bool IsHaveItemByUniqueId(ulong uniqueId)
	{
		for (int i = SubSlotBagBegin; i < SubSlotBagEnd; i++)
		{
			Item item = m_ItemLocker[i];
			if (item != null && item.m_UniqueId != 0 && item.m_UniqueId == uniqueId)
			{
				return true;
			}
		}
		return false;
	}

	public List<UIItemData> GetItemByType(int type, int subtype, bool getEquiped = false)
	{
		List<UIItemData> list = new List<UIItemData>();
		for (int i = ((!getEquiped) ? SubSlotBagBegin : 0); i < SubSlotBagEnd; i++)
		{
			Item item = m_ItemLocker[i];
			if (item != null && item.GetItemPro() != null && item.GetItemPro().type == type && item.GetItemPro().subType == subtype)
			{
				list.Add(item);
			}
		}
		return Tools.SortItemList(list, _mbItem: true);
	}

	public void ItemIteratorFunc(int type, int subtype, bool getEquiped, Action<Item> handler)
	{
		for (int i = ((!getEquiped) ? SubSlotBagBegin : 0); i < SubSlotBagEnd; i++)
		{
			Item item = m_ItemLocker[i];
			if (item != null && item.GetItemPro() != null && item.GetItemPro().type == type && item.GetItemPro().subType == subtype)
			{
				handler(item);
			}
		}
	}

	public List<UIItemData> GetEquipItemsByType(int equipType, int equipSubtype, bool getEquiped = true)
	{
		List<UIItemData> list = new List<UIItemData>();
		for (int i = ((!getEquiped) ? SubSlotBagBegin : 0); i < SubSlotBagEnd; i++)
		{
			Item item = m_ItemLocker[i];
			if (item != null && item.GetEquip() != null && item.GetEquip().partTypeId == equipType)
			{
				if (equipSubtype > -1 && item.GetEquip().subTypeId == equipSubtype)
				{
					list.Add(item);
				}
				else if (equipSubtype == -1)
				{
					list.Add(item);
				}
			}
		}
		return Tools.SortItemList(list, _mbItem: true);
	}

	public int HasItemByType(int quality, int type, int subtype, int skilltype = -1)
	{
		for (int i = 0; i < SubSlotBagEnd; i++)
		{
			Item item = m_ItemLocker[i];
			if (item != null && item.GetItemPro().quality == quality && item.GetItemPro().type == type && item.GetItemPro().subType == subtype && skilltype == -1)
			{
				return 1;
			}
		}
		return 0;
	}

	public int GetBagCapacity()
	{
		return 99999;
	}

	public uint GetFreeBagSlotCount()
	{
		uint num = 0u;
		for (int i = SubSlotBagBegin; i < BagSlotMaxSize; i++)
		{
			if (i < m_ItemLocker.Count && m_ItemLocker[i] == null)
			{
				num++;
			}
			else if (i >= m_ItemLocker.Count)
			{
				num += (uint)(BagSlotMaxSize - i);
				break;
			}
		}
		return num;
	}

	public bool HasTypeItem(int type, int subType, bool IncEqu = true)
	{
		if (IncEqu)
		{
			for (int i = 0; i < 12; i++)
			{
				Item item = m_ItemLocker[i];
				if (item != null && item.GetItemPro().type == type && item.GetItemPro().subType == subType)
				{
					return true;
				}
			}
		}
		for (int i = SubSlotBagBegin; i < SubSlotBagEnd; i++)
		{
			Item item2 = m_ItemLocker[i];
			if (item2 != null && item2.GetItemPro().type == type && item2.GetItemPro().subType == subType)
			{
				return true;
			}
		}
		return false;
	}

	public Item GetFirstTypeItem(int type, int subType)
	{
		Item result = null;
		for (int i = SubSlotBagBegin; i < SubSlotBagEnd; i++)
		{
			Item item = m_ItemLocker[i];
			if (item != null && item.GetItemPro().type == type && item.GetItemPro().subType == subType)
			{
				result = item;
				break;
			}
		}
		return result;
	}

	public Item GetFirstWeaponItem(ItemEquip.EQUIP_SUBTYPE _equipSubType, bool IncEqu = true)
	{
		Item item = null;
		if (IncEqu)
		{
			item = m_ItemLocker[0];
			if (item != null && item.GetEquip() != null && item.GetEquip().subTypeId == (uint)_equipSubType)
			{
				return item;
			}
		}
		int num = 0;
		for (num = SubSlotBagBegin; num < SubSlotBagEnd; num++)
		{
			item = m_ItemLocker[num];
			if (item != null && item.GetEquip() != null && item.GetItemPro().type == 1 && item.GetItemPro().subType == 1 && item.GetEquip().subTypeId == (uint)_equipSubType)
			{
				return item;
			}
		}
		return item;
	}

	private void OnItemMerge(Item pItem, Item lastItem)
	{
		if (lastItem.Amount_NOS < lastItem.GetItemPro().overlapMax)
		{
			int num = lastItem.GetItemPro().overlapMax - lastItem.Amount_NOS;
			if (pItem.Amount_NOS - num > 0)
			{
				pItem.SetOverlap(pItem.Amount_NOS - num);
				lastItem.SetOverlap(lastItem.GetItemPro().overlapMax);
				return;
			}
			lastItem.SetOverlap(lastItem.Amount_NOS + pItem.Amount_NOS);
			int slot = pItem.GetSlot();
			pItem.SetOverlap(0);
			m_ItemLocker[slot] = null;
		}
	}

	public bool HasItem()
	{
		for (int i = 0; i < m_ItemLocker.Count; i++)
		{
			if (m_ItemLocker[i] != null)
			{
				return true;
			}
		}
		return false;
	}

	public List<UIItemData> GetAllItems(bool IncEqu, bool IncCantEquip = false)
	{
		List<UIItemData> list = new List<UIItemData>();
		Item item = null;
		for (int i = SubSlotBagBegin; i < SubSlotBagEnd; i++)
		{
			Item item2 = GetItem(i);
			if (item2 != null && item2.GetItemPro() != null && item2.GetItemPro().type != 5 && (item2.GetItemPro().type != 8 || IncCantEquip))
			{
				list.Add(item2);
			}
		}
		List<UIItemData> list2 = Tools.SortItems2022_6(list);
		if (IncEqu)
		{
			for (int num = 11; num >= 0; num--)
			{
				Item item3 = GetItem(num);
				if (item3 != null)
				{
					list2.Insert(0, item3);
				}
			}
		}
		for (int num2 = list2.Count - 1; num2 >= 0; num2--)
		{
			Item item4 = list2[num2] as Item;
			if (item != null && item4.m_pProtoId == item.m_pProtoId)
			{
				OnItemMerge(item4, item);
				if (item4.Amount_NOS <= 0)
				{
					list2.RemoveAt(num2);
					continue;
				}
			}
			if (item4.Amount_NOS > 0)
			{
				item = item4;
			}
		}
		return list2;
	}

	public List<Item> GetAllItemsAsItem(bool IncEqu, WordEntryType.PARTTYPE thePartType = WordEntryType.PARTTYPE.PT_NONE)
	{
		List<UIItemData> allItems = GetAllItems(IncEqu);
		List<Item> list = new List<Item>();
		for (int i = 0; i < allItems.Count; i++)
		{
			Item item = allItems[i] as Item;
			if (item.GetItemPro() == null || thePartType == WordEntryType.PARTTYPE.PT_NONE || thePartType == (WordEntryType.PARTTYPE)item.GetItemPro().partType)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public Item GetRandomOneItem(bool IncEqu)
	{
		Item result = null;
		List<UIItemData> allItems = GetAllItems(IncEqu);
		List<Item> list = new List<Item>();
		for (int i = 0; i < allItems.Count; i++)
		{
			if (allItems[i] is Item item)
			{
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, list.Count);
			result = list[index];
		}
		return result;
	}

	public Item GetItem(int iSlot)
	{
		if (iSlot == -1 || iSlot >= m_ItemLocker.Count)
		{
			return null;
		}
		return m_ItemLocker[iSlot];
	}

	public Item GetTransformItem(Item pItem)
	{
		if (pItem != null)
		{
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(pItem.transformItemId);
			if (itemPrototype == null)
			{
				return null;
			}
			Item item = new Item();
			item.Create(itemPrototype);
			return item;
		}
		foreach (Item equipItem in GetEquipItemList())
		{
			if (equipItem.transformItemId != 0L)
			{
				ItemPrototype itemPrototype2 = ItemPrototype.GetItemPrototype(equipItem.transformItemId);
				if (itemPrototype2 == null)
				{
					return null;
				}
				Item item2 = new Item();
				item2.Create(itemPrototype2);
				return item2;
			}
		}
		return null;
	}

	public bool CheckCanCreateAndAddByItemId(long itemid, int amount)
	{
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(itemid);
		if (itemPrototype == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("ItemPrototype表中没有物品id:{0}", itemid);
			}
			return false;
		}
		int itemCount = GetItemCount(itemid, IncEqu: false);
		int num = 0;
		if ((long)itemPrototype.type != 1 && itemPrototype.overlapMax > 1 && itemCount > 0 && itemCount % itemPrototype.overlapMax > 0)
		{
			num = itemPrototype.overlapMax - itemCount % itemPrototype.overlapMax;
		}
		int num2 = 0;
		if (amount > num)
		{
			num2 = (amount - num) / itemPrototype.overlapMax;
			if ((amount - num) % itemPrototype.overlapMax > 0)
			{
				num2++;
			}
		}
		if (GetFreeBagSlotCount() < num2)
		{
			return false;
		}
		return true;
	}

	public Item CreateAndAddByItemId(long itemid, int amount, bool mbPopMsgBox = true, int weili = 0, int quality = -1)
	{
		Item item = null;
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(itemid);
		if (itemPrototype == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("ItemPrototype表中没有物品id:" + itemid);
			}
			return null;
		}
		int num = amount;
		int itemCount = GetItemCount(itemid, IncEqu: false);
		int num2 = 0;
		if ((long)itemPrototype.type != 1 && itemPrototype.overlapMax > 1)
		{
			int num3 = 0;
			for (int i = SubSlotBagBegin; i < SubSlotBagEnd; i++)
			{
				if (m_ItemLocker[i] != null && m_ItemLocker[i].m_pProtoId == itemid && m_ItemLocker[i].GetOverlap() < itemPrototype.overlapMax)
				{
					Item item2 = m_ItemLocker[i];
					item2.isNewAdd = true;
					int num4 = itemPrototype.overlapMax - item2.GetOverlap();
					if (num4 >= amount)
					{
						item2.SetOverlap(item2.GetOverlap() + amount);
						amount = 0;
						num3 += num4;
						break;
					}
					item2.SetOverlap(itemPrototype.overlapMax);
					amount -= num4;
					num3 += num4;
				}
			}
			itemCount += num3;
			if (itemCount > 0 && itemCount % itemPrototype.overlapMax > 0)
			{
				num2 = itemPrototype.overlapMax - itemCount % itemPrototype.overlapMax;
			}
		}
		int num5 = 0;
		if (amount > num2)
		{
			num5 = (amount - num2) / Mathf.Max(1, itemPrototype.overlapMax);
			if (itemPrototype.overlapMax == 0)
			{
				itemPrototype.overlapMax = ItemPrototype.MaxOverlapCnt;
			}
			if ((amount - num2) % itemPrototype.overlapMax > 0)
			{
				num5++;
			}
		}
		if (GetFreeBagSlotCount() < num5)
		{
			return null;
		}
		if (num2 > 0)
		{
			for (int j = SubSlotBagBegin; j < SubSlotBagEnd; j++)
			{
				Item item3 = GetItem(j);
				if (item3 != null && item3.GetItemPro().itemId == itemid && item3.GetOverlap() < itemPrototype.overlapMax)
				{
					item = item3;
					if (amount < itemPrototype.overlapMax - item3.GetOverlap())
					{
						item3.SetOverlap(item3.GetOverlap() + amount);
						amount = 0;
					}
					else
					{
						amount -= itemPrototype.overlapMax - item3.GetOverlap();
						item3.SetOverlap(itemPrototype.overlapMax);
					}
					if (amount <= 0)
					{
						break;
					}
				}
			}
		}
		if (amount > 0)
		{
			for (int k = 0; k < num5; k++)
			{
				Item item4 = new Item();
				item4.Create(itemPrototype, weili, quality);
				int num6;
				if (amount > itemPrototype.overlapMax)
				{
					item4.SetOverlap(itemPrototype.overlapMax);
					amount -= itemPrototype.overlapMax;
					num6 = itemPrototype.overlapMax;
				}
				else
				{
					num6 = amount;
					item4.SetOverlap(amount);
					amount = 0;
				}
				int num7 = FindFreeSlot();
				if (num7 != -1)
				{
					m_ItemLocker[num7] = item4;
					item4.SetSlot(num7);
				}
				item = item4;
				item.isNewAdd = true;
				if (m_NpcEntity.guid == 1)
				{
					MPEventArgs e = new MPEventArgs(MPETypes.BAG_ADD_ITEM_NEW);
					e.Params.Add(item);
					e.Params.Add(m_NpcEntity);
					e.Params.Add(num6);
					MPEventManager.Instance.AddNewEvent(e);
				}
				if (amount <= 0)
				{
					break;
				}
			}
		}
		else
		{
			item = new Item();
			item.Create(itemPrototype, weili, quality);
		}
		if (item != null && m_NpcEntity != null)
		{
			item.isNewAdd = true;
			if (WorldManager.Instance.IsPlayer(m_NpcEntity.guid) && item.Proto_NOS() != null)
			{
				if (item.Proto_NOS().notShowTip == 0 && mbPopMsgBox)
				{
					string text = "";
					if (item.m_Quality > 0 && (ItemEquip.mTemplateList.ContainsKey(item.m_pProtoId) || (item.Proto_NOS().type == 3 && (item.Proto_NOS().subType == 12 || item.Proto_NOS().subType == 13))) && item.Proto_NOS().wordentrygroup > 0)
					{
						text = LocalString.weibo;
					}
					string qualityDesNew = Tools.GetQualityDesNew(item.m_Quality, $"{text + item.Name_NOS} x {num}");
					HintUILayer.Instance.PopGetItemMsg(qualityDesNew, LocalString.get2, item.GetItemPro());
				}
				if (MonoSingleton<ShotcutExecuter>.Instance != null)
				{
					MonoSingleton<ShotcutExecuter>.Instance.RefresSlotUI();
				}
				WorldManager.Instance.m_PlayerEntity.m_GetItemIdTemp.Push(itemid);
				WorldManager.Instance.m_PlayerEntity.m_MailManager?.OnTrigger(AnswerViewNew.ExtraConditonType.ECT_Item);
				Singleton<EntrustGlobalManager>.Instance?.OnItemGet(item);
			}
			MPEventArgs e2 = new MPEventArgs(MPETypes.BAG_ADD_ITEM);
			e2.Params.Add(item);
			e2.Params.Add(m_NpcEntity);
			MPEventManager.Instance.AddNewEvent(e2);
			if (Time.unscaledTime - m_LastAddRefreshBagEventTime >= 0.2f)
			{
				MPEventManager.Instance.AddNewEvent(MPETypes.RefreshBag);
				m_LastAddRefreshBagEventTime = Time.unscaledTime;
			}
		}
		if (m_NpcEntity != null)
		{
			if (m_NpcEntity is PlayerEntity { m_Quest: not null } playerEntity)
			{
				playerEntity.m_Quest.DispatchJieMiByTrigger(conditiontype.hasitem, itemid, NewConditionType.Item);
				playerEntity.m_Quest.DispatchQiyuByTrigger(conditiontype.hasitem, itemid);
			}
			Singleton<XiaYunLuManager>.Instance?.ChangeShengBingOwner(itemid, m_NpcEntity.guid);
		}
		if (m_NpcEntity != null && m_NpcEntity.guid == WorldManager.Instance.m_PlayerEntity.guid)
		{
			TriggerTipManager.CheckTriggerID(TipItemTriggerType.AddItem, itemid);
			if (!WorldManager.Instance.m_PlayerEntity.m_CreateItemDic.ContainsKey(itemid))
			{
				WorldManager.Instance.m_PlayerEntity.m_CreateItemDic.Add(itemid, num);
			}
			else
			{
				WorldManager.Instance.m_PlayerEntity.m_CreateItemDic[itemid] += num;
			}
		}
		return item;
	}

	public int RemoveItem(Item pItem, int amount, bool mbPopMsgBox = true)
	{
		int result = 0;
		int num = 0;
		if (pItem == null)
		{
			return result;
		}
		if (GetItemCount(pItem.m_pProtoId) < amount)
		{
			return 0;
		}
		int overlap = pItem.GetOverlap();
		if (overlap > amount)
		{
			num = amount;
			result = overlap - amount;
			pItem.SetOverlap(result);
		}
		else if (overlap <= amount)
		{
			int slot = pItem.GetSlot();
			num = overlap;
			result = amount - overlap;
			pItem.SetOverlap(result);
			m_ItemLocker[slot] = null;
			if (result > 0)
			{
				for (int i = SubSlotBagBegin; i < SubSlotBagEnd; i++)
				{
					if (m_ItemLocker[i] != null && m_ItemLocker[i].m_pProtoId == pItem.m_pProtoId)
					{
						Item item = m_ItemLocker[i];
						if (item.GetOverlap() > result)
						{
							int overlap2 = item.GetOverlap() - result;
							item.SetOverlap(overlap2);
							num += result;
							break;
						}
						num += item.GetOverlap();
						result -= item.GetOverlap();
						m_ItemLocker[i] = null;
						if (result == 0)
						{
							break;
						}
					}
				}
			}
		}
		if (pItem != null && m_NpcEntity != null && WorldManager.Instance.IsPlayer(m_NpcEntity.guid) && mbPopMsgBox)
		{
			MPEventArgs e = new MPEventArgs(MPETypes.On_REMOVE_ITEM);
			e.Params.Add(pItem);
			MPEventManager.Instance.AddNewEventImmediately(e);
			if (Time.unscaledTime - m_LastAddRefreshBagEventTime >= 0.2f)
			{
				MPEventManager.Instance.AddNewEvent(MPETypes.RefreshBag);
				m_LastAddRefreshBagEventTime = Time.unscaledTime;
			}
			if (pItem.Proto_NOS() != null && pItem.Proto_NOS().notShowTip == 0)
			{
				HintUILayer.Instance.PopGetItemMsg(Tools.GetQualityDes(pItem.m_Quality, $"{Stringlang.GetStr(pItem.GetItemPro().nameId)} x {num}"), LocalString.kouchu2, pItem.Proto_NOS());
			}
		}
		if (m_NpcEntity != null)
		{
			if (PlayerController.Instance != null && pItem.Amount_NOS <= 0 && m_NpcEntity.guid == PlayerController.Instance.guid)
			{
				MonoSingleton<ShotcutExecuter>.Instance.CheckAndUnEquiped(pItem.m_pProtoId);
			}
			if (BuYeJingManager.m_JingYuZhuId == pItem.m_pProtoId)
			{
				Singleton<BuYeJingManager>.Instance.CheckBuYeJi(m_NpcEntity);
			}
		}
		return num;
	}

	public bool RemoveItem(long itemId, int amount, bool mbPopMsgBox = true)
	{
		if (GetItemCount(itemId) < amount)
		{
			return false;
		}
		int num = 0;
		for (int i = SubSlotBagBegin; i < SubSlotBagEnd; i++)
		{
			if (m_ItemLocker[i] != null && m_ItemLocker[i].GetItemPro() != null && m_ItemLocker[i].GetItemPro().itemId == itemId)
			{
				num += RemoveItem(m_ItemLocker[i], amount, mbPopMsgBox);
				if (num == amount)
				{
					break;
				}
			}
		}
		return num == amount;
	}

	private Item _TakeOut(int iSlot)
	{
		if (iSlot >= m_ItemLocker.Count)
		{
			return null;
		}
		Item item = m_ItemLocker[iSlot];
		m_ItemLocker[iSlot] = null;
		item?.SetSlot(-1);
		if (item != null && iSlot >= 0 && iSlot < 12)
		{
			item.GetEquip();
		}
		return item;
	}

	private bool _AddItem(Item item, int iSlot)
	{
		if (iSlot >= m_ItemLocker.Count)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("_AddItem iSlot >= this.m_ItemLocker.Count");
			}
			return false;
		}
		if (m_ItemLocker[iSlot] != null)
		{
			DebugManager.ExDebugLogError("m_ItemLocker[iSlot] != null");
			return false;
		}
		m_ItemLocker[iSlot] = item;
		item.SetSlot(iSlot);
		return true;
	}

	private bool _SwapSlotItem(int srcSlot, int dstSlot)
	{
		Item item = _TakeOut(srcSlot);
		if (item == null)
		{
			return false;
		}
		Item item2 = _TakeOut(dstSlot);
		bool flag = _AddItem(item, dstSlot);
		if (!flag)
		{
			return false;
		}
		if (item2 != null)
		{
			flag = _AddItem(item2, srcSlot);
		}
		return flag;
	}

	private bool SwapItem(int srcSlot, int dstSlot)
	{
		return _SwapSlotItem(srcSlot, dstSlot);
	}

	public bool CheckCombineCondition(int id)
	{
		return true;
	}

	public ErrorCode Combine(int id, int weili = 0)
	{
		return ErrorCode.EC_SUC;
	}

	public List<Item> GetBaoWuItemList(ItemEquip.EQUIP_SUBTYPE equipSubType)
	{
		Item item = GetItem(0);
		List<Item> list = new List<Item>();
		for (int i = 0; i < SubSlotBagEnd; i++)
		{
			Item item2 = m_ItemLocker[i];
			if (item2 == null || item2.GetItemPro() == null || (long)item2.GetItemPro().type != 1 || (long)item2.GetItemPro().subType != 8)
			{
				continue;
			}
			int useConditionWeaponType = item2.Proto_NOS().GetUseConditionWeaponType();
			if (item == null)
			{
				if (3 == useConditionWeaponType)
				{
					list.Add(item2);
				}
			}
			else if (item.GetEquip().subTypeId == useConditionWeaponType)
			{
				list.Add(item2);
			}
		}
		return list;
	}

	public List<Item> GetWeaponItemList()
	{
		List<Item> list = new List<Item>();
		for (int i = 0; i < SubSlotBagEnd; i++)
		{
			Item item = m_ItemLocker[i];
			if (item != null && item.GetItemPro() != null && (long)item.GetItemPro().type == 1 && (long)item.GetItemPro().subType == 1)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public List<Item> GetEquipItemList()
	{
		List<Item> list = new List<Item>();
		for (int i = 0; i < SubSlotBagEnd; i++)
		{
			if (i < m_ItemLocker.Count)
			{
				Item item = m_ItemLocker[i];
				if (item != null && item.GetItemPro() != null && (long)item.GetItemPro().type == 1)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public void EquipItemIteratorFunc(Action<Item> handler)
	{
		for (int i = 0; i < SubSlotBagEnd; i++)
		{
			if (i < m_ItemLocker.Count)
			{
				Item item = m_ItemLocker[i];
				if (item != null && item.GetItemPro() != null && (long)item.GetItemPro().type == 1)
				{
					handler(item);
				}
			}
		}
	}

	public List<Item> GetEquipedItemList()
	{
		List<Item> list = new List<Item>();
		for (int i = 0; i < 12; i++)
		{
			Item item = m_ItemLocker[i];
			if (item != null && item.GetItemPro() != null && (long)item.GetItemPro().type == 1)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public Item GetEquipedItemBySlotType(ItemSlot slotType)
	{
		return m_ItemLocker[(int)slotType];
	}

	public bool IsItemEquiped(long itemId, ItemSlot slotType)
	{
		Item equipedItemBySlotType = GetEquipedItemBySlotType(slotType);
		if (equipedItemBySlotType == null)
		{
			return false;
		}
		return equipedItemBySlotType.GetItemPro().itemId == itemId;
	}

	public Item GetEquipItemWithEquipedId(Item item)
	{
		ItemEquip equip = item.GetEquip();
		List<Item> list = new List<Item>();
		for (int i = 0; i < SubSlotBagEnd; i++)
		{
			Item item2 = m_ItemLocker[i];
			if (item2 != null && item2.GetEquip() != null && item2.GetEquip().partTypeId == equip.partTypeId)
			{
				if ((int)equip.subTypeId > -1 && item2.GetEquip().subTypeId == equip.subTypeId)
				{
					list.Add(item2);
				}
				else if (equip.subTypeId == uint.MaxValue)
				{
					list.Add(item2);
				}
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		for (int j = 0; j < list.Count; j++)
		{
			if (list[j].GetItemPro().itemId == item.GetItemPro().itemId && list[j].equipedNpcId == item.equipedNpcId)
			{
				return list[j];
			}
		}
		return null;
	}

	public bool CheckJinglianCondition(int iSlot, int id)
	{
		return true;
	}

	public ErrorCode JingLian(int iSlot, int id)
	{
		return ErrorCode.EC_SUC;
	}

	public void RemoveItemByPartId(ItemEquip.EQUIP_PART part)
	{
		ItemSlot equipSlotByPart = GetEquipSlotByPart(part);
		RemoveItemByItemSlot(equipSlotByPart);
	}

	public void RemoveItemByItemSlot(ItemSlot itemSlot)
	{
		Item item = GetItem((int)itemSlot);
		if (item != null)
		{
			RemoveItem(item, 1);
		}
	}

	public void RefreshEquip()
	{
		foreach (Item allItem in WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetAllItems(IncEqu: true))
		{
			if (allItem.GetSlot() < 4 && allItem.GetSlot() > -1)
			{
				int slot = allItem.GetSlot();
				EquipItem(allItem, bOn: false, -1, mbRemove: true, 0L);
				EquipItem(allItem, bOn: true, slot, mbRemove: true, 0L);
			}
		}
	}

	public uint GetWeaponId(ref ItemEquip itemEquip)
	{
		for (int i = 0; i < 12 && i < m_ItemLocker.Count(); i++)
		{
			Item item = m_ItemLocker[i];
			if (item != null && item.GetEquip().partTypeId == 1)
			{
				itemEquip = item.GetEquip();
				return item.GetItemPro().GetAppearanceByShenFenXianId(WorldManager.Instance.m_CharacterLine);
			}
		}
		return 0u;
	}

	public Item GetEquipedWeapon()
	{
		for (int i = 0; i < 12; i++)
		{
			Item item = m_ItemLocker[i];
			if (item != null && item.GetEquip().partTypeId == 1)
			{
				return item;
			}
		}
		return null;
	}

	public bool EquipItem(Item pItem, bool bOn, int iDstSlot = -1, bool mbRemove = false, long itemSrcGuid = 0L)
	{
		int num = 0;
		int num2 = 0;
		bool flag = false;
		if (bOn && itemSrcGuid != 0L && itemSrcGuid != m_NpcEntity.guid)
		{
			flag = true;
		}
		if (flag)
		{
			Item item = GetItem(iDstSlot);
			EquipItem(item, bOn: false, -1, mbRemove: false, 0L);
			RemoveItem(item, 1);
			if (WorldManager.Instance.GetEntity(itemSrcGuid) is NpcEntity { m_itemStorage: not null } npcEntity)
			{
				npcEntity.m_itemStorage.RemoveItem(pItem, 1);
				int num3 = npcEntity.m_itemStorage.FindFreeSlot();
				if (num3 != -1)
				{
					npcEntity.m_itemStorage.m_ItemLocker[num3] = item;
					item.SetSlot(num3);
				}
			}
			int num4 = FindFreeSlot();
			if (num4 != -1)
			{
				m_ItemLocker[num4] = pItem;
				pItem.SetSlot(num4);
			}
		}
		bool result = true;
		ItemPrototype itemPro = pItem.GetItemPro();
		ItemEquip equip = pItem.GetEquip();
		int slot = pItem.GetSlot();
		if (slot == iDstSlot)
		{
			return false;
		}
		if (bOn)
		{
			SwapItem(slot, iDstSlot);
			if (pItem.GetEquip().partTypeId == 1 && m_NpcEntity != null && m_NpcEntity.m_UnitController != null && m_NpcEntity.m_UnitController.m_FashionComponent != null)
			{
				if (m_NpcEntity == WorldManager.Instance.m_PlayerEntity)
				{
					Item transformItem = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetTransformItem(pItem);
					if (transformItem != null)
					{
						pItem = transformItem;
					}
				}
				if (pItem.GetItemPro().GetAppearanceByShenFenXianId(WorldManager.Instance.m_CharacterLine) != 0)
				{
					bool flag2 = m_NpcEntity.IsRandomNpc();
					if (equip.subTypeId == 3 && flag2)
					{
						m_NpcEntity.m_UnitController.m_MeshComponent.LoadWeapon(0u);
					}
					else
					{
						m_NpcEntity.m_UnitController.m_MeshComponent.LoadWeapon(pItem.GetItemPro().GetAppearanceByShenFenXianId(WorldManager.Instance.m_CharacterLine), pItem.GetEquip().dummyPoint);
					}
				}
				else
				{
					m_NpcEntity.m_UnitController.m_MeshComponent.LoadWeapon(0u);
				}
			}
		}
		else
		{
			if (iDstSlot != -1)
			{
				if (GetItem(iDstSlot) != null)
				{
					return false;
				}
			}
			else
			{
				iDstSlot = FindFreeSlot();
			}
			if (iDstSlot == -1)
			{
				Tools.ShowItemUsedPop(LocalString.bagfull);
				return false;
			}
			GetItem(slot);
			if (SwapItem(slot, iDstSlot) && GetItem(slot) == null && pItem.GetEquip().partTypeId == 1 && m_NpcEntity.m_UnitController != null && m_NpcEntity.m_UnitController.m_FashionComponent != null)
			{
				m_NpcEntity.m_UnitController.m_MeshComponent.LoadWeapon(0u);
			}
			if (mbRemove)
			{
				RemoveItem(pItem, 1);
			}
		}
		CheckWeaponAndChangeTaoLu();
		if (m_NpcEntity.m_WordEntryManager != null)
		{
			m_NpcEntity.m_WordEntryManager.ReCalWordEntry();
		}
		if (m_NpcEntity.m_StuntManager != null)
		{
			m_NpcEntity.m_StuntManager.RefreshPrototypes();
		}
		if (m_NpcEntity.m_AttriManager != null)
		{
			m_NpcEntity.m_AttriManager.SetDirty(-2049, recoverHpMp: true);
		}
		if (m_NpcEntity.guid == PlayerController.Instance?.guid)
		{
			if (bOn)
			{
				num2 = m_NpcEntity.m_AttriManager.CalculateGrowthValue(pItem.GetSellPrice(), 62.876f, -231.504f);
				ItemPrototype oldItemprototype = null;
				Item item2 = GetItem(slot);
				if (item2 != null)
				{
					oldItemprototype = item2.GetItemPro();
					num = m_NpcEntity.m_AttriManager.CalculateGrowthValue(item2.GetSellPrice(), 62.876f, -231.504f);
				}
				CheckSetTitle(itemPro, oldItemprototype);
				ApplyShiZhuang(pItem);
				if (num2 - num != 0)
				{
					WorldManager.Instance.m_PlayerEntity.m_AttriManager.AddAttriField(AttriType.RongMao, num2 - num);
				}
			}
			else
			{
				num = m_NpcEntity.m_AttriManager.CalculateGrowthValue(pItem.GetSellPrice(), 62.876f, -231.504f);
				CheckRevertTitle(itemPro);
				ClearShiZhuang(pItem);
				if (num2 - num != 0)
				{
					WorldManager.Instance.m_PlayerEntity.m_AttriManager.AddAttriField(AttriType.RongMao, num2 - num);
				}
			}
			MPEventArgs args = new MPEventArgs(MPETypes.EquipItem);
			MPEventManager.Instance.AddNewEvent(args);
		}
		return result;
	}

	private void CheckRevertTitle(ItemPrototype prototype)
	{
		if (prototype.type == 1 && prototype.subType == 10)
		{
			int.TryParse(prototype.miscvalue2, out var result);
			m_NpcEntity.titleId = PlayerController.Instance.m_PlayerEntity.m_PlayerPrototype.titleId;
			m_NpcEntity.m_UnitController.RemoveSpellAuraBySpellEffectId(result, m_NpcEntity.m_UnitController, forceRemove: true);
		}
	}

	public void ApplyShiZhuang(Item pItem)
	{
		ItemPrototype itemPro = pItem.GetItemPro();
		if (itemPro.type == 1 && itemPro.subType == 11)
		{
			if (m_NpcEntity.isPlayerTemplate)
			{
				(m_NpcEntity as PlayerEntity).modelClothesId = int.Parse(itemPro.miscvalue1);
				return;
			}
			int.TryParse(itemPro.miscvalue2, out var result);
			m_NpcEntity.m_UnitController.CastEffect(result, null, 0L);
			PlayerController.Instance.ApplyShiZhuangFromItemEquip(pItem);
			PlayerController.Instance.m_PlayerEntity.modelClothesId = int.Parse(itemPro.miscvalue1);
		}
	}

	private void ClearShiZhuang(Item pItem)
	{
		ItemPrototype itemPro = pItem.GetItemPro();
		if (itemPro.type == 1 && itemPro.subType == 11)
		{
			int.TryParse(itemPro.miscvalue2, out var result);
			m_NpcEntity.m_UnitController.RemoveSpellAuraBySpellEffectId(result, m_NpcEntity.m_UnitController, forceRemove: true);
			PlayerController.Instance.ClearShiZhuangFromItemEquip();
			PlayerController.Instance.m_PlayerEntity.modelClothesId = WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.clothesId;
		}
	}

	public void CheckSetTitle(ItemPrototype prototype, ItemPrototype oldItemprototype = null)
	{
		if (oldItemprototype != null && oldItemprototype.type == 1 && oldItemprototype.subType == 10 && m_NpcEntity.m_UnitController != null)
		{
			int.TryParse(oldItemprototype.miscvalue2, out var result);
			m_NpcEntity.m_UnitController.RemoveSpellAuraBySpellEffectId(result, null, forceRemove: true);
		}
		if (prototype.type == 1 && prototype.subType == 10 && m_NpcEntity.m_UnitController != null)
		{
			int.TryParse(prototype.miscvalue1, out var result2);
			m_NpcEntity.titleId = result2;
			int.TryParse(prototype.miscvalue2, out var result3);
			m_NpcEntity.m_UnitController.CastEffect(result3, null, 0L);
		}
	}

	public void CheckWeaponAndChangeTaoLu()
	{
		if (!WorldManager.Instance.IsPlayer(m_NpcEntity.guid))
		{
			return;
		}
		Item item = m_ItemLocker[0];
		TAOLU_TYPE curTaoluType = m_NpcEntity.m_SpellManager.curTaoluType;
		if (item != null)
		{
			uint subTypeId = item.GetEquip().subTypeId;
			if (curTaoluType != TAOLU_TYPE.TAOLU_JIAN && subTypeId == 0)
			{
				m_NpcEntity.m_SpellManager.ChangeSpellTaoLu(TAOLU_TYPE.TAOLU_JIAN, autoUseBestWeapon: false, showPop: false, forceChange: true);
			}
			else if (curTaoluType != TAOLU_TYPE.TAOLU_DAO && subTypeId == 1)
			{
				m_NpcEntity.m_SpellManager.ChangeSpellTaoLu(TAOLU_TYPE.TAOLU_DAO, autoUseBestWeapon: false, showPop: false, forceChange: true);
			}
			else if (curTaoluType != TAOLU_TYPE.TAOLU_QIANG && subTypeId == 2)
			{
				m_NpcEntity.m_SpellManager.ChangeSpellTaoLu(TAOLU_TYPE.TAOLU_QIANG, autoUseBestWeapon: false, showPop: false, forceChange: true);
			}
			else if (curTaoluType != TAOLU_TYPE.TAOLU_QUAN && subTypeId == 3)
			{
				m_NpcEntity.m_SpellManager.ChangeSpellTaoLu(TAOLU_TYPE.TAOLU_QUAN, autoUseBestWeapon: false, showPop: false, forceChange: true);
			}
			else if (curTaoluType != TAOLU_TYPE.TAOLU_ANQI && subTypeId == 5)
			{
				m_NpcEntity.m_SpellManager.ChangeSpellTaoLu(TAOLU_TYPE.TAOLU_ANQI, autoUseBestWeapon: false, showPop: false, forceChange: true);
			}
		}
		else if (curTaoluType != TAOLU_TYPE.TAOLU_QUAN)
		{
			m_NpcEntity.m_SpellManager.ChangeSpellTaoLu(TAOLU_TYPE.TAOLU_QUAN, autoUseBestWeapon: false, showPop: false, forceChange: true);
		}
	}

	public bool DoMatchResultsTip(List<AnswerViewNew.MatchResult> matchResults, Item item)
	{
		for (int i = 0; i < matchResults.Count; i++)
		{
			AnswerViewNew.MatchResult matchResult = matchResults[i];
			if (matchResult.result)
			{
				continue;
			}
			switch (matchResult.extraConditonType)
			{
			case AnswerViewNew.ExtraConditonType.ECT_UsedItemCount:
				if (item.Proto_NOS().type == 4 && item.Proto_NOS().subType == 17)
				{
					Tools.ShowItemUsedPop(LocalString.zaoyiunsatisfied);
				}
				else
				{
					Tools.ShowItemUsedPop(LocalString.cantusethisitem);
				}
				break;
			case AnswerViewNew.ExtraConditonType.ECT_IsInBottleneck:
				Tools.ShowItemUsedPop(LocalString.booknouse);
				return true;
			case AnswerViewNew.ExtraConditonType.ECT_NPCATTRI:
			{
				AnswerCondition answerCondition = item.Proto_NOS().useCondition[0].answerValue[0];
				Tools.ShowItemUsedPop($"{LocalStringArray.m_AttrName[answerCondition.conditionValue2]}{LocalString.unsatisfied}{answerCondition.conditionValue3}");
				break;
			}
			case AnswerViewNew.ExtraConditonType.ECT_IsHaveStunt:
				Tools.ShowItemUsedPop(LocalString.zaoyiunsatisfied2);
				break;
			case AnswerViewNew.ExtraConditonType.ECT_IsUnLockStunt:
				Tools.ShowItemUsedPop(LocalString.zaoyiunsatisfied3);
				break;
			}
		}
		return false;
	}

	public bool UseItemAttri(Item item, NpcEntity useNpcEntity)
	{
		if (useNpcEntity == null)
		{
			useNpcEntity = m_NpcEntity;
		}
		List<AnswerViewNew.MatchResult> matchResults = new List<AnswerViewNew.MatchResult>();
		if (item.GetItemPro().miscvalue1.Length > 1 && !AnswerViewNew.IsMatchMultCondition(item.GetItemPro().miscvalue1, matchResults))
		{
			return DoMatchResultsTip(matchResults, item);
		}
		string text = item.GetItemPro().miscvalue2;
		string text2 = item.GetItemPro().miscvalue3.Trim();
		if (!string.IsNullOrEmpty(text2))
		{
			string[] array = text2.Split("+");
			foreach (string text3 in array)
			{
				if (int.Parse(text3.Split("|")[0]) != 0)
				{
					continue;
				}
				if (m_NpcEntity is PlayerEntity)
				{
					PlayerEntity playerEntity = m_NpcEntity as PlayerEntity;
					if (!playerEntity.m_PlayerUsedItemCount.ContainsKey(item.m_pProtoId) || (playerEntity.m_PlayerUsedItemCount.ContainsKey(item.m_pProtoId) && playerEntity.m_PlayerUsedItemCount[item.m_pProtoId] < 1))
					{
						text = text + "|" + text3.Substring(text3.IndexOf("|") + 1);
					}
				}
				else
				{
					Dictionary<long, int> npcUsedItemCount = useNpcEntity.GetNpcUsedItemCount();
					if (npcUsedItemCount == null || !npcUsedItemCount.ContainsKey(item.m_pProtoId) || (npcUsedItemCount.ContainsKey(item.m_pProtoId) && npcUsedItemCount[item.m_pProtoId] < 1))
					{
						text = text + "|" + text3.Substring(text3.IndexOf("|") + 1);
					}
				}
			}
		}
		List<bool> list = new List<bool>();
		string[] array2 = text.Split('|');
		for (int j = 0; j < array2.Length; j++)
		{
			string[] array3 = array2[j].Split('&');
			int result = -1;
			if (array3.Length < 2 || !int.TryParse(array3[0], out var result2) || !int.TryParse(array3[1], out var result3))
			{
				continue;
			}
			bool flag = true;
			bool flag2 = false;
			if (result2 == 2 && useNpcEntity.m_AttriManager.GetAttriResult(AttriType.FieldHp) >= useNpcEntity.m_AttriManager.GetAttriResult(AttriType.HpMax))
			{
				flag = false;
			}
			if (result2 == 2 && flag && useNpcEntity.guid == PlayerController.Instance.guid && PlayerController.Instance.m_PlayerEntity.hpUseCD > 0f)
			{
				flag = false;
				flag2 = true;
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.hpitemcd);
			}
			if (result2 == 3 && useNpcEntity.m_AttriManager.GetAttriResult(AttriType.FieldMp) >= useNpcEntity.m_AttriManager.GetAttriResult(AttriType.MpMax))
			{
				flag = false;
			}
			if (result2 == 3 && flag && useNpcEntity.guid == PlayerController.Instance.guid && PlayerController.Instance.m_PlayerEntity.mpUseCD > 0f)
			{
				flag = false;
				flag2 = true;
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.mpitemcd);
			}
			if (result2 == 33 && useNpcEntity.m_AttriManager.GetAttriResult(AttriType.FieldQingGong) >= useNpcEntity.m_AttriManager.GetAttriResult(AttriType.QingGongMax))
			{
				flag = false;
			}
			if (result2 == 33 && flag && useNpcEntity.guid == PlayerController.Instance.guid && PlayerController.Instance.m_PlayerEntity.qinggongUseCD > 0f)
			{
				flag = false;
				flag2 = true;
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.qgitemcd);
			}
			if (result2 == 83 && useNpcEntity.m_AttriManager.GetAttriResult(AttriType.FieldJingLi) >= useNpcEntity.m_AttriManager.GetAttriResult(AttriType.JingliMax))
			{
				flag = false;
			}
			if (!flag)
			{
				if (!flag2)
				{
					CommonTipView.Instance.ItemUseResultPop.ShowPop(string.Format(LocalString.isfull, LocalStringArray.m_AttrName[result2]));
				}
				list.Add(item: false);
				continue;
			}
			if (array3.Length >= 3)
			{
				if (int.TryParse(array3[2], out result) && result == 1)
				{
					switch (result2)
					{
					case 2:
						result3 = result3 * useNpcEntity.m_AttriManager.GetAttriResult(AttriType.HpMax) / 100;
						break;
					case 3:
						result3 = result3 * useNpcEntity.m_AttriManager.GetAttriResult(AttriType.MpMax) / 100;
						break;
					case 33:
						result3 = result3 * useNpcEntity.m_AttriManager.GetAttriResult(AttriType.QingGongMax) / 100;
						break;
					case 83:
						result3 = result3 * useNpcEntity.m_AttriManager.GetAttriResult(AttriType.JingliMax) / 100;
						break;
					default:
						list.Add(item: true);
						continue;
					}
				}
				if (array3.Length >= 4 && result <= 1 && int.TryParse(array3[3], out var result4) && UnityEngine.Random.Range(0, 100) > result4)
				{
					list.Add(item: true);
					continue;
				}
			}
			switch (result2)
			{
			case 2:
				useNpcEntity.OnHPChanged(result3);
				if (useNpcEntity.guid == PlayerController.Instance.guid)
				{
					PlayerController.Instance.m_PlayerEntity.hpUseCD = item.GetItemUseCD();
				}
				continue;
			case 3:
				useNpcEntity.OnMPChanged(result3);
				if (useNpcEntity.guid == PlayerController.Instance.guid)
				{
					PlayerController.Instance.m_PlayerEntity.mpUseCD = item.GetItemUseCD();
				}
				continue;
			case 83:
				useNpcEntity.m_UnitController.OnVigorChanged(result3);
				continue;
			case 33:
				if (WorldManager.Instance.IsPlayer(useNpcEntity.guid))
				{
					int attriResult = useNpcEntity.m_AttriManager.GetAttriResult(AttriType.FieldQingGong);
					int num = Mathf.Clamp(attriResult + result3, 0, useNpcEntity.m_AttriManager.GetAttriResult(AttriType.QingGongMax));
					WorldManager.Instance.m_PlayerEntity.m_AttriManager.SetAttriField(AttriType.FieldQingGong, num, 0, useNpcEntity.m_AttriManager.GetAttriResult(AttriType.QingGongMax));
					string msg = $"{LocalStringArray.m_AttrName[33]} x {num - attriResult}";
					HintUILayer.Instance.PopGetItemMsg(msg, LocalString.revery2);
					PlayerController.Instance.m_PlayerEntity.qinggongUseCD = item.GetItemUseCD();
				}
				continue;
			}
			if (WorldManager.Instance.IsPlayer(useNpcEntity.guid) && Tools.HaveSkillLevel(result2))
			{
				int attriResult2 = useNpcEntity.m_AttriManager.GetAttriResult((AttriType)result2);
				int num2 = attriResult2 + result3;
				if (Tools.GetSkillLevel(attriResult2) != -1)
				{
					int num3 = Tools.LVL_GRADE[Tools.GetSkillLevel(attriResult2)];
					if (num2 > num3)
					{
						Tools.ShowItemUsedPop(string.Format(LocalString.zaoyiup, LocalStringArray.m_AttrName[result2]));
					}
				}
			}
			if (result2 == 84)
			{
				int num4 = useNpcEntity.m_AttriManager.GetAttriResult((AttriType)result2) + result3;
				if (num4 > 300)
				{
					num4 = 300;
				}
				num4 -= useNpcEntity.m_AttriManager.GetAttriResult((AttriType)result2);
				useNpcEntity.m_AttriManager.ModAttriField((AttriType)result2, num4);
			}
			else
			{
				int num5 = 0;
				num5 = ((result2 != 69 && result2 != 70) ? useNpcEntity.m_AttriManager.ModAttriField((AttriType)result2, result3) : WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField((AttriType)result2, result3));
				if (num5 <= 0)
				{
					return false;
				}
			}
		}
		if (useNpcEntity.guid == PlayerController.Instance.guid && item.GetItemPro().subType == 11)
		{
			if (PlayerController.Instance.m_PlayerEntity.anqiUseCD > 0f)
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.anqiitemcd);
			}
			else
			{
				PlayerController.Instance.m_PlayerEntity.anqiUseCD = item.GetItemUseCD();
			}
		}
		int num6 = 0;
		for (int k = 0; k < list.Count; k++)
		{
			if (list[k])
			{
				num6++;
			}
		}
		if (list.Count != 0 && num6 == 0)
		{
			return false;
		}
		return true;
	}

	public bool UseItemAttri2(Item item, NpcEntity useNpcEntity, out Dictionary<int, int> attriresult)
	{
		if (useNpcEntity == null)
		{
			useNpcEntity = m_NpcEntity;
		}
		Dictionary<int, int> dictionary = null;
		string text = item.GetItemPro().miscvalue2;
		string text2 = item.GetItemPro().miscvalue3.Trim();
		if (!string.IsNullOrEmpty(text2))
		{
			string[] array = text2.Split("+");
			foreach (string text3 in array)
			{
				if (int.Parse(text3.Split("|")[0]) != 0)
				{
					continue;
				}
				if (m_NpcEntity is PlayerEntity)
				{
					PlayerEntity playerEntity = m_NpcEntity as PlayerEntity;
					if (!playerEntity.m_PlayerUsedItemCount.ContainsKey(item.m_pProtoId) || (playerEntity.m_PlayerUsedItemCount.ContainsKey(item.m_pProtoId) && playerEntity.m_PlayerUsedItemCount[item.m_pProtoId] < 1))
					{
						text = text + "|" + text3.Substring(text3.IndexOf("|") + 1);
					}
				}
				else
				{
					Dictionary<long, int> npcUsedItemCount = useNpcEntity.GetNpcUsedItemCount();
					if (npcUsedItemCount == null || !npcUsedItemCount.ContainsKey(item.m_pProtoId) || (npcUsedItemCount.ContainsKey(item.m_pProtoId) && npcUsedItemCount[item.m_pProtoId] < 1))
					{
						text = text + "|" + text3.Substring(text3.IndexOf("|") + 1);
					}
				}
			}
		}
		List<bool> list = new List<bool>();
		string[] array2 = text.Split('|');
		for (int j = 0; j < array2.Length; j++)
		{
			string[] array3 = array2[j].Split('&');
			int result = -1;
			if (array3.Length < 2 || !int.TryParse(array3[0], out var result2) || !int.TryParse(array3[1], out var result3))
			{
				continue;
			}
			bool flag = true;
			bool flag2 = false;
			if (result2 == 2 && useNpcEntity.m_AttriManager.GetAttriResult(AttriType.FieldHp) >= useNpcEntity.m_AttriManager.GetAttriResult(AttriType.HpMax))
			{
				flag = false;
			}
			if (result2 == 2 && flag && useNpcEntity.guid == PlayerController.Instance.guid && PlayerController.Instance.m_PlayerEntity.hpUseCD > 0f)
			{
				flag = false;
				flag2 = true;
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.hpitemcd);
			}
			if (result2 == 3 && useNpcEntity.m_AttriManager.GetAttriResult(AttriType.FieldMp) >= useNpcEntity.m_AttriManager.GetAttriResult(AttriType.MpMax))
			{
				flag = false;
			}
			if (result2 == 3 && flag && useNpcEntity.guid == PlayerController.Instance.guid && PlayerController.Instance.m_PlayerEntity.mpUseCD > 0f)
			{
				flag = false;
				flag2 = true;
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.mpitemcd);
			}
			if (result2 == 33 && useNpcEntity.m_AttriManager.GetAttriResult(AttriType.FieldQingGong) >= useNpcEntity.m_AttriManager.GetAttriResult(AttriType.QingGongMax))
			{
				flag = false;
			}
			if (result2 == 33 && flag && useNpcEntity.guid == PlayerController.Instance.guid && PlayerController.Instance.m_PlayerEntity.qinggongUseCD > 0f)
			{
				flag = false;
				flag2 = true;
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.qgitemcd);
			}
			if (result2 == 83 && useNpcEntity.m_AttriManager.GetAttriResult(AttriType.FieldJingLi) >= useNpcEntity.m_AttriManager.GetAttriResult(AttriType.JingliMax))
			{
				flag = false;
			}
			if (!flag)
			{
				if (!flag2)
				{
					CommonTipView.Instance.ItemUseResultPop.ShowPop(string.Format(LocalString.isfull, LocalStringArray.m_AttrName[result2]));
				}
				list.Add(item: false);
				continue;
			}
			if (array3.Length >= 3)
			{
				if (int.TryParse(array3[2], out result) && result == 1)
				{
					switch (result2)
					{
					case 2:
						result3 = result3 * useNpcEntity.m_AttriManager.GetAttriResult(AttriType.HpMax) / 100;
						break;
					case 3:
						result3 = result3 * useNpcEntity.m_AttriManager.GetAttriResult(AttriType.MpMax) / 100;
						break;
					case 33:
						result3 = result3 * useNpcEntity.m_AttriManager.GetAttriResult(AttriType.QingGongMax) / 100;
						break;
					case 83:
						result3 = result3 * useNpcEntity.m_AttriManager.GetAttriResult(AttriType.JingliMax) / 100;
						break;
					default:
						list.Add(item: true);
						continue;
					}
				}
				if (array3.Length >= 4 && result <= 1 && int.TryParse(array3[3], out var result4) && UnityEngine.Random.Range(0, 100) > result4)
				{
					list.Add(item: true);
					continue;
				}
			}
			switch (result2)
			{
			case 2:
				useNpcEntity.OnHPChanged(result3);
				if (useNpcEntity.guid == PlayerController.Instance.guid)
				{
					PlayerController.Instance.m_PlayerEntity.hpUseCD = item.GetItemUseCD();
				}
				continue;
			case 3:
				useNpcEntity.OnMPChanged(result3);
				if (useNpcEntity.guid == PlayerController.Instance.guid)
				{
					PlayerController.Instance.m_PlayerEntity.mpUseCD = item.GetItemUseCD();
				}
				continue;
			case 83:
				useNpcEntity.m_UnitController.OnVigorChanged(result3);
				continue;
			case 33:
				if (WorldManager.Instance.IsPlayer(useNpcEntity.guid))
				{
					int attriResult = useNpcEntity.m_AttriManager.GetAttriResult(AttriType.FieldQingGong);
					int num = Mathf.Clamp(attriResult + result3, 0, useNpcEntity.m_AttriManager.GetAttriResult(AttriType.QingGongMax));
					WorldManager.Instance.m_PlayerEntity.m_AttriManager.SetAttriField(AttriType.FieldQingGong, num, 0, useNpcEntity.m_AttriManager.GetAttriResult(AttriType.QingGongMax));
					string msg = $"{LocalStringArray.m_AttrName[33]} x {num - attriResult}";
					HintUILayer.Instance.PopGetItemMsg(msg, LocalString.revery2);
					PlayerController.Instance.m_PlayerEntity.qinggongUseCD = item.GetItemUseCD();
				}
				continue;
			}
			if (WorldManager.Instance.IsPlayer(useNpcEntity.guid) && Tools.HaveSkillLevel(result2))
			{
				int attriResult2 = useNpcEntity.m_AttriManager.GetAttriResult((AttriType)result2);
				int num2 = attriResult2 + result3;
				if (Tools.GetSkillLevel(attriResult2) != -1)
				{
					int num3 = Tools.LVL_GRADE[Tools.GetSkillLevel(attriResult2)];
					if (num2 > num3)
					{
						Tools.ShowItemUsedPop(string.Format(LocalString.zaoyiup, LocalStringArray.m_AttrName[result2]));
					}
				}
			}
			if (result2 == 84)
			{
				int num4 = useNpcEntity.m_AttriManager.GetAttriResult((AttriType)result2) + result3;
				if (num4 > 300)
				{
					num4 = 300;
				}
				num4 -= useNpcEntity.m_AttriManager.GetAttriResult((AttriType)result2);
				useNpcEntity.m_AttriManager.ModAttriField((AttriType)result2, num4);
				continue;
			}
			int num5 = 0;
			num5 = ((result2 != 69 && result2 != 70) ? useNpcEntity.m_AttriManager.ModAttriField((AttriType)result2, result3, mbShowMsg: false) : WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField((AttriType)result2, result3, mbShowMsg: false));
			if (num5 <= 0)
			{
				attriresult = null;
				return false;
			}
			if (dictionary == null)
			{
				dictionary = new Dictionary<int, int>();
			}
			if (dictionary.TryGetValue(result2, out var value))
			{
				dictionary[result2] = value + num5;
			}
			else
			{
				dictionary.Add(result2, num5);
			}
		}
		int num6 = 0;
		for (int k = 0; k < list.Count; k++)
		{
			if (list[k])
			{
				num6++;
			}
		}
		if (list.Count != 0 && num6 == 0)
		{
			attriresult = null;
			return false;
		}
		attriresult = dictionary;
		return true;
	}

	public bool UseItemLearnPeiFang(Item item)
	{
		List<AnswerViewNew.MatchResult> list = new List<AnswerViewNew.MatchResult>();
		if (!string.IsNullOrEmpty(item.GetItemPro().miscvalue1))
		{
			float checkNPCATTRIReduceRate = 0f;
			if (LivingAssemblyConfig.mTemplateList_Recipeid.TryGetValue(item.m_pProtoId, out var value))
			{
				if (value.skillType == LivingType.L_ELIXIR)
				{
					int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.LianDan);
					checkNPCATTRIReduceRate = WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.Xuexi_Yaoqiu_Liandan, attriResult);
				}
				else if (value.skillType == LivingType.L_SEW)
				{
					int attriResult2 = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FengRen);
					checkNPCATTRIReduceRate = WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.Xuexi_Yaoqiu_Fengren, attriResult2);
				}
				else if (value.skillType == LivingType.L_COOK)
				{
					int attriResult3 = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.PenRen);
					checkNPCATTRIReduceRate = WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.Xuexi_Yaoqiu_Pengren, attriResult3);
				}
				else if (value.skillType == LivingType.L_SMELT)
				{
					int attriResult4 = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.LianQi);
					checkNPCATTRIReduceRate = WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.Xuexi_Yaoqiu_Duanzhao, attriResult4);
				}
				else if (value.skillType == LivingType.L_WINE)
				{
					int attriResult5 = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.NiangJiu);
					checkNPCATTRIReduceRate = WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.Xuexi_Yaoqiu_LiangJiu, attriResult5);
				}
				else if (value.skillType == LivingType.L_DAB)
				{
					int attriResult6 = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.QiaoShou);
					checkNPCATTRIReduceRate = WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.Xuexi_Yaoqiu_QiaoShou, attriResult6);
				}
			}
			AnswerViewNew.checkNPCATTRIReduceRate = checkNPCATTRIReduceRate;
			if (!AnswerViewNew.IsMatchMultCondition(item.GetItemPro().miscvalue1, list))
			{
				for (int i = 0; i < list.Count; i++)
				{
					AnswerViewNew.MatchResult matchResult = list[i];
					if (!matchResult.result && matchResult.extraConditonType == AnswerViewNew.ExtraConditonType.ECT_NPCATTRI)
					{
						Tools.ShowItemUsedPop(LocalString.nottopengfangcondition);
						return false;
					}
				}
				return false;
			}
		}
		return WorldManager.Instance.m_PlayerEntity.LearnPeifang(item.m_pProtoId);
	}

	public bool UseItem(Item item, bool mbPlayerItem = false, int num = 1, NpcEntity useNpcEntity = null)
	{
		if (useNpcEntity == null)
		{
			useNpcEntity = m_NpcEntity;
		}
		bool flag = true;
		if (item.Proto_NOS().useCondition != null)
		{
			List<AnswerViewNew.MatchResult> matchResults = new List<AnswerViewNew.MatchResult>();
			if (!AnswerViewNew.IsMatchMultCondition(item.Proto_NOS().useCondition, matchResults))
			{
				flag = DoMatchResultsTip(matchResults, item);
			}
		}
		if (flag)
		{
			switch ((ItemPrototype._CLASS)item.GetItemPro().type)
			{
			case ItemPrototype._CLASS.C_USEABLE:
				switch ((ItemPrototype._SUB_CLASS)item.GetItemPro().subType)
				{
				case ItemPrototype._SUB_CLASS.SC_WEAPON:
				case ItemPrototype._SUB_CLASS.SC_BELT:
				case ItemPrototype._SUB_CLASS.SC_RING:
				case ItemPrototype._SUB_CLASS.SC_NECKLACE:
				case ItemPrototype._SUB_CLASS.SC_MIJI_UPGRADE:
				{
					flag = UseItemAttri(item, useNpcEntity);
					if (item.GetItemPro().spellId <= 0)
					{
						break;
					}
					bool flag2 = false;
					if (item.GetItemPro().subType == 4)
					{
						flag = true;
						flag2 = false;
						for (int i = 0; i < useNpcEntity.m_UnitController.m_ApplyedAuras.Count; i++)
						{
							if (useNpcEntity.m_UnitController.m_ApplyedAuras[i].m_SpellPrototype.id == 1034)
							{
								useNpcEntity.m_UnitController.CastSpellDirect(1034L, 0L);
								flag2 = true;
								CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.overfullup);
								break;
							}
						}
					}
					else if (item.GetItemPro().subType == 5 || item.GetItemPro().subType == 6)
					{
						flag = true;
						flag2 = false;
						for (int j = 0; j < useNpcEntity.m_UnitController.m_ApplyedAuras.Count; j++)
						{
							if (useNpcEntity.m_UnitController.m_ApplyedAuras[j].m_SpellPrototype.id == 1035)
							{
								useNpcEntity.m_UnitController.CastSpellDirect(1035L, 0L);
								flag2 = true;
								CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.overdrunk);
								break;
							}
						}
					}
					if (!flag2 && useNpcEntity.m_UnitController != null && item.GetItemPro().spellId > 0)
					{
						useNpcEntity.m_UnitController.CastEffect(item.GetItemPro().spellId, null, 0L);
					}
					break;
				}
				case ItemPrototype._SUB_CLASS.SC_TRESURE:
				{
					int result5;
					if (useNpcEntity.HasReadJISHUSHU(item))
					{
						flag = false;
					}
					else if (int.TryParse(item.GetItemPro().miscvalue2.Split('|')[0].Split('&')[0], out result5))
					{
						if (useNpcEntity.m_AttriManager.CheckPingJingRealModValue((AttriType)result5, 1) <= 0)
						{
							CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.pingjinidentity);
							flag = false;
						}
						else
						{
							Singleton<ArtistrySystem>.Instance.OpenArtistryRead((AttriType)result5, item);
							flag = true;
						}
					}
					if (flag)
					{
						Singleton<EntrustGlobalManager>.Instance.OnBookUsed(item);
					}
					break;
				}
				case ItemPrototype._SUB_CLASS.SC_ARMOR:
				{
					if (useNpcEntity.m_UnitController != null && int.TryParse(item.GetItemPro().miscvalue1, out var result7))
					{
						useNpcEntity.m_UnitController.CastSpell(result7, 0L);
					}
					break;
				}
				case ItemPrototype._SUB_CLASS.SC_PENDANT:
					flag = UseItemLearnPeiFang(item);
					break;
				case ItemPrototype._SUB_CLASS.SC_QINGGONG_UPGRADE:
				{
					if (useNpcEntity != WorldManager.Instance.m_PlayerEntity && int.TryParse(item.GetItemPro().miscvalue2, out var result) && useNpcEntity.m_SpellManager.curTaoluType != (TAOLU_TYPE)result && result != 4)
					{
						Tools.ShowItemUsedPop(LocalString.taoluusatisfied);
						flag = false;
					}
					if (flag)
					{
						if (!useNpcEntity.m_MiJiMgr.HaveMiJi(item.m_pProtoId))
						{
							useNpcEntity.m_MiJiMgr.Add(item);
							flag = true;
						}
						else
						{
							Tools.ShowItemUsedPop(LocalString.learnt2);
							flag = false;
						}
					}
					break;
				}
				case ItemPrototype._SUB_CLASS.SC_TGT_CGL:
					if (Tools.IsStrAvailable(item.Proto_NOS().miscvalue2) && (long)item.Proto_NOS().type == 4 && (long)item.Proto_NOS().subType == 17)
					{
						int num3 = int.Parse(item.Proto_NOS().miscvalue2);
						string text = ((Mystique.GetInfo(num3).type == 1) ? LocalString.mishu : LocalString.title_mifa);
						text = text + ": " + Stringlang.GetStr(Mystique.GetInfo(num3).name);
						Tools.ShowItemUsedPop(string.Format(LocalString.learnt3, text));
						if (useNpcEntity.AddMystiques(num3))
						{
							flag = true;
							HintUILayer.Instance.PopGetItemMsg(text ?? "", LocalString.learnt4);
							Tools.ShowItemUsedPop(LocalString.learnt4 + text);
						}
						else
						{
							flag = false;
						}
					}
					break;
				case ItemPrototype._SUB_CLASS.SC_MIJINODEWordEntry_DAN_YAO:
				{
					string formName = (AppGame.Instance.m_MobileTest ? "TianGongTuView_mobile" : "TianGongTuView");
					(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_TIAN_GONG_TU_VIEW, formName) as TianGongTuView).InitFormTianGongTuItem(item);
					flag = false;
					break;
				}
				case ItemPrototype._SUB_CLASS.SC_MIJINODEWordEntry_MI_JUAN:
				{
					if (item.Proto_NOS() != null && int.TryParse(item.Proto_NOS().miscvalue1, out var result6) && result6 > 0)
					{
						flag = MiJiPage.CreateVirtualMiJiPage(result6);
						if (!flag)
						{
							HintUILayer.Instance.PopGetItemMsg(LocalString.learnt2);
							Tools.ShowItemUsedPop(LocalString.learnt2);
						}
					}
					break;
				}
				case ItemPrototype._SUB_CLASS.SC_MATERIAL_MIFA:
				{
					int.TryParse(item.Proto_NOS().miscvalue2.Split("|")[0], out var result2);
					if (item.Proto_NOS() == null || !int.TryParse(item.Proto_NOS().miscvalue1, out var result3) || result3 <= 0 || !int.TryParse(item.Proto_NOS().miscvalue2.Split("|")[1], out var result4) || result4 <= 0)
					{
						break;
					}
					if (useNpcEntity.m_MiJiMgr.HaveMiJi(result3))
					{
						useNpcEntity.m_MiJiMgr.m_graphMgr.ForceShowNode(result3, result4);
						ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(result3);
						CommonTipView.Instance.ItemUseResultPop.ShowPop(string.Format(LocalString.canchongling, DataManager.GetStringLangById(itemPrototype.nameId), SpellPrototype.GetNameStr(result2), MiJi_node.GetNameStr(result4)));
						flag = true;
					}
					else
					{
						if (ItemPrototype.GetItemPrototype(result3) != null)
						{
							Tools.ShowItemUsedPop(LocalString.notlearnt + ItemPrototype.GetNameStr(result3));
						}
						flag = false;
					}
					break;
				}
				case ItemPrototype._SUB_CLASS.SC_WEISHI:
					if (WorldManager.Instance.m_PlayerEntity.AddCardSkills(int.Parse(item.Proto_NOS().miscvalue2)))
					{
						CommonTipView.Instance.ItemUseResultPop.ShowPop(string.Format(LocalString.learnt4 + "{0}", item.NameDes_NOS));
					}
					else
					{
						CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.learntyanji);
					}
					break;
				case ItemPrototype._SUB_CLASS.SC_CHONGWOSKILL:
				{
					int itemID = int.Parse(item.Proto_NOS().miscvalue2);
					Singleton<ArtistrySystem>.Instance.OpenArtistryLingWu(ArtistryLearnType.LingWu, itemID);
					break;
				}
				case ItemPrototype._SUB_CLASS.SC_CHUILIAN:
					PlayerQuest.m_PlayerDeadTime += int.Parse(item.Proto_NOS().miscvalue2);
					break;
				case ItemPrototype._SUB_CLASS.SC_PROP_DRAW:
				{
					int num4 = 10;
					if (!Tools.IsPlayerVigorEng(num4))
					{
						CommonTipView.Instance.ItemUseResultPop.ShowPop(string.Format(LocalString.nojingli2, num4));
						flag = false;
						break;
					}
					Singleton<LivingSystem>.Instance.ModifyVigor(-num4);
					ArtistryLearnType learnType = (ArtistryLearnType)int.Parse(item.Proto_NOS().miscvalue1);
					int lootID = int.Parse(item.Proto_NOS().miscvalue2);
					Singleton<ArtistrySystem>.Instance.OpenArtistryDraw(learnType, lootID);
					break;
				}
				case ItemPrototype._SUB_CLASS.SC_PROP_BUFFITEM:
					useNpcEntity.m_UnitController.CastEffect(item.GetItemPro().spellId, null, 0L);
					break;
				case ItemPrototype._SUB_CLASS.SC_PROP_BOXMAP:
				{
					int level2 = int.Parse(item.Proto_NOS().miscvalue1);
					if (!WorldManager.Instance.TryActivePropBoxMap(level2, WorldManager.Instance.m_NotActiveBoxList))
					{
						CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.notfoundtreasure);
					}
					break;
				}
				case ItemPrototype._SUB_CLASS.SC_PROP_REPEATABLE_BOXMAP:
				{
					int level = int.Parse(item.Proto_NOS().miscvalue1);
					if (!WorldManager.Instance.TryActivePropBoxMap(level, WorldManager.Instance.m_NotActiveBoxList) && !WorldManager.Instance.TryActivePropBoxMap(level, WorldManager.Instance.m_OnActiveBoxList))
					{
						flag = false;
						CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.notfoundtreasure);
					}
					break;
				}
				case ItemPrototype._SUB_CLASS.SC_SHIZHUANG:
				{
					int spellId = item.GetItemPro().spellId;
					if (spellId > 0 && useNpcEntity.m_UnitController != null)
					{
						flag = useNpcEntity.m_UnitController.CastSpellDirect(spellId, 0L) != null && UseItemAttri(item, useNpcEntity);
					}
					break;
				}
				}
				break;
			case ItemPrototype._CLASS.C_QUEST:
				switch ((ItemPrototype._SUB_CLASS)item.GetItemPro().subType)
				{
				case ItemPrototype._SUB_CLASS.SC_NECKLACE:
					UseQuestShowItem(item);
					break;
				case ItemPrototype._SUB_CLASS.SC_PENDANT:
				{
					if (string.IsNullOrEmpty(item.Proto_NOS().miscvalue1) || item.Proto_NOS().miscvalue1.Equals("0"))
					{
						break;
					}
					int num2 = 20;
					if (!Tools.IsPlayerVigorEng(num2))
					{
						CommonTipView.Instance.ItemUseResultPop.ShowPop(string.Format(LocalString.nojingli2, num2));
						flag = false;
						break;
					}
					Singleton<LivingSystem>.Instance.ModifyVigor(-num2);
					if (!string.IsNullOrEmpty(item.Proto_NOS().miscvalue1))
					{
						ItemActionType type = (ItemActionType)int.Parse(item.Proto_NOS().miscvalue1);
						ActionItemManager component = FormManager.Instance.Create("ActionItemManager", MainView.instance.transform.gameObject).gameObject.GetComponent<ActionItemManager>();
						component.Open();
						component.OnItemAction(type, item.m_pProtoId);
					}
					break;
				}
				}
				break;
			}
		}
		if (flag)
		{
			if (WorldManager.Instance.IsPlayer(useNpcEntity.guid) && useNpcEntity is PlayerEntity)
			{
				PlayerEntity playerEntity = (PlayerEntity)useNpcEntity;
				if (!playerEntity.m_PlayerUsedItemCount.ContainsKey(item.m_pProtoId))
				{
					playerEntity.m_PlayerUsedItemCount[item.m_pProtoId] = 0;
				}
				playerEntity.m_PlayerUsedItemCount[item.m_pProtoId] += num;
				playerEntity.m_StuntManager.OnUsedItem();
				WorldManager.Instance.m_PlayerEntity.m_MailManager.OnTrigger(AnswerViewNew.ExtraConditonType.ECT_UsedItemCount);
				Singleton<EntrustGlobalManager>.Instance.OnItemUsed(item);
			}
			else
			{
				useNpcEntity.AddNpcUsedItemCount(item.m_pProtoId, num);
			}
			if (item.GetItemPro() != null)
			{
				if (item.GetItemPro().scriptId > 0)
				{
					AutomatScriptManager.Instance.ExeScript(item.GetItemPro().scriptId, useNpcEntity, AutomatScript.ScriptType.ST_NONE);
				}
				int? num5 = item.GetItemPro().useShowDialogId;
				if (num5.HasValue && num5.Value > 0)
				{
					(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "") as NpcChatView).ShowNpcTalk(num5.Value, 0L);
				}
			}
		}
		return flag;
	}

	public void UseQuestShowItem(Item item)
	{
		if (item == null)
		{
			return;
		}
		ItemPrototype itemPrototype = item.Proto_NOS();
		if (itemPrototype == null || itemPrototype.type != 2 || itemPrototype.subType != 6)
		{
			return;
		}
		List<int> list = (from e in itemPrototype.miscvalue1.Split("|")
			select int.Parse(e)).ToList();
		int num = list[UnityEngine.Random.Range(0, list.Count)];
		if (num == 0)
		{
			return;
		}
		Dialoguelist infoById = Dialoguelist.GetInfoById(num);
		if (infoById != null)
		{
			if (int.TryParse(itemPrototype.miscvalue3, out var result) && result == 1)
			{
				infoById.m_OwnedPlayerItem = new WeakReference<Item>(item);
			}
			(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView).ShowNpcTalk(infoById);
		}
	}

	public void UseItem(int itemId, bool mbPlayerItem = false)
	{
		Item firstItem = GetFirstItem(itemId);
		if (firstItem != null)
		{
			UseItem(firstItem, mbPlayerItem);
		}
	}

	public void UseItemImmediately(int itemId)
	{
		Item item = new Item(itemId, 0, 1);
		if (item != null)
		{
			_ = item.GetItemPro().type;
			_ = item.GetItemPro().subType;
			if (false)
			{
				OnUseItemSuccess(item);
			}
		}
	}

	public void OnUseItemSuccess(Item item, bool mbPopMsg = true)
	{
		_ = item.GetItemPro().type;
		_ = item.GetItemPro().subType;
	}

	public bool StealItem(NpcEntity targetEntity, int quality)
	{
		if (targetEntity == null)
		{
			return false;
		}
		List<UIItemData> allItems = targetEntity.m_itemStorage.GetAllItems(IncEqu: true);
		MPEventArgs e = new MPEventArgs(MPETypes.SHOW_CENTERTIP);
		if (allItems.Count == 0)
		{
			return false;
		}
		Item item = null;
		for (int i = 0; i < allItems.Count; i++)
		{
			if (!(allItems[i] is Item item2))
			{
				continue;
			}
			if (item == null)
			{
				if (item2.GetItemPro().quality <= quality)
				{
					item = item2;
				}
			}
			else if (item2.GetItemPro().quality <= quality && item.GetItemPro().quality < item2.GetItemPro().quality)
			{
				item = item2;
			}
		}
		if (item == null)
		{
			e.Params.Add(LocalString.cantsteal);
			MPEventManager.Instance.AddNewEvent(e);
			return false;
		}
		targetEntity.m_itemStorage.RemoveItem(item.GetItemPro().itemId, 1);
		targetEntity.m_EntrustManager.AddStealItem(item.GetItemPro().itemId);
		CreateAndAddByItemId(item.GetItemPro().itemId, 1);
		return true;
	}

	public void ConsumeItemDurability(bool weapon = true)
	{
		if (m_NpcEntity.guid != WorldManager.Instance.m_PlayerEntity.guid || !(m_NpcEntity is PlayerEntity playerEntity))
		{
			return;
		}
		for (int i = 0; i < 12; i++)
		{
			if (i == 11 || i == 10 || i == 9)
			{
				continue;
			}
			Item item = m_ItemLocker[i];
			if (item != null)
			{
				item.ConsumeDurability(weapon);
				if (item.IsEquiped_NOS && !item.CanEquip_NOS)
				{
					playerEntity.m_itemStorage.EquipItem(item, bOn: false, -1, mbRemove: false, 0L);
					Tools.ShowItemUsedPop(string.Format(LocalString.noduration2, item.NameDes_NOS));
				}
			}
		}
	}

	public Item GetBestWeapon(ItemEquip.EQUIP_SUBTYPE equipSubType)
	{
		List<Item> weaponItemList = GetWeaponItemList();
		Item item = null;
		for (int i = 0; i < weaponItemList.Count; i++)
		{
			Item item2 = weaponItemList[i];
			if (WorldManager.Instance.IsPlayer(m_NpcEntity.guid) && item2.equipedNpcId != -1)
			{
				continue;
			}
			ItemEquip equip = item2.GetEquip();
			if (equip != null && (long)equipSubType == equip.subTypeId && item2.m_Durability > 0)
			{
				if (item == null)
				{
					item = item2;
				}
				else if (item2.m_Level > item.m_Level)
				{
					item = item2;
				}
				else if (item2.m_Level <= item.m_Level && item2.m_Quality > item.m_Quality)
				{
					item = item2;
				}
				else if (item2.m_Level <= item.m_Level && item2.m_Quality <= item.m_Quality && item2.m_Intensify > item.m_Intensify)
				{
					item = item2;
				}
			}
		}
		return item;
	}

	public Item GetBestBaoWu(ItemEquip.EQUIP_SUBTYPE equipSubType)
	{
		List<Item> baoWuItemList = GetBaoWuItemList(equipSubType);
		Item item = null;
		for (int i = 0; i < baoWuItemList.Count; i++)
		{
			Item item2 = baoWuItemList[i];
			if ((item2.equipedNpcId == -1 || item2.equipedNpcId == m_NpcEntity.guid) && item2.GetEquip() != null)
			{
				if (item == null)
				{
					item = item2;
				}
				else if (item2.m_Level > item.m_Level)
				{
					item = item2;
				}
				else if (item2.m_Level <= item.m_Level && item2.m_Quality > item.m_Quality)
				{
					item = item2;
				}
				else if (item2.m_Level <= item.m_Level && item2.m_Quality <= item.m_Quality && item2.m_Intensify > item.m_Intensify)
				{
					item = item2;
				}
			}
		}
		return item;
	}

	public void RepairEquip()
	{
		if (m_NpcEntity.guid != WorldManager.Instance.m_PlayerEntity.guid || !(m_NpcEntity is PlayerEntity))
		{
			return;
		}
		List<Item> list = new List<Item>();
		for (int i = 0; i < 12; i++)
		{
			Item item = m_ItemLocker[i];
			if (item != null && item.Proto_NOS().type == 1 && item.CanRepair_NOS)
			{
				list.Add(item);
			}
		}
		bool flag = true;
		while (flag)
		{
			flag = false;
			for (int j = 0; j < list.Count - 1; j++)
			{
				int num = list[j].MaxDurability_NOS - list[j].m_Durability;
				int num2 = list[j + 1].MaxDurability_NOS - list[j + 1].m_Durability;
				if (num == num2)
				{
					if (list[j].GetEquip().partTypeId > list[j + 1].GetEquip().partTypeId)
					{
						Item value = list[j];
						list[j] = list[j + 1];
						list[j + 1] = value;
						flag = true;
					}
				}
				else if (num < num2)
				{
					Item value2 = list[j];
					list[j] = list[j + 1];
					list[j + 1] = value2;
					flag = true;
				}
			}
		}
		for (int k = 0; k < list.Count && list[k].Repair(); k++)
		{
		}
		Tools.ShowItemUsedPop(LocalString.repaircomplete);
	}

	public List<UIItemData> GetPresentItems()
	{
		List<UIItemData> list = new List<UIItemData>();
		for (int i = 0; i < SlotEnd; i++)
		{
			Item item = m_ItemLocker[i];
			if (item == null)
			{
				continue;
			}
			ItemPrototype itemPrototype = item.Proto_NOS();
			if (itemPrototype == null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat($"proto==null itemid{item.m_pProtoId}");
				}
			}
			else if ((itemPrototype.type == 1 && itemPrototype.subType >= 5 && itemPrototype.subType <= 8) || (itemPrototype.type == 4 && itemPrototype.subType >= 3 && itemPrototype.subType <= 6) || itemPrototype.subType == 8 || itemPrototype.subType == 9 || itemPrototype.subType == 29)
			{
				list.Add(item);
			}
		}
		return list.Where(delegate(UIItemData e)
		{
			Item item2 = e as Item;
			return Gift.NpcFeelPresent(WorldManager.Instance.m_PlayerEntity.m_curNpcTalkID, item2.m_pProtoId) == 1;
		}).ToList();
	}

	public bool HasRepaireItem()
	{
		if (m_NpcEntity.guid != WorldManager.Instance.m_PlayerEntity.guid)
		{
			return false;
		}
		if (!(m_NpcEntity is PlayerEntity))
		{
			return false;
		}
		for (int i = 0; i < 12; i++)
		{
			Item item = m_ItemLocker[i];
			if (item != null && item.Proto_NOS().type == 1 && item.CanRepair_NOS)
			{
				return true;
			}
		}
		return false;
	}

	public void NpcBobbedSucByPlayer()
	{
		List<UIItemData> list = new List<UIItemData>();
		List<UIItemData> list2 = new List<UIItemData>();
		for (int i = 0; i < m_ItemLocker.Count; i++)
		{
			if (m_ItemLocker[i] != null)
			{
				list.Add(m_ItemLocker[i]);
				if (m_ItemLocker[i].m_MastBeDuoQu || m_ItemLocker[i].GetItemPro().m_MastBeDuoQu == 1)
				{
					list.Remove(m_ItemLocker[i]);
					list2.Add(m_ItemLocker[i]);
				}
			}
		}
		foreach (UIItemData item3 in list2)
		{
			Item item = item3 as Item;
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(item.m_pProtoId, item.GetOverlap(), mbPopMsgBox: true, item.weaponWeiLi, item.m_Quality)?.CreateData(item);
		}
		int num = Mathf.FloorToInt((float)list.Count * 0.8f);
		if (num <= 0)
		{
			num = 1;
		}
		while (num > 0 && list.Count > 0)
		{
			Item item2 = list[UnityEngine.Random.Range(0, list.Count)] as Item;
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(item2.m_pProtoId, item2.GetOverlap(), mbPopMsgBox: true, 0, item2.m_Quality)?.CreateData(item2);
			list.Remove(item2);
			num--;
		}
	}

	public void Tidy()
	{
		if (!WorldManager.Instance.IsPlayer(m_NpcEntity.guid))
		{
			return;
		}
		for (int i = SubSlotBagBegin; i < SubSlotBagEnd; i++)
		{
			if (m_ItemLocker[i] == null)
			{
				continue;
			}
			Item item = m_ItemLocker[i];
			ItemPrototype itemPro = item.GetItemPro();
			if (itemPro.overlapMax <= 1)
			{
				continue;
			}
			if (i + 1 >= SubSlotBagEnd)
			{
				break;
			}
			int overlapMax = itemPro.overlapMax;
			if (item.GetOverlap() >= overlapMax)
			{
				continue;
			}
			for (int j = i + 1; j < SubSlotBagEnd; j++)
			{
				if (m_ItemLocker[j] != null && item.m_pProtoId == m_ItemLocker[j].m_pProtoId)
				{
					Item item2 = m_ItemLocker[j];
					int num = overlapMax - item.GetOverlap();
					if (num >= item2.GetOverlap())
					{
						item.SetOverlap(item.GetOverlap() + num);
						m_ItemLocker[j] = null;
						break;
					}
					item.SetOverlap(overlapMax);
					item2.SetOverlap(item2.GetOverlap() - num);
				}
			}
		}
	}

	public string GetWeaponDes()
	{
		int equipSlotByPart = (int)GetEquipSlotByPart(ItemEquip.EQUIP_PART.EP_WEAPON);
		Item item = m_ItemLocker[equipSlotByPart];
		if (item == null)
		{
			return LocalString.attriName_boji;
		}
		string result = LocalString.sword;
		switch ((ItemEquip.EQUIP_SUBTYPE)item.GetEquip().subTypeId)
		{
		case ItemEquip.EQUIP_SUBTYPE.ES_DAO:
			result = LocalString.knife;
			break;
		case ItemEquip.EQUIP_SUBTYPE.ES_QIANG_GUN:
			result = LocalString.attriName_qianggun;
			break;
		case ItemEquip.EQUIP_SUBTYPE.ES_BO_JI:
			result = LocalString.attriName_boji;
			break;
		case ItemEquip.EQUIP_SUBTYPE.ES_AN_QI:
			result = LocalString.attriName_anqi;
			break;
		case ItemEquip.EQUIP_SUBTYPE.ES_YIN_LV:
			result = LocalString.swing;
			break;
		}
		return result;
	}

	public List<Item> GetPresetWeaponItems()
	{
		List<Item> list = new List<Item>();
		foreach (Item item in m_ItemLocker)
		{
			if (item != null && item.isSetPresetWeapon)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public List<Item> GetPresetBaoWuItems()
	{
		List<Item> list = new List<Item>();
		foreach (Item item in m_ItemLocker)
		{
			if (item != null && item.isSetPresetBaoWu)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public List<Item> FilterItemsByPrototypeQuality(List<Item> Items, int Quality, RelationalOperator Operator = RelationalOperator.LE)
	{
		if (Items == null || Items.Count == 0)
		{
			return null;
		}
		return Operator switch
		{
			RelationalOperator.LT => Items.FindAll((Item item) => item.GetItemPro().quality < Quality), 
			RelationalOperator.LE => Items.FindAll((Item item) => item.GetItemPro().quality <= Quality), 
			RelationalOperator.EQ => Items.FindAll((Item item) => item.GetItemPro().quality == Quality), 
			RelationalOperator.GT => Items.FindAll((Item item) => item.GetItemPro().quality > Quality), 
			RelationalOperator.GE => Items.FindAll((Item item) => item.GetItemPro().quality >= Quality), 
			RelationalOperator.NE => Items.FindAll((Item item) => item.GetItemPro().quality != Quality), 
			_ => null, 
		};
	}

	public List<Item> FilterItemsByPrototypeType(List<Item> Items, ItemPrototype._CLASS Type, RelationalOperator Operator = RelationalOperator.EQ)
	{
		if (Items == null || Items.Count == 0)
		{
			return null;
		}
		return Operator switch
		{
			RelationalOperator.LT => Items.FindAll((Item item) => (int)item.GetItemPro().type < (int)Type), 
			RelationalOperator.LE => Items.FindAll((Item item) => (int)item.GetItemPro().type <= (int)Type), 
			RelationalOperator.EQ => Items.FindAll((Item item) => (ItemPrototype._CLASS)item.GetItemPro().type == Type), 
			RelationalOperator.GT => Items.FindAll((Item item) => (int)item.GetItemPro().type > (int)Type), 
			RelationalOperator.GE => Items.FindAll((Item item) => (int)item.GetItemPro().type >= (int)Type), 
			RelationalOperator.NE => Items.FindAll((Item item) => (ItemPrototype._CLASS)item.GetItemPro().type != Type), 
			_ => null, 
		};
	}

	public void Load(JsonData data)
	{
		if (data.ContainsKey("itemStorage"))
		{
			jsonData = data;
			InitLoad();
			jsonData = null;
		}
	}

	public void PreInitLoad()
	{
		if (this.jsonData == null)
		{
			return;
		}
		int num = (int)this.jsonData["itemStorage"]["count"];
		m_ItemLocker = new Item[num].ToList();
		if (this.jsonData["itemStorage"].ContainsKey("keys") || this.jsonData["itemStorage"].ContainsKey("content"))
		{
			if (this.jsonData["itemStorage"].ContainsKey("keys"))
			{
				foreach (int item3 in JsonMapper.ToObject<List<int>>(this.jsonData["itemStorage"]["keys"].ToString()))
				{
					Item item = new Item();
					item.Load(this.jsonData["itemStorage"][item3.ToString()], item3);
					if (item.GetItemPro() != null)
					{
						m_ItemLocker[item3] = item;
					}
				}
			}
			else
			{
				JsonData jsonData = this.jsonData["itemStorage"]["content"];
				foreach (string key in jsonData.Keys)
				{
					Item item2 = new Item();
					int num2 = int.Parse(key);
					item2.Load(jsonData[key], num2);
					if (item2.GetItemPro() != null)
					{
						m_ItemLocker[num2] = item2;
					}
				}
			}
		}
		this.jsonData = null;
	}

	public void InitLoad()
	{
		if (this.jsonData != null)
		{
			int num = (int)this.jsonData["itemStorage"]["count"];
			m_ItemLocker = new Item[num].ToList();
			if (this.jsonData["itemStorage"].ContainsKey("keys") || this.jsonData["itemStorage"].ContainsKey("content"))
			{
				if (m_NpcEntity.guid != 1 && m_NpcEntity.needRandomRefresh && !AppGame.IsMainThread)
				{
					this.jsonData = null;
					return;
				}
				if (this.jsonData["itemStorage"].ContainsKey("keys"))
				{
					foreach (int item3 in JsonMapper.ToObject<List<int>>(this.jsonData["itemStorage"]["keys"].ToString()))
					{
						Item item = new Item();
						item.Load(this.jsonData["itemStorage"][item3.ToString()], item3);
						if (item.GetItemPro() != null)
						{
							m_ItemLocker[item3] = item;
						}
					}
				}
				else
				{
					JsonData jsonData = this.jsonData["itemStorage"]["content"];
					foreach (string key in jsonData.Keys)
					{
						try
						{
							Item item2 = new Item();
							int num2 = int.Parse(key);
							item2.Load(jsonData[key], num2);
							if (item2.GetItemPro() != null)
							{
								m_ItemLocker[num2] = item2;
							}
						}
						catch (Exception)
						{
						}
					}
				}
				if (9 < m_ItemLocker.Count && m_ItemLocker[9] != null)
				{
					ItemPrototype itemPro = m_ItemLocker[9].GetItemPro();
					if (itemPro != null && (itemPro.type != 1 || itemPro.subType != 9))
					{
						int dstSlot = FindFreeSlot();
						SwapItem(9, dstSlot);
					}
				}
				if (10 < m_ItemLocker.Count && m_ItemLocker[10] != null)
				{
					ItemPrototype itemPro2 = m_ItemLocker[10].GetItemPro();
					if (itemPro2 != null && (itemPro2.type != 1 || itemPro2.subType != 10))
					{
						int dstSlot2 = FindFreeSlot();
						SwapItem(10, dstSlot2);
					}
				}
				if (11 < m_ItemLocker.Count && m_ItemLocker[11] != null)
				{
					ItemPrototype itemPro3 = m_ItemLocker[11].GetItemPro();
					if (itemPro3 != null && (itemPro3.type != 1 || itemPro3.subType != 11))
					{
						int dstSlot3 = FindFreeSlot();
						SwapItem(11, dstSlot3);
					}
				}
			}
			if (PlayerController.Instance != null && m_NpcEntity.guid == PlayerController.Instance.guid && m_ItemLocker[10] != null)
			{
				ItemPrototype itemPro4 = m_ItemLocker[10].GetItemPro();
				CheckSetTitle(itemPro4);
			}
			if (PlayerController.Instance != null && m_NpcEntity.guid == PlayerController.Instance.guid && m_ItemLocker[11] != null)
			{
				Item pItem = m_ItemLocker[11];
				ApplyShiZhuang(pItem);
			}
			GetActiveItem();
			this.jsonData = null;
		}
		else if (m_NpcEntity.needRandomRefresh && m_NpcEntity.guid != 1 && AppGame.IsMainThread)
		{
			m_NpcEntity.m_itemStorage = new ItemStorage(m_NpcEntity);
			m_NpcEntity.InitNpcStorage();
			m_NpcEntity.InitNpcBag();
			m_NpcEntity.InitNpcEquip();
			m_NpcEntity.InitNpcSpawnPointShenBing();
		}
	}

	public void GetActiveItem()
	{
		if (m_NpcEntity.guid != WorldManager.Instance.m_PlayerEntity.guid)
		{
			return;
		}
		List<long> list = new List<long>();
		if (UploadFile.m_ActivationCodeGetItems.Count > 0)
		{
			foreach (string activationCodeGetItem in UploadFile.m_ActivationCodeGetItems)
			{
				string[] array = activationCodeGetItem.Split("&");
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split("|");
					if (array2.Length >= 2 && int.TryParse(array2[0], out var result) && ItemPrototype.GetItemPrototype(result) != null && !list.Contains(result))
					{
						list.Add(result);
					}
				}
			}
		}
		foreach (long keyItem in WorldManager.Instance.m_PlayerEntity.m_KeyItemList)
		{
			if (!list.Contains(keyItem))
			{
				list.Add(keyItem);
			}
		}
		if (GameSaving.Instance.itemListByKey.Count > 0)
		{
			foreach (long item2 in GameSaving.Instance.itemListByKey)
			{
				if (!list.Contains(item2))
				{
					if (!WorldManager.Instance.m_PlayerEntity.m_KeyItemList.Contains(item2))
					{
						WorldManager.Instance.m_PlayerEntity.m_KeyItemList.Add(item2);
					}
					list.Add(item2);
				}
			}
		}
		foreach (KeyValuePair<long, int> dlcItem in UploadFile.GetDlcItems())
		{
			long key = dlcItem.Key;
			_ = dlcItem.Value;
			if (ItemPrototype.GetItemPrototype(dlcItem.Key) != null && GetItemCount(key) <= 0 && !WorldManager.Instance.m_PlayerEntity.m_PlayerUsedItemCount.ContainsKey(key) && !list.Contains(key))
			{
				list.Add(key);
			}
		}
		HashSet<long> hashSet = new HashSet<long>();
		foreach (UIItemData allItem in GetAllItems(IncEqu: true))
		{
			if (allItem is Item item && item.GetItemPro() != null)
			{
				hashSet.Add(item.GetItemPro().itemId);
			}
		}
		foreach (long item3 in list)
		{
			if (hashSet.Contains(item3))
			{
				continue;
			}
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(item3);
			if (itemPrototype == null)
			{
				continue;
			}
			if (itemPrototype.type == 1 && itemPrototype.subType == 11)
			{
				if (GetItemCount(item3) > 0)
				{
					continue;
				}
			}
			else if (WorldManager.Instance.m_PlayerEntity.m_PlayerUsedItemCount.ContainsKey(item3))
			{
				continue;
			}
			CreateAndAddByItemId(item3, 1, mbPopMsgBox: false);
		}
	}

	public void Save(JsonWriterWrap data)
	{
		if (m_ItemLocker.Count <= 0 || !m_NpcEntity.m_InitComponent)
		{
			return;
		}
		JsonWriterWrap jsonWriterWrap = data.NewJsonData("itemStorage");
		jsonWriterWrap.WriteObjectStart();
		jsonWriterWrap.WriteProperty("count", m_ItemLocker.Count);
		bool flag = false;
		for (int i = 0; i < m_ItemLocker.Count; i++)
		{
			if (m_ItemLocker[i] != null)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			JsonWriterWrap jsonWriterWrap2 = jsonWriterWrap.NewJsonData("content");
			jsonWriterWrap2.WriteObjectStart();
			for (int j = 0; j < m_ItemLocker.Count; j++)
			{
				if (m_ItemLocker[j] != null)
				{
					JsonWriterWrap jsonWriterWrap3 = jsonWriterWrap2.NewJsonData(j.ToString());
					jsonWriterWrap3.WriteObjectStart();
					m_ItemLocker[j].Save(jsonWriterWrap3);
					jsonWriterWrap3.WriteEndObject();
				}
			}
			jsonWriterWrap2.WriteEndObject();
		}
		jsonWriterWrap.WriteEndObject();
	}
}
