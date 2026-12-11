using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.AuctionHouse;

public class ListingItemSlot : UIItemSlot
{
	[SerializeField]
	private GameObject go_Item;

	[SerializeField]
	private Image img_Quality;

	[SerializeField]
	private Image img_Icon;

	[SerializeField]
	private TextMeshProUGUI txt_Name;

	[SerializeField]
	private TextMeshProUGUI txt_Price;

	[SerializeField]
	private GameObject go_SoldSuccess;

	[SerializeField]
	private GameObject go_SoldFailed;

	[SerializeField]
	private GameObject go_AddItem;

	[SerializeField]
	private GameObject go_Locked;

	[SerializeField]
	private Button btn_Select;

	private ListingItemData m_ItemData;

	private ListingPanel BasePanel;

	private int m_ArrIndex;

	public Item ListingItem => m_ItemData.listingItem;

	public bool IsItemDeal
	{
		get
		{
			if (ListingItem != null)
			{
				return ListingItem.m_GuaPaiChengJiaoShiJian > 0.0;
			}
			return false;
		}
	}

	private new void Awake()
	{
		btn_Select.onClick.AddListener(OnClickItem);
		PointerInOutComponnet orAddComponent = btn_Select.GetOrAddComponent<PointerInOutComponnet>();
		orAddComponent.On_MouseIn = delegate
		{
			if (!base.IsSelected)
			{
				mSelectSprite.SetActivate(active: true);
			}
		};
		orAddComponent.On_MouseOut = delegate
		{
			if (!base.IsSelected)
			{
				mSelectSprite.SetActivate(active: false);
			}
		};
	}

	protected override void OnReset()
	{
		base.OnReset();
		m_ItemData = GetItemData<ListingItemData>();
		go_Item.SetActive(value: false);
		go_AddItem.SetActive(value: false);
		go_Locked.SetActive(value: false);
		go_SoldSuccess.SetActive(value: false);
		go_SoldFailed.SetActive(value: false);
		mSelectSprite.SetActivate(base.IsSelected);
		if (m_ItemData != null)
		{
			if (BasePanel == null)
			{
				BasePanel = GetComponentInParent<ListingPanel>();
			}
			m_ArrIndex = m_ItemData.index / 4;
			if (IsLocked())
			{
				go_Locked.SetActivate(active: true);
			}
			else
			{
				RefreshSlot();
			}
		}
	}

	private void RefreshSlot()
	{
		if (m_ItemData.listingItem == null)
		{
			go_AddItem.SetActivate(active: true);
			go_Item.SetActivate(active: false);
			return;
		}
		go_AddItem.SetActivate(active: false);
		go_Item.SetActivate(active: true);
		img_Quality.sprite = Tools.GetIconByQua(ListingItem.m_Quality);
		img_Icon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, ListingItem.GetItemPro().icon);
		txt_Name.SetLocalText(ListingItem.NameDesWithIntensify_NOS);
		txt_Price.SetLocalText(ListingItem.m_GuaPaiJiaGe.ToString());
		if (ListingItem == BasePanel.CurItem)
		{
			SelectItem();
		}
		if (IsItemDeal)
		{
			if (ListingItem.m_GuaPaiChengJiao)
			{
				go_SoldSuccess.SetActivate(active: true);
			}
			else
			{
				go_SoldFailed.SetActivate(active: true);
			}
		}
	}

	public bool IsLocked()
	{
		if (BasePanel.NpcHaoGan >= BuYeJingManager.HaoGanCheck[m_ArrIndex] && BasePanel.PlayerPoint >= BuYeJingManager.PointCheck[m_ArrIndex])
		{
			return BuYeJingManager.HuaFeiMoney < BuYeJingManager.MoneyCheck[m_ArrIndex];
		}
		return true;
	}

	public override void OnClickItem()
	{
		base.OnClickItem();
		if (IsLocked())
		{
			string npcName = (WorldManager.Instance.GetEntity(BuYeJingManager.m_YunYanNpcId) as NpcEntity).GetNpcName();
			int npcHaoGan = BasePanel.NpcHaoGan;
			int num = BuYeJingManager.HaoGanCheck[m_ArrIndex];
			int playerPoint = BasePanel.PlayerPoint;
			int num2 = BuYeJingManager.PointCheck[m_ArrIndex];
			int huaFeiMoney = BuYeJingManager.HuaFeiMoney;
			int num3 = BuYeJingManager.MoneyCheck[m_ArrIndex];
			_ = BuYeJingManager.HuaFeiLongJiaoLing;
			_ = BuYeJingManager.LongJiaoLingCheck[m_ArrIndex];
			string empty = string.Empty;
			empty = ((m_ArrIndex != 0) ? string.Format(LocalString.lockguapai2, npcName, npcHaoGan, num, playerPoint, num2, huaFeiMoney, num3) : string.Format(LocalString.lockguapai, npcName, npcHaoGan, num, playerPoint, num2));
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MEESAGEBOX, "MessageBox") as MessageBox).Show(empty, null, confirmBtnOnly: true);
		}
		BasePanel.OnListingItemSlotClick(this);
	}
}
