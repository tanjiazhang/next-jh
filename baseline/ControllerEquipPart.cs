using System;
using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;

public class ControllerEquipPart : MonoBehaviour
{
	public UIItemFixGrid m_ItemFixGrid;

	private ItemStorage storage;

	private int lastSelectedIndex = -1;

	[HideInInspector]
	public int selectedIndex = -1;

	[NonSerialized]
	public ItemPrototype._SUB_CLASS equipSubType = ItemPrototype._SUB_CLASS.SC_ARMOR;

	[SerializeField]
	private bool canInteract = true;

	private List<UIItemData> equipItems;

	private long guid;

	private TextMeshProUGUI textWeponType;

	private GameObject horseTipGo;

	private GameObject chengHaoTipGo;

	private GameObject shiZhuangTipGo;

	private bool isNpcInformation;

	private void Awake()
	{
		textWeponType = base.transform.FindChildGameObjectRecursively("WeaponTip").GetComponentInChildren<TextMeshProUGUI>();
		horseTipGo = base.transform.FindChildGameObjectRecursively("horseTip");
		chengHaoTipGo = base.transform.FindChildGameObjectRecursively("chenghaoTip");
		shiZhuangTipGo = base.transform.FindChildGameObjectRecursively("shizhuangTip");
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(onRefreshEquip));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(onRefreshEquip));
		if (canInteract)
		{
			m_ItemFixGrid._OnSelect = OnChooseItem;
		}
	}

	public void OnInit(long guid)
	{
		this.guid = guid;
		storage = (WorldManager.Instance.GetEntity(guid) as NpcEntity).m_itemStorage;
		isNpcInformation = GetComponentInParent<NpcInformationView>() != null;
		if (!isNpcInformation)
		{
			string text = LocalString.title_wuqi;
			if (LearnViewNew.Instance.isShowNpc)
			{
				ItemEquip.EQUIP_SUBTYPE weaponLimitType = LearnViewNew.Instance.npcEntity.weaponLimitType;
				if (weaponLimitType == ItemEquip.EQUIP_SUBTYPE.ES_NONE)
				{
					LearnViewNew.Instance.npcEntity.GetWeaponType();
					weaponLimitType = LearnViewNew.Instance.npcEntity.weaponLimitType;
				}
				if (storage != null)
				{
					Item item = storage.GetItem(0);
					if (item != null)
					{
						ItemEquip entry = ItemEquip.GetEntry(item.GetItemPro().itemId);
						if (entry != null && entry.subTypeId != (uint)weaponLimitType)
						{
							storage.EquipItem(item, bOn: false, -1, mbRemove: false, 0L);
							storage.RemoveItem(item, 1);
							item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetEquipItemWithEquipedId(item);
							if (item != null)
							{
								item.equipedNpcId = -1L;
							}
						}
					}
				}
				switch (weaponLimitType)
				{
				case ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_START:
					text = LocalString.title_wuqi + "·" + LocalString.sword;
					break;
				case ItemEquip.EQUIP_SUBTYPE.ES_DAO:
					text = LocalString.title_wuqi + "·" + LocalString.knife;
					break;
				case ItemEquip.EQUIP_SUBTYPE.ES_QIANG_GUN:
					text = LocalString.title_wuqi + "·" + LocalString.spear;
					break;
				case ItemEquip.EQUIP_SUBTYPE.ES_BO_JI:
					text = LocalString.title_wuqi + "·" + LocalString.fist;
					break;
				}
			}
			if (!AppGame.Instance.m_MobileTest)
			{
				textWeponType.SetLocalText(text);
			}
			horseTipGo.SetActivate(!LearnViewNew.Instance.isShowNpc);
			chengHaoTipGo.SetActivate(!LearnViewNew.Instance.isShowNpc);
			shiZhuangTipGo.SetActivate(!LearnViewNew.Instance.isShowNpc);
		}
		OnRefresh();
	}

	public void OnRefresh()
	{
		if (storage == null)
		{
			return;
		}
		equipItems = null;
		if (equipItems == null)
		{
			int count = m_ItemFixGrid.GetItemSlots().Count;
			equipItems = new List<UIItemData>();
			for (int i = 0; i < count; i++)
			{
				equipItems.Add(new AtrriPartItemData());
			}
			if (!canInteract)
			{
				foreach (UIItemSlot itemSlot in m_ItemFixGrid.GetItemSlots())
				{
					(itemSlot as AtrriPartItemSlot).EnableMouseHover();
				}
			}
		}
		List<Item> equipItemList = storage.GetEquipItemList();
		for (int j = 0; j < equipItemList.Count; j++)
		{
			Item item = equipItemList[j];
			int slot = item.GetSlot();
			if (slot >= 9 && slot < 12)
			{
				(equipItems[slot - 1] as AtrriPartItemData).m_Item = item;
			}
			else if (slot >= 0 && slot < equipItems.Count)
			{
				(equipItems[slot] as AtrriPartItemData).m_Item = item;
			}
		}
		m_ItemFixGrid.DataProvider = equipItems;
	}

	private void OnDestroy()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(onRefreshEquip));
	}

	public void CloseAllTog()
	{
	}

	public void OnChooseItem(UIItemSlot selected)
	{
		if (selected == null)
		{
			return;
		}
		AudioController.PlayBtn("system_renwudian");
		LearnViewNew.Instance.m_AttriAndBagView.attriPart.selectedEquipPart = true;
		ItemEquip.EQUIP_PART type = ItemEquip.EQUIP_PART.EP_NONE;
		ItemEquip.EQUIP_SUBTYPE subType = ItemEquip.EQUIP_SUBTYPE.ES_NONE;
		ItemPrototype._SUB_CLASS sUB_CLASS = ItemPrototype._SUB_CLASS.SC_WEAPON;
		int subtype = 0;
		switch (selected.nIndex)
		{
		case 0:
			sUB_CLASS = ItemPrototype._SUB_CLASS.SC_WEAPON;
			type = ItemEquip.EQUIP_PART.EP_WEAPON;
			subType = (isNpcInformation ? ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_COUNT : ((!LearnViewNew.Instance.isShowNpc) ? ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_COUNT : LearnViewNew.Instance.npcEntity.weaponLimitType));
			subtype = 0;
			break;
		case 1:
			sUB_CLASS = ItemPrototype._SUB_CLASS.SC_ARMOR;
			type = ItemEquip.EQUIP_PART.EP_ARMOR;
			subType = ItemEquip.EQUIP_SUBTYPE.ES_ARMOR_START;
			subtype = 1;
			break;
		case 2:
			sUB_CLASS = ItemPrototype._SUB_CLASS.SC_BELT;
			type = ItemEquip.EQUIP_PART.EP_ARMOR;
			subType = ItemEquip.EQUIP_SUBTYPE.ES_ARMOR_Belt;
			subtype = 1;
			break;
		case 3:
			sUB_CLASS = ItemPrototype._SUB_CLASS.SC_SHOE;
			type = ItemEquip.EQUIP_PART.EP_ARMOR;
			subType = ItemEquip.EQUIP_SUBTYPE.ES_ARMOR_Shoe;
			subtype = 1;
			break;
		case 4:
			sUB_CLASS = ItemPrototype._SUB_CLASS.SC_RING;
			type = ItemEquip.EQUIP_PART.EP_JEWELRY;
			subType = ItemEquip.EQUIP_SUBTYPE.ES_SHOU_SHI_START;
			subtype = 2;
			break;
		case 5:
			sUB_CLASS = ItemPrototype._SUB_CLASS.SC_NECKLACE;
			type = ItemEquip.EQUIP_PART.EP_JEWELRY;
			subType = ItemEquip.EQUIP_SUBTYPE.ES_SHOU_SHI_Necklace;
			subtype = 2;
			break;
		case 6:
			sUB_CLASS = ItemPrototype._SUB_CLASS.SC_PENDANT;
			type = ItemEquip.EQUIP_PART.EP_JEWELRY;
			subType = ItemEquip.EQUIP_SUBTYPE.ES_SHOU_SHI_Pendant;
			subtype = 2;
			break;
		case 7:
			sUB_CLASS = ItemPrototype._SUB_CLASS.SC_TRESURE;
			type = ItemEquip.EQUIP_PART.EP_JEWELRY;
			subType = ItemEquip.EQUIP_SUBTYPE.ES_SHOU_SHI_Treasure;
			subtype = 2;
			break;
		case 8:
			sUB_CLASS = ItemPrototype._SUB_CLASS.SC_MA;
			type = ItemEquip.EQUIP_PART.EP_MA;
			subType = ItemEquip.EQUIP_SUBTYPE.ES_MA;
			subtype = 3;
			break;
		case 9:
			sUB_CLASS = ItemPrototype._SUB_CLASS.SC_CHENGHAO;
			type = ItemEquip.EQUIP_PART.EP_CHENGHAO;
			subType = ItemEquip.EQUIP_SUBTYPE.ES_CHENGHAO;
			subtype = 3;
			break;
		case 10:
			sUB_CLASS = ItemPrototype._SUB_CLASS.SC_SHIZHUANG;
			type = ItemEquip.EQUIP_PART.EP_SHIZHUANG;
			subType = ItemEquip.EQUIP_SUBTYPE.ES_SHIZHUANG;
			subtype = 3;
			break;
		}
		MPEventArgs args = new MPEventArgs(MPETypes.ROLEVIEWSTORAGE);
		MPEventManager.Instance.AddNewEvent(args);
		BagTipView bagTipView = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_BAG_TIP_VIEW, "BagTipView") as BagTipView;
		bagTipView.HideEquipChoose(sUB_CLASS != ItemPrototype._SUB_CLASS.SC_WEAPON);
		bagTipView.HideItemDetailCompare(alwaysHideItemCompare: true);
		bagTipView.SetFiltrate(BagTipView.GetFiltrateByItemType(ItemPrototype._CLASS.C_EQUIP, sUB_CLASS), hasExtra: false, subtype);
		bagTipView.SetEquipChooseData(type, subType);
		Vector3 vector = AppGame.Instance.uiCamera.WorldToScreenPoint(PlayerAttriAndBagView.Instance.bagInAttriObj.GetComponent<RectTransform>().position);
		bagTipView.SetItemDetailLeft(left: true);
		if (isNpcInformation)
		{
			bagTipView.ShowBag(guid, (Vector2)vector, autoSelect: true);
			return;
		}
		bagTipView.ShowBag(WorldManager.Instance.m_PlayerEntity.guid, (Vector2)vector, autoSelect: true);
		if (AppGame.Instance.m_MobileTest)
		{
			bagTipView.SetContentCast(flag: false);
		}
	}

	private bool onRefreshEquip(MPEventArgs args)
	{
		if (args.Type == MPETypes.ITEMDETIALEQUIPUSEBTNCLICK || args.Type == MPETypes.On_REMOVE_ITEM)
		{
			OnRefresh();
		}
		return true;
	}
}
