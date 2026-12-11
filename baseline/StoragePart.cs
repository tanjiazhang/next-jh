using System;
using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StoragePart : MonoBehaviour
{
	public class ChooseData : UIItemData
	{
		public ItemEquip.EQUIP_SUBTYPE subType;

		public string str;

		public ChooseData(ItemEquip.EQUIP_SUBTYPE type, string str)
		{
			subType = type;
			this.str = str;
		}
	}

	[HideInInspector]
	public BagNewNew regulator;

	private Button btn_EquipChoose;

	private TextMeshProUGUI txt_Choose;

	[HideInInspector]
	public BagEquipChooseType chooseType;

	private Transform chooseParent;

	private RectTransform rect_Grid;

	[NonSerialized]
	public bool readAllData = true;

	private Dictionary<BagEquipChooseType, List<ChooseData>> chooseStringDic;

	[HideInInspector]
	public ItemEquip.EQUIP_SUBTYPE chooseSubType;

	private string[] weaponText;

	private string[] armorText;

	private string[] baldricText;

	private UIItemGrid chooseGrid;

	private void Awake()
	{
		chooseStringDic = new Dictionary<BagEquipChooseType, List<ChooseData>>();
		chooseStringDic.Add(BagEquipChooseType.Weapon, new List<ChooseData>());
		chooseStringDic.Add(BagEquipChooseType.Armor, new List<ChooseData>());
		chooseStringDic.Add(BagEquipChooseType.Baldric, new List<ChooseData>());
		weaponText = new string[7]
		{
			LocalString.sword,
			LocalString.knife,
			LocalString.attriName_qianggun,
			LocalString.attriName_boji,
			LocalString.attriName_anqi,
			LocalString.swing,
			LocalString.title_all
		};
		armorText = new string[4]
		{
			LocalString.hujia,
			LocalString.yaodai,
			LocalString.xiezi,
			LocalString.title_all
		};
		baldricText = new string[5]
		{
			LocalString.jiezi,
			LocalString.xianglian,
			LocalString.diaozui,
			LocalString.baowu,
			LocalString.title_all
		};
		foreach (KeyValuePair<BagEquipChooseType, List<ChooseData>> item in chooseStringDic)
		{
			int num = 0;
			switch (item.Key)
			{
			case BagEquipChooseType.Weapon:
			{
				for (ItemEquip.EQUIP_SUBTYPE eQUIP_SUBTYPE = ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_START; eQUIP_SUBTYPE <= ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_COUNT; eQUIP_SUBTYPE++)
				{
					if (eQUIP_SUBTYPE == ItemEquip.EQUIP_SUBTYPE.ES_YIN_LV)
					{
						num++;
					}
					else
					{
						item.Value.Add(new ChooseData(eQUIP_SUBTYPE, weaponText[num++]));
					}
				}
				break;
			}
			case BagEquipChooseType.Armor:
			{
				for (ItemEquip.EQUIP_SUBTYPE eQUIP_SUBTYPE = ItemEquip.EQUIP_SUBTYPE.ES_ARMOR_START; eQUIP_SUBTYPE <= ItemEquip.EQUIP_SUBTYPE.ES_ARMOR_COUNT; eQUIP_SUBTYPE++)
				{
					item.Value.Add(new ChooseData(eQUIP_SUBTYPE, armorText[num++]));
				}
				break;
			}
			case BagEquipChooseType.Baldric:
			{
				for (ItemEquip.EQUIP_SUBTYPE eQUIP_SUBTYPE = ItemEquip.EQUIP_SUBTYPE.ES_SHOU_SHI_START; eQUIP_SUBTYPE <= ItemEquip.EQUIP_SUBTYPE.ES_SHOU_SHI_COUNT; eQUIP_SUBTYPE++)
				{
					item.Value.Add(new ChooseData(eQUIP_SUBTYPE, baldricText[num++]));
				}
				break;
			}
			}
		}
		chooseSubType = ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_COUNT;
		regulator = base.transform.GetChildComponentRecursively<BagNewNew>("ItemListRoot");
		btn_EquipChoose = base.transform.GetChildComponentRecursively<Button>("Select");
		btn_EquipChoose.onClick.RemoveAllListeners();
		btn_EquipChoose.onClick.AddListener(onEquipChooseBtnClick);
		txt_Choose = btn_EquipChoose.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
		chooseParent = btn_EquipChoose.transform.Find("BG").GetComponent<Transform>();
		rect_Grid = chooseParent.GetComponent<RectTransform>();
		chooseParent.SetActivate(active: false);
		chooseGrid = chooseParent.GetComponent<UIItemGrid>();
	}

	private void onChooseSelect(UIItemSlot selected)
	{
		if (selected as StorageChooseSlot != null)
		{
			ChooseData chooseData = null;
			chooseSubType = chooseData.subType;
			txt_Choose.SetLocalText(chooseData.str);
			chooseParent.SetActivate(active: false);
			regulator.OnStoratePartChoose();
		}
	}

	private void OnEnable()
	{
		if (MPEventManager.Instance != null)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(onChangeEquipChooseState));
			MPEventManager instance2 = MPEventManager.Instance;
			instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(onChangeEquipChooseState));
		}
		UIItemGrid uIItemGrid = chooseGrid;
		uIItemGrid._OnSelect = (UIItemGrid.OnSelect)Delegate.Remove(uIItemGrid._OnSelect, new UIItemGrid.OnSelect(onChooseSelect));
		UIItemGrid uIItemGrid2 = chooseGrid;
		uIItemGrid2._OnSelect = (UIItemGrid.OnSelect)Delegate.Combine(uIItemGrid2._OnSelect, new UIItemGrid.OnSelect(onChooseSelect));
	}

	public void OnInit(int guid)
	{
		base.gameObject.SetActivate(active: true);
		btn_EquipChoose.SetActivate(active: false);
		regulator.InitStorage(guid, this);
	}

	private void OnDisable()
	{
		if (btn_EquipChoose != null)
		{
			btn_EquipChoose.SetActivate(active: false);
		}
	}

	private void OnDestroy()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(onChangeEquipChooseState));
	}

	private void onEquipChooseBtnClick()
	{
		chooseParent.SetActivate(!chooseParent.gameObject.activeSelf);
	}

	private bool onChangeEquipChooseState(MPEventArgs args)
	{
		if (!base.gameObject.activeSelf)
		{
			return true;
		}
		if (args.Type == MPETypes.ROLEEQUIPCHOOSE)
		{
			if (chooseParent != null)
			{
				chooseParent.SetActivate(active: false);
			}
		}
		else if (args.Type == MPETypes.ROLEVIEWSHOTCUT && chooseParent != null)
		{
			chooseParent.SetActivate(active: false);
		}
		return true;
	}

	public void ChangeChoose(string bagTogName)
	{
		txt_Choose.SetLocalText(LocalString.title_all);
		List<UIItemData> list = new List<UIItemData>();
		List<ChooseData> list2 = new List<ChooseData>();
		switch (bagTogName)
		{
		case "wuqi":
			chooseType = BagEquipChooseType.Weapon;
			chooseSubType = ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_COUNT;
			list2 = chooseStringDic[chooseType];
			break;
		case "fangju":
			chooseType = BagEquipChooseType.Armor;
			chooseSubType = ItemEquip.EQUIP_SUBTYPE.ES_ARMOR_COUNT;
			list2 = chooseStringDic[chooseType];
			break;
		case "peishi":
			chooseType = BagEquipChooseType.Baldric;
			chooseSubType = ItemEquip.EQUIP_SUBTYPE.ES_SHOU_SHI_COUNT;
			list2 = chooseStringDic[chooseType];
			break;
		}
		for (int i = 0; i < list2.Count; i++)
		{
			list.Add(list2[i]);
		}
		btn_EquipChoose.SetActivate(list.Count > 0);
		if (list.Count <= 0)
		{
			return;
		}
		chooseGrid.DataProvider = list;
		LayoutRebuilder.ForceRebuildLayoutImmediate(rect_Grid);
		rect_Grid.sizeDelta = new Vector2(201f, rect_Grid.sizeDelta.y);
		if (PlayerAttriAndBagView.IsInitialized() && btn_EquipChoose.gameObject.activeSelf)
		{
			if (PlayerAttriAndBagView.Instance.ShowAttriPart)
			{
				btn_EquipChoose.SetActivate(bagTogName == "wuqi");
			}
			else
			{
				btn_EquipChoose.SetActivate(active: true);
			}
		}
	}

	public void SetActivateWeaponChoose(bool active)
	{
		btn_EquipChoose.SetActivate(active);
		if (active)
		{
			chooseParent.SetActivate(active: false);
		}
	}

	public void SetTogActive(ItemPrototype._CLASS type, ItemPrototype._SUB_CLASS subType)
	{
		regulator.SetTogActive(type, subType);
	}
}
