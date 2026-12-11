using System;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class ShotcutExecuter : MonoSingleton<ShotcutExecuter>
{
	public ShotcutSlot[] shotcuts;

	public GameObject[] pageTips;

	public Toggle[] toggles;

	public GameObject obj_Items;

	public UIItemGrid ui_Grid;

	public Button btn_Close;

	public Button btn_page1;

	public Button btn_page2;

	public Button btn_switch;

	public Button btn_nextPage;

	private ItemStorage storage;

	private static readonly int UseableType = 4;

	private static readonly int DrugStart = 4;

	private static readonly int DrugEnd = 6;

	private static readonly int ProStart = 11;

	private static readonly int PropEnd = 11;

	public static readonly int Page = 2;

	public static readonly int CtnPerPage = 4;

	private int startType = DrugStart;

	private int endType = DrugEnd;

	private long[][] manager = new long[Page][];

	private int currentPage;

	private int currentSlot;

	public int selectedSlot;

	public ItemStorage PlayerStorage
	{
		get
		{
			if (storage == null)
			{
				storage = WorldManager.Instance.m_PlayerEntity.m_itemStorage;
			}
			return storage;
		}
	}

	public bool ShotcutOpen => obj_Items.activeSelf;

	public long[][] Manager
	{
		get
		{
			return manager;
		}
		set
		{
			manager = value;
			RefresSlotUI();
		}
	}

	public int Currentpage => currentPage;

	protected override void Awake()
	{
		base.Awake();
		for (int i = 0; i < manager.Length; i++)
		{
			manager[i] = new long[CtnPerPage];
		}
		btn_page1.onClick.AddListener(delegate
		{
			OnSwitchShotcutsBtnClick(0);
		});
		btn_page2.onClick.AddListener(delegate
		{
			OnSwitchShotcutsBtnClick(1);
		});
		if (btn_nextPage != null)
		{
			btn_nextPage.onClick.AddListener(OnSwitchShotcuts);
		}
	}

	private void Start()
	{
		btn_Close.onClick.AddListener(CloseObjItem);
		for (int i = 0; i < toggles.Length; i++)
		{
			toggles[i].onValueChanged.RemoveAllListeners();
			toggles[i].onValueChanged.AddListener(OnToggleClick);
		}
		SetKeyTexts();
		SetSlotIndex();
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
	}

	public void ManagerUpdate()
	{
		MainViewSettings x_Instance = MainViewSettings.X_Instance;
		if ((object)x_Instance == null || x_Instance.curUIOtherType != CurUIOtherType.Nomal)
		{
			return;
		}
		MainViewSettings x_Instance2 = MainViewSettings.X_Instance;
		if ((object)x_Instance2 != null && x_Instance2.curUIType.Count > 0)
		{
			return;
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.SwitchPropfast) || (WorldManager.Instance.IsEnabledMainShouBing() && WorldManager.Instance.m_PlayerInputAction.Main.QieHuanDaoJu.WasPerformedThisFrame()))
		{
			if (MainView.instance.CheckMouseState(MouseScrollState.NPCSelection) && WorldManager.Instance.IsEnabledMainShouBing())
			{
				MainView.instance.MoveSelectInteractUp();
			}
			else
			{
				OnSwitchShotcuts();
			}
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.Propfast1) || (WorldManager.Instance.IsEnabledMainShouBing() && WorldManager.Instance.m_PlayerInputAction.Main.DaoJu1.WasPerformedThisFrame()))
		{
			OnUseItem(0);
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.Propfast2) || (WorldManager.Instance.IsEnabledMainShouBing() && WorldManager.Instance.m_PlayerInputAction.Main.DaoJu2.WasPerformedThisFrame()))
		{
			OnUseItem(1);
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.Propfast3))
		{
			OnUseItem(2);
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.Propfast4))
		{
			OnUseItem(3);
		}
		SetKeyTexts();
	}

	public void OnSwitchShotcuts()
	{
		AudioController.PlayBtn("system_tongyongdj");
		currentPage++;
		if (currentPage >= Page)
		{
			currentPage = 0;
		}
		SetPageTip();
		RefresSlotUI();
		SetSlotAmount();
	}

	public void OnSwitchShotcutsBtnClick(int index)
	{
		AudioController.PlayBtn("system_tongyongdj");
		currentPage = index;
		if (currentPage >= Page)
		{
			currentPage = 0;
		}
		SetPageTip();
		RefresSlotUI();
		SetSlotAmount();
	}

	public void SetKeyTexts()
	{
		shotcuts[0].SetKeyText(KeyValue.Propfast1);
		shotcuts[1].SetKeyText(KeyValue.Propfast2);
		shotcuts[2].SetKeyText(KeyValue.Propfast3);
		shotcuts[3].SetKeyText(KeyValue.Propfast4);
	}

	private bool OnMPEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.Switch_Rein)
		{
			SetKeyTexts();
		}
		return true;
	}

	public void OnUseItem(int index)
	{
		AudioController.PlayBtn("system_tongyongdj");
		shotcuts[index].OnUseItem();
	}

	public void OnSlotButtonClick(int slotIndex)
	{
		if (currentSlot == slotIndex)
		{
			obj_Items.SetActive(!obj_Items.activeSelf);
			if (obj_Items.activeSelf)
			{
				currentSlot = slotIndex;
				toggles[0]?.onValueChanged.Invoke(arg0: true);
			}
			else
			{
				currentSlot = -1;
			}
		}
		else
		{
			currentSlot = slotIndex;
			if (currentSlot == -1)
			{
				obj_Items.SetActive(value: false);
			}
			else if (!obj_Items.activeSelf)
			{
				toggles[0]?.onValueChanged.Invoke(arg0: true);
				obj_Items.SetActive(value: true);
			}
		}
		for (int i = 0; i < shotcuts.Length; i++)
		{
			shotcuts[i].SetSelected(currentSlot);
		}
	}

	public void RefreshItemList()
	{
		List<UIItemData> list = new List<UIItemData>();
		for (int i = startType; i <= endType; i++)
		{
			List<UIItemData> itemByType = PlayerStorage.GetItemByType(UseableType, i);
			for (int j = 0; j < itemByType.Count; j++)
			{
				list.Add(itemByType[j]);
			}
		}
		ui_Grid.DataProvider = list;
	}

	public void RefresSlotUI()
	{
		for (int i = 0; i < manager.Length; i++)
		{
			if (manager[i] == null)
			{
				continue;
			}
			for (int j = 0; j < manager[i].Length; j++)
			{
				long num = manager[i][j];
				int num2 = ((num > 0) ? PlayerStorage.GetItemCount(num, IncEqu: false) : 0);
				num = ((num2 <= 0) ? 0 : num);
				if (num == 0L)
				{
					manager[i][j] = 0L;
				}
				if (i == Currentpage)
				{
					shotcuts[j].RefreshUI(num, num2);
				}
			}
		}
	}

	[Obsolete("背包使用不影响格子", true)]
	public void UseItemInBag(int itemid)
	{
		for (int i = 0; i < manager.Length; i++)
		{
			for (int j = 0; j < manager[i].Length; j++)
			{
				if (manager[i][j] == itemid)
				{
					shotcuts[j].UseItem();
				}
			}
		}
	}

	public void EquipItem(long itemid)
	{
		EquipItem(currentPage, currentSlot, itemid);
	}

	public void EquipItem(int indexI, int indexJ, long itemid)
	{
		bool flag = false;
		for (int i = 0; i < manager.Length; i++)
		{
			for (int j = 0; j < manager[i].Length; j++)
			{
				if (manager[i][j] == itemid)
				{
					manager[i][j] = 0L;
					if (i == indexI && j == indexJ)
					{
						flag = true;
					}
				}
			}
		}
		if (!flag)
		{
			manager[indexI][indexJ] = itemid;
		}
		RefresSlotUI();
		RefreshItemList();
	}

	public void CheckAndUnEquiped(long itemid)
	{
		for (int i = 0; i < manager.Length; i++)
		{
			for (int j = 0; j < manager[i].Length; j++)
			{
				if (manager[i][j] == itemid)
				{
					manager[i][j] = 0L;
				}
			}
		}
		RefresSlotUI();
	}

	public bool CheckIsEquped(long itemid)
	{
		bool result = false;
		for (int i = 0; i < manager.Length; i++)
		{
			for (int j = 0; j < manager[i].Length; j++)
			{
				if (manager[i][j] == itemid)
				{
					result = true;
				}
			}
		}
		return result;
	}

	private void SetPageTip()
	{
		for (int i = 0; i < pageTips.Length; i++)
		{
			pageTips[i].SetActive(value: false);
		}
		pageTips[currentPage].SetActive(value: true);
	}

	private void SetSlotIndex()
	{
		for (int i = 0; i < shotcuts.Length; i++)
		{
			shotcuts[i].SlotIndex = i;
		}
	}

	public bool IsCurrentItemSelected(long itemid)
	{
		for (int i = 0; i < manager.Length; i++)
		{
			for (int j = 0; j < manager[i].Length; j++)
			{
				if (manager[i][j] == itemid)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void CloseObjItem()
	{
		OnSlotButtonClick(-1);
	}

	private void OnToggleClick(bool isOn)
	{
		for (int i = 0; i < toggles.Length; i++)
		{
			if (toggles[i].isOn)
			{
				switch (i)
				{
				case 0:
					startType = DrugStart;
					endType = DrugEnd;
					break;
				case 1:
					startType = ProStart;
					endType = PropEnd;
					break;
				}
			}
		}
		RefreshItemList();
	}

	private void SetSlotAmount()
	{
		for (int i = 0; i < shotcuts.Length; i++)
		{
			shotcuts[i].UpdateCoolFillAmount();
		}
	}

	public void Save(JsonWriterWrap jsonData)
	{
		JsonWriterWrap jsonWriterWrap = jsonData.NewJsonData("shotcut");
		jsonWriterWrap.WriteObjectStart();
		for (int i = 0; i < manager.Length; i++)
		{
			JsonWriterWrap jsonWriterWrap2 = jsonWriterWrap.NewJsonData(i.ToString());
			jsonWriterWrap2.WriteObjectStart();
			for (int j = 0; j < manager[i].Length; j++)
			{
				jsonWriterWrap2.WriteProperty(j.ToString(), manager[i][j]);
			}
			jsonWriterWrap2.WriteEndObject();
		}
		jsonWriterWrap.WriteEndObject();
	}

	public void Load()
	{
		if (Singleton<ShotcutJsonLoadHelper>.Instance.manager != null)
		{
			manager = Singleton<ShotcutJsonLoadHelper>.Instance.manager;
		}
		CloseObjItem();
		SetSlotIndex();
		SetPageTip();
		RefresSlotUI();
	}

	public void OnEnable()
	{
		RefresSlotUI();
	}

	private void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
	}
}
