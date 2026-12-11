using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BagView_mobile : Form
{
	public static BagView_mobile Instance;

	public RecruitedTeamPartView team;

	public Button btn_close;

	public Button btn_hide;

	public Button btn_filter;

	public Toggle hideToggle;

	public TextMeshProUGUI txt_PlayerMoney;

	public List<Toggle> m_Toggles;

	public RectTransform BagSelectNew;

	public RectTransform BagSelectPrefabNew;

	public TMP_Dropdown dropdown_BagSort;

	public TMP_Dropdown dropdown_BagLevel;

	public ItemDetailView m_ItemDetailView0;

	public TMP_InputField m_InputField;

	public Button btn_Find;

	public TextMeshProUGUI m_levelText;

	public RoleBagItemListAdapter m_RoleBagItemListAdapter_Big;

	public RoleBagItemListAdapter m_RoleBagItemListAdapter_Small;

	public RectTransform line;

	public RectTransform bg;

	public Button batchBtn;

	public TextMeshProUGUI batchText;

	public Button selectallBtn;

	public TextMeshProUGUI selectallText;

	public Button discardBtn;

	public Button selectallbookBtn;

	private RoleBagItemListAdapter curAdapter;

	public bool isSeen;

	private bool m_batch;

	private bool m_clickbatch;

	private Dictionary<int, List<int>> TeamItemDir = new Dictionary<int, List<int>>
	{
		{
			1,
			new List<int> { 9, 10, 11 }
		},
		{
			4,
			new List<int> { 7, 15, 17, 20, 26, 29 }
		}
	};

	private int type;

	private int subtype;

	private bool isFullMatch;

	public Item m_SelectItem;

	public bool fromHideTog;

	private List<RoleBagItemListModel> dontSortModels = new List<RoleBagItemListModel>();

	private UIItemSlotHolder holder;

	public bool IsHideDetails => hideToggle.isOn;

	protected override void Awake()
	{
		base.Awake();
		Instance = this;
		btn_close.onClick.AddListener(Close);
		WorldManager.Instance.FreezeTime();
		curAdapter = m_RoleBagItemListAdapter_Big;
		for (int i = 0; i < m_Toggles.Count; i++)
		{
			int j = i;
			m_Toggles[j].onValueChanged.AddListener(delegate(bool isOn)
			{
				fromHideTog = false;
				OnToggleClick(isOn, j);
			});
		}
		dropdown_BagSort.SetActivate(active: true);
		dropdown_BagLevel.SetActivate(active: true);
		line.SetActivate(active: true);
		bg.sizeDelta = new Vector2(1500f, bg.sizeDelta.y);
		m_InputField.onValueChanged.AddListener(InpuFeildChance);
		m_InputField.onSelect.AddListener(InpuFeildOnSelect);
		m_InputField.onDeselect.AddListener(InpuFeildOnDeselect);
		m_InputField.onEndEdit.AddListener(InpuFeildOnEndEdit);
		m_InputField.SetTextWithoutNotify("");
		RefreshDropdown();
		btn_hide.onClick.AddListener(delegate
		{
			ShowOrHideFilterPanel(isShow: false);
		});
		btn_filter.onClick.AddListener(delegate
		{
			ShowOrHideFilterPanel(isShow: true);
		});
		hideToggle.onValueChanged.AddListener(delegate(bool isOn)
		{
			fromHideTog = true;
			curAdapter.SetActivate(active: false);
			curAdapter = (isOn ? m_RoleBagItemListAdapter_Small : m_RoleBagItemListAdapter_Big);
			curAdapter.SetActivate(active: true);
			RefreshBag();
		});
		batchBtn.onClick.AddListener(OnClickBatch);
		selectallBtn.onClick.AddListener(OnClickSelectAll);
		discardBtn.onClick.AddListener(OnClickDiscard);
		selectallbookBtn.onClick.AddListener(OnClickSelectAllBook);
	}

	private void Init()
	{
		m_batch = false;
		m_clickbatch = false;
		RefreshBtnState();
	}

	private void OnClickBatch()
	{
		m_clickbatch = !m_clickbatch;
		if (!m_clickbatch)
		{
			m_batch = false;
		}
		curAdapter.SetPiLiang(m_clickbatch);
		RefreshBtnState();
	}

	private void OnClickSelectAll()
	{
		m_batch = !m_batch;
		RefreshBtnState();
		curAdapter.SetAllSelect(m_batch);
	}

	private void OnClickSelectAllBook()
	{
		curAdapter.SetAllSelectBook();
	}

	private void OnClickDiscard()
	{
		if (!m_clickbatch)
		{
			return;
		}
		List<RoleBagItemListModel> list = new List<RoleBagItemListModel>();
		foreach (RoleBagItemListModel item in (IEnumerable<RoleBagItemListModel>)curAdapter.Data)
		{
			if (item.m_Item != null && item.m_PiLiang && item.Selected)
			{
				list.Add(item);
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		List<Item> list2 = new List<Item>();
		foreach (RoleBagItemListModel item2 in list)
		{
			list2.Add(item2.m_Item);
		}
		Discard(list2);
	}

	private void Discard(List<Item> items)
	{
		string diuQiWeiZhuang = LocalString.DiuQiWeiZhuang;
		CommonTipView.Instance.ItemDiscardTip.ShowTip(diuQiWeiZhuang, delegate
		{
			foreach (Item item in items)
			{
				bool num = item.GetSlot() < 12;
				if (item.equipedNpcId != -1 && TeamManager.Instance.IsInPlayerTeam(item.equipedNpcId))
				{
					if (WorldManager.Instance.GetEntity(item.equipedNpcId) is NpcEntity npcEntity)
					{
						Item equipItemWithEquipedId = npcEntity.m_itemStorage.GetEquipItemWithEquipedId(item);
						if (equipItemWithEquipedId != null)
						{
							npcEntity.m_itemStorage.EquipItem(equipItemWithEquipedId, bOn: false, -1, mbRemove: false, 0L);
							npcEntity.m_itemStorage.RemoveItem(equipItemWithEquipedId, item.GetOverlap());
						}
					}
					item.equipedNpcId = -1L;
				}
				if (num)
				{
					WorldManager.Instance.m_PlayerEntity.m_itemStorage.EquipItem(item, bOn: false, -1, mbRemove: false, 0L);
				}
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(item, item.GetOverlap());
			}
			Init();
			RefreshBag();
		});
	}

	private void RefreshBtnState()
	{
		selectallBtn.SetActivate(m_clickbatch);
		discardBtn.SetActivate(m_clickbatch);
		selectallbookBtn.SetActivate(m_clickbatch);
		batchText.SetLocalText(m_clickbatch ? LocalString.quit : LocalString.mostdiscard);
		selectallText.SetLocalText(m_batch ? LocalString.clearall : LocalString.selectall);
	}

	public override void Open()
	{
		base.Open();
		RefreshMoney();
		Init();
		m_Toggles[0].isOn = true;
	}

	public override void Close()
	{
		base.Close();
		WorldManager.Instance.UnFreezeTime();
		if (isSeen)
		{
			curAdapter.SetAllIsNotNewAdd();
		}
	}

	private new void OnEnable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMpEnventHandler));
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Bag);
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Bag);
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Nomal);
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMpEnventHandler));
	}

	private bool OnMpEnventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.Switch_Teammate)
		{
			RefreshBag(team.isPlayer);
		}
		else if (args.Type == MPETypes.ITEMDETIALEQUIPUSEBTNCLICK)
		{
			OnItemSelect(m_SelectItem);
			OnEventRefresh();
		}
		else if (args.Type == MPETypes.RefreshBag)
		{
			OnEventRefresh();
		}
		else if (args.Type == MPETypes.RefreshBagSelectedItem)
		{
			ReSelectItem();
		}
		else if (args.Type == MPETypes.BAG_ADD_ITEM)
		{
			RefreshDontSortBagAndAddNewItem(args.Params);
		}
		else if (args.Type == MPETypes.BAG_ADD_ITEM_NEW)
		{
			RefreshDontSortBagAndAddNewCreateItem(args.Params);
		}
		return true;
	}

	private void RefreshDontSortBagAndAddNewCreateItem(ArrayList list)
	{
		if (list[1] is NpcEntity npcEntity && npcEntity.guid == PlayerController.Instance.guid)
		{
			if (list[0] is Item item && CheckFilter(item) && CheckInputText(item))
			{
				int.TryParse(list[2].ToString(), out var result);
				item.SetOverlap(result);
				dontSortModels.Insert(0, new RoleBagItemListModel
				{
					m_Item = item
				});
			}
			RefreshDontSortBag();
		}
	}

	private bool CheckAddDontSortBag(Item item)
	{
		for (int i = 0; i < dontSortModels.Count; i++)
		{
			RoleBagItemListModel roleBagItemListModel = dontSortModels[i];
			if (roleBagItemListModel.m_Item.m_pProtoId == item.m_pProtoId && roleBagItemListModel.m_Item.Amount_NOS <= roleBagItemListModel.m_Item.Proto_NOS().overlapMax)
			{
				return false;
			}
		}
		return true;
	}

	private bool CheckInputText(Item item)
	{
		if (!string.IsNullOrEmpty(m_InputField.text))
		{
			if (isFullMatch)
			{
				if (!item.Name_NOS.Equals(m_InputField.text))
				{
					return false;
				}
			}
			else if (!item.Name_NOS.Contains(m_InputField.text))
			{
				return false;
			}
		}
		return true;
	}

	private void RefreshDontSortBagAndAddNewItem(ArrayList list)
	{
		if (list[1] is NpcEntity npcEntity && npcEntity.guid == PlayerController.Instance.guid)
		{
			if (list[0] is Item item && CheckFilter(item) && CheckInputText(item) && CheckAddDontSortBag(item))
			{
				dontSortModels.Insert(0, new RoleBagItemListModel
				{
					m_Item = item
				});
			}
			RefreshDontSortBag();
		}
	}

	public void ReSelectItem()
	{
		if (m_SelectItem != null)
		{
			OnItemSelect(m_SelectItem);
		}
	}

	public void OnEventRefresh()
	{
		RefreshDontSortBag();
	}

	public void RefreshDontSortBag()
	{
		for (int num = dontSortModels.Count - 1; num >= 0; num--)
		{
			if (dontSortModels[num].m_Item == null)
			{
				dontSortModels.Remove(dontSortModels[num]);
			}
			else if (dontSortModels[num].m_Item.Amount_NOS <= 0)
			{
				dontSortModels.Remove(dontSortModels[num]);
			}
		}
		curAdapter.SetItems(dontSortModels);
	}

	private void ShowOrHideFilterPanel(bool isShow)
	{
		dropdown_BagSort.SetValueWithoutNotify(0);
		dropdown_BagLevel.SetValueWithoutNotify(0);
		m_InputField.SetTextWithoutNotify("");
		btn_hide.SetActivate(isShow);
		dropdown_BagSort.SetActivate(isShow);
		dropdown_BagLevel.SetActivate(isShow);
		m_InputField.transform.parent.SetActivate(isShow);
		line.SetActivate(isShow);
		bg.sizeDelta = new Vector2(isShow ? 1600 : 1020, bg.sizeDelta.y);
	}

	public void HideDetails()
	{
		m_ItemDetailView0.ShowItem(null);
		curAdapter.SelectHolder(-1);
	}

	public void OnItemSelect(Item item)
	{
		m_SelectItem = item;
		m_ItemDetailView0.ShowItem(null);
		if (item != null)
		{
			item.isNewAdd = false;
			ShowOrHideFilterPanel(isShow: false);
			if (item.IsEquip_NOS && !item.IsEquiped_NOS)
			{
				ItemStorage.ItemSlot equipSlotByPart = ItemStorage.GetEquipSlotByPart(item.GetEquip().partTypeId, (int)item.GetEquip().subTypeId);
				Item compareItem = WorldManager.Instance.m_PlayerEntity.m_itemStorage.m_ItemLocker[(int)equipSlotByPart];
				m_ItemDetailView0.ShowItem(item, notPlayer: false, -1, compareItem);
			}
			else if (item.Amount_NOS > 0)
			{
				m_ItemDetailView0.ShowItem(item);
			}
			else
			{
				m_ItemDetailView0.ShowItem(null);
			}
		}
	}

	private void RefreshMoney()
	{
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		if (playerEntity != null)
		{
			AttriManager attriManager = playerEntity.m_AttriManager;
			txt_PlayerMoney.SetLocalText(attriManager?.GetAttriResult(AttriType.Money).ToString());
		}
	}

	private void OnToggleClick(bool isOn, int type)
	{
		if (isOn)
		{
			AudioController.PlayBtn("system_xingnanghuan", mbOverlap: true);
			dropdown_BagLevel.SetValueWithoutNotify(0);
			dropdown_BagSort.SetValueWithoutNotify(0);
			m_InputField.SetTextWithoutNotify("");
			SetSelectData(type);
			m_levelText.SetLocalText(LocalStringArray.bagtiptags2[type]);
			RectTransform component = m_levelText.GetComponent<RectTransform>();
			component.anchoredPosition = new Vector2(m_Toggles[type].GetComponent<RectTransform>().anchoredPosition.x, component.anchoredPosition.y);
		}
	}

	private void SetSelectData(int type)
	{
		List<string> data = new List<string>();
		if (type == 6 && !LocalStringArray.bagtipFilterTitleTypeOfNameDic2.ContainsKey(6))
		{
			LocalStringArray.bagtipFilterTitleTypeOfNameDic2.Add(6, new List<string> { LocalString.title_all });
		}
		data.AddRange(LocalStringArray.bagtipFilterTitleTypeOfNameDic2[type]);
		if (data.Count > BagSelectNew.childCount)
		{
			int num = data.Count - BagSelectNew.childCount;
			for (int i = 0; i < num; i++)
			{
				UnityEngine.Object.Instantiate(BagSelectPrefabNew.gameObject, BagSelectNew);
			}
			for (int j = 0; j < BagSelectNew.childCount; j++)
			{
				int index = j;
				Transform child = BagSelectNew.GetChild(j);
				child.SetActivate(active: true);
				TextMeshProUGUI childComponentRecursively = child.GetChildComponentRecursively<TextMeshProUGUI>("Text");
				child.FindChildRecursively("line").SetActivate(active: true);
				childComponentRecursively.SetLocalText(data[j]);
				child.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
				{
					subtype = index - 1;
					RefreshColor(index, data.Count);
					RefreshBag();
				};
			}
		}
		else
		{
			for (int num2 = 0; num2 < BagSelectNew.childCount; num2++)
			{
				int index2 = num2;
				Transform child2 = BagSelectNew.GetChild(num2);
				if (num2 < data.Count)
				{
					child2.SetActivate(active: true);
					TextMeshProUGUI childComponentRecursively2 = child2.GetChildComponentRecursively<TextMeshProUGUI>("Text");
					child2.FindChildRecursively("line").SetActivate(active: true);
					childComponentRecursively2.SetLocalText(data[num2]);
					child2.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
					{
						subtype = index2 - 1;
						RefreshColor(index2, data.Count);
						RefreshBag();
					};
				}
				else
				{
					child2.SetActivate(active: false);
				}
			}
		}
		int index3 = data.Count - 1;
		BagSelectNew.GetChild(index3).FindChildRecursively("line").SetActivate(active: false);
		BagSelectNew.GetChild(0).GetComponent<PointerInOutClickComponnet>().On_MouseClick?.Invoke(null);
	}

	private void RefreshColor(int index, int length)
	{
		for (int i = 0; i < length; i++)
		{
			TextMeshProUGUI childComponentRecursively = BagSelectNew.GetChild(i).GetChildComponentRecursively<TextMeshProUGUI>("Text");
			Color color;
			if (index == i)
			{
				ColorUtility.TryParseHtmlString("#c89f6f", out color);
			}
			else
			{
				ColorUtility.TryParseHtmlString("#565656", out color);
			}
			childComponentRecursively.color = color;
		}
	}

	public void RefreshDropdown()
	{
		dropdown_BagSort.AddLocalOptions(LocalStringArray.bagtipsorts);
		dropdown_BagLevel.AddLocalOptions(LocalStringArray.bagtiplevels);
		dropdown_BagLevel.SetValueWithoutNotify(0);
		dropdown_BagSort.SetValueWithoutNotify(0);
		dropdown_BagSort.onValueChanged.AddListener(delegate
		{
			RefreshBag();
		});
		dropdown_BagLevel.onValueChanged.AddListener(delegate
		{
			RefreshBag();
		});
	}

	private void RefreshBag(bool isPlayer = true)
	{
		if (!m_isOpen)
		{
			return;
		}
		List<Item> allItemsAsItem = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetAllItemsAsItem(IncEqu: true);
		allItemsAsItem = GetItemsNew(m_Toggles, allItemsAsItem);
		if (!isPlayer)
		{
			allItemsAsItem = GetItemsByTeam(allItemsAsItem);
		}
		bool haveNew = false;
		List<RoleBagItemListModel> datas = allItemsAsItem.Select(delegate(Item e)
		{
			RoleBagItemListModel roleBagItemListModel = new RoleBagItemListModel
			{
				m_Item = e
			};
			if (m_SelectItem != null && m_SelectItem == e)
			{
				roleBagItemListModel.m_Select = true;
			}
			if (e.isNewAdd)
			{
				haveNew = true;
			}
			return new RoleBagItemListModel
			{
				m_Item = e
			};
		}).ToList();
		datas = CheckFind(datas);
		if (haveNew)
		{
			datas = SortBag(datas);
		}
		else
		{
			datas = GetItemsForLevel(datas);
			datas = GetItemsForSort(datas);
		}
		dontSortModels = datas;
		curAdapter.SetItems(datas);
		Init();
	}

	private List<Item> GetItemsNew(List<Toggle> toggles, List<Item> allItems)
	{
		type = 0;
		for (int i = 0; i < toggles.Count; i++)
		{
			if (toggles[i].isOn)
			{
				type = i;
			}
		}
		if (type == 0 && subtype == -1)
		{
			List<Item> list = new List<Item>();
			for (int j = 0; j < allItems.Count; j++)
			{
				ItemPrototype itemPro = allItems[j].GetItemPro();
				if (itemPro != null && (itemPro.type != 1 || (itemPro.subType != 11 && itemPro.subType != 9 && itemPro.subType != 10)) && itemPro.type != 6)
				{
					list.Add(allItems[j]);
				}
			}
			return list;
		}
		_ = type;
		List<Item> list2 = new List<Item>();
		if (type == 6)
		{
			list2 = GetDLCCloth(allItems);
		}
		else
		{
			for (int k = 0; k < allItems.Count; k++)
			{
				if (allItems[k] != null && CheckFilter(allItems[k]))
				{
					list2.Add(allItems[k]);
				}
			}
		}
		return list2;
	}

	private List<Item> GetDLCCloth(List<Item> allItems)
	{
		List<Item> list = new List<Item>();
		for (int i = 0; i < allItems.Count; i++)
		{
			Item item = allItems[i];
			if (allItems[i] != null)
			{
				ItemPrototype itemPro = item.GetItemPro();
				if (itemPro != null && itemPro.type == 1 && (itemPro.subType == 11 || itemPro.subType == 9 || itemPro.subType == 10))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private bool CheckFilter(Item item)
	{
		if (type == 0)
		{
			return true;
		}
		item.InitFilterType();
		int num = ((type == 7) ? 6 : type);
		if (item.filterType == num)
		{
			if (num == 6 && subtype == -1)
			{
				ItemPrototype itemPro = item.GetItemPro();
				if (itemPro.type == 1 && (itemPro.subType == 11 || itemPro.subType == 9 || itemPro.subType == 10))
				{
					return false;
				}
			}
			if (subtype != -1)
			{
				return item.filterTypesubType == subtype;
			}
			return true;
		}
		return false;
	}

	private List<Item> GetItemsByTeam(List<Item> list)
	{
		for (int num = list.Count - 1; num >= 0; num--)
		{
			bool flag = false;
			if (list[num].Proto_NOS().type == 1)
			{
				if (TeamItemDir[list[num].Proto_NOS().type].Contains(list[num].Proto_NOS().subType))
				{
					flag = true;
				}
			}
			else if (list[num].Proto_NOS().type == 2)
			{
				flag = true;
			}
			else if (list[num].Proto_NOS().type == 4 && TeamItemDir[list[num].Proto_NOS().type].Contains(list[num].Proto_NOS().subType) && (list[num].Proto_NOS().subType == 15 || list[num].Proto_NOS().subType == 20))
			{
				int curTaoluType = (int)team.selectedEntity.m_SpellManager.curTaoluType;
				int.TryParse(list[num].Proto_NOS().miscvalue2, out var result);
				if (result != curTaoluType && result != 4)
				{
					flag = true;
				}
			}
			if (flag)
			{
				list.Remove(list[num]);
			}
		}
		return list;
	}

	public List<RoleBagItemListModel> CheckFind(List<RoleBagItemListModel> datas)
	{
		if (!string.IsNullOrEmpty(m_InputField.text))
		{
			for (int num = datas.Count - 1; num >= 0; num--)
			{
				if (isFullMatch)
				{
					if (!datas[num].m_Item.Name_NOS.Equals(m_InputField.text))
					{
						datas.Remove(datas[num]);
					}
				}
				else if (!datas[num].m_Item.Name_NOS.Contains(m_InputField.text))
				{
					datas.Remove(datas[num]);
				}
			}
		}
		return datas;
	}

	private List<RoleBagItemListModel> SortBag(List<RoleBagItemListModel> list)
	{
		List<RoleBagItemListModel> list2 = new List<RoleBagItemListModel>();
		List<RoleBagItemListModel> list3 = new List<RoleBagItemListModel>();
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].m_Item.isNewAdd)
			{
				list2.Add(list[i]);
			}
			else
			{
				list3.Add(list[i]);
			}
		}
		list2 = GetItemsForLevel(list2);
		list2 = GetItemsForSort(list2);
		list3 = GetItemsForLevel(list3);
		list3 = GetItemsForSort(list3);
		list2.AddRange(list3);
		return list2;
	}

	private List<RoleBagItemListModel> GetItemsForSort(List<RoleBagItemListModel> items)
	{
		int num = 0;
		num = dropdown_BagSort.value;
		bool isAscending = num == 1;
		items.Sort(delegate(RoleBagItemListModel item1, RoleBagItemListModel item2)
		{
			if (item1 == null)
			{
				if (item2 != null)
				{
					if (!isAscending)
					{
						return 1;
					}
					return -1;
				}
				return 0;
			}
			if (item2 == null)
			{
				if (!isAscending)
				{
					return -1;
				}
				return 1;
			}
			Item item3 = item1.m_Item;
			Item item4 = item2.m_Item;
			int num2 = item3.m_Level.CompareTo(item4.m_Level);
			if (num2 != 0)
			{
				if (!isAscending)
				{
					return -num2;
				}
				return num2;
			}
			int num3 = item3.m_Quality.CompareTo(item4.m_Quality);
			if (num3 != 0)
			{
				if (!isAscending)
				{
					return -num3;
				}
				return num3;
			}
			int num4 = item3.GetSellPrice().CompareTo(item4.GetSellPrice());
			return (!isAscending) ? (-num4) : num4;
		});
		return items;
	}

	private List<RoleBagItemListModel> GetItemsForLevel(List<RoleBagItemListModel> items)
	{
		int num = 0;
		num = dropdown_BagLevel.value;
		bool flag = num == 0;
		List<RoleBagItemListModel> list = new List<RoleBagItemListModel>();
		foreach (RoleBagItemListModel item in items)
		{
			if (flag)
			{
				list.Add(item);
			}
			else if (item.m_Item.m_Level == num - 1)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private void InpuFeildOnSelect(string str)
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Input);
		m_InputField.placeholder.GetComponent<TextMeshProUGUI>().SetLocalText("");
	}

	private void InpuFeildOnDeselect(string str)
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Nomal);
		m_InputField.placeholder.GetComponent<TextMeshProUGUI>().SetLocalText("");
	}

	private void InpuFeildChance(string str)
	{
		string key = "";
		if (!KeywordFilter.CanPass(str, out key))
		{
			Tools.MsgBox(LocalString.illegelinput, null, confirmBtnOnly: true);
			m_InputField.text = "";
		}
		else
		{
			RefreshBag();
		}
	}

	private void InpuFeildOnEndEdit(string str)
	{
		string key = "";
		if (!KeywordFilter.CanPass(str, out key))
		{
			m_InputField.text = "";
		}
	}
}
