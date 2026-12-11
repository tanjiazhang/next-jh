using System;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class BagNewNew : MonoBehaviour
{
	private Toggle[] toggles;

	private ToggleGroup togGroup;

	private int selectedTog = -1;

	private int lastSelectedTog = -1;

	[NonSerialized]
	public StoragePart storagePart;

	private List<Item> datas = new List<Item>();

	private List<Item> datasOnShow = new List<Item>();

	private BagNewNewItemUI selectedItemUI;

	private Item selectedItem;

	private VirtualGrid scrollGrid;

	private ItemStorage storage;

	public BagNewNewItemUI SelectedItemUI
	{
		get
		{
			return selectedItemUI;
		}
		set
		{
			selectedItemUI = value;
		}
	}

	public Item SelectedItem
	{
		get
		{
			return selectedItem;
		}
		set
		{
			selectedItem = value;
		}
	}

	private void Awake()
	{
		togGroup = base.transform.GetChildComponentRecursively<ToggleGroup>("toggroup");
		toggles = togGroup.GetComponentsInChildren<Toggle>();
		for (int i = 0; i < toggles.Length; i++)
		{
			toggles[i].onValueChanged.RemoveAllListeners();
			toggles[i].onValueChanged.AddListener(OnTogClicked);
		}
		scrollGrid = base.transform.FindChildGameObjectRecursively("ItemScrollView").transform.GetChild(0).transform.GetChild(0).GetComponent<VirtualGrid>();
	}

	public void InitStorage(int guid, StoragePart storagePart)
	{
		this.storagePart = storagePart;
		togGroup.allowSwitchOff = true;
		for (int i = 0; i < toggles.Length; i++)
		{
			toggles[i].isOn = false;
		}
		togGroup.allowSwitchOff = false;
		storage = (WorldManager.Instance.GetEntity(guid) as NpcEntity).m_itemStorage;
		datas.Clear();
		datas = storage.GetAllItemsAsItem(IncEqu: true);
		toggles[0].isOn = true;
	}

	public void InitStorage(int guid)
	{
		togGroup.allowSwitchOff = true;
		for (int i = 0; i < toggles.Length; i++)
		{
			toggles[i].isOn = false;
		}
		togGroup.allowSwitchOff = false;
		storage = (WorldManager.Instance.GetEntity(guid) as NpcEntity).m_itemStorage;
		datas.Clear();
		datas = storage.GetAllItemsAsItem(IncEqu: true);
		toggles[0].isOn = true;
	}

	public void ResetData(bool invoke)
	{
		datas.Clear();
		datas = storage.GetAllItemsAsItem(IncEqu: true);
		if (invoke)
		{
			toggles[selectedTog].onValueChanged.Invoke(arg0: true);
		}
	}

	private void OnEnable()
	{
		for (int i = 0; i < toggles.Length; i++)
		{
			toggles[i].SetActivate(active: true);
		}
		if (MPEventManager.Instance != null)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(onMPEventHandler));
			MPEventManager instance2 = MPEventManager.Instance;
			instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(onMPEventHandler));
		}
	}

	private void OnDisable()
	{
		if (MPEventManager.Instance != null)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(onMPEventHandler));
		}
	}

	private void OnDestroy()
	{
		if (MPEventManager.Instance != null)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(onMPEventHandler));
		}
	}

	private void OnTogClicked(bool arg0)
	{
		if (!arg0)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < toggles.Length; i++)
		{
			if (toggles[i].isOn)
			{
				num = i;
				break;
			}
		}
		if (num <= -1)
		{
			return;
		}
		selectedTog = num;
		lastSelectedTog = selectedTog;
		datasOnShow.Clear();
		switch (num)
		{
		case 0:
		{
			for (int m = 0; m < datas.Count; m++)
			{
				datasOnShow.Add(datas[m]);
			}
			break;
		}
		case 1:
		{
			for (int num4 = 0; num4 < datas.Count; num4++)
			{
				ItemPrototype itemPro6 = datas[num4].GetItemPro();
				if (itemPro6.type == 1 && itemPro6.subType == 1)
				{
					datasOnShow.Add(datas[num4]);
				}
			}
			break;
		}
		case 2:
		{
			for (int num6 = 0; num6 < datas.Count; num6++)
			{
				ItemPrototype itemPro7 = datas[num6].GetItemPro();
				if (itemPro7.type == 1 && (long)itemPro7.subType > 1L && (long)itemPro7.subType <= 4L)
				{
					datasOnShow.Add(datas[num6]);
				}
			}
			break;
		}
		case 3:
		{
			for (int num2 = 0; num2 < datas.Count; num2++)
			{
				ItemPrototype itemPro4 = datas[num2].GetItemPro();
				if (itemPro4.type == 1 && itemPro4.subType >= 5 && itemPro4.subType <= 8)
				{
					datasOnShow.Add(datas[num2]);
				}
			}
			break;
		}
		case 4:
		{
			for (int k = 0; k < datas.Count; k++)
			{
				ItemPrototype itemPro2 = datas[k].GetItemPro();
				if (itemPro2.type == 4 && itemPro2.subType <= 6 && itemPro2.subType != 3)
				{
					datasOnShow.Add(datas[k]);
				}
			}
			break;
		}
		case 5:
		{
			for (int num5 = 0; num5 < datas.Count; num5++)
			{
				if (datas[num5].GetItemPro().type == 3)
				{
					datasOnShow.Add(datas[num5]);
				}
			}
			break;
		}
		case 6:
		{
			for (int num3 = 0; num3 < datas.Count; num3++)
			{
				ItemPrototype itemPro5 = datas[num3].GetItemPro();
				if (itemPro5.type == 4 && itemPro5.subType > 6 && itemPro5.subType != 15 && itemPro5.subType != 8 && itemPro5.subType != 16 && itemPro5.subType != 9)
				{
					datasOnShow.Add(datas[num3]);
				}
			}
			break;
		}
		case 7:
		{
			for (int n = 0; n < datas.Count; n++)
			{
				ItemPrototype itemPro3 = datas[n].GetItemPro();
				if (itemPro3.type == 4 && (itemPro3.subType == 15 || itemPro3.subType == 8 || itemPro3.subType == 16))
				{
					datasOnShow.Add(datas[n]);
				}
			}
			break;
		}
		case 8:
		{
			for (int l = 0; l < datas.Count; l++)
			{
				if (datas[l].GetItemPro().type == 2)
				{
					datasOnShow.Add(datas[l]);
				}
			}
			break;
		}
		case 9:
		{
			for (int j = 0; j < datas.Count; j++)
			{
				ItemPrototype itemPro = datas[j].GetItemPro();
				if (itemPro.type == 4 && (itemPro.subType == 3 || itemPro.subType == 9))
				{
					datasOnShow.Add(datas[j]);
				}
			}
			break;
		}
		}
		storagePart.ChangeChoose(toggles[selectedTog].name);
		scrollGrid.ProvideDatas(datasOnShow);
	}

	public void OnStoratePartChoose()
	{
		int num = -1;
		switch (storagePart.chooseType)
		{
		case BagEquipChooseType.Weapon:
			switch (storagePart.chooseSubType)
			{
			case ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_START:
				num = 0;
				break;
			case ItemEquip.EQUIP_SUBTYPE.ES_DAO:
				num = 1;
				break;
			case ItemEquip.EQUIP_SUBTYPE.ES_QIANG_GUN:
				num = 2;
				break;
			case ItemEquip.EQUIP_SUBTYPE.ES_BO_JI:
				num = 3;
				break;
			case ItemEquip.EQUIP_SUBTYPE.ES_AN_QI:
				num = 5;
				break;
			case ItemEquip.EQUIP_SUBTYPE.ES_YIN_LV:
				num = 6;
				break;
			}
			break;
		case BagEquipChooseType.Armor:
			switch (storagePart.chooseSubType)
			{
			case ItemEquip.EQUIP_SUBTYPE.ES_ARMOR_START:
				num = 20;
				break;
			case ItemEquip.EQUIP_SUBTYPE.ES_ARMOR_Belt:
				num = 21;
				break;
			case ItemEquip.EQUIP_SUBTYPE.ES_ARMOR_Shoe:
				num = 22;
				break;
			}
			break;
		case BagEquipChooseType.Baldric:
			switch (storagePart.chooseSubType)
			{
			case ItemEquip.EQUIP_SUBTYPE.ES_SHOU_SHI_START:
				num = 40;
				break;
			case ItemEquip.EQUIP_SUBTYPE.ES_SHOU_SHI_Necklace:
				num = 41;
				break;
			case ItemEquip.EQUIP_SUBTYPE.ES_SHOU_SHI_Pendant:
				num = 42;
				break;
			case ItemEquip.EQUIP_SUBTYPE.ES_SHOU_SHI_Treasure:
				num = 43;
				break;
			}
			break;
		}
		if (num == -1)
		{
			scrollGrid.ProvideDatas(datas);
			return;
		}
		List<Item> list = new List<Item>();
		for (int i = 0; i < datas.Count; i++)
		{
			if (datas[i].GetEquip() != null && datas[i].GetEquip().subTypeId == num)
			{
				list.Add(datas[i]);
			}
		}
		scrollGrid.ProvideDatas(list);
	}

	public void SetTogActive(ItemPrototype._CLASS type, ItemPrototype._SUB_CLASS subType)
	{
		if (storage == null)
		{
			return;
		}
		lastSelectedTog = -1;
		switch (type)
		{
		case ItemPrototype._CLASS.C_EQUIP:
			switch (subType)
			{
			case ItemPrototype._SUB_CLASS.SC_WEAPON:
				selectedTog = 1;
				break;
			case ItemPrototype._SUB_CLASS.SC_ARMOR:
			case ItemPrototype._SUB_CLASS.SC_SHOE:
			case ItemPrototype._SUB_CLASS.SC_BELT:
				selectedTog = 2;
				break;
			case ItemPrototype._SUB_CLASS.SC_RING:
			case ItemPrototype._SUB_CLASS.SC_NECKLACE:
			case ItemPrototype._SUB_CLASS.SC_PENDANT:
			case ItemPrototype._SUB_CLASS.SC_TRESURE:
				selectedTog = 3;
				break;
			}
			break;
		case ItemPrototype._CLASS.C_MATERIAL:
			if (subType == ItemPrototype._SUB_CLASS.SC_NECKLACE || (uint)(subType - 11) <= 1u)
			{
				selectedTog = 5;
			}
			break;
		case ItemPrototype._CLASS.C_USEABLE:
			if (subType == ItemPrototype._SUB_CLASS.SC_WEAPON || (uint)(subType - 4) <= 2u)
			{
				selectedTog = 4;
			}
			break;
		}
		datas.Clear();
		toggles[selectedTog].isOn = true;
		for (int i = 0; i < toggles.Length; i++)
		{
			toggles[i].SetActivate(active: false);
		}
		toggles[selectedTog].SetActivate(active: true);
		List<UIItemData> list = ((type != ItemPrototype._CLASS.C_EQUIP || subType != ItemPrototype._SUB_CLASS.SC_WEAPON) ? storage.GetItemByType((int)type, (int)subType) : storage.GetEquipItemsByType(1, -1));
		for (int j = 0; j < list.Count; j++)
		{
			datas.Add(list[j] as Item);
		}
		scrollGrid.ProvideDatas(datas);
	}

	private bool onMPEventHandler(MPEventArgs args)
	{
		switch (args.Type)
		{
		case MPETypes.On_REMOVE_ITEM:
		{
			Item item = args.Params[0] as Item;
			MPEventArgs e = new MPEventArgs(MPETypes.ON_STORAGE_ITEM_CLICKED);
			if (item.GetEquip() != null)
			{
				datas.Clear();
				datas = storage.GetAllItemsAsItem(IncEqu: true);
				scrollGrid.OnDeleteCurrentSelectedData();
				e.Params.Add(null);
			}
			else
			{
				if (item.GetOverlap() == 0)
				{
					datas.Clear();
					datas = storage.GetAllItemsAsItem(IncEqu: true);
					scrollGrid.OnDeleteCurrentSelectedData();
				}
				else
				{
					scrollGrid.OnRefreshSelectedData();
				}
				object value = ((item.GetOverlap() > 0) ? item : null);
				e.Params.Add(value);
			}
			MPEventManager.Instance.AddNewEvent(e);
			break;
		}
		case MPETypes.ITEMDETIALEQUIPUSEBTNCLICK:
			if ((scrollGrid.selectedData as Item).GetOverlap() == 0)
			{
				scrollGrid.OnDeleteCurrentSelectedData();
			}
			else
			{
				scrollGrid.OnRefreshSelectedData();
			}
			break;
		case MPETypes.BAG_ADD_ITEM:
		{
			long guid = (args.Params[1] as NpcEntity).guid;
			if (!WorldManager.Instance.IsPlayer(guid))
			{
				return true;
			}
			datas.Clear();
			datas = storage.GetAllItemsAsItem(IncEqu: true);
			break;
		}
		}
		return true;
	}
}
