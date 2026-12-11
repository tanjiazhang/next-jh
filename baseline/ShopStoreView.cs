using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopStoreView : Form
{
	public enum ShopMode
	{
		BuyBack,
		Sell,
		Shop
	}

	public Toggle[] toggles;

	public Button btn_BuyBack;

	public Button btn_Sell;

	public Button btn_Shop;

	public Button btn_Repair;

	public Button btn_Buy;

	public Button btn_AddBtn;

	public Button btn_LessBtn;

	public Button btn_CloseView;

	public TextMeshProUGUI txt_MyMoney;

	public TextMeshProUGUI txt_Price;

	public TextMeshProUGUI txt_PriceDes;

	public InputField inputField;

	public UIItemGrid pageItemGrid;

	private TextMeshProUGUI txt_Buy;

	public ItemDetailView itemDetail;

	public ScrollContent rollContent;

	public Image img_Cost;

	private Sprite m_OriginCostImg;

	private List<ShopStoreItemData> shopData = new List<ShopStoreItemData>();

	private List<ShopBuyBackData> buyBackData = new List<ShopBuyBackData>();

	private List<UIItemData> sellData = new List<UIItemData>();

	private List<UIItemData> provider = new List<UIItemData>();

	private int _selectCtn;

	private int _bigtype;

	private int _subStartType;

	private int _subEndType;

	private int inputNum;

	private const int CountPerPage = 12;

	private int _shopID;

	private ShopMode _nowShopMode;

	private UIItemData SelectData { get; set; }

	public int ShopID
	{
		set
		{
			_shopID = value;
			NowShopMode = ShopMode.Shop;
		}
	}

	public ShopMode NowShopMode
	{
		set
		{
			_nowShopMode = value;
			string text = LocalString.buy;
			string zongJia = LocalString.ZongJia;
			bool togglesActive = false;
			provider = new List<UIItemData>();
			switch (_nowShopMode)
			{
			case ShopMode.BuyBack:
			{
				togglesActive = true;
				buyBackData = Singleton<ShopStoreSystem>.Instance.OnEnterBuyBackMode();
				for (int k = 0; k < buyBackData.Count; k++)
				{
					provider.Add(buyBackData[k]);
				}
				if (buyBackData.Count > 0)
				{
					Singleton<ShopStoreSystem>.Instance.ItemToSellOrBuyBack = buyBackData[0];
					Item item2 = buyBackData[0].Item;
					itemDetail.ShowItem(item2, notPlayer: true, buyBackData[0].Price);
				}
				else
				{
					itemDetail.ShowItem(null, notPlayer: true);
				}
				toggles[0].onValueChanged.Invoke(arg0: true);
				ExUtils.SetUIGray(btn_Sell.gameObject);
				ExUtils.SetUIGray(btn_BuyBack.gameObject, isGrey: false);
				ExUtils.SetUIGray(btn_Shop.gameObject);
				break;
			}
			case ShopMode.Sell:
			{
				text = LocalString.sell2;
				zongJia = LocalString.ZongJia;
				togglesActive = true;
				sellData = Singleton<ShopStoreSystem>.Instance.OnEnterSellMode();
				for (int j = 0; j < sellData.Count; j++)
				{
					provider.Add(sellData[j]);
				}
				if (sellData.Count > 0)
				{
					Singleton<ShopStoreSystem>.Instance.ItemToSellOrBuyBack = sellData[0] as ShopBuyBackData;
					Item item = Singleton<ShopStoreSystem>.Instance.ItemToSellOrBuyBack.Item;
					itemDetail.ShowItem(item, notPlayer: true, Singleton<ShopStoreSystem>.Instance.ItemToSellOrBuyBack.Price);
				}
				else
				{
					itemDetail.ShowItem(null, notPlayer: true);
				}
				toggles[0].onValueChanged.Invoke(arg0: true);
				ExUtils.SetUIGray(btn_Sell.gameObject, isGrey: false);
				ExUtils.SetUIGray(btn_BuyBack.gameObject);
				ExUtils.SetUIGray(btn_Shop.gameObject);
				break;
			}
			case ShopMode.Shop:
			{
				togglesActive = false;
				for (int i = 0; i < shopData.Count; i++)
				{
					ShopStoreItemData shopStoreItemData = shopData[i];
					if (!Tools.IsStrAvailable(shopStoreItemData.Condition) || AnswerViewNew.IsMatchAnswerExtraConditions(shopStoreItemData.Condition, 0))
					{
						provider.Add(shopData[i]);
					}
				}
				if (provider.Count > 0)
				{
					ShopStoreItemData shopStoreItemData2 = provider[0] as ShopStoreItemData;
					Singleton<ShopStoreSystem>.Instance.ItemToBuy = shopStoreItemData2;
					itemDetail.ShowItem(shopStoreItemData2.ItemID, shopStoreItemData2.Price, shopStoreItemData2.Quality, shopStoreItemData2.Level);
				}
				else
				{
					itemDetail.ShowItem(-1L);
				}
				ExUtils.SetUIGray(btn_Sell.gameObject);
				ExUtils.SetUIGray(btn_BuyBack.gameObject);
				ExUtils.SetUIGray(btn_Shop.gameObject, isGrey: false);
				break;
			}
			}
			SetTogglesActive(togglesActive);
			txt_Buy.SetLocalText(text);
			txt_PriceDes.SetLocalText(zongJia);
			ShowMyMoney();
			SetProvider();
			ResetData();
		}
	}

	protected override void Awake()
	{
		base.Awake();
		txt_Buy = btn_Buy.GetComponentInChildren<TextMeshProUGUI>();
		m_OriginCostImg = img_Cost.sprite;
	}

	protected override void Start()
	{
		base.Start();
		RegistListener();
	}

	protected override void Update()
	{
		base.Update();
	}

	private void RefreshOnBuy()
	{
		NowShopMode = Singleton<ShopStoreSystem>.Instance.ShopMode;
		ShowMyMoney();
	}

	private void ResetData(bool refresh = true)
	{
		img_Cost.sprite = m_OriginCostImg;
		if (Singleton<ShopStoreSystem>.Instance.ItemToBuy != null && Singleton<ShopStoreSystem>.Instance.ItemToBuy.costItemId > 0 && Singleton<ShopStoreSystem>.Instance.ItemToBuy.costItemCount > 0)
		{
			int costItemId = Singleton<ShopStoreSystem>.Instance.ItemToBuy.costItemId;
			int costItemCount = Singleton<ShopStoreSystem>.Instance.ItemToBuy.costItemCount;
			int itemCount = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(costItemId);
			if (refresh)
			{
				_selectCtn = ((itemCount >= costItemCount) ? 1 : 0);
			}
			ExUtils.SetUIGray(btn_Buy.gameObject, _selectCtn <= 0);
			inputField.text = _selectCtn.ToString();
			txt_Price.SetLocalText($"{costItemCount * _selectCtn}");
			ExUtils.SetUIGray(btn_AddBtn.gameObject, _selectCtn + 1 > Singleton<ShopStoreSystem>.Instance.MaxCount);
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(Singleton<ShopStoreSystem>.Instance.ItemToBuy.costItemId);
			if (itemPrototype != null)
			{
				img_Cost.sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemPrototype.icon);
			}
		}
		else
		{
			int singlePrice = GetSinglePrice();
			if (refresh)
			{
				_selectCtn = ((Singleton<ShopStoreSystem>.Instance.ShopMode == ShopMode.Sell) ? 1 : ((Singleton<ShopStoreSystem>.Instance.GetPlayerMoney() >= singlePrice) ? 1 : 0));
			}
			ExUtils.SetUIGray(btn_Buy.gameObject, _selectCtn <= 0);
			inputField.text = _selectCtn.ToString();
			txt_Price.SetLocalText($"{singlePrice * _selectCtn}");
			ExUtils.SetUIGray(btn_AddBtn.gameObject, _selectCtn + 1 > Singleton<ShopStoreSystem>.Instance.MaxCount);
		}
	}

	private void ShowMyMoney()
	{
		txt_MyMoney.SetLocalText(Singleton<ShopStoreSystem>.Instance.GetPlayerMoney().ToString());
	}

	private void SetTogglesActive(bool active)
	{
		toggles[0].transform.parent.gameObject.SetActive(active);
	}

	private void RegistListener()
	{
		for (int i = 0; i < toggles.Length; i++)
		{
			Toggle obj = toggles[i];
			obj.onValueChanged.RemoveAllListeners();
			obj.onValueChanged.AddListener(OnToggleClick);
		}
		btn_AddBtn.onClick.AddListener(AddItemCount);
		btn_LessBtn.onClick.AddListener(LessItemCount);
		btn_Buy.onClick.AddListener(OnBuyBtnClick);
		btn_BuyBack.onClick.AddListener(OnBuyBackBtnClick);
		btn_Sell.onClick.AddListener(OnSellBtnClick);
		btn_Shop.onClick.AddListener(OnShopBtnClick);
		btn_Repair.onClick.AddListener(OnRepairBtnClick);
		btn_CloseView.onClick.AddListener(delegate
		{
			Form.SafeClose(GetFormType());
		});
		inputField.onEndEdit.AddListener(OnEndEdit);
	}

	private void OnToggleClick(bool isOn)
	{
		for (int i = 0; i < toggles.Length; i++)
		{
			if (toggles[i].isOn)
			{
				switch (i)
				{
				case 0:
					_bigtype = -1;
					break;
				case 1:
					_bigtype = 1;
					_subStartType = 1;
					_subEndType = 1;
					break;
				case 2:
					_bigtype = 1;
					_subStartType = 2;
					_subEndType = 4;
					break;
				case 3:
					_bigtype = 1;
					_subStartType = 5;
					_subEndType = 8;
					break;
				case 4:
					_bigtype = 4;
					_subStartType = 1;
					_subEndType = 6;
					break;
				case 5:
					_bigtype = 3;
					_subStartType = 1;
					_subEndType = 10;
					break;
				case 6:
					_bigtype = 4;
					_subStartType = 7;
					_subEndType = 14;
					break;
				}
				break;
			}
		}
		provider = new List<UIItemData>();
		switch (_nowShopMode)
		{
		case ShopMode.BuyBack:
		{
			if (_bigtype < 0)
			{
				for (int k = 0; k < buyBackData.Count; k++)
				{
					provider.Add(buyBackData[k]);
				}
				break;
			}
			for (int l = 0; l < buyBackData.Count; l++)
			{
				ItemPrototype itemPro2 = buyBackData[l].Item.GetItemPro();
				if (itemPro2.type == _bigtype && itemPro2.subType >= _subStartType && itemPro2.subType <= _subEndType)
				{
					provider.Add(buyBackData[l]);
				}
			}
			break;
		}
		case ShopMode.Sell:
		{
			if (_bigtype < 0)
			{
				provider = sellData;
				break;
			}
			for (int j = 0; j < sellData.Count; j++)
			{
				ItemPrototype itemPro = (sellData[j] as ShopBuyBackData).Item.GetItemPro();
				if (itemPro.type == _bigtype && itemPro.subType >= _subStartType && itemPro.subType <= _subEndType)
				{
					provider.Add(sellData[j]);
				}
			}
			break;
		}
		}
		SetProvider();
	}

	private void SetProvider()
	{
		int num = Mathf.CeilToInt((float)provider.Count / 12f);
		List<ShopPageData> list = new List<ShopPageData>();
		for (int i = 0; i < num; i++)
		{
			List<UIItemData> list2 = new List<UIItemData>();
			for (int j = i * 12; j < (i + 1) * 12 && j < provider.Count; j++)
			{
				list2.Add(provider[j]);
			}
			ShopPageData shopPageData = new ShopPageData();
			shopPageData.index = i;
			shopPageData.SetItemData(list2);
			list.Add(shopPageData);
		}
		List<UIItemData> list3 = new List<UIItemData>();
		for (int k = 0; k < list.Count; k++)
		{
			list3.Add(list[k]);
		}
		pageItemGrid.DataProvider = list3;
		rollContent.Init(list3.Count);
	}

	private void OnRepairBtnClick()
	{
		WorldManager.Instance.m_PlayerEntity.m_itemStorage.RepairEquip();
	}

	private void OnSellBtnClick()
	{
		switch (_nowShopMode)
		{
		case ShopMode.BuyBack:
		case ShopMode.Shop:
			NowShopMode = ShopMode.Sell;
			break;
		case ShopMode.Sell:
			break;
		}
	}

	private void OnBuyBackBtnClick()
	{
		ShopMode nowShopMode = _nowShopMode;
		if (nowShopMode != ShopMode.BuyBack && (uint)(nowShopMode - 1) <= 1u)
		{
			NowShopMode = ShopMode.BuyBack;
		}
	}

	private void OnShopBtnClick()
	{
		ShopMode nowShopMode = _nowShopMode;
		if ((uint)nowShopMode > 1u)
		{
			_ = 2;
		}
		else
		{
			NowShopMode = ShopMode.Shop;
		}
	}

	private void OnBuyBtnClick()
	{
		if (_selectCtn <= 0)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.nocointobuy);
			return;
		}
		switch (_nowShopMode)
		{
		case ShopMode.BuyBack:
			Singleton<ShopStoreSystem>.Instance.OnBuyFromBuyBack(_selectCtn);
			break;
		case ShopMode.Sell:
			Singleton<ShopStoreSystem>.Instance.OnSellToShop(_selectCtn);
			break;
		case ShopMode.Shop:
			Singleton<ShopStoreSystem>.Instance.OnBuyFormShop(_selectCtn);
			break;
		}
		RefreshOnBuy();
	}

	private void OnSelectToShowData(params object[] datas)
	{
		switch (Singleton<ShopStoreSystem>.Instance.ShopMode)
		{
		case ShopMode.BuyBack:
		case ShopMode.Sell:
		{
			ShopBuyBackData itemToSellOrBuyBack = Singleton<ShopStoreSystem>.Instance.ItemToSellOrBuyBack;
			itemDetail.ShowItem(itemToSellOrBuyBack.Item, notPlayer: true, itemToSellOrBuyBack.Price);
			break;
		}
		case ShopMode.Shop:
		{
			ShopStoreItemData itemToBuy = Singleton<ShopStoreSystem>.Instance.ItemToBuy;
			itemDetail.ShowItem(itemToBuy.ItemID, itemToBuy.Price, itemToBuy.Quality, itemToBuy.Level, itemToBuy);
			break;
		}
		}
		ResetData();
	}

	private int GetSinglePrice()
	{
		int result = 0;
		switch (_nowShopMode)
		{
		case ShopMode.BuyBack:
		case ShopMode.Sell:
			if (Singleton<ShopStoreSystem>.Instance.ItemToSellOrBuyBack != null)
			{
				result = Singleton<ShopStoreSystem>.Instance.ItemToSellOrBuyBack.Price;
			}
			break;
		case ShopMode.Shop:
			result = Singleton<ShopStoreSystem>.Instance.ItemToBuy.Price;
			break;
		}
		return result;
	}

	private void LessItemCount()
	{
		_selectCtn = ((_selectCtn - 1 < 0) ? _selectCtn : (_selectCtn - 1));
		ResetData(refresh: false);
	}

	private void AddItemCount()
	{
		if (_selectCtn + 1 <= Singleton<ShopStoreSystem>.Instance.MaxCount)
		{
			_selectCtn = ((_selectCtn + 1 > Singleton<ShopStoreSystem>.Instance.MaxCount) ? _selectCtn : (_selectCtn + 1));
			ResetData(refresh: false);
		}
	}

	private void OnEndEdit(string arg)
	{
		if (int.TryParse(arg, out inputNum))
		{
			_selectCtn = Mathf.Clamp(inputNum, 0, Singleton<ShopStoreSystem>.Instance.MaxCount);
			ResetData(refresh: false);
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		Singleton<EventManager>.Instance.AddUIListener(EventName.OnSelectShopItem, OnSelectToShowData);
		btn_Repair.interactable = WorldManager.Instance.m_PlayerEntity.m_itemStorage.HasRepaireItem();
	}

	protected override void OnClose()
	{
		base.OnClose();
		Singleton<EventManager>.Instance.RemoveUIListener(EventName.OnSelectShopItem, OnSelectToShowData);
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_SHOPSTOREVIEW;
	}
}
