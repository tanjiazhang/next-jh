using System.Collections.Generic;
using System.Linq;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HandbookView : Form
{
	public Button btn_close;

	public List<Toggle> toggles;

	public MyToggleGroup toggleGroup;

	public Toggle togglePrefab;

	public TMP_InputField findInput;

	public ItemAdapter itemAdapter;

	public TextMeshProUGUI itemName;

	public Image itemType;

	public TextMeshProUGUI itemQuality;

	public TextMeshProUGUI itemLevel;

	public Image itemIcon;

	public TextMeshProUGUI itemDescription;

	public TextMeshProUGUI itemProperty;

	public GameObject fromGO;

	public GameObject sourceGO;

	public RectTransform txt_key;

	public RectTransform txt_rein;

	public RectTransform img_rein;

	private List<Toggle> leftToggles = new List<Toggle>();

	private int togIndex;

	private int smallTogIndex;

	private Item selectedItem;

	private NpcEntity entity;

	private bool isFullMatch;

	protected override void Awake()
	{
		base.Awake();
		btn_close.onClick.AddListener(Close);
		for (int i = 0; i < toggles.Count; i++)
		{
			int j = i;
			toggles[i].onValueChanged.AddListener(delegate(bool isOn)
			{
				togIndex = j;
				OnClickToggle(j, isOn);
			});
		}
		findInput.onValueChanged.AddListener(delegate(string value)
		{
			List<Item> allItemBase = RoleBagDataModel.m_AllItemBase;
			List<Item> list = new List<Item>();
			if (string.IsNullOrEmpty(value))
			{
				for (int k = 0; k < allItemBase.Count; k++)
				{
					if (CheckFilter(allItemBase[k], togIndex + 1, smallTogIndex))
					{
						list.Add(allItemBase[k]);
					}
				}
			}
			else
			{
				for (int l = 0; l < allItemBase.Count; l++)
				{
					if (isFullMatch)
					{
						if (allItemBase[l].Name_NOSNew.Equals(value))
						{
							list.Add(allItemBase[l]);
						}
					}
					else if (allItemBase[l].Name_NOSNew.Contains(value))
					{
						list.Add(allItemBase[l]);
					}
				}
			}
			Sort(list);
			SetItems(list);
		});
		findInput.SetTextWithoutNotify("");
		if (AppGame.Instance.m_MobileTest)
		{
			fromGO.transform.GetChild(0).GetOrAddComponent<Button>().onClick.AddListener(ShowItemSourceOnMap);
		}
	}

	private new void OnEnable()
	{
		WorldManager.Instance.FreezeTime();
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Handbook);
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		CameraControllerNew.Instance.SceneHide(isHide: true);
	}

	protected override void OnClose()
	{
		base.OnClose();
		CameraControllerNew.Instance.SceneHide(isHide: false);
	}

	protected override void Start()
	{
		base.Start();
		toggles[0].isOn = true;
	}

	private void OnClickToggle(int index, bool isOn)
	{
		if (!isOn)
		{
			return;
		}
		List<string> list = LocalStringArray.bagtipFilterTitleTypeOfNameDic[index + 1];
		for (int i = leftToggles.Count; i < list.Count; i++)
		{
			findInput.SetTextWithoutNotify("");
			int j = i;
			Toggle toggle = Object.Instantiate(togglePrefab, toggleGroup.transform);
			toggle.transform.SetAsLastSibling();
			toggle.onValueChanged.AddListener(delegate(bool isOn2)
			{
				OnClickLeftToggle(index, j, isOn2);
			});
			PointerInOutComponnet orAddComponent = toggle.GetOrAddComponent<PointerInOutComponnet>();
			orAddComponent.On_MouseIn = delegate
			{
				if (!toggle.isOn)
				{
					toggle.graphic.CrossFadeAlpha(0.35f, 0.1f, ignoreTimeScale: true);
				}
			};
			orAddComponent.On_MouseOut = delegate
			{
				if (!toggle.isOn)
				{
					toggle.graphic.CrossFadeAlpha(0f, 0.1f, ignoreTimeScale: true);
				}
			};
			leftToggles.Add(toggle);
			SetColor(toggle, isOn: false);
		}
		for (int num = 0; num < leftToggles.Count; num++)
		{
			findInput.SetTextWithoutNotify("");
			Toggle toggle2 = leftToggles[num];
			TextMeshProUGUI text = toggle2.transform.FindChildCustom<TextMeshProUGUI>();
			if (num < list.Count)
			{
				toggle2.SetActivate(active: true);
				text.SetLocalText(list[num]);
			}
			else
			{
				toggle2.SetActivate(active: false);
			}
			toggle2.group = null;
			toggle2.SetIsOnWithoutNotify(value: false);
			toggle2.group = toggleGroup;
		}
		leftToggles[0].isOn = true;
	}

	private void SetColor(Toggle toggle, bool isOn)
	{
		if (ColorUtility.TryParseHtmlString(isOn ? "#141313" : "#838180", out var color))
		{
			toggle.transform.FindChildCustom<TextMeshProUGUI>().color = color;
		}
	}

	private void OnClickLeftToggle(int type, int subType, bool isOn)
	{
		if (!isOn)
		{
			return;
		}
		smallTogIndex = subType;
		foreach (Toggle leftToggle in leftToggles)
		{
			SetColor(leftToggle, isOn: false);
		}
		SetColor(leftToggles[subType], isOn: true);
		List<Item> allItemBase = RoleBagDataModel.m_AllItemBase;
		List<Item> list = new List<Item>();
		for (int i = 0; i < allItemBase.Count; i++)
		{
			if (CheckFilter(allItemBase[i], togIndex + 1, subType))
			{
				list.Add(allItemBase[i]);
			}
		}
		Sort(list);
		SetItems(list);
	}

	private void Sort(List<Item> datas)
	{
		datas.Sort(delegate(Item a, Item b)
		{
			if (a == null || b == null)
			{
				return 1;
			}
			ItemPrototype itemPro = a.GetItemPro();
			ItemPrototype itemPro2 = b.GetItemPro();
			int num = itemPro.levelPro;
			int num2 = itemPro2.levelPro;
			if (itemPro.quality >= 1000 || itemPro.levelPro > 16)
			{
				num = 10;
			}
			if (itemPro2.quality >= 1000 || itemPro2.levelPro > 16)
			{
				num2 = 10;
			}
			return (num >= num2) ? 1 : (-1);
		});
	}

	private void SetItems(List<Item> datas)
	{
		itemAdapter.SetItems(datas);
		if (datas.Count > 0)
		{
			itemAdapter.GetCellViewsHolderIfVisible(0)?.OnClickItem();
			itemAdapter.SetActivate(active: true);
		}
		else
		{
			selectedItem = null;
			itemAdapter.SetActivate(active: false);
			itemName.transform.parent.SetActivate(active: false);
		}
		SelectablePanel componentInParent = itemAdapter.GetComponentInParent<SelectablePanel>();
		if (componentInParent != null)
		{
			componentInParent.CurrentSelection(null);
			componentInParent.FirstSelectable = itemAdapter;
			componentInParent.OnFocus();
		}
	}

	private bool CheckFilter(Item item, int type, int subType)
	{
		if (type == 0)
		{
			return true;
		}
		item.InitFilterType();
		if (item.filterType == type && item.filterTypesubType == subType)
		{
			return true;
		}
		return false;
	}

	public void RefreshDetails(Item item)
	{
		selectedItem = item;
		entity = item.GetItemFromDes();
		if (item != null)
		{
			itemName.transform.parent.SetActivate(active: true);
			itemName.SetLocalText(item.Name_NOS);
			itemIcon.sprite = item.Icon_NOS();
			itemIcon.SetActivate(itemIcon.sprite != null);
			itemQuality.SetLocalText($"{LocalString.quality}{item.QualityDes_NOS}");
			itemLevel.SetLocalText($"{LocalString.level}{item.LevelDes_NOS}");
			if (item.IsEquip_NOS)
			{
				itemType.sprite = item.WeaponTypeIcon_NOS();
			}
			else
			{
				itemType.sprite = item.ItemTypeIcon_NOS();
			}
			string nameAndPos = NpcPrototype.GetNameAndPos(item.m_ChuShiRandomNpcId);
			itemDescription.SetLocalText(item.Description_NOS.Replace("{X}", nameAndPos));
			itemProperty.SetLocalText("");
			ItemPrototype itemPro = item.GetItemPro();
			if (itemPro.quality >= 1000 || itemPro.levelPro > 16)
			{
				itemQuality.SetLocalText($"{LocalString.quality}{Tools.GetQualityDes(0)}");
				itemLevel.SetLocalText($"{LocalString.level}{LocalStringArray.RarityDes[0]}");
			}
			else
			{
				itemQuality.SetLocalText($"{LocalString.quality}{Tools.GetQualityDes(itemPro.levelPro - 10)}");
				itemLevel.SetLocalText($"{LocalString.level}{LocalStringArray.RarityDes[itemPro.levelPro - 10]}");
			}
			List<WordEntryItem> wordEntryList = item.m_WordEntryList;
			RefreshSourceDes(item, itemPro.type != 1, wordEntryList.Count > 0 && !isShow(itemPro));
			RefreshProperty(item);
		}
	}

	private void RefreshProperty(Item item)
	{
		ItemPrototype itemPro = item.GetItemPro();
		switch ((ItemPrototype._CLASS)itemPro.type)
		{
		case ItemPrototype._CLASS.C_EQUIP:
		{
			if (itemPro.subType != 11)
			{
				break;
			}
			int.TryParse(itemPro.miscvalue2, out var result4);
			string text8 = "";
			if (result4 != 0)
			{
				SpellEffect infoById2 = SpellEffect.GetInfoById(result4);
				if (infoById2 != null && Tools.IsStrAvailable(Stringlang.GetStr(infoById2.buffdescription)))
				{
					text8 = string.Format(LocalString.geteffect, Stringlang.GetStr(infoById2.buffname), Stringlang.GetStr(infoById2.buffdescription));
				}
			}
			itemProperty.SetLocalText("<nobr>" + LocalString.geteffecttitle2 + text8 + "</nobr>");
			break;
		}
		case ItemPrototype._CLASS.C_QUEST:
			switch ((ItemPrototype._SUB_CLASS)itemPro.subType)
			{
			case ItemPrototype._SUB_CLASS.SC_NECKLACE:
				if (!string.IsNullOrEmpty(itemPro.miscvalue1))
				{
					itemProperty.SetLocalText("<nobr>" + item.GetItemMiscvaluePurpose() + "</nobr>");
				}
				break;
			case ItemPrototype._SUB_CLASS.SC_PENDANT:
				if (!string.IsNullOrEmpty(itemPro.miscvalue1))
				{
					itemProperty.SetLocalText("<nobr>" + item.GetItemMiscvaluePurpose() + "</nobr>");
				}
				break;
			}
			break;
		case ItemPrototype._CLASS.C_MATERIAL:
		{
			string text7 = item.GetItemMiscvaluePurpose();
			if (itemPro.subType == 18 || itemPro.miscvalue4 == "DAOJU")
			{
				text7 += LocalString.useasitem;
			}
			else if (itemPro.subType == 19 || itemPro.miscvalue4 == "DANYAO")
			{
				text7 += LocalString.useasdanyao;
			}
			else if (itemPro.subType == 20 || itemPro.miscvalue4 == "MIJUAN")
			{
				text7 += LocalString.useasmijuan;
			}
			itemProperty.SetLocalText("<nobr>" + text7 + "</nobr>");
			break;
		}
		case ItemPrototype._CLASS.C_USEABLE:
			itemProperty.SetLocalText("<nobr>" + item.GetItemMiscvaluePurpose() + "</nobr>");
			switch ((ItemPrototype._SUB_CLASS)itemPro.subType)
			{
			case ItemPrototype._SUB_CLASS.SC_WEAPON:
			case ItemPrototype._SUB_CLASS.SC_BELT:
			case ItemPrototype._SUB_CLASS.SC_RING:
			case ItemPrototype._SUB_CLASS.SC_NECKLACE:
			case ItemPrototype._SUB_CLASS.SC_PENDANT:
			case ItemPrototype._SUB_CLASS.SC_TRESURE:
			case ItemPrototype._SUB_CLASS.SC_MA:
			case ItemPrototype._SUB_CLASS.SC_MIJI_UPGRADE:
			case ItemPrototype._SUB_CLASS.SC_MIJINODEWordEntry_DAN_YAO:
			case ItemPrototype._SUB_CLASS.SC_MIJINODEWordEntry_MI_JUAN:
			case ItemPrototype._SUB_CLASS.SC_MATERIAL_MIFA:
			{
				string text = item.GetItemMiscvaluePurpose();
				itemProperty.SetLocalText(text);
				if (itemPro.subType == 6 || itemPro.subType == 4)
				{
					UnitController unitController = WorldManager.Instance.m_PlayerEntity.m_Controller as UnitController;
					int num = 0;
					string text2 = "\n";
					bool flag = itemPro.subType == 4;
					bool flag2 = false;
					SpellEffect infoById = SpellEffect.GetInfoById(itemPro.spellId);
					if (infoById != null)
					{
						for (int i = 0; i < unitController.m_CurSpellList.Count; i++)
						{
							if (unitController.m_CurSpellList[i].m_SpellPrototype.id == (flag ? 1034 : 1035))
							{
								text2 += (flag ? LocalString.fullup : LocalString.drunk);
								flag2 = true;
								break;
							}
						}
						foreach (SpellAura applyedAura in unitController.m_ApplyedAuras)
						{
							if (!flag2 && applyedAura.m_SpellEffect.id == (flag ? 12000 : 14000))
							{
								text2 += (flag ? LocalString.fullup : LocalString.drunk);
								flag2 = true;
								break;
							}
							if (applyedAura.m_SpellEffect.overlapType == 4 && applyedAura.m_SpellEffect.overlapTypeGroup == (flag ? 12010 : 14010))
							{
								num++;
							}
						}
						if (!flag2)
						{
							text2 += string.Format(LocalString.degree, flag ? LocalString.fullup2 : LocalString.drunk2, num);
						}
						string text3 = Stringlang.GetStr(flag ? 160005 : 160007) + Stringlang.GetStr(infoById.buffdescription) + Stringlang.GetStr(flag ? 160006 : 160008) + text2;
						text = text + "\n" + text3;
						itemProperty.SetLocalText(text);
					}
				}
				itemProperty.SetLocalText("<nobr>" + text + "</nobr>");
				if (PlayerAttriAndBagView.Instance != null && PlayerAttriAndBagView.Instance.isLearnViewNewOpen && PlayerAttriAndBagView.IsInitialized() && PlayerAttriAndBagView.Instance.ShowAttriPart)
				{
					string[] array = PlayerAttriAndBagView.Instance.attriPart.selectedShotcut.Split('.');
					int result2 = 0;
					int result3 = 0;
					if (int.TryParse(array[0], out result2))
					{
						int.TryParse(array[1], out result3);
					}
				}
				break;
			}
			case ItemPrototype._SUB_CLASS.SC_QINGGONG_UPGRADE:
			case ItemPrototype._SUB_CLASS.SC_TGT_CGL:
				itemProperty.SetLocalText("<nobr>" + item.GetItemMiscvaluePurpose() + "</nobr>");
				break;
			case ItemPrototype._SUB_CLASS.SC_SHIZHUANG:
			{
				int waiGongWeiLi = 0;
				int neiGongWeiLi = 0;
				int spellId = itemPro.spellId;
				SpellPrototype.GetNeiGongWaiGongWeiLi(spellId, ref waiGongWeiLi, ref neiGongWeiLi);
				long[] array2 = SpellPrototype.GetSpellProtype(spellId).effectValue.ToList().Distinct().ToArray();
				MiJi_graph.GetClassifyNodeList(PlayerController.Instance.guid, spellId);
				string text4 = "";
				string text5 = "";
				string text6 = "";
				long[] array3 = array2;
				foreach (long num2 in array3)
				{
					if (SpellEffect.GetInfoById(num2) != null)
					{
						SpellEffect.GetInfoById(num2);
						text5 = SpellEffect.GetNameStr(num2, mbUseQualityColor: false);
						text6 = SpellEffect.GetDescStr(num2);
						if (!string.IsNullOrEmpty(text5) && !string.IsNullOrEmpty(text6))
						{
							text4 = text4 + "(" + text5 + ")" + text6 + "。";
						}
					}
				}
				itemProperty.SetLocalText(string.Format(LocalString.propertytitle, waiGongWeiLi, neiGongWeiLi, SpellPrototype.GetRangeDescStr(spellId), Tools.IsStrAvailable(text4) ? text4 : LocalString.causedamage));
				break;
			}
			case ItemPrototype._SUB_CLASS.SC_WEISHI:
				itemProperty.SetLocalText("<nobr>" + string.Format(LocalString.propertytitle2, item.NameDes_NOS) + "</nobr>");
				break;
			case ItemPrototype._SUB_CLASS.SC_CHUILIAN:
			{
				int result = 0;
				if (int.TryParse(itemPro.miscvalue2, out result))
				{
					itemProperty.SetLocalText("<nobr>" + string.Format(LocalString.propertytitle3, result / 720) + "</nobr>");
				}
				break;
			}
			case ItemPrototype._SUB_CLASS.SC_ARMOR:
			case ItemPrototype._SUB_CLASS.SC_SHOE:
			case ItemPrototype._SUB_CLASS.SC_CHENGHAO:
			case ItemPrototype._SUB_CLASS.SC_EQUIP_END:
			case ItemPrototype._SUB_CLASS.SC_SPECIAL_ADDWORD:
			case ItemPrototype._SUB_CLASS.SC_SPECIAL_ATTRIVALUE:
			case ItemPrototype._SUB_CLASS.SC_MIJINODEWordEntry_DAO_JU:
			case ItemPrototype._SUB_CLASS.SC_CHONGWOSKILL:
				break;
			}
			break;
		}
	}

	private bool isShow(ItemPrototype prototype)
	{
		if (prototype == null)
		{
			return false;
		}
		if (prototype.type == 3 && (prototype.subType == 18 || prototype.subType == 19 || prototype.subType == 20))
		{
			return true;
		}
		if (prototype.miscvalue4 == "DAOJU" || prototype.miscvalue4 == "DANYAO" || prototype.miscvalue4 == "MIJUAN")
		{
			return true;
		}
		return false;
	}

	private void RefreshSourceDes(Item item, bool active = true, bool hide = false)
	{
		if (hide)
		{
			fromGO.SetActivate(active: false);
			sourceGO.SetActivate(active: false);
			return;
		}
		List<TextMeshProUGUI> list = new List<TextMeshProUGUI>();
		RectTransform content = sourceGO.transform.GetComponentInChildren<ScrollRect>().content;
		if (list.Count == 0)
		{
			for (int i = 0; i < content.childCount; i++)
			{
				list.Add(content.GetChild(i).GetComponentInChildren<TextMeshProUGUI>());
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			SetShowOrHideBySourceDes(list, j, active: false);
		}
		if (!active)
		{
			entity = null;
			fromGO.SetActivate(active: false);
			sourceGO.SetActivate(active: true);
			SetShowOrHideBySourceDes(list, 0);
			list[0].SetLocalText(LocalString.unknownsource);
			return;
		}
		if (fromGO == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("当前ItemDetailView没有设置参数对象");
			}
			return;
		}
		if (entity == null)
		{
			fromGO.SetActivate(active: false);
			entity = null;
		}
		else
		{
			fromGO.SetActivate(active: true);
			string text = $"{entity.GetNpcName()}({(int)entity.savePos.x},{(int)entity.savePos.z})";
			fromGO.transform.FindChildCustom<TextMeshProUGUI>("TextDescription").SetLocalText(text);
		}
		string sourceDes = item.Proto_NOS().GetSourceDes();
		if (Tools.IsStrAvailable(sourceDes))
		{
			string[] array = sourceDes.Split("|");
			for (int k = 0; k < array.Length; k++)
			{
				SetShowOrHideBySourceDes(list, k);
				list[k].SetLocalText(array[k]);
			}
			sourceGO.SetActivate(active: true);
		}
		else if (entity == null)
		{
			sourceGO.SetActivate(active: true);
			SetShowOrHideBySourceDes(list, 0);
			list[0].SetLocalText(LocalString.nosource);
		}
		else
		{
			sourceGO.SetActivate(active: false);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(content);
	}

	private void SetShowOrHideBySourceDes(List<TextMeshProUGUI> m_ItemTextSourceDes, int index, bool active = true)
	{
		m_ItemTextSourceDes[index].transform.parent.SetActivate(active);
		if (active)
		{
			Image component = m_ItemTextSourceDes[index].transform.parent.GetComponent<Image>();
			LayoutRebuilder.ForceRebuildLayoutImmediate(component.GetComponent<RectTransform>());
			component.SetLayoutDirty();
		}
	}

	private new void Update()
	{
		if ((Input.GetKeyDown(KeyCode.Q) || (WorldManager.Instance.m_PlayerInputAction.UI.enabled && WorldManager.Instance.m_PlayerInputAction.UI.Locate.WasPerformedThisFrame())) && entity != null)
		{
			ShowItemSourceOnMap();
		}
		ShowKeyOrRein(!WorldManager.Instance.IsShouBing());
	}

	private void ShowItemSourceOnMap()
	{
		if (selectedItem != null)
		{
			WorldManager.Instance.m_PlayerEntity.m_CustomMapMuBiaoPos = entity.savePos;
			MapManager.Instance?.OpenMapViewAndSetMapShowPos(entity.savePos);
		}
	}

	private void ShowKeyOrRein(bool isKey = true)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			txt_key.SetActivate(active: false);
			txt_rein.SetActivate(active: false);
			img_rein.SetActivate(active: false);
		}
		else
		{
			txt_key.SetActivate(isKey);
			txt_rein.SetActivate(!isKey);
			img_rein.SetActivate(!isKey);
		}
	}

	private new void OnDisable()
	{
		WorldManager.Instance.UnFreezeTime();
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Handbook);
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_HANDBOOK;
	}

	public void OnCloseClick()
	{
		if (!SafeClose())
		{
			Close();
		}
	}
}
