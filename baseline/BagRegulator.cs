using System;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class BagRegulator : MonoBehaviour
{
	public enum ViewType
	{
		PlayerStorage,
		NpcStorage,
		WashAndIntensify,
		QuickItems,
		Present
	}

	private static BagRegulator _instance;

	[SerializeField]
	private BagItemUI[] itemUIs;

	[SerializeField]
	private Toggle[] togs_Select;

	[SerializeField]
	private ViewType viewType;

	[SerializeField]
	private GameObject go_Noitems;

	[SerializeField]
	private Scrollbar bar_Vertical;

	[SerializeField]
	private ToggleGroup tg_Select;

	private uint scrollSpeed = 4u;

	private int lastSelectTog = -1;

	private ItemStorage storage;

	private List<UIItemData>[] typeItems;

	private List<UIItemData> datas;

	public UIItemData selectedItem;

	private bool scrollable;

	private bool barValueChange;

	private Toggle[] togs_ActiveSelect;

	private int[] dataOnShow;

	private int oldDataCount;

	private Vector2 firstTouch = Vector2.zero;

	private Vector2 secondTouch = Vector2.zero;

	[SerializeField]
	private bool useMouseDragScroll;

	[SerializeField]
	private bool useNewUI;

	private StoragePart parent;

	public bool setChoose = true;

	public static BagRegulator Instance => _instance;

	public ViewType OpenViewType => viewType;

	private void Awake()
	{
		if (!useNewUI)
		{
			if (_instance != null)
			{
				UnityEngine.Object.Destroy(this);
			}
			_instance = this;
		}
		bar_Vertical.onValueChanged.AddListener(OnBarValueChange);
		List<Toggle> list = new List<Toggle>();
		for (int i = 0; i < togs_Select.Length; i++)
		{
			if (togs_Select[i].gameObject.activeSelf)
			{
				list.Add(togs_Select[i]);
			}
		}
		togs_ActiveSelect = list.ToArray();
		for (int j = 0; j < togs_ActiveSelect.Length; j++)
		{
			togs_ActiveSelect[j].onValueChanged.RemoveAllListeners();
			togs_ActiveSelect[j].onValueChanged.AddListener(OnSelectTogValueChange);
		}
		dataOnShow = new int[itemUIs.Length];
		scrollSpeed = ((scrollSpeed == 0) ? 1u : scrollSpeed);
		setAllActive();
	}

	private void OnEnable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(onMPEventHandler));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(onMPEventHandler));
		setAllActive();
	}

	private void OnDestroy()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(onMPEventHandler));
	}

	private bool onMPEventHandler(MPEventArgs args)
	{
		_ = args.Type;
		_ = 87;
		return true;
	}

	private void Update()
	{
		barValueChange = false;
		if (!RectTransformUtility.RectangleContainsScreenPoint(base.transform as RectTransform, Input.mousePosition))
		{
			return;
		}
		if (scrollable)
		{
			if (Input.mouseScrollDelta.y > 0f)
			{
				for (int i = 0; i < scrollSpeed; i++)
				{
					OnScrollDown();
				}
			}
			else if (Input.mouseScrollDelta.y < 0f)
			{
				for (int j = 0; j < scrollSpeed; j++)
				{
					OnScrollUp();
				}
			}
		}
		if (!useMouseDragScroll)
		{
			return;
		}
		if (Input.GetMouseButtonDown(0))
		{
			firstTouch = Input.mousePosition;
		}
		if (Input.GetMouseButton(0))
		{
			secondTouch = Input.mousePosition;
			if (secondTouch.y < firstTouch.y)
			{
				OnScrollDown();
			}
			else if (secondTouch.y > firstTouch.y)
			{
				OnScrollUp();
			}
			firstTouch = secondTouch;
		}
	}

	public void InitStorage(ItemStorage storage, StoragePart parent = null)
	{
		if (storage != null)
		{
			base.gameObject.SetActivate(active: true);
			this.parent = parent;
			this.storage = storage;
			lastSelectTog = 0;
			oldDataCount = 0;
			ResetData();
		}
	}

	public void ResetData()
	{
		selectedItem = null;
		if (!useNewUI && togs_ActiveSelect == null)
		{
			return;
		}
		if (useNewUI)
		{
			togs_ActiveSelect = togs_Select;
		}
		typeItems = new List<UIItemData>[togs_ActiveSelect.Length];
		if (GameSaving.Instance.bagAutoTidy)
		{
			storage.Tidy();
		}
		List<UIItemData> list = ((viewType == ViewType.Present) ? storage.GetPresentItems() : storage.GetAllItems(IncEqu: true));
		for (int i = 0; i < togs_ActiveSelect.Length; i++)
		{
			typeItems[i] = new List<UIItemData>();
			switch (togs_ActiveSelect[i].name)
			{
			case "all":
				foreach (Item item12 in list)
				{
					typeItems[i].Add(item12);
				}
				break;
			case "wuqi":
				foreach (Item item13 in list)
				{
					ItemPrototype itemPrototype = ItemPrototype.mTemplateList[item13.m_pProtoId];
					if (itemPrototype.type != 1 || itemPrototype.subType != 1)
					{
						continue;
					}
					if (parent == null)
					{
						typeItems[i].Add(item13);
					}
					else if (parent.chooseSubType != ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_COUNT)
					{
						if (item13.GetEquip().subTypeId == (uint)parent.chooseSubType)
						{
							typeItems[i].Add(item13);
						}
					}
					else
					{
						typeItems[i].Add(item13);
					}
				}
				break;
			case "fangju":
				foreach (Item item14 in list)
				{
					ItemPrototype itemPrototype = ItemPrototype.mTemplateList[item14.m_pProtoId];
					if (itemPrototype.type != 1 || (long)itemPrototype.subType <= 1L || (long)itemPrototype.subType > 4L)
					{
						continue;
					}
					if (PlayerAttriAndBagView.IsInitialized())
					{
						if (PlayerAttriAndBagView.Instance.ShowAttriPart)
						{
							if (itemPrototype.subType == (uint)PlayerAttriAndBagView.Instance.attriPart.equipPart.equipSubType)
							{
								typeItems[i].Add(item14);
							}
						}
						else if (parent.chooseSubType != ItemEquip.EQUIP_SUBTYPE.ES_ARMOR_COUNT)
						{
							if (item14.GetEquip().subTypeId == (uint)parent.chooseSubType)
							{
								typeItems[i].Add(item14);
							}
						}
						else
						{
							typeItems[i].Add(item14);
						}
					}
					else
					{
						typeItems[i].Add(item14);
					}
				}
				break;
			case "peishi":
				foreach (Item item15 in list)
				{
					ItemPrototype itemPrototype = ItemPrototype.mTemplateList[item15.m_pProtoId];
					if (itemPrototype.type != 1 || itemPrototype.subType < 5 || itemPrototype.subType > 8)
					{
						continue;
					}
					if (PlayerAttriAndBagView.IsInitialized())
					{
						if (PlayerAttriAndBagView.Instance.ShowAttriPart)
						{
							if (itemPrototype.subType == (uint)PlayerAttriAndBagView.Instance.attriPart.equipPart.equipSubType)
							{
								typeItems[i].Add(item15);
							}
						}
						else if (parent.chooseSubType != ItemEquip.EQUIP_SUBTYPE.ES_SHOU_SHI_COUNT)
						{
							if (item15.GetEquip().subTypeId == (uint)parent.chooseSubType)
							{
								typeItems[i].Add(item15);
							}
						}
						else
						{
							typeItems[i].Add(item15);
						}
					}
					else
					{
						typeItems[i].Add(item15);
					}
				}
				break;
			case "yao":
				switch (viewType)
				{
				case ViewType.PlayerStorage:
				case ViewType.NpcStorage:
				case ViewType.WashAndIntensify:
				case ViewType.QuickItems:
					foreach (Item item16 in list)
					{
						ItemPrototype itemPrototype = ItemPrototype.mTemplateList[item16.m_pProtoId];
						if (itemPrototype.type == 4 && itemPrototype.subType <= 6 && itemPrototype.subType != 3)
						{
							typeItems[i].Add(item16);
						}
					}
					break;
				case ViewType.Present:
					foreach (Item item17 in list)
					{
						if ((item17.Proto_NOS().type == 4 && item17.Proto_NOS().subType > 3 && item17.Proto_NOS().subType <= 6) || item17.Proto_NOS().subType == 9 || item17.Proto_NOS().subType == 1)
						{
							typeItems[i].Add(item17);
						}
					}
					break;
				}
				break;
			case "cailiao":
				foreach (Item item18 in list)
				{
					ItemPrototype itemPrototype = ItemPrototype.mTemplateList[item18.m_pProtoId];
					if (itemPrototype.type == 3)
					{
						typeItems[i].Add(item18);
					}
				}
				break;
			case "daoju":
				foreach (Item item19 in list)
				{
					ItemPrototype itemPrototype = ItemPrototype.mTemplateList[item19.m_pProtoId];
					if (itemPrototype.type == 4 && itemPrototype.subType > 6 && itemPrototype.subType != 15 && itemPrototype.subType != 8 && itemPrototype.subType != 16 && itemPrototype.subType != 9)
					{
						typeItems[i].Add(item19);
					}
				}
				break;
			case "miji":
				switch (viewType)
				{
				case ViewType.PlayerStorage:
				case ViewType.NpcStorage:
				case ViewType.WashAndIntensify:
				case ViewType.QuickItems:
					foreach (Item item20 in list)
					{
						ItemPrototype itemPrototype = ItemPrototype.mTemplateList[item20.m_pProtoId];
						if (itemPrototype.type == 4 && (itemPrototype.subType == 15 || itemPrototype.subType == 8 || itemPrototype.subType == 16))
						{
							typeItems[i].Add(item20);
						}
					}
					break;
				case ViewType.Present:
					foreach (Item item21 in list)
					{
						if ((item21.Proto_NOS().type == 4 && item21.Proto_NOS().subType == 8) || item21.Proto_NOS().subType == 9)
						{
							typeItems[i].Add(item21);
						}
					}
					break;
				}
				break;
			case "renwudaoju":
				foreach (Item item22 in list)
				{
					ItemPrototype itemPrototype = ItemPrototype.mTemplateList[item22.m_pProtoId];
					if (itemPrototype.type == 2)
					{
						typeItems[i].Add(item22);
					}
				}
				break;
			case "liwu":
				foreach (Item item23 in list)
				{
					ItemPrototype itemPrototype = ItemPrototype.mTemplateList[item23.m_pProtoId];
					if (itemPrototype.type == 4 && (itemPrototype.subType == 3 || itemPrototype.subType == 9))
					{
						typeItems[i].Add(item23);
					}
				}
				break;
			}
		}
		ChangeSelectTog(lastSelectTog);
	}

	private void ChangeSelectTog(int select)
	{
		if (select < 0 || select >= togs_ActiveSelect.Length)
		{
			return;
		}
		tg_Select.allowSwitchOff = true;
		for (int i = 0; i < togs_Select.Length; i++)
		{
			togs_Select[i].isOn = false;
		}
		togs_Select[select].isOn = true;
		tg_Select.allowSwitchOff = false;
		if (!useNewUI)
		{
			return;
		}
		int num = 0;
		for (int j = 0; j < togs_Select.Length; j++)
		{
			if (togs_Select[j].gameObject.activeSelf)
			{
				num++;
			}
		}
		if (num == 1)
		{
			OnSelectTogValueChange(isOn: true);
		}
	}

	private void OnSelectTogValueChange(bool isOn)
	{
		if (!isOn)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < togs_ActiveSelect.Length; i++)
		{
			if (togs_ActiveSelect[i].isOn)
			{
				num = i;
				break;
			}
		}
		selectedItem = null;
		if (num > -1)
		{
			setChoose = lastSelectTog != num;
			lastSelectTog = num;
			datas = typeItems[num];
			if (useNewUI && datas.Count > 0 && PlayerAttriAndBagView.IsInitialized())
			{
				selectedItem = datas[0];
			}
			else
			{
				PlayerAttriAndBagView.IsInitialized();
			}
			int divergence = datas.Count - oldDataCount;
			if (oldDataCount == 0)
			{
				divergence = 0;
			}
			oldDataCount = datas.Count;
			scrollable = datas.Count > itemUIs.Length;
			go_Noitems.SetActive(datas.Count <= 0);
			bar_Vertical.size = Mathf.Clamp((float)itemUIs.Length / (float)datas.Count, 0f, 1f);
			if (useNewUI)
			{
				divergence = 0;
				for (int j = 0; j < dataOnShow.Length; j++)
				{
					dataOnShow[j] = 0;
				}
			}
			ResetShow(divergence);
			if (parent != null && setChoose)
			{
				parent.ChangeChoose(togs_ActiveSelect[num].name);
				setChoose = false;
				MPEventArgs e = new MPEventArgs(MPETypes.ONBAGTOGGLECLICK);
				if (datas.Count > 0)
				{
					e.Params.Add(datas[0]);
				}
				MPEventManager.Instance.AddNewEvent(e);
			}
		}
		switch (viewType)
		{
		case ViewType.PlayerStorage:
			if (!useNewUI)
			{
				BagPartViewNew.Instance?.ShowItem(null);
			}
			break;
		case ViewType.NpcStorage:
		case ViewType.WashAndIntensify:
		case ViewType.QuickItems:
		case ViewType.Present:
			break;
		}
	}

	public void OnItemClicked(UIItemData data)
	{
		if (selectedItem == null || selectedItem != data)
		{
			selectedItem = data;
		}
		else if (selectedItem == data)
		{
			selectedItem = null;
		}
		for (int i = 0; i < itemUIs.Length; i++)
		{
			itemUIs[i].Selected = selectedItem == data;
			itemUIs[i].SetSelect = false;
		}
		switch (viewType)
		{
		case ViewType.PlayerStorage:
			if (!useNewUI)
			{
				BagPartViewNew.Instance?.ShowItem(selectedItem);
			}
			break;
		case ViewType.NpcStorage:
		{
			MPEventArgs e = new MPEventArgs(MPETypes.PointerEnterToShowItemDetail);
			e.Params.Add(selectedItem);
			MPEventManager.Instance.AddNewEvent(e);
			break;
		}
		case ViewType.WashAndIntensify:
		case ViewType.QuickItems:
		case ViewType.Present:
			break;
		}
	}

	private void OnBarValueChange(float proportion)
	{
		barValueChange = true;
		SetShowItemByBarValue(proportion);
	}

	private void OnScrollUp()
	{
		if (dataOnShow[itemUIs.Length - 1] < datas.Count - 1)
		{
			for (int i = 0; i < dataOnShow.Length; i++)
			{
				dataOnShow[i]++;
			}
			if (!barValueChange)
			{
				SetBarHandlerPos();
			}
			Refresh();
		}
	}

	private void OnScrollDown()
	{
		if (dataOnShow[0] > 0)
		{
			for (int i = 0; i < dataOnShow.Length; i++)
			{
				dataOnShow[i]--;
			}
			if (!barValueChange)
			{
				SetBarHandlerPos();
			}
			Refresh();
		}
	}

	private void Refresh()
	{
		for (int i = 0; i < dataOnShow.Length; i++)
		{
			int num = dataOnShow[i];
			UIItemData data = null;
			if (num < datas.Count)
			{
				data = datas[num];
			}
			itemUIs[i].Refresh(data);
		}
	}

	private void ResetShow(int divergence = 0)
	{
		int num = dataOnShow[0] + divergence;
		if (num < 0)
		{
			num = 0;
		}
		int num2 = 0;
		while (num2 < itemUIs.Length)
		{
			dataOnShow[num2++] = num++;
		}
		if (!barValueChange)
		{
			SetBarHandlerPos();
		}
		Refresh();
	}

	private void SetBarHandlerPos()
	{
		if (datas.Count > 0)
		{
			bar_Vertical.onValueChanged.RemoveAllListeners();
			bar_Vertical.value = ((datas.Count > itemUIs.Length) ? ((float)dataOnShow[0] / (float)(datas.Count - itemUIs.Length)) : 1f);
			bar_Vertical.onValueChanged.AddListener(OnBarValueChange);
		}
	}

	private void SetShowItemByBarValue(float barvalue)
	{
		int num = (int)((float)(datas.Count - itemUIs.Length) * barvalue);
		int num2 = 0;
		while (num2 < itemUIs.Length)
		{
			dataOnShow[num2++] = num++;
		}
		Refresh();
	}

	public void SetTogActive(ItemPrototype._CLASS type, ItemPrototype._SUB_CLASS subType)
	{
		if (parent == null)
		{
			setAllActive();
			return;
		}
		for (int i = 0; i < togs_Select.Length; i++)
		{
			togs_Select[i].SetActivate(active: false);
		}
		switch (type)
		{
		case ItemPrototype._CLASS.C_EQUIP:
			switch (subType)
			{
			case ItemPrototype._SUB_CLASS.SC_WEAPON:
				lastSelectTog = 1;
				break;
			case ItemPrototype._SUB_CLASS.SC_ARMOR:
			case ItemPrototype._SUB_CLASS.SC_SHOE:
			case ItemPrototype._SUB_CLASS.SC_BELT:
				lastSelectTog = 2;
				break;
			case ItemPrototype._SUB_CLASS.SC_RING:
			case ItemPrototype._SUB_CLASS.SC_NECKLACE:
			case ItemPrototype._SUB_CLASS.SC_PENDANT:
			case ItemPrototype._SUB_CLASS.SC_TRESURE:
				lastSelectTog = 3;
				break;
			}
			break;
		case ItemPrototype._CLASS.C_USEABLE:
			if (subType == ItemPrototype._SUB_CLASS.SC_WEAPON || (uint)(subType - 4) <= 2u)
			{
				lastSelectTog = 4;
			}
			break;
		}
		togs_Select[lastSelectTog].SetActivate(active: true);
		if (parent != null)
		{
			parent.SetActivateWeaponChoose(lastSelectTog == 1);
		}
		ResetData();
	}

	private void setAllActive()
	{
		for (int i = 0; i < togs_Select.Length; i++)
		{
			togs_Select[i].SetActivate(active: true);
		}
	}
}
