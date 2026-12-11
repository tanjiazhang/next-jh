using System;
using System.Collections;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class UnitInfoDetailItemSlotNew : UIItemSlot
{
	public UnitInfoItemData itemData;

	public UIItemGrid gridEquip;

	public Text[] attValue;

	public Text[] valuePianxiang = new Text[5];

	public Text txtName;

	private List<UIItemData> m_equipItemList = new List<UIItemData>();

	private List<UIItemData> m_attrLst = new List<UIItemData>();

	public RawImage rttImage;

	public GameObject gbTaoluPart;

	public GameObject gbXinfaPart;

	public Transform xinfaEyePos;

	public GameObject gbBagPart;

	public ToggleEx togTaolu;

	public ToggleEx togXinfa;

	public ToggleEx togBag;

	public Text txtJingTongValue;

	public UIItemGrid gridSpell;

	public UIItemGrid gridXinfa;

	public UIItemGrid gridBag;

	public UIItemGrid gridUnEquip;

	public GameObject gbEquip;

	public GameObject gbUnEquip;

	private List<UIItemData> m_NotEquipItemList = new List<UIItemData>();

	private NpcEntity m_Entity => WorldManager.Instance.GetEntity(itemData.guid) as NpcEntity;

	protected override void Awake()
	{
		base.Awake();
		gbTaoluPart.SetActive(value: false);
		gbXinfaPart.SetActive(value: false);
		gbBagPart.SetActive(value: false);
		gbEquip.SetActive(value: false);
		gridEquip._OnSelect = null;
		UIItemGrid uIItemGrid = gridEquip;
		uIItemGrid._OnSelect = (UIItemGrid.OnSelect)Delegate.Combine(uIItemGrid._OnSelect, new UIItemGrid.OnSelect(EquipChangeSelect));
		gridEquip.AutoSelect = false;
		gridUnEquip._OnSelect = null;
		UIItemGrid uIItemGrid2 = gridUnEquip;
		uIItemGrid2._OnSelect = (UIItemGrid.OnSelect)Delegate.Combine(uIItemGrid2._OnSelect, new UIItemGrid.OnSelect(UnEquipChangeSelect));
		gridUnEquip.AutoSelect = false;
	}

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<UnitInfoItemData>();
		if (itemData == null)
		{
			return;
		}
		if (m_Entity == null)
		{
			DebugManager.ExDebugLogError("m_Entity is null！！！");
		}
		if (txtName != null)
		{
			if (WorldManager.Instance.IsPlayer(itemData.guid))
			{
				txtName.text = WorldManager.Instance.m_PlayerEntity.m_name;
			}
			else
			{
				txtName.text = NpcPrototype.GetNameStr(itemData.guid);
			}
		}
		if (rttImage != null)
		{
			int modelId = ((!WorldManager.Instance.IsPlayer(itemData.guid)) ? (WorldManager.Instance.GetEntity(itemData.guid) as NpcEntity).m_NpcPrototypeBase.modelid : 0);
			UnitInfoListView unitInfoListView = FormManager.Instance.Find("UnitInfoListView") as UnitInfoListView;
			if (unitInfoListView != null)
			{
				RTTManager.Instance.DrawImage(unitInfoListView, rttImage, modelId, nIndex);
			}
		}
		ShowGridAttri();
		ShowEquipedItem();
		togBag.gameObject.SetActive(HasBagItems());
		togTaolu.group.SetAllToggleExsOff();
		togTaolu.isOn = true;
	}

	private bool HasBagItems()
	{
		if (m_Entity == null)
		{
			return false;
		}
		new List<UIItemData>();
		return m_Entity.m_itemStorage.GetAllItems(IncEqu: false).Count > 0;
	}

	public void OnShowBagPart()
	{
		if (itemData == null || !togBag.isOn || m_Entity == null)
		{
			return;
		}
		CloseSpellTip();
		gbTaoluPart.SetActive(value: false);
		gbXinfaPart.SetActive(value: false);
		gbBagPart.SetActive(value: true);
		List<UIItemData> list = new List<UIItemData>();
		list = m_Entity.m_itemStorage.GetAllItems(IncEqu: false);
		int constraintCount = gridBag.GetComponent<GridLayoutGroup>().constraintCount;
		int maxViewCount = gridBag.maxViewCount;
		int num = constraintCount * maxViewCount;
		if (list.Count < num)
		{
			for (int i = list.Count; i < num; i++)
			{
				Item item = new Item();
				list.Add(item);
			}
		}
		gridBag.DataProvider = list;
	}

	public void OnShowTaoluPart()
	{
	}

	public void OnShowAttriDetail()
	{
		CloseSpellTip();
		MainUILayer.Instance.PushForm("AttriDetailView");
	}

	private void OnShowEye()
	{
		if (m_Entity != null)
		{
			StartCoroutine(ShowEyeRoutine());
		}
	}

	private IEnumerator ShowEyeRoutine()
	{
		SpellTip tips = HintUILayer.Instance.PushForm("SpellTip") as SpellTip;
		yield return null;
		if (!(xinfaEyePos == null))
		{
			tips.ShowEye(itemData.guid, xinfaEyePos.position);
		}
	}

	private void ShowGridAttri()
	{
	}

	private void ShowEquipedItem()
	{
		if (itemData != null && m_Entity != null)
		{
			int itemSlotIndex = 0;
			if (gridEquip.SelectItem != null)
			{
				itemSlotIndex = gridEquip.SelectItem.nIndex;
			}
			m_equipItemList.Clear();
			for (int i = 0; i <= 11; i++)
			{
				EquipedItemData equipedItemData = new EquipedItemData();
				Item item = m_Entity.m_itemStorage.GetItem(i);
				equipedItemData.guid = m_Entity.guid;
				equipedItemData.item = item;
				m_equipItemList.Add(equipedItemData);
			}
			gridEquip.DataProvider = m_equipItemList;
			gridEquip.SelectItemSlot(itemSlotIndex);
		}
	}

	private void CloseSpellTip()
	{
		SpellTip spellTip = HintUILayer.Instance.GetFormFromStack(FormType.FORM_TYPE_SPELL_TIP) as SpellTip;
		if (spellTip != null && !spellTip.IsClosed())
		{
			SpellTip.Instance.OnClickClose();
		}
	}

	private void EquipChangeSelect(UIItemSlot selected)
	{
		OnCloseTips();
		if (selected != null)
		{
			EquipItemSlot equipItemSlot = selected as EquipItemSlot;
			if (!(equipItemSlot == null))
			{
				gbEquip.SetActive(value: true);
				RefreshUnEquip(equipItemSlot.part);
			}
		}
	}

	private void RefreshUnEquip(ItemEquip.EQUIP_PART equipPartType)
	{
		m_NotEquipItemList.Clear();
		ItemStorage itemStorage = WorldManager.Instance.m_PlayerEntity.m_itemStorage;
		for (int i = itemStorage.SubSlotBagBegin; i < itemStorage.SlotCount; i++)
		{
			Item item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItem(i);
			if (item != null && item.GetEquip() != null && (long)item.GetItemPro().type == 1 && item.GetEquip().partTypeId == (uint)equipPartType)
			{
				if (!WorldManager.Instance.IsPlayer(m_Entity.guid))
				{
					_ = item.GetItemPro().subType;
					_ = 1;
				}
				m_NotEquipItemList.Add(item);
			}
		}
		gbUnEquip.gameObject.SetActive(value: true);
		gridUnEquip.DataProvider = m_NotEquipItemList;
		int maxViewCount = gridUnEquip.maxViewCount;
		if (m_NotEquipItemList.Count < maxViewCount)
		{
			for (int j = m_NotEquipItemList.Count; j < maxViewCount; j++)
			{
				Item item2 = null;
				m_NotEquipItemList.Add(item2);
			}
		}
		gridUnEquip.AutoSelect = false;
		gridUnEquip.DataProvider = m_NotEquipItemList;
	}

	public void UnEquipChangeSelect(UIItemSlot selected)
	{
		if (selected == null)
		{
			return;
		}
		Item item = selected.GetItemData<Item>();
		if (item == null || item.GetEquip() == null || item.GetSlot() < 12)
		{
			return;
		}
		ItemNotEquipedItemSlot itemNotEquipedItemSlot = selected as ItemNotEquipedItemSlot;
		if (!(itemNotEquipedItemSlot == null))
		{
			if (!itemNotEquipedItemSlot.canEquiped)
			{
				HintUILayer.Instance.PopMsgBox(LocalString.cantequip);
			}
			else if (m_Entity.m_itemStorage.EquipItem(item, bOn: true, (int)WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetEquipSlotByPart((ItemEquip.EQUIP_PART)item.GetEquip().partTypeId), mbRemove: false, WorldManager.Instance.m_PlayerEntity.guid))
			{
				_ = gridEquip.SelectItem.nIndex;
				ShowEquipedItem();
				RefreshUnEquip((ItemEquip.EQUIP_PART)item.GetEquip().partTypeId);
			}
		}
	}

	public void OnClickUnEquip()
	{
		OnCloseTips();
		if (gridEquip.SelectItem != null)
		{
			Item item = gridEquip.SelectItem.GetComponentInChildren<EquipItemSlot>().m_item;
			if (item != null)
			{
				m_Entity.m_itemStorage.EquipItem(item, bOn: false, -1, mbRemove: false, 0L);
				int selectIndex = gridEquip.SelectItem.nIndex;
				gridEquip.SelectIndex = selectIndex;
				ShowEquipedItem();
			}
		}
	}

	private void OnCloseTips()
	{
		CloseSpellTip();
	}

	public void OnClickCloseEquip()
	{
		OnCloseTips();
		gbEquip.SetActive(value: false);
	}
}
