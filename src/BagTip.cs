using System;
using System.Collections.Generic;
using System.Linq;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class BagTip : SelectablePanelHolder
{
	public Sprite[] sp_toggle;

	public Image curSelect;

	public TextMeshProUGUI curSelectText;

	public TMP_InputField m_InputField;

	private bool isFullMatch;

	private Toggle[] toggles;

	private ToggleGroup togGroup;

	public Button equipChooseBtn;

	public TextMeshProUGUI equipChooseText;

	public RectTransform BagSelectNew;

	public RectTransform BagSelectPrefabNew;

	public TMP_Dropdown selectDropdown;

	public TMP_Dropdown sortDropdown;

	public TMP_Dropdown levelDropdown;

	public TextMeshProUGUI money;

	private int subtype;

	public BagTipView bagTipView;

	private int selectedTog = -1;

	private Filtrate filtrate;

	[NonSerialized]
	public StoragePart storagePart;

	private List<Item> datas = new List<Item>();

	private List<Item> datasOnShow = new List<Item>();

	private BagChooseData bagEquipChooseData;

	public BagTipAdapter m_Adapter;

	public int m_CurrentSelectToggleIndex;

	private UIItemGrid equipChooseGrid;

	private ItemStorage storage;

	private new void Awake()
	{
		base.Awake();
		togGroup = base.transform.GetChildComponentRecursively<ToggleGroup>("toggroup");
		toggles = togGroup.GetComponentsInChildren<Toggle>();
		for (int i = 0; i < toggles.Length; i++)
		{
			toggles[i].onValueChanged.RemoveAllListeners();
			toggles[i].onValueChanged.AddListener(OnTogClicked);
		}
		equipChooseGrid = equipChooseBtn.transform.GetChildComponentRecursively<UIItemGrid>("BG");
		UIItemGrid uIItemGrid = equipChooseGrid;
		uIItemGrid._OnSelect = (UIItemGrid.OnSelect)Delegate.Combine(uIItemGrid._OnSelect, new UIItemGrid.OnSelect(OnEquipChoose));
	}

	public void Refresh()
	{
		m_Adapter.Refresh();
	}

	private void InitDropdown()
	{
		m_InputField.onValueChanged.AddListener(InpuFeildChance);
		m_InputField.onSelect.AddListener(InpuFeildOnSelect);
		m_InputField.onDeselect.AddListener(InpuFeildOnDeselect);
		sortDropdown.AddLocalOptions(LocalStringArray.bagtipsorts);
		levelDropdown.AddLocalOptions(LocalStringArray.bagtiplevels);
		List<string> list = new List<string>();
		list = LocalStringArray.bagtipFilterTitleTypeOfNameDic[0];
		selectDropdown.AddLocalOptions(list);
		SetSelectData();
		selectDropdown.value = 0;
		sortDropdown.value = 0;
		levelDropdown.value = 0;
		m_InputField.text = string.Empty;
		selectDropdown.onValueChanged.AddListener(delegate
		{
			SetData();
		});
		sortDropdown.onValueChanged.AddListener(delegate
		{
			SetData();
		});
		levelDropdown.onValueChanged.AddListener(delegate
		{
			SetData();
		});
		money.SetLocalText("0");
	}

	private new void OnEnable()
	{
		base.OnEnable();
	}

	private new void OnDisable()
	{
		base.OnDisable();
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Nomal);
	}

	private void InpuFeildChance(string str)
	{
		string key = "";
		if (!KeywordFilter.CanPass(str, out key))
		{
			Tools.MsgBox(LocalString.illegelinput, null, confirmBtnOnly: true);
			m_InputField.text = "";
			return;
		}
		if (FabricationView.m_Instance != null && FabricationView.m_Instance.cur_Yindao.yindao)
		{
			FabricationView.m_Instance.BagTipSet();
		}
		SetData();
	}

	private void InpuFeildOnSelect(string str)
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Input);
		m_InputField.placeholder.GetComponent<TextMeshProUGUI>().SetLocalText("");
	}

	private void InpuFeildOnDeselect(string str)
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Nomal);
		m_InputField.placeholder.GetComponent<TextMeshProUGUI>().SetLocalText(LocalString.finditem);
	}

	private void OnEquipChoose(UIItemSlot selected)
	{
		if (!(selected != null))
		{
			return;
		}
		equipChooseGrid.SetActivate(active: false);
		bagEquipChooseData = (selected as StorageChooseSlot).data;
		equipChooseText.SetLocalText(LocalStringArray.FilterTitleTypeOfNameDic[bagEquipChooseData.groupIndex][bagEquipChooseData.chooseIndex]);
		List<Item> list = new List<Item>();
		switch (bagEquipChooseData.chooseType)
		{
		case BagChooseData.BagChooseType.ItemPrototype:
		{
			for (int num2 = 0; num2 < datasOnShow.Count; num2++)
			{
				Item item2 = datasOnShow[num2];
				if (bagEquipChooseData.chooseIndex == 0)
				{
					list.Add(item2);
					continue;
				}
				foreach (ItemType item3 in Tools.FilterList[bagEquipChooseData.groupIndex][bagEquipChooseData.chooseIndex - 1])
				{
					if (item3.type == item2.Proto_NOS().type && item3.subtype == item2.Proto_NOS().subType)
					{
						list.Add(item2);
						break;
					}
				}
			}
			break;
		}
		case BagChooseData.BagChooseType.ItemEquip:
		{
			if (bagEquipChooseData.equipSubType == ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_COUNT || bagEquipChooseData.equipSubType == ItemEquip.EQUIP_SUBTYPE.ES_ARMOR_COUNT || bagEquipChooseData.equipSubType == ItemEquip.EQUIP_SUBTYPE.ES_SHOU_SHI_COUNT)
			{
				List<BagTipAdapterModle> items = datasOnShow.Select((Item e) => new BagTipAdapterModle(e)).ToList();
				m_Adapter.SetItems(items);
				return;
			}
			for (int num = 0; num < datasOnShow.Count; num++)
			{
				Item item = datasOnShow[num];
				if (item.IsEquip_NOS && item.GetEquip().partTypeId == (int)bagEquipChooseData.equipType && item.GetEquip().subTypeId == (uint)bagEquipChooseData.equipSubType)
				{
					list.Add(item);
				}
			}
			break;
		}
		}
		List<BagTipAdapterModle> items2 = list.Select((Item e) => new BagTipAdapterModle(e)).ToList();
		m_Adapter.SetItems(items2);
	}

	private void SetSelectData()
	{
		int key = (int)filtrate;
		List<string> data = new List<string>();
		data.AddRange(LocalStringArray.bagtipFilterTitleTypeOfNameDic[key]);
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
					RefreshColor(index, data.Count);
					subtype = index;
					SetData();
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
						RefreshColor(index2, data.Count);
						subtype = index2;
						SetData();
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
		BagSelectNew.GetChild(subtype).GetComponent<PointerInOutClickComponnet>().On_MouseClick?.Invoke(null);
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

	private List<Item> CheckSelect(List<Item> datas)
	{
		int key = subtype;
		List<Item> list = new List<Item>();
		if (filtrate == Filtrate.All)
		{
			return datas;
		}
		for (int i = 0; i < datas.Count; i++)
		{
			Item item = datas[i];
			foreach (ItemType item2 in Tools.FilterList[(int)filtrate][key])
			{
				if (item2.type == item.Proto_NOS().type && item2.subtype == item.Proto_NOS().subType)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private void OnEquipChooseClick()
	{
		List<UIItemData> list = new List<UIItemData>();
		if (filtrate == Filtrate.Wuqi)
		{
			ItemEquip.EQUIP_PART equipType = ItemEquip.EQUIP_PART.EP_WEAPON;
			for (ItemEquip.EQUIP_SUBTYPE eQUIP_SUBTYPE = ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_START; eQUIP_SUBTYPE <= ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_COUNT; eQUIP_SUBTYPE++)
			{
				if (eQUIP_SUBTYPE != ItemEquip.EQUIP_SUBTYPE.ES_YIN_LV && eQUIP_SUBTYPE != ItemEquip.EQUIP_SUBTYPE.ES_AN_QI)
				{
					list.Add(new BagChooseData
					{
						chooseType = BagChooseData.BagChooseType.ItemEquip,
						equipType = equipType,
						equipSubType = eQUIP_SUBTYPE
					});
				}
			}
		}
		else
		{
			for (int i = 0; i < LocalStringArray.FilterTitleTypeOfNameDic[Mathf.Clamp((int)filtrate, 0, 9)].Count; i++)
			{
				list.Add(new BagChooseData
				{
					chooseType = BagChooseData.BagChooseType.ItemPrototype,
					chooseIndex = i,
					groupIndex = Mathf.Clamp((int)filtrate, 0, 9)
				});
			}
		}
		List<string> list2 = new List<string>();
		list2 = LocalStringArray.bagtipFilterTitleTypeOfNameDic[Mathf.Clamp((int)filtrate, 0, 9)];
		selectDropdown.AddLocalOptions(list2);
		SetSelectData();
		equipChooseGrid.AutoSelect = false;
		equipChooseGrid.DataProvider = list;
		LayoutRebuilder.ForceRebuildLayoutImmediate(equipChooseGrid.transform as RectTransform);
		(equipChooseGrid.transform as RectTransform).SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 201f);
	}

	private void OnDestroy()
	{
		UIItemGrid uIItemGrid = equipChooseGrid;
		uIItemGrid._OnSelect = (UIItemGrid.OnSelect)Delegate.Remove(uIItemGrid._OnSelect, new UIItemGrid.OnSelect(OnEquipChoose));
	}

	public void ReCallDatas()
	{
		if (storage != null)
		{
			datas = storage.GetAllItemsAsItem(IncEqu: true);
		}
	}

	public void ReShowToggles()
	{
		togGroup.allowSwitchOff = true;
		int num = Mathf.Clamp((int)filtrate, 0, 9);
		for (int i = 0; i < toggles.Length; i++)
		{
			toggles[i].enabled = true;
			toggles[i].SetActivate(active: true);
			toggles[num].isOn = false;
		}
		togGroup.allowSwitchOff = false;
		toggles[num].isOn = true;
		if (bagTipView.Filtrate != Filtrate.All)
		{
			for (int j = 0; j < toggles.Length; j++)
			{
				toggles[j].SetActivate(active: false);
			}
			ForceReShowToggle(bagTipView.Filtrate);
			toggles[num].enabled = false;
		}
		foreach (Filtrate item in bagTipView.needHideFiltrate)
		{
			toggles[(int)item].SetActivate(active: false);
		}
	}

	public void ForceReShowToggle(Filtrate filtrate)
	{
		toggles[Mathf.Clamp((int)filtrate, 0, 9)].SetActivate(active: true);
	}

	public void InitStorage()
	{
		equipChooseBtn.SetActivate(active: false);
		storage = (WorldManager.Instance.GetEntity(bagTipView.Guid) as NpcEntity).m_itemStorage;
		ReCallDatas();
		filtrate = bagTipView.Filtrate;
		subtype = bagTipView.Subtype;
		InitDropdown();
		ReShowToggles();
		if (LearnViewNew.Instance != null && LearnViewNew.Instance.m_AttriAndBagView != null && LearnViewNew.Instance.m_AttriAndBagView != null && LearnViewNew.Instance.m_AttriAndBagView != null && LearnViewNew.Instance.m_AttriAndBagView.attriPart != null && LearnViewNew.Instance.m_AttriAndBagView.attriPart.yindao && LearnViewNew.Instance.m_AttriAndBagView.attriPart.yindaoView.curIndex == 2)
		{
			m_InputField.text = LocalString.jinchuangyao;
		}
		else
		{
			m_InputField.text = "";
		}
	}

	public void SetPreSelections<T>(List<T> selections) where T : UIItemData
	{
		List<BagTipAdapterModle> items = selections.Select((T e) => new BagTipAdapterModle(e as Item)).ToList();
		m_Adapter.SetItems(items);
	}

	public void SetPreSelectionsRefresh<T>(List<T> selections) where T : UIItemData
	{
	}

	public void SetToggleSelectByIndex(int index = 0)
	{
		if (index < toggles.Length)
		{
			for (int i = 0; i < toggles.Length; i++)
			{
				toggles[i].SetIsOnWithoutNotify(value: false);
			}
			toggles[index].isOn = true;
		}
	}

	public void OnScrollValueChange()
	{
	}

	private void OnTogClicked(bool arg0)
	{
		if (!arg0)
		{
			return;
		}
		AudioController.PlayBtn("system_xingnanghuan", mbOverlap: true);
		for (int i = 0; i < toggles.Length; i++)
		{
			if (toggles[i].isOn)
			{
				filtrate = ((filtrate < Filtrate.Ma) ? ((Filtrate)i) : filtrate);
				m_CurrentSelectToggleIndex = i;
				curSelect.sprite = sp_toggle[i];
				curSelectText.SetLocalText(LocalStringArray.bagtiptags[i]);
				List<string> list = new List<string>();
				list = LocalStringArray.bagtipFilterTitleTypeOfNameDic[Mathf.Clamp((int)filtrate, 0, 9)];
				selectDropdown.AddLocalOptions(list);
				SetSelectData();
				selectDropdown.onValueChanged.RemoveAllListeners();
				selectDropdown.onValueChanged.AddListener(delegate
				{
					SetData();
				});
				break;
			}
		}
	}

	public void SetData()
	{
		datasOnShow.Clear();
		if (bagTipView.preinstallChooseData != null && bagTipView.preinstallChooseData.chooseType == BagChooseData.BagChooseType.JingYuZhu)
		{
			datas.Clear();
			datas.AddRange(JingYuZhuXuanZeView.Instance.m_JingYuZhuItems);
		}
		if (filtrate == Filtrate.All)
		{
			for (int i = 0; i < datas.Count; i++)
			{
				bool flag = true;
				datas[i].Proto_NOS();
				foreach (Filtrate item9 in bagTipView.needHideFiltrate)
				{
					FiltrateTypeUint(item9);
					FiltrateSubTypeUint(item9);
					if (datas[i].filterType == (int)filtrate && datas[i].filterTypesubType == subtype)
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					datasOnShow.Add(datas[i]);
				}
			}
		}
		else
		{
			FiltrateTypeUint(filtrate);
			FiltrateSubTypeUint(filtrate);
			for (int j = 0; j < datas.Count; j++)
			{
				datas[j].Proto_NOS();
				datas[j].InitFilterType();
				if (datas[j].filterType == (int)filtrate && datas[j].filterTypesubType == subtype)
				{
					datasOnShow.Add(datas[j]);
				}
			}
		}
		if (bagTipView.preinstallChooseData != null && bagTipView.preinstallChooseData.chooseType != BagChooseData.BagChooseType.None)
		{
			BagChooseData preinstallChooseData = bagTipView.preinstallChooseData;
			List<Item> list = new List<Item>();
			switch (preinstallChooseData.chooseType)
			{
			case BagChooseData.BagChooseType.ItemEquip:
				if (preinstallChooseData.equipType != ItemEquip.EQUIP_PART.EP_WEAPON && preinstallChooseData.equipSubType != ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_COUNT)
				{
					for (int m = 0; m < datasOnShow.Count; m++)
					{
						Item item3 = datasOnShow[m];
						if (item3.IsEquip_NOS && item3.GetEquip().partTypeId == (int)preinstallChooseData.equipType && item3.GetEquip().subTypeId == (uint)preinstallChooseData.equipSubType)
						{
							list.Add(item3);
						}
					}
				}
				else if (preinstallChooseData.equipType == ItemEquip.EQUIP_PART.EP_WEAPON && preinstallChooseData.equipSubType >= ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_START && preinstallChooseData.equipSubType <= ItemEquip.EQUIP_SUBTYPE.ES_AN_QI)
				{
					for (int n = 0; n < datasOnShow.Count; n++)
					{
						Item item4 = datasOnShow[n];
						if (item4.IsEquip_NOS && item4.GetEquip().partTypeId == (int)preinstallChooseData.equipType && item4.GetEquip().subTypeId == (uint)preinstallChooseData.equipSubType)
						{
							list.Add(item4);
						}
					}
				}
				else
				{
					for (int num = 0; num < datasOnShow.Count; num++)
					{
						list.Add(datasOnShow[num]);
					}
				}
				break;
			case BagChooseData.BagChooseType.ItemPrototype:
			{
				for (int num12 = 0; num12 < datasOnShow.Count; num12++)
				{
					Item item8 = datasOnShow[num12];
					if ((ItemPrototype._CLASS)item8.Proto_NOS().type == preinstallChooseData.itemType && (ItemPrototype._SUB_CLASS)item8.Proto_NOS().subType == preinstallChooseData.itemSubtype)
					{
						list.Add(item8);
					}
				}
				break;
			}
			case BagChooseData.BagChooseType.JingMaiChooseItemData:
			{
				ChooseItemData mChooseItemData = preinstallChooseData.mChooseItemData;
				switch (mChooseItemData.assisantType)
				{
				case AssisantType.DAOJU:
				{
					for (int num9 = 0; num9 < datas.Count; num9++)
					{
						ItemPrototype itemPrototype3 = datas[num9].Proto_NOS();
						if (mChooseItemData.chooseItemFromType == ChooseItemFromType.MiJi)
						{
							if ((((long)itemPrototype3.type == 3 && (long)itemPrototype3.subType == 18) || (bagTipView.hasExtraItem && itemPrototype3.miscvalue4 == "DAOJU")) && datas[num9].GetItemPro().quality > mChooseItemData.qianliMax)
							{
								list.Add(datas[num9]);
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
									list.Add(datas[num9]);
								}
							}
							else
							{
								list.Add(datas[num9]);
							}
						}
					}
					break;
				}
				case AssisantType.DANYAO:
				{
					for (int num10 = 0; num10 < datas.Count; num10++)
					{
						ItemPrototype itemPrototype4 = datas[num10].Proto_NOS();
						if (mChooseItemData.chooseItemFromType == ChooseItemFromType.MiJi)
						{
							if ((((long)itemPrototype4.type == 3 && (long)itemPrototype4.subType == 19) || (bagTipView.hasExtraItem && itemPrototype4.miscvalue4 == "DANYAO")) && datas[num10].GetItemPro().quality > mChooseItemData.qianliMax)
							{
								list.Add(datas[num10]);
							}
						}
						else if ((long)itemPrototype4.type == 3 && (long)itemPrototype4.subType == 11)
						{
							list.Add(datas[num10]);
						}
					}
					break;
				}
				case AssisantType.MIJUAN:
				{
					for (int num4 = 0; num4 < datas.Count; num4++)
					{
						ItemPrototype itemPrototype2 = datas[num4].Proto_NOS();
						Item item6 = datas[num4];
						if (item6 == null || item6.GetItemPro() == null || (long)itemPrototype2.type != 3)
						{
							continue;
						}
						if (WashIntensifyView.Instance != null)
						{
							if ((long)itemPrototype2.subType == 13)
							{
								list.Add(datas[num4]);
							}
						}
						else if (mChooseItemData.chooseItemFromType == ChooseItemFromType.MiJi)
						{
							if ((((long)itemPrototype2.type != 3 || (long)itemPrototype2.subType != 20) && (!bagTipView.hasExtraItem || !(itemPrototype2.miscvalue4 == "MIJUAN"))) || item6.GetItemPro().quality <= mChooseItemData.qianliMax)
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
								int num5 = int.Parse(array2[0]);
								string[] array3 = array2[1].Split('|');
								if (array3.Length != 0)
								{
									List<long> list2 = new List<long>();
									for (int num6 = 0; num6 < array3.Length; num6++)
									{
										list2.Add(int.Parse(array3[num6]));
									}
									bool flag2 = false;
									if (list2.Count > 0 && num5 == 12)
									{
										flag2 = list2.Contains(mChooseItemData.misValue1);
									}
									if (flag2)
									{
										list.Add(datas[num4]);
									}
								}
							}
							else
							{
								list.Add(datas[num4]);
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
								int num7 = int.Parse(array4[0]);
								string[] array5 = array4[1].Split('|');
								if (array5.Length == 0)
								{
									continue;
								}
								List<long> list3 = new List<long>();
								for (int num8 = 0; num8 < array5.Length; num8++)
								{
									list3.Add(int.Parse(array5[num8]));
								}
								bool flag3 = false;
								if (list3.Count > 0)
								{
									switch (mChooseItemData.chooseItemFromType)
									{
									case ChooseItemFromType.JingMaiNormal:
										switch (num7)
										{
										case 3:
											flag3 = list3.Contains(mChooseItemData.misValue1);
											break;
										case 5:
											flag3 = list3.Contains(mChooseItemData.misValue2);
											break;
										}
										break;
									case ChooseItemFromType.JingMaiWuZang:
										switch (num7)
										{
										case 4:
											flag3 = list3.Contains(mChooseItemData.misValue1);
											break;
										case 5:
											flag3 = list3.Contains(mChooseItemData.misValue2);
											break;
										}
										break;
									case ChooseItemFromType.LianZhao:
										switch (num7)
										{
										case 9:
											flag3 = list3.Contains(mChooseItemData.misValue1);
											break;
										case 10:
											flag3 = list3.Contains(mChooseItemData.misValue2);
											break;
										}
										break;
									}
								}
								if (flag3)
								{
									list.Add(datas[num4]);
								}
							}
							else
							{
								list.Add(datas[num4]);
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
				for (int num11 = 0; num11 < datasOnShow.Count; num11++)
				{
					Item item7 = datasOnShow[num11];
					if (preinstallChooseData.fixedItemIDs.Contains(item7.m_pProtoId) && !list.Contains(datasOnShow[num11]))
					{
						list.Add(datasOnShow[num11]);
					}
				}
				break;
			}
			case BagChooseData.BagChooseType.LivingFiltrate:
			{
				for (int num3 = 0; num3 < datasOnShow.Count; num3++)
				{
					ItemPrototype itemPrototype = datasOnShow[num3].Proto_NOS();
					if (itemPrototype.type == 3 && itemPrototype.subType >= 1 && itemPrototype.subType <= 5 && (!Tools.IsStrAvailable(itemPrototype.miscvalue3) || !itemPrototype.miscvalue3.Contains('&')))
					{
						continue;
					}
					string[] array = itemPrototype.miscvalue3.Split('&');
					if (array.Length >= 2 && int.Parse(array[0]) == 11 && (preinstallChooseData.fixedItemIDs == null || !preinstallChooseData.fixedItemIDs.Contains(datasOnShow[num3].m_pProtoId)))
					{
						string obj = array[1];
						int livingType = (int)preinstallChooseData.livingType;
						if (obj.Contains(livingType.ToString()))
						{
							list.Add(datasOnShow[num3]);
						}
					}
				}
				break;
			}
			case BagChooseData.BagChooseType.TianGongTu:
			{
				for (int num2 = 0; num2 < datas.Count; num2++)
				{
					Item item5 = datas[num2];
					if (item5.Proto_NOS().type == 3 && item5.Proto_NOS().subType == 17)
					{
						list.Add(item5);
					}
				}
				break;
			}
			case BagChooseData.BagChooseType.PaiMaiHang:
			{
				for (int l = 0; l < datasOnShow.Count; l++)
				{
					Item item2 = datasOnShow[l];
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
				list = datas.Where((Item e) => e.Proto_NOS().type == 4 && e.Proto_NOS().subType == 10).ToList();
				break;
			case BagChooseData.BagChooseType.BaoWu:
			{
				if (preinstallChooseData.equipType == ItemEquip.EQUIP_PART.EP_WEAPON || preinstallChooseData.equipSubType == ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_COUNT)
				{
					break;
				}
				for (int k = 0; k < datasOnShow.Count; k++)
				{
					Item item = datasOnShow[k];
					if (item.IsEquip_NOS && item.GetEquip().partTypeId == (int)preinstallChooseData.equipType && item.GetEquip().subTypeId == (uint)preinstallChooseData.equipSubType && item.Proto_NOS().GetUseConditionWeaponType() == preinstallChooseData.baowuIndex)
					{
						list.Add(item);
					}
				}
				break;
			}
			}
			datasOnShow = list;
		}
		_ = bagTipView.alwaysHideEquipChoose;
		datasOnShow = CheckFind(datasOnShow);
		datasOnShow = CheckLevel(datasOnShow);
		datasOnShow = CheckSort(datasOnShow);
		List<BagTipAdapterModle> items = datasOnShow.Select((Item e) => new BagTipAdapterModle(e)).ToList();
		m_Adapter.SetItems(items);
	}

	public List<Item> CheckFind(List<Item> datas)
	{
		if (!string.IsNullOrEmpty(m_InputField.text))
		{
			for (int num = datas.Count - 1; num >= 0; num--)
			{
				if (isFullMatch)
				{
					if (!datas[num].Name_NOS.Equals(m_InputField.text))
					{
						datas.Remove(datas[num]);
					}
				}
				else if (!datas[num].Name_NOS.Contains(m_InputField.text))
				{
					datas.Remove(datas[num]);
				}
			}
		}
		return datas;
	}

	public List<Item> CheckLevel(List<Item> datas)
	{
		if (levelDropdown.value == 0)
		{
			return datas;
		}
		for (int num = datas.Count - 1; num >= 0; num--)
		{
			if (datas[num].m_Level != levelDropdown.value - 1)
			{
				datas.Remove(datas[num]);
			}
		}
		return datas;
	}

	public List<Item> CheckSort(List<Item> datas)
	{
		int value = sortDropdown.value;
		bool isAscending = value == 1;
		datas.Sort(delegate(Item item1, Item item2)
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
			int num = item1.m_Level.CompareTo(item2.m_Level);
			if (num != 0)
			{
				if (!isAscending)
				{
					return -num;
				}
				return num;
			}
			int num2 = item1.m_Quality.CompareTo(item2.m_Quality);
			if (num2 != 0)
			{
				if (!isAscending)
				{
					return -num2;
				}
				return num2;
			}
			int num3 = item1.GetSellPrice().CompareTo(item2.GetSellPrice());
			return (!isAscending) ? (-num3) : num3;
		});
		return datas;
	}

	public List<ItemPrototype._CLASS> FiltrateType(Filtrate _filtrate)
	{
		List<ItemPrototype._CLASS> list = new List<ItemPrototype._CLASS>();
		switch (_filtrate)
		{
		case Filtrate.All:
		{
			for (ItemPrototype._CLASS cLASS = ItemPrototype._CLASS.C_EQUIP; cLASS < ItemPrototype._CLASS.Count; cLASS++)
			{
				list.Add(cLASS);
			}
			break;
		}
		case Filtrate.Wuqi:
			list.Add(ItemPrototype._CLASS.C_EQUIP);
			break;
		case Filtrate.Cailiao:
			list.Add(ItemPrototype._CLASS.C_MATERIAL);
			break;
		case Filtrate.Miji:
		case Filtrate.Yao:
			list.Add(ItemPrototype._CLASS.C_USEABLE);
			break;
		case Filtrate.Renwudaoju:
			list.Add(ItemPrototype._CLASS.C_QUEST);
			break;
		case Filtrate.Ma:
			list.Add(ItemPrototype._CLASS.C_EQUIP);
			break;
		case Filtrate.ChengHao:
			list.Add(ItemPrototype._CLASS.C_EQUIP);
			break;
		case Filtrate.ShiZhuang:
			list.Add(ItemPrototype._CLASS.C_EQUIP);
			break;
		case Filtrate.Xiulian:
			list.Add(ItemPrototype._CLASS.C_MATERIAL);
			break;
		}
		return list;
	}

	public List<uint> FiltrateTypeUint(Filtrate _filtrate)
	{
		List<ItemPrototype._CLASS> list = FiltrateType(_filtrate);
		List<uint> list2 = new List<uint>();
		for (int i = 0; i < list.Count; i++)
		{
			list2.Add((uint)list[i]);
		}
		return list2;
	}

	public List<ItemPrototype._SUB_CLASS> FiltrateSubType(Filtrate _filtrate)
	{
		List<ItemPrototype._SUB_CLASS> list = new List<ItemPrototype._SUB_CLASS>();
		switch (_filtrate)
		{
		case Filtrate.Wuqi:
		{
			list.Add(ItemPrototype._SUB_CLASS.SC_WEAPON);
			for (ItemPrototype._SUB_CLASS sUB_CLASS = ItemPrototype._SUB_CLASS.SC_ARMOR; sUB_CLASS <= ItemPrototype._SUB_CLASS.SC_BELT; sUB_CLASS++)
			{
				list.Add(sUB_CLASS);
			}
			for (ItemPrototype._SUB_CLASS sUB_CLASS = ItemPrototype._SUB_CLASS.SC_RING; sUB_CLASS <= ItemPrototype._SUB_CLASS.SC_TRESURE; sUB_CLASS++)
			{
				list.Add(sUB_CLASS);
			}
			break;
		}
		case Filtrate.Yao:
		{
			for (ItemPrototype._SUB_CLASS sUB_CLASS = ItemPrototype._SUB_CLASS.SC_BELT; sUB_CLASS <= ItemPrototype._SUB_CLASS.SC_NECKLACE; sUB_CLASS++)
			{
				list.Add(sUB_CLASS);
			}
			break;
		}
		case Filtrate.Cailiao:
		{
			for (ItemPrototype._SUB_CLASS sUB_CLASS = ItemPrototype._SUB_CLASS.SC_WEAPON; sUB_CLASS < ItemPrototype._SUB_CLASS.SC_MATERIAL_END; sUB_CLASS++)
			{
				list.Add(sUB_CLASS);
			}
			break;
		}
		case Filtrate.Miji:
		{
			list.Add(ItemPrototype._SUB_CLASS.SC_QINGGONG_UPGRADE);
			list.Add(ItemPrototype._SUB_CLASS.SC_TRESURE);
			list.Add(ItemPrototype._SUB_CLASS.SC_MIJI_UPGRADE);
			list.Add(ItemPrototype._SUB_CLASS.SC_TGT_CGL);
			list.Add(ItemPrototype._SUB_CLASS.SC_MIJINODEWordEntry_DAN_YAO);
			for (ItemPrototype._SUB_CLASS sUB_CLASS = ItemPrototype._SUB_CLASS.SC_PENDANT; sUB_CLASS < ItemPrototype._SUB_CLASS.SC_PROP_END; sUB_CLASS++)
			{
				if (sUB_CLASS != ItemPrototype._SUB_CLASS.SC_QINGGONG_UPGRADE && sUB_CLASS != ItemPrototype._SUB_CLASS.SC_TRESURE && sUB_CLASS != ItemPrototype._SUB_CLASS.SC_MIJI_UPGRADE && sUB_CLASS != ItemPrototype._SUB_CLASS.SC_MA && sUB_CLASS != ItemPrototype._SUB_CLASS.SC_MIJINODEWordEntry_DAN_YAO)
				{
					list.Add(sUB_CLASS);
				}
			}
			break;
		}
		case Filtrate.Ma:
			list.Add(ItemPrototype._SUB_CLASS.SC_MA);
			break;
		case Filtrate.ChengHao:
			list.Add(ItemPrototype._SUB_CLASS.SC_CHENGHAO);
			break;
		case Filtrate.ShiZhuang:
			list.Add(ItemPrototype._SUB_CLASS.SC_SHIZHUANG);
			break;
		case Filtrate.Xiulian:
			list.Add(ItemPrototype._SUB_CLASS.SC_SHOE);
			list.Add(ItemPrototype._SUB_CLASS.SC_MA);
			break;
		}
		return list;
	}

	public List<uint> FiltrateSubTypeUint(Filtrate _filtrate)
	{
		List<ItemPrototype._SUB_CLASS> list = FiltrateSubType(_filtrate);
		List<uint> list2 = new List<uint>();
		for (int i = 0; i < list.Count; i++)
		{
			list2.Add((uint)list[i]);
		}
		return list2;
	}
}
