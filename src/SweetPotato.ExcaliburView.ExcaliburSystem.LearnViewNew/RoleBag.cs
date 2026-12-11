using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SweetPotato.BagView;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.ExcaliburView.ExcaliburSystem.LearnViewNew;

public class RoleBag : SelectablePanelHolder
{
	public ScrollRect _ScrollRect;

	public List<Toggle> m_Toggles;

	public Toggle m_AllBagToggle;

	public TextMeshProUGUI m_levelText;

	public RectTransform m_BagSelect;

	public RectTransform m_BagSelectContent;

	public RectTransform m_BagSelectContentItemPrefab;

	private List<RectTransform> m_BagSelectContentCreatedItem = new List<RectTransform>();

	public RectTransform m_BagSort;

	public RectTransform m_BagSortContent;

	public RectTransform m_BagSortContentItemPrefab;

	private List<RectTransform> m_BagSortContentCreatedItem = new List<RectTransform>();

	public RectTransform m_BagLevel;

	public RectTransform m_BagLevelContent;

	public RectTransform m_BagLevelContentItemPrefab;

	private List<RectTransform> m_BagLevelContentCreatedItem = new List<RectTransform>();

	public RectTransform BagSelectNew;

	public RectTransform BagSelectPrefabNew;

	public TMP_Dropdown dropdown_BagSelect;

	public TMP_Dropdown dropdown_BagSort;

	public TMP_Dropdown dropdown_BagLevel;

	public Sprite[] dropdown_sprites;

	private TMP_Dropdown clicked_dropdown;

	public Sprite[] arrow_sprites;

	public ItemDetailView m_ItemDetailView0;

	public ItemDetailView m_ItemDetailView1;

	public RoleBagItemListAdapter m_RoleBagItemListAdapter;

	public TMP_InputField m_InputField;

	public Button btn_Find;

	public BagYinDaoTip _BagYinDaoTip;

	public BagTianGongTuYinDaoTip _BagTianGongTuYinDaoTip;

	public Action<List<RoleBagItemListModel>> _BagFilterHanlder;

	public List<Sprite> _ToggleTitleSprites;

	public Image _ToggleTitleImage;

	public TextMeshProUGUI _ToggleTitleText;

	public Button _ToggleLeftButton;

	public Button _ToggleRightButton;

	public Image npc_tip;

	public Sprite[] npc_tipSprites;

	public TextMeshProUGUI txt_PlayerMoney;

	public GameObject useItemTip;

	[HideInInspector]
	public bool isFullMatch;

	private int clickedToggleIndex;

	private int m_SelectedTog;

	private int m_FilterIndex;

	private string m_FilterIndexStr = "";

	private Item m_SelectItem;

	private int m_FilterIndexForSort;

	private string m_FilterIndexStrForSort = "";

	private int m_FilterIndexForLevel;

	private string m_FilterIndexStrForLevel = "";

	public bool isSeen;

	[Header("图鉴")]
	public Toggle m_IllustratedHandbookToggle;

	public Button batchBtn;

	public TextMeshProUGUI batchText;

	public Button selectallBtn;

	public TextMeshProUGUI selectallText;

	public Button discardBtn;

	public Button selectallbookBtn;

	private bool m_batch;

	private bool m_clickbatch;

	private bool isOpen;

	private List<RoleBagItemListModel> dontSortModels = new List<RoleBagItemListModel>();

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

	private new void Awake()
	{
		base.Awake();
		m_RoleBagItemListAdapter.m_RoleBag = this;
		foreach (Toggle toggle in m_Toggles)
		{
			toggle.onValueChanged.RemoveAllListeners();
			toggle.onValueChanged.AddListener(OnToggleClick);
		}
		m_BagSelectContentItemPrefab.SetActivate(active: false);
		m_BagSortContentItemPrefab.SetActivate(active: false);
		m_BagLevelContentItemPrefab.SetActivate(active: false);
		m_BagLevel.SetActivate(active: false);
		m_BagSelect.SetActivate(active: false);
		m_BagSort.SetActivate(active: false);
		dropdown_BagSelect.SetActivate(active: false);
		dropdown_BagSort.SetActivate(active: true);
		dropdown_BagLevel.SetActivate(active: true);
		PointerInOutClickComponnet pointerInOutClickComponnet = dropdown_BagSelect.AddComponent<PointerInOutClickComponnet>();
		PointerInOutClickComponnet pointerInOutClickComponnet2 = dropdown_BagSort.AddComponent<PointerInOutClickComponnet>();
		PointerInOutClickComponnet pointerInOutClickComponnet3 = dropdown_BagLevel.AddComponent<PointerInOutClickComponnet>();
		Image image1 = dropdown_BagSelect.GetComponent<Image>();
		Image image2 = dropdown_BagSort.GetComponent<Image>();
		Image image3 = dropdown_BagLevel.GetComponent<Image>();
		Image arrow1 = dropdown_BagSelect.transform.FindChildCustom("Arrow").GetComponent<Image>();
		Image arrow2 = dropdown_BagSort.transform.FindChildCustom("Arrow").GetComponent<Image>();
		Image arrow3 = dropdown_BagLevel.transform.FindChildCustom("Arrow").GetComponent<Image>();
		pointerInOutClickComponnet.On_MouseClick = delegate
		{
			if (clicked_dropdown != null)
			{
				clicked_dropdown.GetComponent<Image>().sprite = dropdown_sprites[0];
				clicked_dropdown.transform.FindChildCustom("Arrow").GetComponent<Image>().sprite = arrow_sprites[0];
			}
			clicked_dropdown = dropdown_BagSelect;
			image1.sprite = dropdown_sprites[1];
			arrow1.sprite = arrow_sprites[1];
		};
		pointerInOutClickComponnet2.On_MouseClick = delegate
		{
			if (clicked_dropdown != null)
			{
				clicked_dropdown.GetComponent<Image>().sprite = dropdown_sprites[0];
				clicked_dropdown.transform.FindChildCustom("Arrow").GetComponent<Image>().sprite = arrow_sprites[0];
			}
			clicked_dropdown = dropdown_BagSort;
			image2.sprite = dropdown_sprites[1];
			arrow2.sprite = arrow_sprites[1];
		};
		pointerInOutClickComponnet3.On_MouseClick = delegate
		{
			if (clicked_dropdown != null)
			{
				clicked_dropdown.GetComponent<Image>().sprite = dropdown_sprites[0];
				clicked_dropdown.transform.FindChildCustom("Arrow").GetComponent<Image>().sprite = arrow_sprites[0];
			}
			clicked_dropdown = dropdown_BagLevel;
			image3.sprite = dropdown_sprites[1];
			arrow3.sprite = arrow_sprites[1];
		};
		foreach (Toggle toggle2 in m_Toggles)
		{
			toggle2.SetIsOnWithoutNotify(value: false);
		}
		m_Toggles[0].SetIsOnWithoutNotify(value: true);
		m_InputField.onValueChanged.AddListener(InpuFeildChance);
		m_InputField.onSelect.AddListener(InpuFeildOnSelect);
		m_InputField.onDeselect.AddListener(InpuFeildOnDeselect);
		m_InputField.onEndEdit.AddListener(InpuFeildOnEndEdit);
		if (_ScrollRect != null)
		{
			if (_ToggleLeftButton != null)
			{
				_ToggleLeftButton.onClick.AddListener(delegate
				{
					_ScrollRect.horizontalNormalizedPosition = 0f;
				});
			}
			if (_ToggleRightButton != null)
			{
				_ToggleRightButton.onClick.AddListener(delegate
				{
					_ScrollRect.horizontalNormalizedPosition = 1f;
				});
			}
		}
		SwitchTips(!WorldManager.Instance.IsShouBing());
		if ((bool)m_IllustratedHandbookToggle)
		{
			m_IllustratedHandbookToggle.gameObject.SetActive(AppGame.Instance.bShowIllustratedHandbook);
		}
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
		m_RoleBagItemListAdapter.SetPiLiang(m_clickbatch);
		RefreshBtnState();
	}

	private void OnClickSelectAll()
	{
		m_batch = !m_batch;
		RefreshBtnState();
		m_RoleBagItemListAdapter.SetAllSelect(m_batch);
	}

	private void OnClickSelectAllBook()
	{
		m_RoleBagItemListAdapter.SetAllSelectBook();
	}

	private void OnClickDiscard()
	{
		if (!m_clickbatch)
		{
			return;
		}
		List<RoleBagItemListModel> list = new List<RoleBagItemListModel>();
		foreach (RoleBagItemListModel item in (IEnumerable<RoleBagItemListModel>)m_RoleBagItemListAdapter.Data)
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
						npcEntity.m_itemStorage.EquipItem(equipItemWithEquipedId, bOn: false, -1, mbRemove: false, 0L);
						npcEntity.m_itemStorage.RemoveItem(equipItemWithEquipedId, item.GetOverlap());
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
		batchText.SetLocalText(m_clickbatch ? LocalString.exitbatchOp : LocalString.batchOp);
		selectallText.SetLocalText(m_batch ? LocalString.cancelselectall : LocalString.onekeyselectall);
	}

	private new void OnEnable()
	{
		base.OnEnable();
		Init();
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMpEnventHandler));
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Bag);
	}

	private void Update()
	{
	}

	private new void OnDisable()
	{
		base.OnDisable();
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Bag);
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Nomal);
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMpEnventHandler));
	}

	private bool OnMpEnventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.Switch_Rein)
		{
			SwitchTips(!WorldManager.Instance.IsShouBing());
		}
		return true;
	}

	public void SwitchTips(bool isKey = true)
	{
	}

	public void OnOpen()
	{
		isOpen = true;
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Bag);
		AudioController.PlayBtn("system_xingnangkai");
		this.SetActivate(active: true);
		OnItemSelect(null);
		RefreshDropdown();
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
		m_InputField.text = "";
		_BagYinDaoTip.SetActivate(active: false);
		_BagTianGongTuYinDaoTip.SetActivate(active: false);
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		if (playerEntity != null)
		{
			AttriManager attriManager = playerEntity.m_AttriManager;
			txt_PlayerMoney.SetLocalText(attriManager?.GetAttriResult(AttriType.Money).ToString());
		}
		new List<string>().AddRange(LocalStringArray.bagtipFilterTitleTypeOfNameDic3[type]);
		SetSelectData();
		dropdown_BagSort.AddLocalOptions(LocalStringArray.bagtipsorts);
		dropdown_BagLevel.AddLocalOptions(LocalStringArray.bagtiplevels);
		if (clicked_dropdown != null)
		{
			clicked_dropdown.GetComponent<Image>().sprite = dropdown_sprites[0];
			clicked_dropdown.transform.FindChildCustom("Arrow").GetComponent<Image>().sprite = arrow_sprites[0];
		}
		useItemTip.SetActivate(!AppGame.Instance.m_MobileTest);
		CheckSelectablePanel();
	}

	private void SetSelectData()
	{
		int key = 0;
		for (int i = 0; i < m_Toggles.Count; i++)
		{
			if (m_Toggles[i].isOn)
			{
				key = i;
			}
		}
		List<string> data = new List<string>();
		data.AddRange(LocalStringArray.bagtipFilterTitleTypeOfNameDic3[key]);
		if (data.Count > BagSelectNew.childCount)
		{
			int num = data.Count - BagSelectNew.childCount;
			for (int j = 0; j < num; j++)
			{
				UnityEngine.Object.Instantiate(BagSelectPrefabNew.gameObject, BagSelectNew);
			}
			for (int k = 0; k < BagSelectNew.childCount; k++)
			{
				int index = k;
				Transform child = BagSelectNew.GetChild(k);
				child.SetActivate(active: true);
				TextMeshProUGUI childComponentRecursively = child.GetChildComponentRecursively<TextMeshProUGUI>("Text");
				child.FindChildRecursively("line").SetActivate(active: true);
				childComponentRecursively.SetLocalText(data[k]);
				child.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
				{
					m_FilterIndex = index - 1;
					m_FilterIndexStr = data[index];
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
						m_FilterIndex = index2 - 1;
						m_FilterIndexStr = data[index2];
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

	public void OnClose()
	{
		OnItemSelect(null);
		this.SetActivate(active: false);
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
		if (isOpen)
		{
			isOpen = false;
			m_RoleBagItemListAdapter.SetAllIsNotNewAdd();
		}
	}

	private bool OnEvent(MPEventArgs args)
	{
		if (args.Type == MPETypes.ITEMDETIALEQUIPUSEBTNCLICK)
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

	private void OnToggleClick(bool isOn)
	{
		if (!isOn)
		{
			return;
		}
		AudioController.PlayBtn("system_xingnanghuan", mbOverlap: true);
		new List<string>().AddRange(LocalStringArray.bagtipFilterTitleTypeOfNameDic3[type]);
		RefreshDropdown();
		m_InputField.text = "";
		SetSelectData();
		int num = -1;
		for (int i = 0; i < m_Toggles.Count; i++)
		{
			if (m_Toggles[i].isOn)
			{
				num = i;
				break;
			}
		}
		clickedToggleIndex = num;
	}

	public void RefreshDropdown()
	{
		for (int i = 0; i < m_Toggles.Count; i++)
		{
			if (m_Toggles[i].isOn && i < _ToggleTitleSprites.Count && _ToggleTitleImage != null)
			{
				_ToggleTitleImage.sprite = _ToggleTitleSprites[i];
				_ToggleTitleText.SetLocalText(LocalStringArray.bagtiptags[i]);
			}
		}
		m_BagSelect.FindChildCustom<TextMeshProUGUI>("SelectText").SetLocalText(LocalString.allthings);
		m_BagSort.FindChildCustom<TextMeshProUGUI>("SelectText").SetLocalText(LocalString.defaultsort);
		m_BagLevel.FindChildCustom<TextMeshProUGUI>("SelectText").SetLocalText(LocalString.level_all);
		dropdown_BagLevel.value = 0;
		dropdown_BagSort.value = 0;
		dropdown_BagSort.onValueChanged.RemoveAllListeners();
		dropdown_BagLevel.onValueChanged.RemoveAllListeners();
		dropdown_BagSort.onValueChanged.AddListener(delegate(int index)
		{
			m_FilterIndexForSort = index - 1;
			m_FilterIndexStrForSort = dropdown_BagSort.options[index].text;
			RefreshBag();
		});
		dropdown_BagLevel.onValueChanged.AddListener(delegate(int index)
		{
			m_FilterIndexForLevel = index - 1;
			m_FilterIndexStrForLevel = dropdown_BagLevel.options[index].text;
			RefreshBag();
		});
		RefreshFilterForSort();
		RefreshFilterForLevel();
	}

	public void Refresh()
	{
		RefreshDropdown();
		RefreshBag();
	}

	public void OnEventRefresh()
	{
		if (AppGame.Instance.bShowIllustratedHandbook && m_IllustratedHandbookToggle.isOn)
		{
			return;
		}
		for (int i = 0; i < m_Toggles.Count; i++)
		{
			if (m_Toggles[i].isOn && i < _ToggleTitleSprites.Count && _ToggleTitleImage != null)
			{
				_ToggleTitleImage.sprite = _ToggleTitleSprites[i];
				_ToggleTitleText.SetLocalText(LocalStringArray.bagtiptags[i]);
			}
		}
		RefreshDontSortBag();
	}

	private void RefreshDontSortBagAndAddNewCreateItem(ArrayList list)
	{
		if ((!AppGame.Instance.bShowIllustratedHandbook || !m_IllustratedHandbookToggle.isOn) && list[1] is NpcEntity npcEntity && npcEntity.guid == PlayerController.Instance.guid)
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

	private void RefreshDontSortBagAndAddNewItem(ArrayList list)
	{
		if ((!AppGame.Instance.bShowIllustratedHandbook || !m_IllustratedHandbookToggle.isOn) && list[1] is NpcEntity npcEntity && npcEntity.guid == PlayerController.Instance.guid)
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

	public void RefreshDontSortBag()
	{
		if (AppGame.Instance.bShowIllustratedHandbook && m_IllustratedHandbookToggle.isOn)
		{
			return;
		}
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
		_BagFilterHanlder?.Invoke(dontSortModels);
		m_RoleBagItemListAdapter.SetItems(dontSortModels);
		RoleBagItemSlot[] componentsInChildren = m_RoleBagItemListAdapter.GetComponentsInChildren<RoleBagItemSlot>();
		SelectablePanel componentInChildren = m_RoleBagItemListAdapter.GetComponentInChildren<SelectablePanel>();
		if (componentInChildren != null)
		{
			componentInChildren.ReCalcSelectables();
			componentInChildren.CurrentSelection(null);
			componentInChildren.FirstSelectable = componentsInChildren[0].GetComponent<Selectable>();
			componentInChildren.OnFocus();
		}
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
				int curTaoluType = (int)SweetPotato.LearnViewNew.Instance.npcEntity.m_SpellManager.curTaoluType;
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

	public void RefreshBag()
	{
		OnItemSelect(null);
		List<Item> list = GetItemsNew(allItems: (!AppGame.Instance.bShowIllustratedHandbook || !m_IllustratedHandbookToggle.isOn) ? WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetAllItemsAsItem(IncEqu: true) : RoleBagDataModel.m_AllItemBase, toggles: m_Toggles);
		if (SweetPotato.LearnViewNew.Instance.isShowNpc)
		{
			list = GetItemsByTeam(list);
		}
		bool haveNew = false;
		List<RoleBagItemListModel> datas = list.Select(delegate(Item e)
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
		if (!AppGame.Instance.bShowIllustratedHandbook || !m_IllustratedHandbookToggle.isOn)
		{
			if (haveNew)
			{
				datas = SortBag(datas);
			}
			else
			{
				datas = GetItemsForLevel(datas);
				datas = GetItemsForSort(datas);
			}
		}
		dontSortModels = datas;
		_BagFilterHanlder?.Invoke(datas);
		m_RoleBagItemListAdapter.SetItems(datas);
		RoleBagItemSlot[] componentsInChildren = m_RoleBagItemListAdapter.GetComponentsInChildren<RoleBagItemSlot>();
		SelectablePanel componentInChildren = m_RoleBagItemListAdapter.GetComponentInChildren<SelectablePanel>();
		if (componentInChildren != null)
		{
			componentInChildren.ReCalcSelectables();
			componentInChildren.CurrentSelection(null);
			componentInChildren.FirstSelectable = componentsInChildren[0].GetComponent<Selectable>();
			componentInChildren.OnFocus();
		}
		Init();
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

	private void RefreshFilter(bool showContent = false, bool resetIndex = true)
	{
		if (resetIndex)
		{
			m_FilterIndex = -1;
			m_FilterIndexStr = "";
		}
		int key = 0;
		for (int i = 0; i < m_Toggles.Count; i++)
		{
			if (m_Toggles[i].isOn)
			{
				key = i;
			}
		}
		foreach (RectTransform item in m_BagSelectContentCreatedItem)
		{
			UnityEngine.Object.DestroyImmediate(item.gameObject);
		}
		m_BagSelectContentCreatedItem.Clear();
		List<string> list = new List<string>();
		list.AddRange(LocalStringArray.bagtipFilterTitleTypeOfNameDic3[key]);
		if (m_BagSelect.gameObject.activeSelf)
		{
			Button component = m_BagSelect.GetComponent<Button>();
			component.onClick.RemoveAllListeners();
			component.onClick.AddListener(delegate
			{
				AudioController.PlayBtn("system_renwudian");
				RefreshFilter(!m_BagSelectContent.gameObject.activeSelf, resetIndex: false);
			});
		}
		m_BagSelectContent.SetActivate(showContent);
		foreach (string name in list)
		{
			int index = list.IndexOf(name);
			RectTransform orCreatedOneFilterBtn = GetOrCreatedOneFilterBtn();
			_ = index;
			TextMeshProUGUI text = orCreatedOneFilterBtn.FindChildCustom<TextMeshProUGUI>("Text");
			Image itemselecticon = orCreatedOneFilterBtn.FindChildCustom<Image>("ItemSelectIcon");
			itemselecticon.SetActivate(m_FilterIndex == index - 1);
			text.SetLocalText(name);
			PointerInOutClickComponnet orAddComponent = orCreatedOneFilterBtn.GetOrAddComponent<PointerInOutClickComponnet>();
			orAddComponent.On_MouseIn = delegate
			{
				itemselecticon.SetActivate(active: true);
			};
			orAddComponent.On_MouseOut = delegate
			{
				if (m_FilterIndex != index - 1)
				{
					itemselecticon.SetActivate(active: false);
				}
			};
			orAddComponent.On_MouseClick = delegate
			{
				m_FilterIndex = index - 1;
				m_FilterIndexStr = name;
				m_BagSelect.FindChildCustom<TextMeshProUGUI>("SelectText").text = name;
				RefreshBag();
				RefreshFilter(showContent: false, resetIndex: false);
			};
		}
		dropdown_BagSelect.AddLocalOptions(list);
		SetSelectData();
	}

	private void RefreshFilterForSort(bool showContent = false, bool resetIndex = true)
	{
		if (resetIndex)
		{
			m_FilterIndexForSort = -1;
			m_FilterIndexStrForSort = "";
		}
		for (int i = 0; i < m_Toggles.Count; i++)
		{
			_ = m_Toggles[i].isOn;
		}
	}

	private void RefreshFilterForLevel(bool showContent = false, bool resetIndex = true)
	{
		if (resetIndex)
		{
			m_FilterIndexForLevel = -1;
			m_FilterIndexStrForLevel = "";
		}
		for (int i = 0; i < m_Toggles.Count; i++)
		{
			_ = m_Toggles[i].isOn;
		}
	}

	public void ReSelectItem()
	{
		if (m_SelectItem != null)
		{
			OnItemSelect(m_SelectItem);
		}
	}

	public void OnItemSelect(Item item)
	{
		m_SelectItem = item;
		m_ItemDetailView0.ShowItem(null);
		m_ItemDetailView1.ShowItem(null);
		if (item == null)
		{
			return;
		}
		if (item.IsEquip_NOS && !item.IsEquiped_NOS)
		{
			ItemStorage.ItemSlot equipSlotByPart = ItemStorage.GetEquipSlotByPart(item.GetEquip().partTypeId, (int)item.GetEquip().subTypeId);
			Item item2 = WorldManager.Instance.m_PlayerEntity.m_itemStorage.m_ItemLocker[(int)equipSlotByPart];
			m_ItemDetailView0.ShowItem(item, notPlayer: false, -1, item2);
			m_ItemDetailView1.ShowItem(item2);
		}
		else
		{
			if (item.Amount_NOS > 0)
			{
				m_ItemDetailView0.ShowItem(item);
			}
			else
			{
				m_ItemDetailView0.ShowItem(null);
			}
			m_ItemDetailView1.ShowItem(null);
		}
	}

	public void OnItemHover(Item item)
	{
		if (m_SelectItem == null)
		{
			if (item == null)
			{
				m_ItemDetailView0.ShowItem(null);
				m_ItemDetailView1.ShowItem(null);
			}
			else if (item.IsEquip_NOS && !item.IsEquiped_NOS)
			{
				ItemStorage.ItemSlot equipSlotByPart = ItemStorage.GetEquipSlotByPart(item.GetEquip().partTypeId, (int)item.GetEquip().subTypeId);
				Item item2 = WorldManager.Instance.m_PlayerEntity.m_itemStorage.m_ItemLocker[(int)equipSlotByPart];
				m_ItemDetailView0.ShowItem(item, notPlayer: false, -1, item2);
				m_ItemDetailView1.ShowItem(item2);
			}
			else
			{
				m_ItemDetailView0.ShowItem(item);
				m_ItemDetailView1.ShowItem(null);
			}
		}
	}

	private RectTransform GetOrCreatedOneFilterBtn()
	{
		RectTransform rectTransform = null;
		for (int i = 0; i < m_BagSelectContentCreatedItem.Count; i++)
		{
			if (!m_BagSelectContentCreatedItem[i].gameObject.activeSelf)
			{
				rectTransform = m_BagSelectContentCreatedItem[i];
			}
		}
		if (rectTransform == null)
		{
			rectTransform = UnityEngine.Object.Instantiate(m_BagSelectContentItemPrefab, m_BagSelectContent);
			m_BagSelectContentCreatedItem.Add(rectTransform);
		}
		rectTransform.SetActivate(active: true);
		rectTransform.SetAsLastSibling();
		return rectTransform;
	}

	private RectTransform GetOrCreatedOneFilterBtnForSort()
	{
		RectTransform rectTransform = null;
		for (int i = 0; i < m_BagSortContentCreatedItem.Count; i++)
		{
			if (!m_BagSortContentCreatedItem[i].gameObject.activeSelf)
			{
				rectTransform = m_BagSortContentCreatedItem[i];
			}
		}
		if (rectTransform == null)
		{
			rectTransform = UnityEngine.Object.Instantiate(m_BagSortContentItemPrefab, m_BagSortContent);
			m_BagSortContentCreatedItem.Add(rectTransform);
		}
		rectTransform.SetActivate(active: true);
		rectTransform.SetAsLastSibling();
		return rectTransform;
	}

	private RectTransform GetOrCreatedOneFilterBtnForLevel()
	{
		RectTransform rectTransform = null;
		for (int i = 0; i < m_BagLevelContentCreatedItem.Count; i++)
		{
			if (!m_BagLevelContentCreatedItem[i].gameObject.activeSelf)
			{
				rectTransform = m_BagLevelContentCreatedItem[i];
			}
		}
		if (rectTransform == null)
		{
			rectTransform = UnityEngine.Object.Instantiate(m_BagLevelContentItemPrefab, m_BagLevelContent);
			m_BagLevelContentCreatedItem.Add(rectTransform);
		}
		rectTransform.SetActivate(active: true);
		rectTransform.SetAsLastSibling();
		return rectTransform;
	}

	private bool CheckFilter(Item item)
	{
		if (type == 0)
		{
			return true;
		}
		item.InitFilterType();
		if (item.filterType == type && (subtype == -1 || item.filterTypesubType == subtype))
		{
			return true;
		}
		return false;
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
		subtype = m_FilterIndex;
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
		for (int k = 0; k < allItems.Count; k++)
		{
			if (allItems[k] != null && CheckFilter(allItems[k]))
			{
				list2.Add(allItems[k]);
			}
		}
		return list2;
	}

	private List<RoleBagItemListModel> GetItemsForSort(List<RoleBagItemListModel> items)
	{
		string filterIndexStrForSort = m_FilterIndexStrForSort;
		int num = 0;
		for (int i = 0; i < LocalStringArray.bagtipsorts.Count; i++)
		{
			if (LocalStringArray.bagtipsorts[i].Equals(filterIndexStrForSort))
			{
				num = i;
				break;
			}
		}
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
		string filterIndexStrForLevel = m_FilterIndexStrForLevel;
		int num = 0;
		for (int i = 0; i < LocalStringArray.bagtiplevels.Count; i++)
		{
			if (LocalStringArray.bagtiplevels[i].Equals(filterIndexStrForLevel))
			{
				num = i;
				break;
			}
		}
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

	private List<Item> GetShowItems(List<Toggle> toggles, List<Item> allItems)
	{
		int num = 0;
		for (int i = 0; i < toggles.Count; i++)
		{
			if (toggles[i].isOn)
			{
				num = i;
			}
		}
		int num2 = num;
		int num3 = m_FilterIndex;
		string filterIndexStr = m_FilterIndexStr;
		List<Item> list = new List<Item>();
		while (true)
		{
			IL_0043:
			switch (num2)
			{
			case 0:
				if (num3 == -1)
				{
					list = allItems;
					break;
				}
				foreach (KeyValuePair<int, List<string>> item in LocalStringArray.bagtipFilterTitleTypeOfNameDic3)
				{
					if (item.Value.Contains(filterIndexStr))
					{
						num2 = item.Key;
						num3 = item.Value.IndexOf(filterIndexStr) - 1;
						goto IL_0043;
					}
				}
				list = allItems;
				break;
			case 1:
				foreach (Item allItem in allItems)
				{
					ItemPrototype itemPrototype4 = allItem.Proto_NOS();
					if (itemPrototype4 != null && itemPrototype4.type == 1 && itemPrototype4.subType == 1)
					{
						ItemEquip.mTemplateList.TryGetValue(itemPrototype4.itemId, out var value);
						if (num3 == -1)
						{
							list.Add(allItem);
						}
						else if (value != null && value.subTypeId == num3)
						{
							list.Add(allItem);
						}
					}
				}
				break;
			case 2:
				foreach (Item allItem2 in allItems)
				{
					ItemPrototype itemPrototype6 = allItem2.Proto_NOS();
					if (itemPrototype6 != null && itemPrototype6.type == 1 && ((itemPrototype6.subType >= 2) & (itemPrototype6.subType <= 4)))
					{
						if (num3 == -1)
						{
							list.Add(allItem2);
						}
						else if (num3 + 2 == itemPrototype6.subType)
						{
							list.Add(allItem2);
						}
					}
				}
				break;
			case 3:
				foreach (Item allItem3 in allItems)
				{
					ItemPrototype itemPrototype5 = allItem3.Proto_NOS();
					if (itemPrototype5 != null && itemPrototype5.type == 1 && ((itemPrototype5.subType >= 5) & (itemPrototype5.subType <= 8)))
					{
						if (num3 == -1)
						{
							list.Add(allItem3);
						}
						else if (num3 + 5 == itemPrototype5.subType)
						{
							list.Add(allItem3);
						}
					}
				}
				break;
			case 4:
			{
				HashSet<int> hashSet11 = new HashSet<int>();
				bool flag5 = false;
				if (num3 == -1)
				{
					flag5 = true;
				}
				if (num3 == 0 || flag5)
				{
					hashSet11.Add(5);
					hashSet11.Add(24);
				}
				if (num3 == 1 || flag5)
				{
					hashSet11.Add(4);
				}
				if (num3 == 2 || flag5)
				{
					hashSet11.Add(6);
				}
				foreach (Item allItem4 in allItems)
				{
					ItemPrototype itemPrototype9 = allItem4.Proto_NOS();
					if (itemPrototype9 != null && itemPrototype9.type == 4 && hashSet11.Contains(itemPrototype9.subType))
					{
						list.Add(allItem4);
					}
				}
				break;
			}
			case 5:
			{
				HashSet<int> hashSet5 = new HashSet<int>();
				HashSet<int> hashSet6 = new HashSet<int>();
				bool flag2 = false;
				if (num3 == -1)
				{
					flag2 = true;
				}
				if (num3 == 0 || flag2)
				{
					hashSet5.Add(2);
					hashSet5.Add(3);
				}
				if (num3 == 1 || flag2)
				{
					hashSet5.Add(1);
					hashSet5.Add(5);
					hashSet6.Add(9);
					hashSet6.Add(10);
					hashSet6.Add(11);
					hashSet6.Add(12);
					hashSet6.Add(13);
					hashSet6.Add(14);
					hashSet6.Add(18);
					hashSet6.Add(22);
					hashSet6.Add(23);
					hashSet6.Add(27);
					hashSet6.Add(28);
					hashSet6.Add(30);
				}
				if (num3 == 2 || flag2)
				{
					hashSet5.Add(6);
					hashSet5.Add(7);
					hashSet5.Add(11);
					hashSet5.Add(12);
					hashSet5.Add(13);
					hashSet5.Add(15);
					hashSet5.Add(18);
					hashSet5.Add(19);
					hashSet5.Add(20);
				}
				if (num3 == 3 || flag2)
				{
					hashSet5.Add(8);
					hashSet5.Add(9);
					hashSet5.Add(10);
					hashSet5.Add(14);
					hashSet5.Add(17);
					hashSet5.Add(21);
					hashSet5.Add(22);
					hashSet5.Add(23);
					hashSet5.Add(24);
				}
				foreach (Item allItem5 in allItems)
				{
					ItemPrototype itemPrototype3 = allItem5.Proto_NOS();
					if (itemPrototype3 != null)
					{
						if (itemPrototype3.type == 3 && hashSet5.Contains(itemPrototype3.subType))
						{
							list.Add(allItem5);
						}
						if (itemPrototype3.type == 4 && hashSet6.Contains(itemPrototype3.subType))
						{
							list.Add(allItem5);
						}
					}
				}
				break;
			}
			case 6:
			{
				HashSet<int> hashSet9 = new HashSet<int>();
				HashSet<int> hashSet10 = new HashSet<int>();
				bool flag4 = false;
				if (num3 == -1)
				{
					flag4 = true;
				}
				if (num3 == 0 || flag4)
				{
					hashSet10.Add(7);
				}
				foreach (Item allItem6 in allItems)
				{
					ItemPrototype itemPrototype8 = allItem6.Proto_NOS();
					if (itemPrototype8 != null)
					{
						if (itemPrototype8.type == 3 && hashSet9.Contains(itemPrototype8.subType))
						{
							list.Add(allItem6);
						}
						if (itemPrototype8.type == 4 && hashSet10.Contains(itemPrototype8.subType))
						{
							list.Add(allItem6);
						}
					}
				}
				break;
			}
			case 7:
			{
				HashSet<int> hashSet7 = new HashSet<int>();
				HashSet<int> hashSet8 = new HashSet<int>();
				bool flag3 = false;
				if (num3 == -1)
				{
					flag3 = true;
				}
				if (num3 == 0 || flag3)
				{
					hashSet8.Add(15);
					hashSet8.Add(20);
				}
				if (num3 == 1 || flag3)
				{
					hashSet8.Add(17);
				}
				if (num3 == 2 || flag3)
				{
					hashSet8.Add(8);
					hashSet8.Add(16);
				}
				if (num3 == 3 || flag3)
				{
					hashSet7.Add(16);
					hashSet8.Add(21);
				}
				foreach (Item allItem7 in allItems)
				{
					ItemPrototype itemPrototype7 = allItem7.Proto_NOS();
					if (itemPrototype7 != null)
					{
						if (itemPrototype7.type == 3 && hashSet7.Contains(itemPrototype7.subType))
						{
							list.Add(allItem7);
						}
						if (itemPrototype7.type == 4 && hashSet8.Contains(itemPrototype7.subType))
						{
							list.Add(allItem7);
						}
					}
				}
				break;
			}
			case 8:
			{
				HashSet<int> hashSet12 = new HashSet<int>();
				HashSet<int> hashSet13 = new HashSet<int>();
				bool flag6 = false;
				if (num3 == -1)
				{
					flag6 = true;
				}
				if (num3 == 0 || flag6)
				{
					hashSet13.Add(3);
					hashSet13.Add(29);
				}
				foreach (Item allItem8 in allItems)
				{
					ItemPrototype itemPrototype10 = allItem8.Proto_NOS();
					if (itemPrototype10 != null)
					{
						if (itemPrototype10.type == 3 && hashSet12.Contains(itemPrototype10.subType))
						{
							list.Add(allItem8);
						}
						if (itemPrototype10.type == 4 && hashSet13.Contains(itemPrototype10.subType))
						{
							list.Add(allItem8);
						}
					}
				}
				break;
			}
			case 9:
			{
				HashSet<int> hashSet2 = new HashSet<int>();
				HashSet<int> hashSet3 = new HashSet<int>();
				HashSet<int> hashSet4 = new HashSet<int>();
				bool flag = false;
				if (num3 == -1)
				{
					flag = true;
				}
				if (num3 == 0 || flag)
				{
					hashSet4.Add(1);
					hashSet4.Add(2);
					hashSet4.Add(3);
					hashSet4.Add(4);
					hashSet4.Add(5);
				}
				if (num3 == 1 || flag)
				{
					hashSet4.Add(6);
				}
				if (num3 == 2 || flag)
				{
					hashSet3.Add(10);
					hashSet3.Add(19);
					hashSet3.Add(28);
					hashSet3.Add(30);
					hashSet3.Add(26);
					hashSet2.Add(4);
				}
				foreach (Item allItem9 in allItems)
				{
					ItemPrototype itemPrototype2 = allItem9.Proto_NOS();
					if (itemPrototype2 != null)
					{
						if (itemPrototype2.type == 3 && hashSet2.Contains(itemPrototype2.subType))
						{
							list.Add(allItem9);
						}
						if (itemPrototype2.type == 4 && hashSet3.Contains(itemPrototype2.subType))
						{
							list.Add(allItem9);
						}
						if (itemPrototype2.type == 2 && hashSet4.Contains(itemPrototype2.subType))
						{
							list.Add(allItem9);
						}
					}
				}
				break;
			}
			case 10:
			{
				HashSet<int> hashSet = new HashSet<int>();
				_ = -1;
				hashSet.Add(25);
				foreach (Item allItem10 in allItems)
				{
					ItemPrototype itemPrototype = allItem10.Proto_NOS();
					if (itemPrototype != null && itemPrototype.type == 4 && hashSet.Contains(itemPrototype.subType))
					{
						list.Add(allItem10);
					}
				}
				break;
			}
			}
			break;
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

	public void OpenAllBag()
	{
		foreach (Toggle toggle in m_Toggles)
		{
			toggle.SetIsOnWithoutNotify(value: false);
		}
		if (m_AllBagToggle != null)
		{
			m_AllBagToggle.isOn = true;
		}
	}

	private void InpuFeildOnSelect(string str)
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Input);
		m_InputField.placeholder.GetComponent<TextMeshProUGUI>().text = "";
	}

	private void InpuFeildOnDeselect(string str)
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Nomal);
		m_InputField.placeholder.GetComponent<TextMeshProUGUI>().SetLocalText(LocalString.finditem);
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
			Refresh();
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

	public void StartBagYinDaoTip()
	{
		_BagYinDaoTip.SetActivate(active: true);
		_BagYinDaoTip.StartTip();
	}

	public void StartBagTianGongTuYinDaoTip()
	{
		if (!(WorldManager.Instance != null) || WorldManager.Instance.m_PlayerEntity == null || WorldManager.Instance.m_PlayerEntity.m_Yindao == null || !WorldManager.Instance.m_PlayerEntity.m_Yindao.Contains(6))
		{
			_BagTianGongTuYinDaoTip.SetActivate(active: true);
			_BagTianGongTuYinDaoTip.StartTip();
		}
	}

	private void OnIllustratedHandbookToggleValueChanged(bool bSelected)
	{
		RefreshBag();
	}
}
