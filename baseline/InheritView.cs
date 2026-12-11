using System.Collections.Generic;
using System.Linq;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InheritView : Form
{
	public List<Toggle> toggles;

	public MyButtonsGroup btnGroup;

	public InheritAdapter inheritAdapterUp;

	public TMP_Dropdown dropdown_BagSort;

	public TMP_Dropdown dropdown_BagLevel;

	public TMP_InputField filterInputField;

	public Button btnfilter;

	public RectTransform filterRect;

	public RectTransform right2Rect;

	public InheritAdapter inheritAdapterDown;

	public Button inheritCompleteBtn;

	public RectTransform right1Rect;

	public Button right1RectBtn;

	public ItemDetailView itemDetails;

	public GameObject itemDetails2;

	public TextMeshProUGUI itemName;

	public TextMeshProUGUI itemQuality;

	public TextMeshProUGUI itemLevel;

	public TextMeshProUGUI itemRequest;

	public TextMeshProUGUI itemDurability;

	public Image itemIcon;

	public Image itemType;

	public TextMeshProUGUI itemDesc;

	public TMP_InputField inputField;

	public Button addBtn;

	public Button reduceBtn;

	public TextMeshProUGUI costPointText;

	public Button inheritBtn;

	public TextMeshProUGUI sumPoint;

	public Button tipBtn;

	public RectTransform tipRect;

	private InheritHolder selectHolder;

	private int count;

	private static Dictionary<InheritModel, int> items = new Dictionary<InheritModel, int>();

	private List<InheritModel> showdatas = new List<InheritModel>();

	private List<InheritModel> alldatas = new List<InheritModel>();

	private int remainPoint;

	protected override void Awake()
	{
		base.Awake();
		for (int i = 0; i < toggles.Count; i++)
		{
			int j = i;
			toggles[i].onValueChanged.AddListener(delegate(bool isOn)
			{
				OnToggleClick(j, isOn);
			});
		}
		addBtn.onClick.AddListener(delegate
		{
			ChangeCount(count + 1);
		});
		reduceBtn.onClick.AddListener(delegate
		{
			ChangeCount(count - 1);
		});
		inheritBtn.onClick.AddListener(OnInherit);
		inheritCompleteBtn.onClick.AddListener(NextStep);
		right1RectBtn.onClick.AddListener(OnClickSwitchPanel);
		dropdown_BagSort.AddLocalOptions(LocalStringArray.bagtipsorts);
		dropdown_BagLevel.AddLocalOptions(LocalStringArray.bagtiplevels);
		dropdown_BagLevel.SetValueWithoutNotify(0);
		dropdown_BagSort.SetValueWithoutNotify(0);
		filterInputField.SetTextWithoutNotify("");
		dropdown_BagSort.onValueChanged.AddListener(delegate
		{
			RefreshAdapterUP();
		});
		dropdown_BagLevel.onValueChanged.AddListener(delegate
		{
			RefreshAdapterUP();
		});
		filterInputField.onValueChanged.AddListener(InpuFeildChance);
		filterInputField.onSelect.AddListener(InpuFeildOnSelect);
		filterInputField.onDeselect.AddListener(InpuFeildOnDeselect);
		filterInputField.onEndEdit.AddListener(InpuFeildOnEndEdit);
		btnfilter.onClick.AddListener(delegate
		{
			if (filterRect.gameObject.activeSelf)
			{
				OnClickSwitchPanel();
			}
			else
			{
				filterRect.SetActivate(active: true);
				right1Rect.SetActivate(active: false);
				right2Rect.SetActivate(active: false);
			}
			dropdown_BagLevel.SetValueWithoutNotify(0);
			dropdown_BagSort.SetValueWithoutNotify(0);
			filterInputField.SetTextWithoutNotify("");
		});
		tipBtn.onClick.AddListener(delegate
		{
			tipRect.SetActivate(!tipRect.gameObject.activeSelf);
		});
		remainPoint = GetInheritFromAchieve();
		RefreshInfo(null);
		RefreshPoint();
		filterRect.SetActivate(active: false);
		InitInheritItems();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		tipRect.SetActivate(active: false);
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		toggles[0].isOn = true;
	}

	private void InitInheritItems()
	{
		foreach (KeyValuePair<int, Inherit> mTemplate in Inherit.mTemplateList)
		{
			Item item = new Item();
			item.m_pProtoId = mTemplate.Value.itemid;
			item.CreateData(mTemplate.Value.quality);
			item.InitFilterType();
			InheritModel inheritModel = new InheritModel(mTemplate.Value, item);
			inheritModel.SetFromDB(fromDB: true);
			alldatas.Add(inheritModel);
		}
	}

	private void OnToggleClick(int index, bool isOn)
	{
		if (isOn)
		{
			ShowBtnGroup(index);
		}
	}

	private void ShowBtnGroup(int index)
	{
		btnGroup.ReCalcButtons();
		List<string> list = new List<string>(LocalStringArray.bagtipFilterTitleTypeOfNameDic3[index + 1]);
		list.RemoveAt(0);
		int num = list.Count - btnGroup.m_Buttons.Count;
		for (int i = 0; i < num; i++)
		{
			btnGroup.m_Buttons.Add(Object.Instantiate(btnGroup.m_Buttons[0], btnGroup.transform));
		}
		for (int j = 0; j < btnGroup.m_Buttons.Count; j++)
		{
			btnGroup.m_Buttons[j].SetActivate(j < list.Count);
			if (j < list.Count)
			{
				btnGroup.m_Buttons[j].GetComponentInChildren<TextMeshProUGUI>().SetLocalText(list[j]);
				int type = index;
				int selectIndex = j;
				btnGroup.m_Buttons[j].onClick.RemoveAllListeners();
				btnGroup.m_Buttons[j].onClick.AddListener(delegate
				{
					btnGroup.clickedButtonIndex = selectIndex;
					OnBtnGroupClick(type, selectIndex);
					SetBtnColor(selectIndex);
				});
			}
		}
		btnGroup.ClickButton(0);
	}

	private void SetBtnColor(int index)
	{
		for (int i = 0; i < btnGroup.m_Buttons.Count; i++)
		{
			TextMeshProUGUI componentInChildren = btnGroup.m_Buttons[i].GetComponentInChildren<TextMeshProUGUI>();
			if (ColorUtility.TryParseHtmlString((i == index) ? "#ffeca9" : "#c9c9c9", out var color))
			{
				componentInChildren.color = color;
			}
		}
	}

	private void OnBtnGroupClick(int type, int subtype)
	{
		showdatas.Clear();
		foreach (InheritModel alldata in alldatas)
		{
			if (AppGame.Instance.CurGameType != GameSaving.GAME_TYPE.GT_ZHENSHI || !alldata.inherit.hide)
			{
				alldata.m_Item.InitFilterType();
				if (alldata.m_Item.filterType == type + 1 && alldata.m_Item.filterTypesubType == subtype)
				{
					showdatas.Add(alldata);
				}
			}
		}
		RefreshAdapters();
		RefreshPoint();
	}

	private void InpuFeildOnSelect(string str)
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Input);
		filterInputField.placeholder.GetComponent<TextMeshProUGUI>().text = "";
	}

	private void InpuFeildOnDeselect(string str)
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Nomal);
		filterInputField.placeholder.GetComponent<TextMeshProUGUI>().text = "";
	}

	private void InpuFeildChance(string str)
	{
		string key = "";
		if (!KeywordFilter.CanPass(str, out key))
		{
			Tools.MsgBox(LocalString.illegelinput, null, confirmBtnOnly: true);
			filterInputField.text = "";
		}
		else
		{
			RefreshAdapterUP();
		}
	}

	private void InpuFeildOnEndEdit(string str)
	{
		string key = "";
		if (!KeywordFilter.CanPass(str, out key))
		{
			filterInputField.text = "";
		}
	}

	private void OnClickSwitchPanel()
	{
		right1Rect.SetActivate(active: false);
		right2Rect.SetActivate(active: true);
		filterRect.SetActivate(active: false);
	}

	private void ChangeCount(int ct)
	{
		if (ct <= 0)
		{
			count = 1;
		}
		else if (selectHolder != null)
		{
			count = ct;
			inputField.text = ct.ToString();
			RefreshPoint();
		}
	}

	private void OnInherit()
	{
		OnClickSwitchPanel();
		if (selectHolder == null)
		{
			return;
		}
		int num = 0;
		InheritModel inheritModel = null;
		Inherit inherit = selectHolder.Model.inherit;
		foreach (KeyValuePair<InheritModel, int> item in items)
		{
			if (item.Key.inherit == inherit)
			{
				inheritModel = item.Key;
			}
			else
			{
				num += item.Value * item.Key.inherit.cost;
			}
		}
		if (remainPoint - num >= inherit.cost * count)
		{
			if (inheritModel != null)
			{
				items[inheritModel] = count;
			}
			else
			{
				items.Add(selectHolder.Model, count);
			}
			count = 1;
			inputField.text = count.ToString();
			RefreshAdapters();
			RefreshPoint();
		}
	}

	private void RefreshPoint()
	{
		int num = 0;
		foreach (KeyValuePair<InheritModel, int> item in items)
		{
			num += item.Value * item.Key.inherit.cost;
		}
		sumPoint.SetLocalText(string.Format(LocalString.inheritPoint, remainPoint - num));
		if (selectHolder != null)
		{
			costPointText.SetLocalText($"{selectHolder.Model.inherit.cost * count}");
		}
	}

	private void RefreshAdapterUP()
	{
		List<InheritModel> list = new List<InheritModel>();
		foreach (InheritModel showdata in showdatas)
		{
			int itemCount = GetItemCount(showdata.inherit);
			showdata.SetCount(itemCount);
			if (string.IsNullOrEmpty(filterInputField.text) || showdata.m_Item.Name_NOS.Contains(filterInputField.text))
			{
				list.Add(showdata);
			}
		}
		list = GetItemsForLevel(list);
		list = GetItemsForSort(list);
		inheritAdapterUp.SetItems(list);
	}

	private void RefreshAdapterDown()
	{
		List<InheritModel> list = new List<InheritModel>();
		foreach (KeyValuePair<InheritModel, int> item2 in items)
		{
			Item item = item2.Key.m_Item;
			InheritModel inheritModel = new InheritModel(item2.Key.inherit, item);
			inheritModel.SetFromDB(fromDB: false);
			inheritModel.SetCount(item2.Value);
			list.Add(inheritModel);
		}
		inheritAdapterDown.SetItems(list);
	}

	private void RefreshAdapters()
	{
		RefreshAdapterUP();
		RefreshAdapterDown();
	}

	private List<InheritModel> GetItemsForSort(List<InheritModel> items)
	{
		int num = 0;
		num = dropdown_BagSort.value;
		bool isAscending = num == 1;
		items.Sort(delegate(InheritModel item1, InheritModel item2)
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

	private List<InheritModel> GetItemsForLevel(List<InheritModel> items)
	{
		int num = 0;
		num = dropdown_BagLevel.value;
		bool flag = num == 0;
		List<InheritModel> list = new List<InheritModel>();
		foreach (InheritModel item in items)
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

	private int GetItemCount(Inherit inherit)
	{
		foreach (KeyValuePair<InheritModel, int> item in items)
		{
			if (item.Key.inherit == inherit)
			{
				return item.Value;
			}
		}
		return 0;
	}

	public void RefreshInfo(InheritHolder holder)
	{
		selectHolder = holder;
		if (holder == null)
		{
			right1Rect.SetActivate(active: false);
			filterRect.SetActivate(active: false);
			right2Rect.SetActivate(active: true);
			return;
		}
		right1Rect.SetActivate(active: true);
		right2Rect.SetActivate(active: false);
		filterRect.SetActivate(active: false);
		Item item = holder.Model.m_Item;
		itemDetails2.SetActivate(active: false);
		itemDetails.ShowItem(null);
		itemDetails.MobileScrollLimit = 420f;
		itemDetails.ShowItem(item);
		itemDetails.HidePriceAndButtons();
		InheritModel inheritModel = null;
		foreach (KeyValuePair<InheritModel, int> item2 in items)
		{
			if (item2.Key.inherit == holder.Model.inherit)
			{
				inheritModel = item2.Key;
				break;
			}
		}
		if (inheritModel != null)
		{
			count = items[inheritModel];
			inputField.text = count.ToString();
		}
		else
		{
			count = 1;
			inputField.text = count.ToString();
		}
		RefreshPoint();
	}

	public static void AddInheritItem()
	{
		foreach (KeyValuePair<InheritModel, int> item2 in items)
		{
			item2.Key.m_Item.SetOverlap(1);
			for (int i = 0; i < item2.Value; i++)
			{
				Item item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(item2.Key.inherit.itemid, 1, mbPopMsgBox: false, 0, item2.Key.inherit.quality);
				if (item == null)
				{
					if (Debuger.EnableLog)
					{
						Debuger.Log($"inherit itemid={item2.Key.inherit.itemid} is invalid!");
					}
				}
				else if (!item2.Key.m_Item.IsEquip_NOS)
				{
					item.CreateData(item2.Key.m_Item);
				}
			}
		}
	}

	public static void ClearData()
	{
		items.Clear();
	}

	public override void Close()
	{
		base.Close();
	}

	public void LastStep()
	{
		if (!right2Rect.gameObject.activeSelf)
		{
			OnClickSwitchPanel();
			return;
		}
		InstantiateViewNewNew_mobile.Instance?.OnBackClick();
		ClearData();
		Close();
	}

	private void NextStep()
	{
		InstantiateViewNewNew_mobile.Instance?.OnNextClick();
		base.gameObject.SetActivate(active: false);
	}

	public override bool ProcessEscKey()
	{
		return true;
	}

	public void ReduceItem(InheritModel model)
	{
		InheritModel inheritModel = null;
		foreach (KeyValuePair<InheritModel, int> item in items)
		{
			if (item.Key.inherit == model.inherit)
			{
				inheritModel = item.Key;
			}
		}
		if (inheritModel != null)
		{
			items.Remove(inheritModel);
		}
		RefreshAdapters();
		RefreshPoint();
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_INHERIT;
	}

	private int GetInheritFromAchieve()
	{
		int num = 0;
		List<long> list = AppGame.Instance.m_AchievementList.Distinct().ToList();
		foreach (KeyValuePair<long, AchievementTrigger> mTemplate in AchievementTrigger.mTemplateList)
		{
			if (list.Contains(mTemplate.Value.id))
			{
				num += mTemplate.Value.inheritPoint;
			}
		}
		return num;
	}
}
