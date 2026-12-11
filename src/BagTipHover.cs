using SweetPotato;
using UnityEngine;

public class BagTipHover : Form
{
	private RectTransform rect;

	public RectTransform content;

	public ItemDetailView detail0;

	public ItemDetailView detail1;

	private Vector3 rightPoint;

	private Vector3 leftPoint;

	private bool alwaysHideItemDetail;

	private bool alwaysHideItemDetailCompare;

	[HideInInspector]
	public bool setToLeftSide;

	[HideInInspector]
	public bool hoverToSelectItem;

	[HideInInspector]
	public bool hoverToSelectItemDontClose;

	private static BagTipHover instance;

	public static BagTipHover Instance
	{
		get
		{
			if (instance == null)
			{
				instance = HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_BAG_TIP_VIEW, "BagTipHover") as BagTipHover;
			}
			return instance;
		}
	}

	public Vector3 Position => content.position;

	public float DetailWidth => (detail0.transform as RectTransform).rect.width;

	protected override void Awake()
	{
		base.Awake();
		rect = base.transform as RectTransform;
		content = base.transform.FindChildGameObjectRecursively("Content").transform as RectTransform;
		detail0 = base.transform.GetChildComponentRecursively<ItemDetailView>("ItemDetail0");
		detail1 = base.transform.GetChildComponentRecursively<ItemDetailView>("ItemDetail1");
		rightPoint = base.transform.FindChildGameObjectRecursively("right").transform.localPosition;
		leftPoint = base.transform.FindChildGameObjectRecursively("left").transform.localPosition;
	}

	protected override void OnOpen()
	{
		AudioController.PlayBtn("system_renwudian");
		base.OnOpen();
	}

	public void HideItemDetail(bool alwaysHideItemDetail)
	{
		this.alwaysHideItemDetail = alwaysHideItemDetail;
	}

	public void HideItemDetailCompare(bool alwaysHideItemCompare)
	{
		alwaysHideItemDetailCompare = alwaysHideItemCompare;
	}

	public void SetItemDetailLeft(bool left)
	{
		setToLeftSide = left;
		detail0.transform.localPosition = (setToLeftSide ? leftPoint : rightPoint);
		HideItemDetailCompare(left);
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
		content.SetActivate(active: false);
		HideItemDetail(alwaysHideItemDetail: false);
		HideItemDetailCompare(alwaysHideItemCompare: false);
		SetItemDetailLeft(left: false);
		SetHoverToSelectItem(hoverToSelectItem: false);
		detail0.ShowItem(null);
		detail1.ShowItem(null);
		hoverToSelectItemDontClose = false;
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
			detail0.transform.localPosition = ((screenPoint.x > (float)Screen.width * 0.75f) ? new Vector2(localPoint.x - DetailWidth * 0.6f, detail0.transform.localPosition.y) : new Vector2(localPoint.x + DetailWidth * 0.6f, detail0.transform.localPosition.y));
		}
	}

	protected override bool OnMPEventHandler(MPEventArgs args)
	{
		if (base.OnMPEventHandler(args) && content.gameObject.activeInHierarchy)
		{
			switch (args.Type)
			{
			case MPETypes.BAG_ADD_ITEM:
			{
				long guid = (args.Params[1] as NpcEntity).guid;
				if (!WorldManager.Instance.IsPlayer(guid))
				{
					return true;
				}
				break;
			}
			case MPETypes.ON_STORAGE_ITEM_CLICKED:
			{
				AudioController.PlayBtn("system_renwudian");
				if (alwaysHideItemDetail)
				{
					break;
				}
				Item item = args.Params[0] as Item;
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
			}
		}
		return base.OnMPEventHandler(args);
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_BAG_TIP_HOVER;
	}
}
