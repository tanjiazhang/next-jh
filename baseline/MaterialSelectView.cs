using System;
using System.Collections.Generic;
using System.Linq;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MaterialSelectView : Form
{
	[Header("左边背包")]
	public TextMeshProUGUI title;

	public RectTransform typePrefab;

	public RectTransform typeParent;

	public TMP_Dropdown sortDropdown;

	public TMP_Dropdown levelDropdown;

	public TMP_InputField name_input;

	public Toggle illustratedHandbookToggle;

	public RoleBagItemListAdapter roleBagItemListAdapter;

	[Header("中间详情")]
	public ItemDetailView itemDetailView;

	[Header("右边详情")]
	public RectTransform details;

	public RectTransform qualityRect;

	public RectTransform qualityRate;

	public TextMeshProUGUI numText;

	public Button btn_Add;

	public Button btn_Sub;

	public Button btn_Ok;

	private static MaterialSelectView m_Instance;

	public Action<Item, int> OnChooseItemCallBack;

	private BagChooseData _preinstallChooseData;

	public RoleBagItemListModel selectItem;

	private Filtrate filtrate;

	private bool hasExtraItem;

	private int subtype;

	private ShowType showType = ShowType.None;

	private ItemStorage storage;

	private Item m_SelectItem;

	private bool isFullMatch = true;

	private int selectNum;

	private int maxSelectNum = 20;

	public static Dictionary<int, List<float>> increase = new Dictionary<int, List<float>>
	{
		{
			0,
			new List<float> { -2f, 2f, 0f, 0f, 0f }
		},
		{
			1,
			new List<float> { -2.2f, 0.5f, 1.7f, 0f, 0f }
		},
		{
			2,
			new List<float> { -2f, 0.2f, 0.5f, 1.3f, 0f }
		},
		{
			3,
			new List<float> { -2.2f, 0.2f, 0.6f, 1.4f, 0f }
		},
		{
			4,
			new List<float> { -2.1f, -0.9f, 0.5f, 0.7f, 1.8f }
		}
	};

	public static MaterialSelectView Instance => m_Instance;

	public BagChooseData preinstallChooseData
	{
		get
		{
			return _preinstallChooseData;
		}
		set
		{
			_preinstallChooseData = value;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		m_Instance = this;
		btn_Add.onClick.AddListener(delegate
		{
			if (m_SelectItem != null)
			{
				selectNum++;
				selectNum = Mathf.Clamp(selectNum, 0, storage.GetItemCount(m_SelectItem.GetItemPro().itemId));
				selectNum = Mathf.Clamp(selectNum, 0, maxSelectNum);
				numText.SetLocalText(selectNum.ToString());
				RefreshQualityRate();
			}
		});
		btn_Sub.onClick.AddListener(delegate
		{
			if (m_SelectItem != null && selectNum != 1)
			{
				selectNum--;
				numText.SetLocalText(selectNum.ToString());
				RefreshQualityRate();
			}
		});
		btn_Ok.onClick.AddListener(delegate
		{
			if (m_SelectItem == null || selectNum == 0)
			{
				Tools.ShowItemUsedPop(LocalString.selectMaterial);
			}
			else
			{
				OnChooseItemCallBack?.Invoke(m_SelectItem, selectNum);
				OnClickClose();
			}
		});
		sortDropdown.onValueChanged.AddListener(delegate
		{
			RefreshBag();
		});
		levelDropdown.onValueChanged.AddListener(delegate
		{
			RefreshBag();
		});
		name_input.onValueChanged.AddListener(delegate
		{
			RefreshBag();
		});
		illustratedHandbookToggle.onValueChanged.AddListener(delegate
		{
			RefreshBag();
		});
		sortDropdown.AddLocalOptions(LocalStringArray.bagtipsorts);
		levelDropdown.AddLocalOptions(LocalStringArray.bagtiplevels);
		preinstallChooseData = new BagChooseData();
		itemDetailView.ShowItem(null);
		details.SetActivate(active: false);
	}

	public void SetFishChooseData(ChooseItemData itemdata)
	{
		preinstallChooseData.chooseType = BagChooseData.BagChooseType.Fish;
		preinstallChooseData.SetChoose(itemdata);
	}

	public void SetFishRodChooseData(ChooseItemData itemdata)
	{
		preinstallChooseData.chooseType = BagChooseData.BagChooseType.FishRod;
		preinstallChooseData.SetChoose(itemdata);
	}

	public void SetEquipChooseData(ItemEquip.EQUIP_PART type, ItemEquip.EQUIP_SUBTYPE subType)
	{
		preinstallChooseData.chooseType = BagChooseData.BagChooseType.ItemEquip;
		preinstallChooseData.SetChoose(type, subType);
	}

	public void SetJingMaiChooseData(ChooseItemData itemdata)
	{
		preinstallChooseData.chooseType = BagChooseData.BagChooseType.JingMaiChooseItemData;
		preinstallChooseData.SetChoose(itemdata);
	}

	public void SetTianGongTuChooseData(ChooseItemData itemdata)
	{
		preinstallChooseData.chooseType = BagChooseData.BagChooseType.TianGongTu;
		preinstallChooseData.SetChoose(itemdata);
	}

	public void SetJingYuZhuXuanZe(ChooseItemData itemdata)
	{
		preinstallChooseData.chooseType = BagChooseData.BagChooseType.JingYuZhu;
		preinstallChooseData.SetChoose(itemdata);
	}

	public void SetPaiMaiHangData(ChooseItemData itemdata)
	{
		preinstallChooseData.chooseType = BagChooseData.BagChooseType.PaiMaiHang;
		preinstallChooseData.SetChoose(itemdata);
	}

	public void SetItemTypeChooseData(ItemPrototype._CLASS type, ItemPrototype._SUB_CLASS subType)
	{
		preinstallChooseData.chooseType = BagChooseData.BagChooseType.ItemPrototype;
		preinstallChooseData.SetChoose(type, subType);
	}

	public void SetBaoWuFiltrate(int index)
	{
		preinstallChooseData.chooseType = BagChooseData.BagChooseType.BaoWu;
		preinstallChooseData.baowuIndex = index;
		preinstallChooseData.SetChoose(ItemEquip.EQUIP_PART.EP_JEWELRY, ItemEquip.EQUIP_SUBTYPE.ES_SHOU_SHI_Treasure);
	}

	public void ShowBag()
	{
		storage = WorldManager.Instance.m_PlayerEntity.m_itemStorage;
		Init();
		SetSelectData();
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
	}

	private void Init()
	{
		sortDropdown.SetValueWithoutNotify(0);
		levelDropdown.SetValueWithoutNotify(0);
		name_input.SetTextWithoutNotify("");
		selectItem = null;
		m_SelectItem = null;
		selectNum = 1;
		numText.SetLocalText("1");
	}

	public void SetFiltrate(Filtrate filtrate = Filtrate.All, bool hasExtra = false, int subtype = 0)
	{
		this.filtrate = filtrate;
		hasExtraItem = hasExtra;
		this.subtype = subtype;
	}

	public void SetShowType(ShowType showType = ShowType.None)
	{
		this.showType = showType;
	}

	protected override bool OnMPEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.ItemSelected)
		{
			if (args.Params[0] is RoleBagItemListHolder { Model: not null } roleBagItemListHolder)
			{
				selectItem = roleBagItemListHolder.Model;
				m_SelectItem = selectItem.m_Item;
				selectNum = 1;
				numText.SetLocalText(selectNum.ToString());
				itemDetailView.ShowItem(roleBagItemListHolder.Model.m_Item);
				itemDetailView.HidePriceAndButtons();
				details.SetActivate(active: true);
				btn_Ok.SetActivate(active: true);
				RefreshDetails();
			}
			else
			{
				itemDetailView.ShowItem(null);
				selectItem = null;
				m_SelectItem = null;
				details.SetActivate(active: false);
			}
		}
		return true;
	}

	private Dictionary<int, int> ReCalRate(Dictionary<int, int> qualityRatioDic)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int key = 0;
		if (m_SelectItem.m_Level >= 3)
		{
			key = m_SelectItem.m_Level - 2;
		}
		foreach (KeyValuePair<int, int> item in qualityRatioDic)
		{
			if (increase.ContainsKey(item.Key))
			{
				int num = Mathf.FloorToInt(increase[key][item.Key] * (float)selectNum * 100f);
				dictionary.Add(item.Key, item.Value + num);
			}
			else
			{
				dictionary.Add(item.Key, item.Value);
			}
		}
		return dictionary;
	}

	private void RefreshDetails()
	{
		switch (showType)
		{
		case ShowType.ShowQuality:
			qualityRect.SetActivate(active: true);
			RefreshQualityRate();
			break;
		case ShowType.None:
			qualityRect.SetActivate(active: false);
			break;
		}
	}

	private void RefreshQualityRate()
	{
		Dictionary<int, int> qualityRatioDic = new Dictionary<int, int>(BaseProbability.GetRatioDic(1000));
		qualityRatioDic = ReCalRate(qualityRatioDic);
		List<KeyValuePair<string, string>> list = RatioToString(qualityRatioDic, quality: true);
		for (int i = 0; i < qualityRate.childCount; i++)
		{
			qualityRate.GetChild(i).SetActivate(active: false);
		}
		int num = list.Count - qualityRate.childCount;
		GameObject original = qualityRate.GetChild(0).gameObject;
		for (int j = 0; j < num; j++)
		{
			UnityEngine.Object.Instantiate(original, qualityRate);
		}
		for (int k = 0; k < list.Count; k++)
		{
			Transform child = qualityRate.GetChild(k);
			child.GetChildComponentRecursively<TextMeshProUGUI>("Txt_Quality").SetLocalText(list[k].Key);
			child.GetChildComponentRecursively<TextMeshProUGUI>("Txt_Ratio").SetLocalText(list[k].Value);
			child.SetActivate(active: true);
		}
	}

	private static List<KeyValuePair<string, string>> RatioToString(Dictionary<int, int> ratioDic, bool quality, bool useColor = true)
	{
		string[] array = (quality ? LocalStringArray.QualityDes : LocalStringArray.LevelDes);
		List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
		foreach (KeyValuePair<int, int> item in ratioDic)
		{
			string empty = string.Empty;
			empty = ((!useColor) ? $"<color=#cbd1d1>{array[item.Key]}</color>" : string.Format(Tools.GetQualityColorStr(item.Key), array[item.Key]));
			string value = $"<color=#f0f0f0>{(float)item.Value / 100f}%</color>";
			list.Add(new KeyValuePair<string, string>(empty, value));
		}
		return list;
	}

	private void SetSelectData()
	{
		int key = (int)filtrate;
		List<string> data = new List<string>();
		data.AddRange(LocalStringArray.bagtipFilterTitleTypeOfNameDic[key]);
		if (data.Count > typeParent.childCount)
		{
			int num = data.Count - typeParent.childCount;
			for (int i = 0; i < num; i++)
			{
				UnityEngine.Object.Instantiate(typePrefab.gameObject, typeParent);
			}
			for (int j = 0; j < typeParent.childCount; j++)
			{
				int index = j;
				Transform child = typeParent.GetChild(j);
				child.SetActivate(active: true);
				TextMeshProUGUI childComponentRecursively = child.GetChildComponentRecursively<TextMeshProUGUI>("Text");
				child.FindChildRecursively("line").SetActivate(active: true);
				childComponentRecursively.SetLocalText(data[j]);
				child.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
				{
					RefreshColor(index, data.Count);
					RefreshBag();
				};
			}
		}
		else
		{
			for (int num2 = 0; num2 < typeParent.childCount; num2++)
			{
				int index2 = num2;
				Transform child2 = typeParent.GetChild(num2);
				if (num2 < data.Count)
				{
					child2.SetActivate(active: true);
					TextMeshProUGUI childComponentRecursively2 = child2.GetChildComponentRecursively<TextMeshProUGUI>("Text");
					child2.FindChildRecursively("line").SetActivate(active: true);
					childComponentRecursively2.SetLocalText(data[num2]);
					child2.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
					{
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
		typeParent.GetChild(index3).FindChildRecursively("line").SetActivate(active: false);
		typeParent.GetChild(0).GetComponent<PointerInOutClickComponnet>().On_MouseClick?.Invoke(null);
	}

	private void RefreshColor(int index, int length)
	{
		for (int i = 0; i < length; i++)
		{
			TextMeshProUGUI childComponentRecursively = typeParent.GetChild(i).GetChildComponentRecursively<TextMeshProUGUI>("Text");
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

	public void RefreshBag()
	{
		List<Item> allItemsAsItem = storage.GetAllItemsAsItem(IncEqu: true);
		allItemsAsItem = GetItemsNew(allItemsAsItem);
		allItemsAsItem = Filter(allItemsAsItem);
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
		if (!AppGame.Instance.bShowIllustratedHandbook || !illustratedHandbookToggle.isOn)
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
		roleBagItemListAdapter.SetItems(datas);
		roleBagItemListAdapter.SetNormalizedPosition(1.0);
		if (datas.Count > 0)
		{
			roleBagItemListAdapter.GetCellViewsHolderIfVisible(0)?.OnClickItem();
		}
		else
		{
			itemDetailView.ShowItem(null);
			details.SetActivate(active: false);
		}
		RoleBagItemSlot[] componentsInChildren = roleBagItemListAdapter.GetComponentsInChildren<RoleBagItemSlot>();
		SelectablePanel componentInChildren = roleBagItemListAdapter.GetComponentInChildren<SelectablePanel>();
		if (componentInChildren != null)
		{
			componentInChildren.ReCalcSelectables();
			componentInChildren.CurrentSelection(null);
			componentInChildren.FirstSelectable = componentsInChildren[0].GetComponent<Selectable>();
			componentInChildren.OnFocus();
		}
	}

	private List<Item> Filter(List<Item> datasOnShow)
	{
		List<Item> allItemsAsItem = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetAllItemsAsItem(IncEqu: true);
		if (preinstallChooseData != null && preinstallChooseData.chooseType == BagChooseData.BagChooseType.JingYuZhu)
		{
			allItemsAsItem.Clear();
			allItemsAsItem.AddRange(JingYuZhuXuanZeView.Instance.m_JingYuZhuItems);
		}
		if (preinstallChooseData != null && preinstallChooseData.chooseType != BagChooseData.BagChooseType.None)
		{
			BagChooseData bagChooseData = preinstallChooseData;
			List<Item> list = new List<Item>();
			switch (bagChooseData.chooseType)
			{
			case BagChooseData.BagChooseType.ItemEquip:
				if (bagChooseData.equipType != ItemEquip.EQUIP_PART.EP_WEAPON && bagChooseData.equipSubType != ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_COUNT)
				{
					for (int k = 0; k < datasOnShow.Count; k++)
					{
						Item item3 = datasOnShow[k];
						if (item3.IsEquip_NOS && item3.GetEquip().partTypeId == (int)bagChooseData.equipType && item3.GetEquip().subTypeId == (uint)bagChooseData.equipSubType)
						{
							list.Add(item3);
						}
					}
				}
				else if (bagChooseData.equipType == ItemEquip.EQUIP_PART.EP_WEAPON && bagChooseData.equipSubType >= ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_START && bagChooseData.equipSubType <= ItemEquip.EQUIP_SUBTYPE.ES_AN_QI)
				{
					for (int l = 0; l < datasOnShow.Count; l++)
					{
						Item item4 = datasOnShow[l];
						if (item4.IsEquip_NOS && item4.GetEquip().partTypeId == (int)bagChooseData.equipType && item4.GetEquip().subTypeId == (uint)bagChooseData.equipSubType)
						{
							list.Add(item4);
						}
					}
				}
				else
				{
					for (int m = 0; m < datasOnShow.Count; m++)
					{
						list.Add(datasOnShow[m]);
					}
				}
				break;
			case BagChooseData.BagChooseType.ItemPrototype:
			{
				for (int num10 = 0; num10 < datasOnShow.Count; num10++)
				{
					Item item8 = datasOnShow[num10];
					if ((ItemPrototype._CLASS)item8.Proto_NOS().type == bagChooseData.itemType && (ItemPrototype._SUB_CLASS)item8.Proto_NOS().subType == bagChooseData.itemSubtype)
					{
						list.Add(item8);
					}
				}
				break;
			}
			case BagChooseData.BagChooseType.JingMaiChooseItemData:
			{
				ChooseItemData mChooseItemData = bagChooseData.mChooseItemData;
				switch (mChooseItemData.assisantType)
				{
				case AssisantType.DAOJU:
				{
					for (int num7 = 0; num7 < allItemsAsItem.Count; num7++)
					{
						ItemPrototype itemPrototype3 = allItemsAsItem[num7].Proto_NOS();
						if (mChooseItemData.chooseItemFromType == ChooseItemFromType.MiJi)
						{
							if ((((long)itemPrototype3.type == 3 && (long)itemPrototype3.subType == 18) || (hasExtraItem && itemPrototype3.miscvalue4 == "DAOJU")) && allItemsAsItem[num7].GetItemPro().quality > mChooseItemData.qianliMax)
							{
								list.Add(allItemsAsItem[num7]);
							}
						}
						else
						{
							if ((long)itemPrototype3.type != 3 || (long)itemPrototype3.subType != 6)
							{
								continue;
							}
							if (WashIntensifyView.Instance != null)
							{
								if (itemPrototype3.itemId >= 54022 && itemPrototype3.itemId <= 54028)
								{
									list.Add(allItemsAsItem[num7]);
								}
							}
							else
							{
								list.Add(allItemsAsItem[num7]);
							}
						}
					}
					break;
				}
				case AssisantType.DANYAO:
				{
					for (int num8 = 0; num8 < allItemsAsItem.Count; num8++)
					{
						ItemPrototype itemPrototype4 = allItemsAsItem[num8].Proto_NOS();
						if (mChooseItemData.chooseItemFromType == ChooseItemFromType.MiJi)
						{
							if ((((long)itemPrototype4.type == 3 && (long)itemPrototype4.subType == 19) || (hasExtraItem && itemPrototype4.miscvalue4 == "DANYAO")) && allItemsAsItem[num8].GetItemPro().quality > mChooseItemData.qianliMax)
							{
								list.Add(allItemsAsItem[num8]);
							}
						}
						else if ((long)itemPrototype4.type == 3 && (long)itemPrototype4.subType == 11)
						{
							list.Add(allItemsAsItem[num8]);
						}
					}
					break;
				}
				case AssisantType.MIJUAN:
				{
					for (int num2 = 0; num2 < allItemsAsItem.Count; num2++)
					{
						ItemPrototype itemPrototype2 = allItemsAsItem[num2].Proto_NOS();
						Item item6 = allItemsAsItem[num2];
						if (item6 == null || item6.GetItemPro() == null || (long)itemPrototype2.type != 3)
						{
							continue;
						}
						if (WashIntensifyView.Instance != null)
						{
							if ((long)itemPrototype2.subType == 13)
							{
								list.Add(allItemsAsItem[num2]);
							}
						}
						else if (mChooseItemData.chooseItemFromType == ChooseItemFromType.MiJi)
						{
							if ((((long)itemPrototype2.type != 3 || (long)itemPrototype2.subType != 20) && (!hasExtraItem || !(itemPrototype2.miscvalue4 == "MIJUAN"))) || item6.GetItemPro().quality <= mChooseItemData.qianliMax)
							{
								continue;
							}
							if (Tools.IsStrAvailable(item6.GetItemPro().miscvalue3))
							{
								string[] array2 = item6.GetItemPro().miscvalue3.Split('&');
								if (array2.Length != 2)
								{
									continue;
								}
								int num3 = int.Parse(array2[0]);
								string[] array3 = array2[1].Split('|');
								if (array3.Length != 0)
								{
									List<long> list2 = new List<long>();
									for (int num4 = 0; num4 < array3.Length; num4++)
									{
										list2.Add(int.Parse(array3[num4]));
									}
									bool flag = false;
									if (list2.Count > 0 && num3 == 12)
									{
										flag = list2.Contains(mChooseItemData.misValue1);
									}
									if (flag)
									{
										list.Add(allItemsAsItem[num2]);
									}
								}
							}
							else
							{
								list.Add(allItemsAsItem[num2]);
							}
						}
						else
						{
							if ((long)itemPrototype2.subType != 12)
							{
								continue;
							}
							if (Tools.IsStrAvailable(item6.GetItemPro().miscvalue3))
							{
								string[] array4 = item6.GetItemPro().miscvalue3.Split('&');
								if (array4.Length != 2)
								{
									continue;
								}
								int num5 = int.Parse(array4[0]);
								string[] array5 = array4[1].Split('|');
								if (array5.Length == 0)
								{
									continue;
								}
								List<long> list3 = new List<long>();
								for (int num6 = 0; num6 < array5.Length; num6++)
								{
									list3.Add(int.Parse(array5[num6]));
								}
								bool flag2 = false;
								if (list3.Count > 0)
								{
									switch (mChooseItemData.chooseItemFromType)
									{
									case ChooseItemFromType.JingMaiNormal:
										switch (num5)
										{
										case 3:
											flag2 = list3.Contains(mChooseItemData.misValue1);
											break;
										case 5:
											flag2 = list3.Contains(mChooseItemData.misValue2);
											break;
										}
										break;
									case ChooseItemFromType.JingMaiWuZang:
										switch (num5)
										{
										case 4:
											flag2 = list3.Contains(mChooseItemData.misValue1);
											break;
										case 5:
											flag2 = list3.Contains(mChooseItemData.misValue2);
											break;
										}
										break;
									case ChooseItemFromType.LianZhao:
										switch (num5)
										{
										case 9:
											flag2 = list3.Contains(mChooseItemData.misValue1);
											break;
										case 10:
											flag2 = list3.Contains(mChooseItemData.misValue2);
											break;
										}
										break;
									}
								}
								if (flag2)
								{
									list.Add(allItemsAsItem[num2]);
								}
							}
							else
							{
								list.Add(allItemsAsItem[num2]);
							}
						}
					}
					break;
				}
				}
				break;
			}
			case BagChooseData.BagChooseType.FixedItems:
			{
				for (int num9 = 0; num9 < datasOnShow.Count; num9++)
				{
					Item item7 = datasOnShow[num9];
					if (bagChooseData.fixedItemIDs.Contains(item7.m_pProtoId) && !list.Contains(datasOnShow[num9]))
					{
						list.Add(datasOnShow[num9]);
					}
				}
				break;
			}
			case BagChooseData.BagChooseType.LivingFiltrate:
			{
				for (int num = 0; num < datasOnShow.Count; num++)
				{
					ItemPrototype itemPrototype = datasOnShow[num].Proto_NOS();
					if (itemPrototype.type == 3 && itemPrototype.subType >= 1 && itemPrototype.subType <= 5 && (!Tools.IsStrAvailable(itemPrototype.miscvalue3) || !itemPrototype.miscvalue3.Contains('&')))
					{
						continue;
					}
					string[] array = itemPrototype.miscvalue3.Split('&');
					if (array.Length >= 2 && int.Parse(array[0]) == 11 && (bagChooseData.fixedItemIDs == null || !bagChooseData.fixedItemIDs.Contains(datasOnShow[num].m_pProtoId)))
					{
						string obj = array[1];
						int livingType = (int)bagChooseData.livingType;
						if (obj.Contains(livingType.ToString()))
						{
							list.Add(datasOnShow[num]);
						}
					}
				}
				break;
			}
			case BagChooseData.BagChooseType.TianGongTu:
			{
				for (int n = 0; n < allItemsAsItem.Count; n++)
				{
					Item item5 = allItemsAsItem[n];
					if (item5.Proto_NOS().type == 3 && item5.Proto_NOS().subType == 17)
					{
						list.Add(item5);
					}
				}
				break;
			}
			case BagChooseData.BagChooseType.PaiMaiHang:
			{
				for (int j = 0; j < datasOnShow.Count; j++)
				{
					Item item2 = datasOnShow[j];
					if (item2 != null && !item2.IsEquiped_NOS && item2.m_Level >= 5)
					{
						list.Add(item2);
					}
				}
				break;
			}
			case BagChooseData.BagChooseType.JingYuZhu:
				list = datasOnShow;
				break;
			case BagChooseData.BagChooseType.Fish:
				list = datasOnShow.Where((Item e) => e.Proto_NOS().subType == 4).ToList();
				break;
			case BagChooseData.BagChooseType.FishRod:
				list = allItemsAsItem.Where((Item e) => e.Proto_NOS().type == 4 && e.Proto_NOS().subType == 10).ToList();
				break;
			case BagChooseData.BagChooseType.BaoWu:
			{
				if (bagChooseData.equipType == ItemEquip.EQUIP_PART.EP_WEAPON || bagChooseData.equipSubType == ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_COUNT)
				{
					break;
				}
				for (int i = 0; i < datasOnShow.Count; i++)
				{
					Item item = datasOnShow[i];
					if (item.IsEquip_NOS && item.GetEquip().partTypeId == (int)bagChooseData.equipType && item.GetEquip().subTypeId == (uint)bagChooseData.equipSubType && item.Proto_NOS().GetUseConditionWeaponType() == bagChooseData.baowuIndex)
					{
						list.Add(item);
					}
				}
				break;
			}
			}
			datasOnShow = list;
		}
		return datasOnShow;
	}

	public List<RoleBagItemListModel> CheckFind(List<RoleBagItemListModel> datas)
	{
		if (!string.IsNullOrEmpty(name_input.text))
		{
			for (int num = datas.Count - 1; num >= 0; num--)
			{
				if (isFullMatch)
				{
					if (!datas[num].m_Item.Name_NOS.Equals(name_input.text))
					{
						datas.Remove(datas[num]);
					}
				}
				else if (!datas[num].m_Item.Name_NOS.Contains(name_input.text))
				{
					datas.Remove(datas[num]);
				}
			}
		}
		return datas;
	}

	private bool CheckFilter(Item item)
	{
		if (filtrate == Filtrate.All)
		{
			return true;
		}
		item.InitFilterType();
		if (item.filterType == (int)filtrate && item.filterTypesubType == subtype)
		{
			return true;
		}
		return false;
	}

	private List<Item> GetItemsNew(List<Item> allItems)
	{
		if (filtrate == Filtrate.All)
		{
			return allItems;
		}
		List<Item> list = new List<Item>();
		for (int i = 0; i < allItems.Count; i++)
		{
			if (CheckFilter(allItems[i]))
			{
				list.Add(allItems[i]);
			}
		}
		return list;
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
		num = sortDropdown.value;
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
			int num2 = item1.m_Item.m_Level.CompareTo(item2.m_Item.m_Level);
			if (num2 != 0)
			{
				if (!isAscending)
				{
					return -num2;
				}
				return num2;
			}
			int num3 = item1.m_Item.m_Quality.CompareTo(item2.m_Item.m_Quality);
			if (num3 != 0)
			{
				if (!isAscending)
				{
					return -num3;
				}
				return num3;
			}
			int num4 = item1.m_Item.GetSellPrice().CompareTo(item2.m_Item.GetSellPrice());
			return (!isAscending) ? (-num4) : num4;
		});
		return items;
	}

	private List<RoleBagItemListModel> GetItemsForLevel(List<RoleBagItemListModel> items)
	{
		int num = 0;
		num = levelDropdown.value;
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

	public void OnClickClose()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		OnChooseItemCallBack = null;
		if (!Form.SafeClose(GetFormType()))
		{
			Close();
		}
	}
}
