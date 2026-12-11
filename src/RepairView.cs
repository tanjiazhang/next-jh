using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RepairView : Form
{
	public static RepairView Instance;

	public RectTransform bgMask;

	public Button m_CloseBtn;

	public ShopStoreViewItemListAdapter m_PlayerBagItemsAdapter;

	public TextMeshProUGUI m_PlayerZongJiaText;

	public TextMeshProUGUI m_PlayerQianShanBiText;

	public TextMeshProUGUI m_PlayerQianShanBiNameText;

	public List<Toggle> m_PlayerBagFilterToggles = new List<Toggle>();

	public Sprite[] m_GouXuanSprite;

	public Sprite m_ActivePiLiangGouMaiSprite;

	public Sprite m_UnActivePiLiangGouMaiSprite;

	private int m_PlayerMoneyCount;

	public bool isRepair;

	public Button m_PiLiangBtn;

	private bool m_PiLiangXiuLi;

	public Button m_XiuLiBtn;

	public Button m_PiLiangAll;

	public Image img_PiLiangAll;

	private bool isSelectAll;

	private int m_XiuLiCount;

	private int m_SellZongJia;

	public Sprite m_ActivePiLiangChuShouSprite;

	public Sprite m_UnActivePiLiangChuShouSprite;

	public RectTransform zongjiaRoot;

	public TMP_Dropdown m_PlayerSort;

	public TMP_Dropdown m_PlayerLevel;

	public TMP_InputField m_PlayerInputName;

	public bool isFullMatch = true;

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Repair);
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Repair);
	}

	protected override void Awake()
	{
		base.Awake();
		AudioController.PlayBtn("system_shangdiankai");
		Instance = this;
		m_PiLiangAll.SetActivate(active: false);
		m_CloseBtn.onClick.RemoveAllListeners();
		m_CloseBtn.onClick.AddListener(delegate
		{
			OnClickClose();
		});
		m_PiLiangAll.onClick.RemoveAllListeners();
		m_PiLiangAll.onClick.AddListener(SelectAll);
		m_PiLiangBtn.onClick.RemoveAllListeners();
		m_PiLiangBtn.onClick.AddListener(PiLiangXiuLi);
		m_XiuLiBtn.onClick.RemoveAllListeners();
		m_XiuLiBtn.onClick.AddListener(XiuLi);
		foreach (Toggle playerBagFilterToggle in m_PlayerBagFilterToggles)
		{
			playerBagFilterToggle.onValueChanged.RemoveAllListeners();
			playerBagFilterToggle.onValueChanged.AddListener(delegate(bool ison)
			{
				if (ison)
				{
					RefreshXiuLi();
				}
			});
		}
		m_PlayerSort.AddLocalOptions(LocalStringArray.bagtipsorts);
		m_PlayerSort.onValueChanged.AddListener(delegate
		{
			RefreshXiuLiBag();
		});
		m_PlayerSort.value = 0;
		m_PlayerLevel.AddLocalOptions(LocalStringArray.bagtiplevels);
		m_PlayerLevel.onValueChanged.AddListener(delegate
		{
			RefreshXiuLiBag();
		});
		m_PlayerLevel.value = 0;
		m_PlayerInputName.onValueChanged.AddListener(delegate
		{
			InpuFeildChance(m_PlayerInputName);
		});
		m_PlayerInputName.onSelect.AddListener(delegate
		{
			InpuFeildOnSelect(m_PlayerInputName);
		});
		m_PlayerInputName.onDeselect.AddListener(delegate
		{
			InpuFeildOnDeselect(m_PlayerInputName);
		});
		m_PlayerInputName.onEndEdit.AddListener(delegate
		{
			InpuFeildOnEndEdit(m_PlayerInputName);
		});
	}

	private void InpuFeildChance(TMP_InputField input)
	{
		string key = "";
		if (!KeywordFilter.CanPass(input.text, out key))
		{
			Tools.MsgBox(LocalString.illegelinput, null, confirmBtnOnly: true);
			input.text = "";
		}
		else if (input == m_PlayerInputName)
		{
			RefreshXiuLiBag();
		}
	}

	private void InpuFeildOnSelect(TMP_InputField input)
	{
		input.placeholder.GetComponent<TextMeshProUGUI>().text = "";
	}

	private void InpuFeildOnDeselect(TMP_InputField input)
	{
		input.placeholder.GetComponent<TextMeshProUGUI>().text = LocalString.finditem;
	}

	private void InpuFeildOnEndEdit(TMP_InputField input)
	{
		string key = "";
		if (!KeywordFilter.CanPass(input.text, out key))
		{
			input.text = "";
		}
	}

	private void CalXiuLiPrice()
	{
		int num = 0;
		int num2 = 0;
		List<ShopStoreViewItemModel> list = m_PlayerBagItemsAdapter.Data.Where((ShopStoreViewItemModel e) => e.Selected).ToList();
		if (list.Count > 1 || (list.Count == 1 && list[0].m_PiLiang))
		{
			foreach (ShopStoreViewItemModel item in list)
			{
				num += item.m_TempItem.Amount_NOS;
				num2 += item.m_TempItem.Amount_NOS * item.m_TempItem.RepairPrice();
			}
		}
		else if (list.Count == 1 && !list[0].m_PiLiang)
		{
			ShopStoreViewItemModel shopStoreViewItemModel = list.First();
			if (m_XiuLiCount > shopStoreViewItemModel.m_TempItem.Amount_NOS)
			{
				m_XiuLiCount = shopStoreViewItemModel.m_TempItem.Amount_NOS;
			}
			num = m_XiuLiCount;
			num2 += num * shopStoreViewItemModel.m_TempItem.RepairPrice();
		}
		m_PlayerZongJiaText.SetLocalText(num2.ToString());
		m_SellZongJia = num2;
		m_PlayerQianShanBiNameText.SetLocalText(LocalString.coin);
		m_PlayerMoneyCount = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money);
		m_PlayerQianShanBiText.SetLocalText(m_PlayerMoneyCount.ToString());
		LayoutRebuilder.ForceRebuildLayoutImmediate(zongjiaRoot);
		if (m_PlayerMoneyCount < m_SellZongJia || m_SellZongJia == 0)
		{
			m_XiuLiBtn.interactable = false;
		}
		else
		{
			m_XiuLiBtn.interactable = true;
		}
	}

	private void ChangeXiuLiCount(int count)
	{
		AudioController.PlayBtn("system_shangdiansl");
		m_XiuLiCount += count;
		if (m_XiuLiCount <= 0)
		{
			m_XiuLiCount = 0;
		}
		CalXiuLiPrice();
	}

	private void XiuLi()
	{
		List<ShopStoreViewItemModel> list = m_PlayerBagItemsAdapter.Data.Where((ShopStoreViewItemModel e) => e.Selected).ToList();
		if (list.Count > 1 || (list.Count == 1 && list[0].m_PiLiang))
		{
			foreach (ShopStoreViewItemModel item in list)
			{
				item.m_Item.Repair();
			}
		}
		else if (list.Count == 1 && !list[0].m_PiLiang)
		{
			list[0].m_Item.Repair();
		}
		if (AppGame.Instance.m_MobileTest)
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ShowItemDetail(null, Vector2.zero);
		}
		RefreshXiuLi();
	}

	public void OpenXiuLi()
	{
		RefreshXiuLi();
	}

	public void RefreshXiuLi()
	{
		RefreshXiuLiBag();
		isSelectAll = false;
		img_PiLiangAll.sprite = m_GouXuanSprite[isSelectAll ? 1 : 0];
		m_PlayerBagItemsAdapter.SetPiLiang(m_PiLiangXiuLi);
		CalXiuLiPrice();
	}

	public void RefreshXiuLiBag()
	{
		List<Item> allItemsAsItem = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetAllItemsAsItem(IncEqu: true);
		List<Item> equipedItems = new List<Item>();
		List<Item> list = allItemsAsItem.Where(delegate(Item e)
		{
			if (e.CanRepair_NOS)
			{
				if (e.IsEquiped_NOS)
				{
					equipedItems.Add(e);
					return false;
				}
				return true;
			}
			return false;
		}).ToList();
		list.InsertRange(0, equipedItems);
		List<ShopStoreViewItemModel> source = list.Select((Item e) => new ShopStoreViewItemModel
		{
			m_Item = e,
			isPlayer = true
		}).ToList();
		List<ItemPrototype> allItems = source.Select((ShopStoreViewItemModel e) => e.m_Item.Proto_NOS()).ToList();
		allItems = GetShowItems(m_PlayerBagFilterToggles, allItems);
		HashSet<long> showItemIds = allItems.Select((ItemPrototype e) => e.itemId).ToHashSet();
		source = source.Where((ShopStoreViewItemModel e) => showItemIds.Contains(e.m_Item.m_pProtoId)).ToList();
		source = FilterModel(isPlayer: true, source);
		m_PlayerBagItemsAdapter.SetItems(source);
	}

	private List<ShopStoreViewItemModel> FilterModel(bool isPlayer, List<ShopStoreViewItemModel> models)
	{
		int num = 0;
		bool isAscending = false;
		bool flag = false;
		string value = string.Empty;
		if (isPlayer)
		{
			num = m_PlayerLevel.value;
			isAscending = m_PlayerSort.value == 1;
			value = m_PlayerInputName.text;
		}
		flag = num == 0;
		List<ShopStoreViewItemModel> list = new List<ShopStoreViewItemModel>();
		foreach (ShopStoreViewItemModel model in models)
		{
			ShopStoreViewItemModel shopStoreViewItemModel = model;
			if (flag)
			{
				if (string.IsNullOrEmpty(value))
				{
					list.Add(shopStoreViewItemModel);
				}
				else if (isFullMatch)
				{
					if (shopStoreViewItemModel.m_TempItem.Name_NOS.Equals(value))
					{
						list.Add(model);
					}
				}
				else if (shopStoreViewItemModel.m_TempItem.Name_NOS.Contains(value))
				{
					list.Add(model);
				}
			}
			else
			{
				if (shopStoreViewItemModel.m_TempItem.m_Level != num - 1)
				{
					continue;
				}
				if (string.IsNullOrEmpty(value))
				{
					list.Add(model);
				}
				else if (isFullMatch)
				{
					if (shopStoreViewItemModel.m_TempItem.Name_NOS.Equals(value))
					{
						list.Add(model);
					}
				}
				else if (shopStoreViewItemModel.m_TempItem.Name_NOS.Contains(value))
				{
					list.Add(model);
				}
			}
		}
		list.Sort(delegate(ShopStoreViewItemModel item1, ShopStoreViewItemModel item2)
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
			int num2 = (num2 = item1.m_TempItem.m_Level.CompareTo(item2.m_TempItem.m_Level));
			if (num2 != 0)
			{
				if (!isAscending)
				{
					return -num2;
				}
				return num2;
			}
			int num3 = item1.m_TempItem.m_Quality.CompareTo(item2.m_TempItem.m_Quality);
			if (num3 != 0)
			{
				if (!isAscending)
				{
					return -num3;
				}
				return num3;
			}
			int num4 = item1.m_TempItem.GetSellPrice().CompareTo(item2.m_TempItem.GetSellPrice());
			return (!isAscending) ? (-num4) : num4;
		});
		return list;
	}

	public void CheckPiLiang(ShopStoreViewItemListAdapter adapter = null)
	{
		CheckPiLiangXiuLi();
		CalXiuLiPrice();
	}

	public void CheckPiLiangXiuLi()
	{
		List<ShopStoreViewItemModel> list = m_PlayerBagItemsAdapter.Data.Where((ShopStoreViewItemModel e) => e.Selected).ToList();
		m_XiuLiCount = ((list.Count > 0) ? 1 : 0);
		ChangeXiuLiCount(0);
	}

	public void SelectAll()
	{
		isSelectAll = !isSelectAll;
		img_PiLiangAll.sprite = m_GouXuanSprite[isSelectAll ? 1 : 0];
		for (int i = 0; i < m_PlayerBagItemsAdapter.Data.Count; i++)
		{
			m_PlayerBagItemsAdapter.Data[i].Selected = isSelectAll;
			m_PlayerBagItemsAdapter.ForceUpdateViewsHolderIfVisible(i);
		}
		CheckPiLiang();
	}

	public void PiLiangXiuLi()
	{
		m_PiLiangXiuLi = !m_PiLiangXiuLi;
		m_PiLiangAll.SetActivate(m_PiLiangXiuLi);
		isSelectAll = false;
		img_PiLiangAll.sprite = m_GouXuanSprite[isSelectAll ? 1 : 0];
		m_PiLiangBtn.image.sprite = (m_PiLiangXiuLi ? m_ActivePiLiangGouMaiSprite : m_UnActivePiLiangGouMaiSprite);
		_ = m_PiLiangXiuLi;
		m_PlayerBagItemsAdapter.SetPiLiang(m_PiLiangXiuLi);
		CalXiuLiPrice();
	}

	private List<ItemPrototype> GetShowItems(List<Toggle> toggles, List<ItemPrototype> allItems)
	{
		int num = 0;
		for (int i = 0; i < toggles.Count; i++)
		{
			if (toggles[i].isOn)
			{
				num = i;
			}
		}
		List<ItemPrototype> list = new List<ItemPrototype>();
		switch (num)
		{
		case 0:
			list = allItems;
			break;
		case 1:
			foreach (ItemPrototype allItem in allItems)
			{
				ItemPrototype itemPrototype7 = allItem;
				if (itemPrototype7.type == 1 && itemPrototype7.subType == 1)
				{
					list.Add(allItem);
				}
			}
			break;
		case 2:
			foreach (ItemPrototype allItem2 in allItems)
			{
				ItemPrototype itemPrototype6 = allItem2;
				if (itemPrototype6.type == 1 && ((itemPrototype6.subType >= 2) & (itemPrototype6.subType <= 4)))
				{
					list.Add(allItem2);
				}
			}
			break;
		case 3:
			foreach (ItemPrototype allItem3 in allItems)
			{
				ItemPrototype itemPrototype5 = allItem3;
				if (itemPrototype5.type == 1 && ((itemPrototype5.subType >= 5) & (itemPrototype5.subType <= 8)))
				{
					list.Add(allItem3);
				}
			}
			break;
		case 4:
			foreach (ItemPrototype allItem4 in allItems)
			{
				ItemPrototype itemPrototype4 = allItem4;
				if (itemPrototype4.type == 4 && itemPrototype4.subType <= 6)
				{
					list.Add(allItem4);
				}
			}
			break;
		case 5:
			foreach (ItemPrototype allItem5 in allItems)
			{
				if (allItem5.type == 3)
				{
					list.Add(allItem5);
				}
			}
			break;
		case 6:
			foreach (ItemPrototype allItem6 in allItems)
			{
				ItemPrototype itemPrototype3 = allItem6;
				if (itemPrototype3.type == 4 && itemPrototype3.subType > 6 && itemPrototype3.subType != 15 && itemPrototype3.subType != 8 && itemPrototype3.subType != 16)
				{
					list.Add(allItem6);
				}
			}
			break;
		case 7:
			foreach (ItemPrototype allItem7 in allItems)
			{
				ItemPrototype itemPrototype2 = allItem7;
				if (itemPrototype2.type == 4 && (itemPrototype2.subType == 15 || itemPrototype2.subType == 8 || itemPrototype2.subType == 16))
				{
					list.Add(allItem7);
				}
			}
			break;
		case 8:
			foreach (ItemPrototype allItem8 in allItems)
			{
				ItemPrototype itemPrototype = allItem8;
				if (itemPrototype.type == 4 && itemPrototype.subType == 3)
				{
					list.Add(allItem8);
				}
			}
			break;
		}
		return list;
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_SHOP_STORE_VIEW_NEW;
	}

	public void OnClickClose()
	{
		CanvasGroup bgMaskCanvasGroup = bgMask.GetOrAddComponent<CanvasGroup>();
		bgMaskCanvasGroup.alpha = 1f;
		DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
		{
			bgMaskCanvasGroup.alpha = v;
		}, 0f, 0.25f))
			.AppendCallback(delegate
			{
				if (!SafeClose())
				{
					Close();
				}
			});
		(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ShowItemDetail(null, new Vector2(-210f, 40f));
	}

	public override void Close()
	{
		base.Close();
		AudioController.PlayBtn("system_tongyongguan");
	}
}
