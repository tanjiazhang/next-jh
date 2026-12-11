using System;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class ShopView : Form
{
	public enum ShopType
	{
		None,
		Normal,
		City
	}

	public UIItemGrid grid;

	public Image icon;

	public new Text name;

	public Text des;

	public Text attri;

	public Text jiuliangText;

	public Transform spellUpDetail;

	public UIItemGrid gridEffect;

	private int m_buyNum;

	public Text txtbuyNum;

	public Button btnbuySell;

	public ToggleEx m_toggleBuy;

	public ToggleEx m_toggleSell;

	public Text money;

	public Button btnAdd;

	public Button btnReduce;

	public GameObject gbBagNotEmpty;

	public GameObject gbBagEmpty;

	public ShopType m_shopType;

	private ShopItemslot curShopItem;

	private int m_group;

	private ViewType m_viewType;

	private int cityGuid;

	private int cityNpcFunctionId;

	public ViewType CurViewType => m_viewType;

	protected override void Awake()
	{
		base.Awake();
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_SHOP;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		m_toggleBuy.group.SetAllToggleExsOff();
		m_shopType = ShopType.None;
		m_viewType = ViewType.None;
		curShopItem = null;
		gbBagNotEmpty.SetActive(value: false);
		gbBagEmpty.SetActive(value: false);
		UIItemGrid uIItemGrid = grid;
		uIItemGrid._OnSelect = (UIItemGrid.OnSelect)Delegate.Combine(uIItemGrid._OnSelect, new UIItemGrid.OnSelect(ChangeSelect));
		ResetBuyNum();
	}

	protected override void OnReset()
	{
		icon.gameObject.SetActive(value: true);
		bool mbHasCurSelectItemId = false;
		long num = 0L;
		List<UIItemData> list = new List<UIItemData>();
		switch (m_shopType)
		{
		case ShopType.Normal:
			WorldManager.Instance.m_PlayerEntity.m_ShopMgr.RefreshShop();
			switch (m_viewType)
			{
			case ViewType.Buy:
			{
				list = WorldManager.Instance.m_PlayerEntity.m_ShopMgr.GetShop(m_group);
				if (list.Count == 0)
				{
					gbBagNotEmpty.SetActive(value: false);
					gbBagEmpty.SetActive(value: true);
					return;
				}
				gbBagNotEmpty.SetActive(value: true);
				gbBagEmpty.SetActive(value: false);
				grid.DataProvider = list;
				btnbuySell.GetComponentInChildren<Text>().SetLocalText(LocalString.buy);
				if (curShopItem != null && curShopItem.m_ShopItem != null && curShopItem.m_ShopItem.itemcount != 0)
				{
					num = curShopItem.m_ShopItem.itemid;
				}
				for (int k = 0; k < list.Count; k++)
				{
					if (list[k] is ShopItemData shopItemData)
					{
						ShopProto infoById = ShopProto.GetInfoById(shopItemData.id);
						if (infoById != null && num == infoById.itemid)
						{
							mbHasCurSelectItemId = true;
							break;
						}
					}
				}
				break;
			}
			case ViewType.Sell:
			{
				foreach (UIItemData allItem in WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetAllItems(IncEqu: false))
				{
					if (allItem is Item item2 && item2.GetItemPro() != null && item2.GetItemPro().sale != 0)
					{
						list.Add(allItem);
					}
				}
				if (list.Count == 0)
				{
					gbBagNotEmpty.SetActive(value: false);
					gbBagEmpty.SetActive(value: true);
					return;
				}
				gbBagNotEmpty.SetActive(value: true);
				gbBagEmpty.SetActive(value: false);
				grid.DataProvider = list;
				btnbuySell.GetComponentInChildren<Text>().SetLocalText(LocalString.sell2);
				if (curShopItem != null && curShopItem.m_Item != null && curShopItem.m_Item.GetOverlap() != 0 && curShopItem.m_Item.GetItemPro() != null)
				{
					num = curShopItem.m_Item.GetItemPro().itemId;
				}
				for (int j = 0; j < list.Count; j++)
				{
					if (list[j] is Item item3 && item3.GetItemPro() != null && num == item3.GetItemPro().itemId)
					{
						mbHasCurSelectItemId = true;
						break;
					}
				}
				break;
			}
			}
			break;
		case ShopType.City:
		{
			if (WorldManager.Instance.GetEntity(cityGuid) is NpcEntity npcEntity)
			{
				list = npcEntity.m_itemStorage.GetAllItems(IncEqu: false);
			}
			if (list.Count == 0)
			{
				gbBagNotEmpty.SetActive(value: false);
				gbBagEmpty.SetActive(value: true);
				return;
			}
			gbBagNotEmpty.SetActive(value: true);
			gbBagEmpty.SetActive(value: false);
			grid.DataProvider = list;
			btnbuySell.GetComponentInChildren<Text>().SetLocalText(LocalString.buy);
			if (curShopItem != null && curShopItem.m_Item != null && curShopItem.m_Item.GetOverlap() != 0 && curShopItem.m_Item.GetItemPro() != null)
			{
				num = curShopItem.m_Item.GetItemPro().itemId;
			}
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] is Item item && item.GetItemPro() != null && num == item.GetItemPro().itemId)
				{
					mbHasCurSelectItemId = true;
					break;
				}
			}
			break;
		}
		}
		money.SetLocalText(LocalString.coin3, WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money).ToString());
		InitDes(mbHasCurSelectItemId);
	}

	private void InitDes(bool mbHasCurSelectItemId)
	{
		if (mbHasCurSelectItemId && curShopItem != null)
		{
			grid.SelectItemSlot(curShopItem);
		}
		else
		{
			curShopItem = null;
			grid.ChooseFirst();
		}
		if ((grid.DataProvider != null && grid.DataProvider.Count == 0) || grid.DataProvider == null)
		{
			icon.sprite = null;
			icon.gameObject.SetActive(value: false);
			name.text = "";
			des.text = "";
			attri.text = "";
			txtbuyNum.text = "0";
		}
	}

	public void ShowShopData(int group)
	{
		m_shopType = ShopType.Normal;
		m_group = group;
		m_viewType = ViewType.Buy;
		m_toggleBuy.gameObject.SetActive(value: true);
		m_toggleSell.gameObject.SetActive(value: true);
		Dirty(isRightNow: true);
		m_toggleBuy.isOn = true;
	}

	public void ShowCityExchangeData(int _cityGuid, int _cityNpcFunctionId)
	{
		m_shopType = ShopType.City;
		cityGuid = _cityGuid;
		cityNpcFunctionId = _cityNpcFunctionId;
		m_viewType = ViewType.Buy;
		m_toggleBuy.gameObject.SetActive(value: true);
		m_toggleSell.gameObject.SetActive(value: false);
		Dirty(isRightNow: true);
	}

	protected override void OnClose()
	{
		base.OnClose();
		UIItemGrid uIItemGrid = grid;
		uIItemGrid._OnSelect = (UIItemGrid.OnSelect)Delegate.Remove(uIItemGrid._OnSelect, new UIItemGrid.OnSelect(ChangeSelect));
	}

	private void ChangeSelect(UIItemSlot selected)
	{
	}

	public void OnClickClose()
	{
		Form.SafeClose(FormType.FORM_TYPE_SHOP);
		HintUILayer.Instance.CloseAllMsgBox();
	}

	public void OnClickAdd()
	{
		if (curShopItem != null)
		{
			int num = 0;
			int num2 = 0;
			ItemPrototype itemPrototype = null;
			switch (m_shopType)
			{
			case ShopType.Normal:
				switch (m_viewType)
				{
				case ViewType.Buy:
					num = curShopItem.GetItemData<ShopItemData>().count;
					itemPrototype = WorldManager.Instance.m_PlayerEntity.m_ShopMgr.GetItem(m_group, curShopItem.m_ShopItem.id);
					if (itemPrototype != null)
					{
						num2 = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money);
						num = Mathf.Min(num, num2);
					}
					break;
				case ViewType.Sell:
					num = curShopItem.m_Item.GetOverlap();
					break;
				}
				break;
			case ShopType.City:
			{
				num = curShopItem.m_Item.GetOverlap();
				Item item = curShopItem.m_Item;
				if (item != null)
				{
					itemPrototype = item.GetItemPro();
					if (itemPrototype != null)
					{
						num2 = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money) / ItemPrototype.GetCost(itemPrototype.itemId);
						num = Mathf.Min(num, num2);
					}
				}
				break;
			}
			}
			if (m_buyNum < num)
			{
				m_buyNum++;
				if (m_buyNum == num)
				{
					btnAdd.GetComponent<RepeatPressEventTrigger>().StopKeepLongPress();
				}
			}
		}
		txtbuyNum.text = m_buyNum.ToString();
	}

	public void OnClickReduce()
	{
		if (curShopItem != null && m_buyNum > 1)
		{
			m_buyNum--;
			if (m_buyNum == 1)
			{
				btnReduce.GetComponent<RepeatPressEventTrigger>().StopKeepLongPress();
			}
		}
		txtbuyNum.text = m_buyNum.ToString();
	}

	public void OnClickBuy()
	{
		if (m_buyNum < 1)
		{
			return;
		}
		if (curShopItem == null)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.selectitem);
		}
		else if (m_viewType == ViewType.Buy)
		{
			bool flag = false;
			switch (m_shopType)
			{
			case ShopType.Normal:
				if (curShopItem.m_ShopItem == null)
				{
					return;
				}
				flag = WorldManager.Instance.m_PlayerEntity.m_ShopMgr.BuyItem(m_group, curShopItem.m_ShopItem.id, m_buyNum);
				break;
			case ShopType.City:
			{
				Item item = curShopItem.m_Item;
				if (item == null)
				{
					return;
				}
				ItemPrototype itemPro = item.GetItemPro();
				if (itemPro == null)
				{
					return;
				}
				if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money) < ItemPrototype.GetCost(itemPro.itemId) * m_buyNum)
				{
					HintUILayer.Instance.PopMsgBox(LocalString.moneyunsatisfied);
					return;
				}
				NpcController npc = WorldManager.Instance.GetNpc(cityGuid);
				if (npc == null || NpcInteract.GetInfoById(cityNpcFunctionId) == null)
				{
					return;
				}
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, -ItemPrototype.GetCost(itemPro.itemId) * m_buyNum);
				npc.m_Entity.m_itemStorage.RemoveItem(item, m_buyNum);
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(itemPro.itemId, m_buyNum);
				flag = true;
				break;
			}
			}
			if (flag)
			{
				ResetBuyNum();
				Dirty(isRightNow: true);
			}
		}
		else
		{
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, ItemPrototype.GetRecyclePrice(curShopItem.m_Item.GetItemPro().itemId) * m_buyNum);
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(curShopItem.m_Item, m_buyNum);
			Dirty(isRightNow: true);
		}
	}

	public void OnClickShowBuy()
	{
		if (m_toggleBuy.isOn)
		{
			curShopItem = null;
			m_viewType = ViewType.Buy;
			Dirty(isRightNow: true);
			grid.ChooseFirst();
			ResetBuyNum();
		}
	}

	public void OnClickShowSell()
	{
		if (m_toggleSell.isOn)
		{
			curShopItem = null;
			m_viewType = ViewType.Sell;
			Dirty(isRightNow: true);
			grid.ChooseFirst();
			ResetBuyNum();
		}
	}

	private void ResetBuyNum()
	{
		m_buyNum = 1;
		txtbuyNum.text = m_buyNum.ToString();
	}
}
