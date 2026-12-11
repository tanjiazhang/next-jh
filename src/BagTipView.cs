using System;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class BagTipView : Form
{
	private static BagTipView m_Instance;

	private long guid;

	private RectTransform rect;

	public RectTransform content;

	private BagTip bag;

	private BagTip_mobile bag_mobile;

	public ItemDetailView detail0;

	private ItemDetailView detail1;

	private Vector3 rightPoint;

	private Vector3 leftPoint;

	private Filtrate filtrate;

	private int subtype;

	public List<Filtrate> needHideFiltrate = new List<Filtrate>();

	public ItemEquip.EQUIP_SUBTYPE m_FiltrateEquipSubtype;

	[HideInInspector]
	public bool alwaysHideEquipChoose;

	private bool alwaysHideItemDetail;

	private bool alwaysHideItemDetailCompare;

	[HideInInspector]
	public bool setToLeftSide;

	[HideInInspector]
	public bool hoverToSelectItem;

	[HideInInspector]
	public bool hoverToSelectItemDontClose;

	private BagChooseData _preinstallChooseData;

	public Action<BagNewNewItemUI> OnChooseItemCallBack;

	public Action OnCloseFormCallBack;

	public Button btn_Mask;

	public JingMaiGraphDetailView m_JingMaiGraphDetailView;

	public Item selectItem;

	public bool hasExtraItem;

	public bool isIngoreBg;

	public static BagTipView Instance => m_Instance;

	public long Guid => guid;

	public Filtrate Filtrate => filtrate;

	public int Subtype => subtype;

	[HideInInspector]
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

	public bool IsOpen => content.gameObject.activeInHierarchy;

	public Vector3 Position => content.position;

	public float DetailWidth => (detail0.transform as RectTransform).rect.width;

	protected override void Awake()
	{
		m_Instance = this;
		base.Awake();
		rect = base.transform as RectTransform;
		content = base.transform.FindChildGameObjectRecursively("Content").transform as RectTransform;
		if (AppGame.Instance.m_MobileTest)
		{
			bag_mobile = base.transform.GetChildComponentRecursively<BagTip_mobile>("Bag");
			bag_mobile.bagTipView = this;
		}
		else
		{
			bag = base.transform.GetChildComponentRecursively<BagTip>("Bag");
			bag.bagTipView = this;
		}
		detail0 = base.transform.GetChildComponentRecursively<ItemDetailView>("ItemDetail0");
		detail1 = base.transform.GetChildComponentRecursively<ItemDetailView>("ItemDetail1");
		rightPoint = base.transform.FindChildGameObjectRecursively("right").transform.localPosition;
		leftPoint = base.transform.FindChildGameObjectRecursively("left").transform.localPosition;
		preinstallChooseData = new BagChooseData();
		btn_Mask?.onClick.AddListener(CloseBag);
	}

	protected override void OnOpen()
	{
		AudioController.PlayBtn("system_renwudian");
		base.OnOpen();
		needHideFiltrate.Clear();
		OnChooseItemCallBack = null;
		OnCloseFormCallBack = null;
		btn_Mask.SetActivate(active: true);
	}

	public override bool ProcessEscKey()
	{
		CloseBag();
		return base.ProcessEscKey();
	}

	public void SetPreSelectionsRefresh<T>(List<T> selections) where T : UIItemData
	{
		if (AppGame.Instance.m_MobileTest)
		{
			bag_mobile.SetPreSelectionsRefresh(selections);
		}
		else
		{
			bag.SetPreSelectionsRefresh(selections);
		}
	}

	public void SetFiltrate(Filtrate filtrate = Filtrate.All, bool hasExtra = false, int subtype = 0)
	{
		this.filtrate = filtrate;
		hasExtraItem = hasExtra;
		this.subtype = subtype;
	}

	public void SetHideFiltrate(List<Filtrate> filtrateList)
	{
		needHideFiltrate = filtrateList;
	}

	public void HideEquipChoose(bool alwaysHideEquipChoose)
	{
		this.alwaysHideEquipChoose = alwaysHideEquipChoose;
	}

	public void HideItemDetail(bool alwaysHideItemDetail)
	{
		this.alwaysHideItemDetail = alwaysHideItemDetail;
	}

	public void SetMultiSelect()
	{
	}

	public void HideItemDetailCompare(bool alwaysHideItemCompare)
	{
		alwaysHideItemDetailCompare = alwaysHideItemCompare;
	}

	public void SetChooseData(ChooseItemData itemdata)
	{
		preinstallChooseData.chooseType = BagChooseData.BagChooseType.None;
		preinstallChooseData.SetChoose(itemdata);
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

	public void SetItemFixedChooseData(List<long> fixedItemIDs)
	{
		preinstallChooseData.chooseType = BagChooseData.BagChooseType.FixedItems;
		preinstallChooseData.SetChoose(fixedItemIDs);
	}

	public void SetLivingFiltrate(LivingType livingType, List<long> expectedIDs)
	{
		preinstallChooseData.chooseType = BagChooseData.BagChooseType.LivingFiltrate;
		preinstallChooseData.SetChoose(livingType, expectedIDs);
	}

	public void SetBaoWuFiltrate(int index)
	{
		preinstallChooseData.chooseType = BagChooseData.BagChooseType.BaoWu;
		preinstallChooseData.baowuIndex = index;
		preinstallChooseData.SetChoose(ItemEquip.EQUIP_PART.EP_JEWELRY, ItemEquip.EQUIP_SUBTYPE.ES_SHOU_SHI_Treasure);
	}

	public void SetItemDetailLeft(bool left)
	{
		setToLeftSide = left;
		if (!AppGame.Instance.m_MobileTest)
		{
			detail0.transform.localPosition = (setToLeftSide ? leftPoint : rightPoint);
		}
		HideItemDetailCompare(left);
	}

	public void JustSetItemDetailPosLeft()
	{
		if (!AppGame.Instance.m_MobileTest)
		{
			detail0.transform.localPosition = leftPoint;
		}
	}

	public void SetBagPreSelections<T>(List<T> selections) where T : UIItemData
	{
		if (AppGame.Instance.m_MobileTest)
		{
			bag_mobile.SetPreSelections(selections);
		}
		else
		{
			bag.SetPreSelections(selections);
		}
	}

	public void SetHoverToSelectItem(bool hoverToSelectItem)
	{
		this.hoverToSelectItem = hoverToSelectItem;
		HideItemDetailCompare(this.hoverToSelectItem);
	}

	public void SetHoverToSelectItemDontClose(bool hoverToSelectItem)
	{
		SetHoverToSelectItem(hoverToSelectItem);
		hoverToSelectItemDontClose = true;
	}

	public void ShowBag(long guid, Transform transform, bool autoSelect = true)
	{
		ShowBag(guid, transform.position, autoSelect);
	}

	public void ShowBag(long guid, Vector3 worldPoint, bool autoSelect = true)
	{
		Vector2 screenPoint = AppGame.Instance.uiCamera.WorldToScreenPoint(worldPoint);
		ShowBag(guid, screenPoint, autoSelect);
	}

	public void ShowOrHideMask(bool isShow)
	{
		btn_Mask.SetActivate(isShow);
	}

	public void RefreshBag()
	{
		if (bag != null)
		{
			bag.Refresh();
		}
		else if (bag_mobile != null)
		{
			bag_mobile.Refresh();
		}
	}

	public void ShowBag(long guid, Vector2 screenPoint, bool autoSelect = true)
	{
		AudioController.PlayBtn("system_tongyongdj");
		this.guid = guid;
		if (!AppGame.Instance.m_MobileTest)
		{
			AppGame.ScreenPointToLocalPointInRectangle(rect, screenPoint, out var localPoint);
			content.anchoredPosition = localPoint;
		}
		content.SetActivate(active: true);
		if (guid > 0)
		{
			if (AppGame.Instance.m_MobileTest)
			{
				bag_mobile.SetActivate(active: true);
				bag_mobile.InitStorage();
			}
			else
			{
				bag.SetActivate(active: true);
				bag.InitStorage();
			}
			SetContentCast(flag: true);
		}
	}

	public int GetShowedBagToggleIsOnIndex()
	{
		return bag.m_CurrentSelectToggleIndex;
	}

	public void SetShowedBagToggleIsOnIndex(int index = 0)
	{
		bag.SetToggleSelectByIndex(index);
	}

	public void SetContentPos(Vector2 pos)
	{
		content.anchoredPosition = pos;
	}

	public void ShowItemDetail(Item item)
	{
		detail0.ShowItem(item);
	}

	public void CloseBag()
	{
		SafeClose();
		if (OnCloseFormCallBack != null)
		{
			OnCloseFormCallBack();
		}
	}

	public void ShowItemDetailOnHover(Item item, Vector2 screenPoint, bool mbFromDaTing = false)
	{
		AppGame.ScreenPointToLocalPointInRectangle(content, screenPoint, out var localPoint);
		if (item != null)
		{
			content.SetActivate(active: true);
			if (detail0.showingitem != item)
			{
				detail0.ShowItem(item, notPlayer: false, -1, null, mbFromDaTing);
			}
			if (!AppGame.Instance.m_MobileTest)
			{
				detail0.transform.localPosition = ((screenPoint.x > (float)Screen.width * 0.75f) ? new Vector2(localPoint.x - DetailWidth * 0.6f, detail0.transform.localPosition.y) : new Vector2(localPoint.x + DetailWidth * 0.6f, detail0.transform.localPosition.y));
			}
		}
	}

	protected override bool OnMPEventHandler(MPEventArgs args)
	{
		if (base.OnMPEventHandler(args) && content.gameObject.activeInHierarchy)
		{
			bool flag = false;
			if ((!AppGame.Instance.m_MobileTest) ? bag.gameObject.activeInHierarchy : bag_mobile.gameObject.activeInHierarchy)
			{
				switch (args.Type)
				{
				case MPETypes.SelectItem:
					CloseBag();
					break;
				case MPETypes.On_REMOVE_ITEM:
					if (AppGame.Instance.m_MobileTest)
					{
						bag_mobile.ReCallDatas();
						bag_mobile.SetData();
					}
					else
					{
						bag.ReCallDatas();
						bag.SetData();
					}
					if ((args.Params[0] as Item).GetOverlap() != 0)
					{
					}
					break;
				case MPETypes.BAG_ADD_ITEM:
				{
					long num = (args.Params[1] as NpcEntity).guid;
					if (!WorldManager.Instance.IsPlayer(num))
					{
						return true;
					}
					if (AppGame.Instance.m_MobileTest)
					{
						bag_mobile.ReCallDatas();
						bag_mobile.SetData();
					}
					else
					{
						bag.ReCallDatas();
						bag.SetData();
					}
					RefreshBag();
					break;
				}
				case MPETypes.ON_STORAGE_ITEM_CLICKED:
				{
					AudioController.PlayBtn("system_renwudian");
					if (alwaysHideItemDetail)
					{
						break;
					}
					Item item = (selectItem = args.Params[0] as Item);
					SetContentCast(flag: true);
					detail0.ShowItem(null);
					detail1.ShowItem(null);
					if (item == null)
					{
						detail0.ShowItem(item);
					}
					else if (item.IsEquip_NOS && !item.IsEquiped_NOS)
					{
						ItemStorage.ItemSlot equipSlotByPart = ItemStorage.GetEquipSlotByPart(item.GetEquip().partTypeId, (int)item.GetEquip().subTypeId);
						Item item2 = null;
						item2 = ((!LearnViewNew.Instance.isShowNpc) ? WorldManager.Instance.m_PlayerEntity.m_itemStorage.m_ItemLocker[(int)equipSlotByPart] : LearnViewNew.Instance.npcEntity.m_itemStorage.m_ItemLocker[(int)equipSlotByPart]);
						if (item.Proto_NOS().type == 1 && item.Proto_NOS().subType == 8)
						{
							if (item2 != null)
							{
								int useConditionWeaponType = item2.Proto_NOS().GetUseConditionWeaponType();
								int useConditionWeaponType2 = item.Proto_NOS().GetUseConditionWeaponType();
								if (useConditionWeaponType == useConditionWeaponType2)
								{
									detail0.ShowItem(item, notPlayer: false, -1, item2);
								}
								else
								{
									detail0.ShowItem(item);
								}
							}
							else
							{
								detail0.ShowItem(item);
							}
						}
						else
						{
							detail0.ShowItem(item, notPlayer: false, -1, item2);
						}
						if (!alwaysHideItemDetailCompare)
						{
							detail1.ShowItem(item2);
						}
					}
					else
					{
						detail0.ShowItem(item);
						if (!alwaysHideItemDetailCompare)
						{
							detail1.ShowItem(null);
						}
					}
					break;
				}
				case MPETypes.ON_FORCE_CLOSE_BAG:
					CloseBag();
					break;
				}
			}
		}
		return base.OnMPEventHandler(args);
	}

	public static Filtrate GetFiltrateByItemType(ItemPrototype._CLASS type, ItemPrototype._SUB_CLASS subType)
	{
		Filtrate result = Filtrate.All;
		switch (type)
		{
		case ItemPrototype._CLASS.C_EQUIP:
			switch (subType)
			{
			case ItemPrototype._SUB_CLASS.SC_WEAPON:
				result = Filtrate.Wuqi;
				break;
			case ItemPrototype._SUB_CLASS.SC_ARMOR:
			case ItemPrototype._SUB_CLASS.SC_SHOE:
			case ItemPrototype._SUB_CLASS.SC_BELT:
				result = Filtrate.Wuqi;
				break;
			case ItemPrototype._SUB_CLASS.SC_RING:
			case ItemPrototype._SUB_CLASS.SC_NECKLACE:
			case ItemPrototype._SUB_CLASS.SC_PENDANT:
			case ItemPrototype._SUB_CLASS.SC_TRESURE:
				result = Filtrate.Wuqi;
				break;
			case ItemPrototype._SUB_CLASS.SC_MA:
				result = Filtrate.Renwudaoju;
				break;
			case ItemPrototype._SUB_CLASS.SC_CHENGHAO:
				result = Filtrate.Renwudaoju;
				break;
			case ItemPrototype._SUB_CLASS.SC_SHIZHUANG:
				result = Filtrate.Renwudaoju;
				break;
			}
			break;
		case ItemPrototype._CLASS.C_QUEST:
			result = Filtrate.Renwudaoju;
			break;
		case ItemPrototype._CLASS.C_MATERIAL:
			if (subType == ItemPrototype._SUB_CLASS.SC_NECKLACE || (uint)(subType - 11) <= 1u)
			{
				result = Filtrate.Cailiao;
			}
			break;
		case ItemPrototype._CLASS.C_USEABLE:
			if (subType == ItemPrototype._SUB_CLASS.SC_WEAPON || (uint)(subType - 4) <= 2u)
			{
				result = Filtrate.Yao;
			}
			break;
		}
		return result;
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_BAG_TIP_VIEW;
	}

	public void OnChooseItem(BagNewNewItemUI item)
	{
		if (OnChooseItemCallBack != null)
		{
			OnChooseItemCallBack(item);
		}
		else if (hoverToSelectItem && !hoverToSelectItemDontClose)
		{
			CloseBag();
		}
	}

	public void SetIngoreBg()
	{
		isIngoreBg = true;
	}

	public void CloseDetails()
	{
		selectItem = null;
		detail0.ShowItem(null);
		SetContentCast(!isIngoreBg);
	}

	public void CloseDetails2()
	{
		selectItem = null;
		detail0.ShowItem(null);
		SetContentCast(flag: false);
	}

	public void SetContentCast(bool flag)
	{
		Image component = content.GetComponent<Image>();
		if (component != null)
		{
			component.raycastTarget = flag;
		}
	}

	public void ShowFilterBtn(bool isShow = true)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			bag_mobile.ShowFilterBtn(isShow);
		}
	}

	public void SetBgAlpha(float alpha = 1f)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			bag_mobile.SetBgAlpha(alpha);
		}
	}

	public void SetOldItem(Item oldItem)
	{
	}
}
