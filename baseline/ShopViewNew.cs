using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopViewNew : Form
{
	public static ShopViewNew Instance;

	public Button btn_close;

	public List<Toggle> toggles;

	public TMP_InputField findInput;

	public ShopAdapter itemAdapter;

	public ItemDetailView itemDetailView;

	public List<Toggle> leftToggles;

	public ToggleGroup leftToggleGroup;

	public Button btn_batch;

	public TextMeshProUGUI batchText;

	public Button btn_selectall;

	public TextMeshProUGUI selectallText;

	public Button btn_selectallbook;

	public TextMeshProUGUI btn_text;

	public TextMeshProUGUI moneyText;

	public TMP_InputField num_input;

	public Button addBtn;

	public Button reduceBtn;

	public Button btn_deal;

	public TextMeshProUGUI changeText;

	public Button btn_refresh;

	public RectTransform goodsTimeRect;

	public TextMeshProUGUI goodsTimeText;

	public TextMeshProUGUI costText;

	public TextMeshProUGUI zongJiaText;

	public TextMeshProUGUI qianShanBiText;

	public TextMeshProUGUI qianShanBiNameText;

	public TextMeshProUGUI npcQianShanBiText;

	public TextMeshProUGUI npcQianShanBiNameText;

	public GameObject npcQianShanBiRoot;

	public Image huoBiImg1;

	public Image huobiAllImg;

	public List<Sprite> sprites;

	public List<Sprite> m_GouXuanSprite;

	public Sprite m_HuoBiSprite;

	public RectTransform right2;

	public Button btn_OK;

	public TMP_Dropdown sort;

	public TMP_Dropdown level;

	private bool isSell;

	private int togIndex;

	private int smallTogIndex;

	private Item selectedItem;

	private NpcEntity entity;

	private long m_ShopId;

	private bool isFullMatch;

	private bool m_batch;

	private bool m_clickbatch;

	public int m_JiaoYiItemId;

	private ShopStoreViewItemModel curPlayerModel;

	private int m_SellCount;

	private int m_BuyCount;

	private ShopStoreViewItemModel curShopModel;

	private List<Item> buyItems = new List<Item>();

	private int m_NpcMoneyCount;

	private int m_SellZongJia;

	private Dictionary<ShopStoreViewItemModel, int> m_SellItemDanJia = new Dictionary<ShopStoreViewItemModel, int>();

	private int m_PlayerMoneyCount;

	private int m_BuyZongJia;

	private int m_KouCaiPrice;

	private int m_ShangDaoPrice;

	private bool m_IsPress;

	private bool m_IsDoPressChangeCount;

	private float m_PressTime;

	private bool m_AddPress;

	public ShopDealType _ShopDealType;

	protected override void Awake()
	{
		base.Awake();
		Instance = this;
		btn_close.onClick.AddListener(Close);
		for (int i = 0; i < toggles.Count; i++)
		{
			int j = i;
			toggles[i].onValueChanged.AddListener(delegate(bool isOn)
			{
				Init();
				OnClickToggle(j, isOn);
			});
		}
		for (int num = 0; num < leftToggles.Count; num++)
		{
			int j2 = num;
			leftToggles[num].onValueChanged.AddListener(delegate(bool isOn)
			{
				Init();
				togIndex = j2;
				OnClickLeftToggle(j2, isOn);
			});
		}
		PointerInOutClickComponnet orAddComponent = addBtn.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseDown = delegate
		{
			m_IsPress = true;
			m_PressTime = Time.time;
			m_AddPress = true;
			m_IsDoPressChangeCount = false;
		};
		orAddComponent.On_MouseUp = delegate
		{
			m_IsPress = false;
		};
		orAddComponent.On_MouseOut = orAddComponent.On_MouseUp;
		PointerInOutClickComponnet orAddComponent2 = reduceBtn.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent2.On_MouseDown = delegate
		{
			m_IsPress = true;
			m_PressTime = Time.time;
			m_AddPress = false;
			m_IsDoPressChangeCount = false;
		};
		orAddComponent2.On_MouseUp = delegate
		{
			m_IsPress = false;
		};
		orAddComponent2.On_MouseOut = orAddComponent2.On_MouseUp;
		findInput.onValueChanged.AddListener(OnFindInputValueChanged);
		btn_batch.onClick.AddListener(OnClickBatch);
		num_input.onValueChanged.AddListener(OnNumInputValueChanged);
		addBtn.onClick.AddListener(OnClickAdd);
		reduceBtn.onClick.AddListener(OnClickReduce);
		btn_deal.onClick.AddListener(OnClickDeal);
		btn_refresh.onClick.AddListener(OnClickRefresh);
		sort.AddLocalOptions(LocalStringArray.bagtipsorts);
		level.AddLocalOptions(LocalStringArray.bagtiplevels);
		if (AppGame.Instance.m_MobileTest)
		{
			btn_OK.onClick.AddListener(RefreshAll);
		}
		else
		{
			sort.onValueChanged.AddListener(delegate
			{
				RefreshAll();
			});
			level.onValueChanged.AddListener(delegate
			{
				RefreshAll();
			});
		}
		batchText.SetLocalText(LocalString.batchOp);
		selectallText.SetLocalText(LocalString.onekeyselectall);
		btn_selectall.SetActivate(active: false);
		btn_selectallbook.SetActivate(active: false);
		btn_selectall.onClick.AddListener(OnClickSelectAll);
		btn_selectallbook.onClick.AddListener(OnClickSelectAllBook);
	}

	private void InitDropdown()
	{
		sort.SetValueWithoutNotify(0);
		level.SetValueWithoutNotify(0);
	}

	private void OnClickToggle(int index, bool isOn)
	{
		if (isOn)
		{
			isSell = index == 1;
			goodsTimeRect.SetActivate(!isSell);
			for (int i = 0; i < leftToggles.Count; i++)
			{
				leftToggles[i].group = null;
				leftToggles[i].SetIsOnWithoutNotify(value: false);
				SetColor(leftToggles[i], isOn: false);
				leftToggles[i].group = leftToggleGroup;
			}
			Init();
			btn_batch.image.sprite = sprites[1];
			RefreshBtnState();
			leftToggles[0].isOn = true;
			btn_text.SetLocalText(isSell ? LocalString.sell2 : LocalString.buy);
			btn_refresh.SetActivate(!isSell);
			RefreshMoney();
			if (entity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_MENPAI_GONGNENG || entity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_SPECIALSHOP)
			{
				huoBiImg1.sprite = ItemPrototype.GetIcon(m_JiaoYiItemId);
				huobiAllImg.sprite = ItemPrototype.GetIcon(m_JiaoYiItemId);
			}
			else
			{
				huoBiImg1.sprite = m_HuoBiSprite;
				huobiAllImg.sprite = m_HuoBiSprite;
			}
		}
	}

	private void SetColor(Toggle toggle, bool isOn)
	{
		if (ColorUtility.TryParseHtmlString(isOn ? "#141313" : "#838180", out var color))
		{
			toggle.transform.FindChildCustom<TextMeshProUGUI>().color = color;
		}
	}

	private void Init()
	{
		m_batch = false;
		m_clickbatch = false;
		curPlayerModel = null;
		curShopModel = null;
		m_BuyZongJia = 0;
		m_BuyCount = 0;
		m_SellCount = 0;
		m_SellZongJia = 0;
		buyItems.Clear();
		RefreshBtnState();
	}

	public NpcEntity GetNpcEntity()
	{
		return entity;
	}

	public void OpenFromShopId(NpcEntity npcEntity, long shopId)
	{
		m_ShopId = shopId;
		entity = npcEntity;
		if (entity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_MENPAI_GONGNENG || entity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_SPECIALSHOP)
		{
			ShopProto fisrtShopProtoBuyGroup = ShopProto.GetFisrtShopProtoBuyGroup(m_ShopId);
			m_JiaoYiItemId = fisrtShopProtoBuyGroup.costItem;
			_ShopDealType = ShopDealType.JunGong;
		}
		toggles[toggles.Count - 1].SetIsOnWithoutNotify(value: true);
		toggles[0].isOn = true;
		toggles[1].SetActivate(_ShopDealType == ShopDealType.Normal);
		findInput.SetTextWithoutNotify("");
		InitDropdown();
	}

	private void OnClickRefresh()
	{
		if (m_ShopId > 0)
		{
			ShopStoreData shopStoreData = Singleton<ShopStoreSystem>.Instance.GetShopStoreData(entity.guid, m_ShopId);
			if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money) >= shopStoreData.refreshCost)
			{
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, -shopStoreData.refreshCost);
				shopStoreData.Refresh(isForce: true);
				OpenFromShopId(entity, m_ShopId);
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.shoprefresh);
			}
			else
			{
				MessageBox.Instance.Show(LocalString.moneyunsatisfied, null);
			}
		}
		Init();
		RefreshAll();
	}

	public void CheckPiLiang(ShopStoreViewItemModel curModel)
	{
		if (isSell)
		{
			curPlayerModel = (curModel.Selected ? curModel : null);
			CheckPiLiangChuShou();
			curShopModel = null;
		}
		else
		{
			curShopModel = (curModel.Selected ? curModel : null);
			CheckPiLiangGouMai();
			curPlayerModel = null;
		}
	}

	public void CheckPiLiangChuShou()
	{
		List<ShopStoreViewItemModel> list = itemAdapter.Data.Where((ShopStoreViewItemModel e) => e.Selected).ToList();
		if (list.Count <= 0)
		{
			curPlayerModel = null;
		}
		if (list.Count == 1 && !list[0].m_PiLiang)
		{
			if (curPlayerModel != null)
			{
				curPlayerModel.selectedNum = 0;
			}
			list[0].selectedNum = 1;
		}
		m_SellCount = 0;
		ChangeSellCount(0);
	}

	public void CheckPiLiangGouMai()
	{
		List<ShopStoreViewItemModel> list = itemAdapter.Data.Where((ShopStoreViewItemModel e) => e.Selected).ToList();
		if (list.Count <= 0)
		{
			curShopModel = null;
		}
		if (list.Count == 1 && !list[0].m_PiLiang)
		{
			if (curShopModel != null)
			{
				curShopModel.selectedNum = 0;
			}
			list[0].selectedNum = 1;
		}
		m_BuyCount = 0;
		ChangeBuyCount(0);
	}

	private new void Update()
	{
		if (m_IsPress && ((!m_IsDoPressChangeCount && Time.time - m_PressTime >= 0.25f) || Time.time - m_PressTime >= 0.5f))
		{
			m_PressTime = Time.time;
			m_IsDoPressChangeCount = true;
			if (m_AddPress)
			{
				if (isSell)
				{
					ChangeSellCount(10);
				}
				else
				{
					ChangeBuyCount(10);
				}
			}
			else if (isSell)
			{
				ChangeSellCount(-10);
			}
			else
			{
				ChangeBuyCount(-10);
			}
		}
		UpdateShopRefreshTime();
	}

	private void UpdateShopRefreshTime()
	{
		if (m_ShopId > 0)
		{
			ShopStoreData shopStoreData = Singleton<ShopStoreSystem>.Instance.GetShopStoreData(entity.guid, m_ShopId);
			if (shopStoreData != null)
			{
				float refreshRemainTime = shopStoreData.GetRefreshRemainTime();
				TimeSpan timeSpan = TimeSpan.FromSeconds(refreshRemainTime);
				_ = timeSpan.Minutes;
				_ = timeSpan.Seconds;
				goodsTimeText?.SetLocalText(Tools.GetRemainTimeDate(refreshRemainTime));
				costText?.SetLocalText(LocalString.refresh, shopStoreData.refreshCost.ToString());
			}
		}
		else
		{
			goodsTimeText?.SetLocalText("");
			costText?.SetLocalText(LocalString.refresh, "");
		}
	}

	private void ChangeBuyCount(int count)
	{
		AudioController.PlayBtn("system_shangdiansl");
		m_BuyCount += count;
		if (m_BuyCount <= 0)
		{
			m_BuyCount = 0;
		}
		if (curShopModel != null && m_BuyCount >= curShopModel.m_TempItem.Amount_NOS)
		{
			m_BuyCount = curShopModel.m_TempItem.Amount_NOS;
		}
		if (count != 0 && curShopModel != null)
		{
			curShopModel.selectedNum = m_BuyCount;
			itemAdapter.RefreshAllVH();
		}
		CalBuyPrice();
	}

	private void ChangeSellCount(int count)
	{
		AudioController.PlayBtn("system_shangdiansl");
		m_SellCount += count;
		if (m_SellCount <= 0)
		{
			m_SellCount = 0;
		}
		if (curPlayerModel != null && m_SellCount >= curPlayerModel.m_TempItem.Amount_NOS)
		{
			m_SellCount = curPlayerModel.m_TempItem.Amount_NOS;
		}
		if (count != 0 && curPlayerModel != null)
		{
			curPlayerModel.selectedNum = m_SellCount;
			itemAdapter.RefreshAllVH();
		}
		CalSellPrice();
	}

	private void OnClickDeal()
	{
		if (isSell)
		{
			Sell();
		}
		else
		{
			Buy();
		}
		RefreshMoney();
	}

	private void Sell()
	{
		if (m_NpcMoneyCount < m_SellZongJia || m_SellZongJia == 0)
		{
			if (m_SellZongJia == 0)
			{
				MessageBox.Instance.Show(LocalString.selectitem, null);
			}
			else
			{
				MessageBox.Instance.Show(LocalString.henomoney, null);
			}
			return;
		}
		if (m_ShopId > 0)
		{
			ShopStoreData shopStoreData = Singleton<ShopStoreSystem>.Instance.GetShopStoreData(entity.guid, m_ShopId);
			if (m_JiaoYiItemId > 0)
			{
				shopStoreData.shopItemMoney -= m_SellZongJia;
				shopStoreData.shopItemMoney = ((shopStoreData.shopItemMoney >= 0) ? shopStoreData.shopItemMoney : 0);
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(m_JiaoYiItemId, m_SellZongJia);
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.AddAttriField(AttriType.ShangDao, m_SellZongJia);
			}
			else
			{
				shopStoreData.shopMoney -= m_SellZongJia;
				shopStoreData.shopMoney = ((shopStoreData.shopMoney >= 0) ? shopStoreData.shopMoney : 0);
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, m_SellZongJia, mbShowMsg: true, -1, -1, checkTeJi: true, calGainConsume: false);
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.AddAttriField(AttriType.ShangDao, m_SellZongJia);
			}
		}
		else if (m_JiaoYiItemId > 0)
		{
			entity.m_itemStorage.RemoveItem(m_JiaoYiItemId, m_SellZongJia);
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(m_JiaoYiItemId, m_SellZongJia);
		}
		else
		{
			entity.m_AttriManager.ModAttriField(AttriType.Money, -m_SellZongJia);
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, m_SellZongJia, mbShowMsg: true, -1, -1, checkTeJi: true, calGainConsume: false);
		}
		List<ShopStoreViewItemModel> list = itemAdapter.Data.Where((ShopStoreViewItemModel e) => e.Selected).ToList();
		if (list.Count > 1 || (list.Count == 1 && list[0].m_PiLiang))
		{
			foreach (ShopStoreViewItemModel item3 in list)
			{
				if (!m_SellItemDanJia.ContainsKey(item3))
				{
					return;
				}
				Item item = new Item();
				item.CreateData(item3.m_Item);
				ShopStoreData shopStoreData2 = Singleton<ShopStoreSystem>.Instance.GetShopStoreData(entity.guid, m_ShopId);
				item.SetOverlap(item3.selectedNum);
				shopStoreData2.OnPlayerSellToShop(item, m_JiaoYiItemId, item3.selectedNum);
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(item3.m_Item, item3.selectedNum);
			}
		}
		else if (list.Count == 1 && !list[0].m_PiLiang)
		{
			ShopStoreViewItemModel shopStoreViewItemModel = list[0];
			if (!m_SellItemDanJia.ContainsKey(shopStoreViewItemModel))
			{
				return;
			}
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(shopStoreViewItemModel.m_Item, m_SellCount);
			Item item2 = new Item();
			item2.CreateData(shopStoreViewItemModel.m_Item);
			item2.SetOverlap(m_SellCount);
			Singleton<ShopStoreSystem>.Instance.GetShopStoreData(entity.guid, m_ShopId).OnPlayerSellToShop(item2, m_JiaoYiItemId, m_SellItemDanJia[shopStoreViewItemModel]);
		}
		curPlayerModel = null;
		curShopModel = null;
		m_SellZongJia = 0;
		RefreshAll();
		AudioController.PlayBtn("system_shangdianmai");
	}

	private void Buy()
	{
		if (m_PlayerMoneyCount < m_BuyZongJia)
		{
			MessageBox.Instance.Show(LocalString.nomoney5, null);
			return;
		}
		if (m_BuyZongJia <= 0 && m_KouCaiPrice <= 0)
		{
			MessageBox.Instance.Show(LocalString.selectitem, null);
			return;
		}
		if (m_ShopId > 0)
		{
			ShopStoreData shopStoreData = Singleton<ShopStoreSystem>.Instance.GetShopStoreData(entity.guid, m_ShopId);
			if (shopStoreData != null)
			{
				if (m_JiaoYiItemId > 0)
				{
					shopStoreData.shopItemMoney += m_BuyZongJia;
					WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(m_JiaoYiItemId, m_BuyZongJia);
					WorldManager.Instance.m_PlayerEntity.m_AttriManager.AddAttriField(AttriType.KouCai, m_SellZongJia, isBuyOrSell: true);
				}
				else
				{
					shopStoreData.shopMoney += m_BuyZongJia;
					WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, -m_BuyZongJia, mbShowMsg: true, -1, -1, checkTeJi: true, calGainConsume: false);
					WorldManager.Instance.m_PlayerEntity.m_AttriManager.AddAttriField(AttriType.KouCai, m_SellZongJia, isBuyOrSell: true);
				}
			}
		}
		else if (m_JiaoYiItemId > 0)
		{
			entity.m_itemStorage.CreateAndAddByItemId(m_JiaoYiItemId, m_BuyZongJia);
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(m_JiaoYiItemId, m_BuyZongJia);
		}
		else
		{
			entity.m_AttriManager.ModAttriField(AttriType.Money, m_BuyZongJia);
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, -m_BuyZongJia, mbShowMsg: true, -1, -1, checkTeJi: true, calGainConsume: false);
		}
		buyItems.Clear();
		List<ShopStoreViewItemModel> list = itemAdapter.Data.Where((ShopStoreViewItemModel e) => e.Selected).ToList();
		if (list.Count > 1 || (list.Count == 1 && list[0].m_PiLiang))
		{
			foreach (ShopStoreViewItemModel item in list)
			{
				long num = 0L;
				Item buyItem = null;
				bool flag = false;
				if (m_ShopId > 0)
				{
					if (item.m_ShopStoreItemData != null && item.m_ShopStoreItemData.ToItem() != null)
					{
						num = item.m_ShopStoreItemData.itemid;
						buyItem = item.m_ShopStoreItemData.ToItem();
						flag = true;
					}
				}
				else
				{
					num = item.m_Item.m_pProtoId;
					buyItem = item.m_Item;
				}
				if (num != 0L)
				{
					BuyItem(num, buyItem, item.selectedNum);
					if (flag)
					{
						item.m_ShopStoreItemData.amount = Math.Max(0, item.m_ShopStoreItemData.amount - item.selectedNum);
					}
					else
					{
						entity.m_itemStorage.RemoveItem(item.m_Item, item.selectedNum);
					}
				}
			}
		}
		else if (list.Count == 1 && !list[0].m_PiLiang)
		{
			ShopStoreViewItemModel shopStoreViewItemModel = list[0];
			long num2 = 0L;
			Item buyItem2 = null;
			if (m_ShopId > 0)
			{
				if (shopStoreViewItemModel.m_ShopStoreItemData != null && shopStoreViewItemModel.m_ShopStoreItemData.ToItem() != null)
				{
					num2 = shopStoreViewItemModel.m_ShopStoreItemData.itemid;
					buyItem2 = shopStoreViewItemModel.m_ShopStoreItemData.ToItem();
				}
			}
			else
			{
				num2 = shopStoreViewItemModel.m_Item.m_pProtoId;
				buyItem2 = shopStoreViewItemModel.m_Item;
			}
			if (num2 != 0L)
			{
				BuyItem(num2, buyItem2, m_BuyCount);
				if (m_ShopId > 0)
				{
					if (shopStoreViewItemModel.m_ShopStoreItemData != null && shopStoreViewItemModel.m_ShopStoreItemData.ToItem() != null)
					{
						shopStoreViewItemModel.m_ShopStoreItemData.amount = Math.Max(0, shopStoreViewItemModel.m_ShopStoreItemData.amount - m_BuyCount);
					}
				}
				else
				{
					entity.m_itemStorage.RemoveItem(shopStoreViewItemModel.m_Item, m_BuyCount);
				}
			}
		}
		curShopModel = null;
		curPlayerModel = null;
		m_BuyZongJia = 0;
		if (!WorldManager.Instance.m_PlayerEntity.m_ShopBuyCountDic.ContainsKey(entity.guid))
		{
			WorldManager.Instance.m_PlayerEntity.m_ShopBuyCountDic.Add(entity.guid, m_BuyCount);
		}
		else
		{
			WorldManager.Instance.m_PlayerEntity.m_ShopBuyCountDic[entity.guid] += m_BuyCount;
		}
		RefreshAll();
		AudioController.PlayBtn("system_shangdianmai");
		foreach (Item buyItem3 in buyItems)
		{
			if (buyItem3.Proto_NOS().notShowTip == 0)
			{
				string text = "";
				if (buyItem3.m_Quality > 0 && (ItemEquip.mTemplateList.ContainsKey(buyItem3.m_pProtoId) || (buyItem3.Proto_NOS().type == 3 && (buyItem3.Proto_NOS().subType == 12 || buyItem3.Proto_NOS().subType == 13))) && buyItem3.Proto_NOS().wordentrygroup > 0)
				{
					text = LocalString.weibo;
				}
				string qualityDesNew = Tools.GetQualityDesNew(buyItem3.m_Quality, $"{text + buyItem3.Name_NOS} x {buyItem3.GetOverlap()}");
				HintUILayer.Instance.PopGetItemMsg(qualityDesNew, LocalString.get, buyItem3.GetItemPro());
			}
		}
	}

	private void BuyItem(long itemId, Item buyItem, int num)
	{
		if (buyItem.IsEquip_NOS)
		{
			for (int i = 0; i < num; i++)
			{
				Item item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(itemId, 1, mbPopMsgBox: false);
				if (item != null)
				{
					item.CreateData(buyItem);
					item.SetOverlap(1);
					buyItems.Add(item);
				}
			}
		}
		else
		{
			Item item2 = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(itemId, num, mbPopMsgBox: false);
			if (item2 != null)
			{
				item2.CreateData(buyItem);
				item2.SetOverlap(num);
				buyItems.Add(item2);
			}
		}
	}

	private void OnClickReduce()
	{
		if (!m_IsDoPressChangeCount)
		{
			if (isSell)
			{
				ChangeSellCount(-1);
			}
			else
			{
				ChangeBuyCount(-1);
			}
		}
	}

	private void OnClickAdd()
	{
		if (!m_IsDoPressChangeCount)
		{
			if (isSell)
			{
				ChangeSellCount(1);
			}
			else
			{
				ChangeBuyCount(1);
			}
		}
	}

	private void CalBuyPrice()
	{
		int num = 0;
		int num2 = 0;
		List<ShopStoreViewItemModel> list = itemAdapter.Data.Where((ShopStoreViewItemModel e) => e.Selected).ToList();
		_ = list.Count;
		if (list.Count > 1 || (list.Count == 1 && list[0].m_PiLiang))
		{
			foreach (ShopStoreViewItemModel item in list)
			{
				num += item.m_TempItem.Amount_NOS;
				if (m_ShopId > 0)
				{
					num2 = ((m_JiaoYiItemId <= 0) ? (num2 + item.selectedNum * item.m_ShopStoreItemData.Price) : (num2 + item.selectedNum * item.m_ShopStoreItemData.costItemCount));
				}
				else if (m_JiaoYiItemId > 0)
				{
					int m_IsCostAll = 0;
					int m_CostAllCount = 0;
					Dictionary<int, int> costItemDic = ItemPrototype.GetCostItemDic(item.m_TempItem.Proto_NOS().itemId, ref m_IsCostAll, ref m_CostAllCount);
					num2 = ((m_IsCostAll != 1) ? (num2 + item.selectedNum * costItemDic[m_JiaoYiItemId]) : (num2 + item.selectedNum * m_CostAllCount));
				}
				else
				{
					num2 += item.selectedNum * item.m_TempItem.GetSellPrice(isSell: false);
				}
			}
		}
		else if (list.Count == 1 && !list[0].m_PiLiang)
		{
			ShopStoreViewItemModel shopStoreViewItemModel = (curShopModel = list.First());
			if (shopStoreViewItemModel.m_TempItem != null && m_BuyCount > shopStoreViewItemModel.m_TempItem.Amount_NOS)
			{
				m_BuyCount = shopStoreViewItemModel.m_TempItem.Amount_NOS;
			}
			m_BuyCount = Mathf.Max(1, m_BuyCount);
			shopStoreViewItemModel.selectedNum = m_BuyCount;
			num = m_BuyCount;
			if (m_ShopId > 0)
			{
				num2 = ((m_JiaoYiItemId <= 0) ? (num2 + num * shopStoreViewItemModel.m_ShopStoreItemData.Price) : (num2 + num * shopStoreViewItemModel.m_ShopStoreItemData.costItemCount));
			}
			else if (m_JiaoYiItemId > 0)
			{
				int m_IsCostAll2 = 0;
				int m_CostAllCount2 = 0;
				Dictionary<int, int> costItemDic2 = ItemPrototype.GetCostItemDic(shopStoreViewItemModel.m_TempItem.Proto_NOS().itemId, ref m_IsCostAll2, ref m_CostAllCount2);
				num2 = ((m_IsCostAll2 != 1) ? (num2 + num * costItemDic2[m_JiaoYiItemId]) : (num2 + num * m_CostAllCount2));
			}
			else
			{
				num2 += num * shopStoreViewItemModel.m_TempItem.GetSellPrice(isSell: false);
			}
		}
		m_KouCaiPrice = Mathf.RoundToInt((float)(num2 * WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.KouCai)) / 1000f * 0.2f);
		num2 -= m_KouCaiPrice;
		num2 = Mathf.Max(0, num2);
		if (m_KouCaiPrice > 0)
		{
			changeText.SetLocalText(LocalString.koucai, m_KouCaiPrice);
		}
		else
		{
			changeText.SetLocalText("");
		}
		if (curShopModel != null)
		{
			num_input.SetTextWithoutNotify(curShopModel.selectedNum.ToString());
		}
		else
		{
			num_input.SetTextWithoutNotify("0");
		}
		zongJiaText.SetLocalText(num2.ToString());
		m_BuyZongJia = num2;
		RefreshMoney();
	}

	private void RefreshMoney()
	{
		if (m_JiaoYiItemId > 0)
		{
			qianShanBiNameText.SetLocalText(LocalString.have2, ItemPrototype.GetNameStr(m_JiaoYiItemId));
			m_PlayerMoneyCount = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(m_JiaoYiItemId);
		}
		else
		{
			qianShanBiNameText.SetLocalText(LocalString.havecoin);
			m_PlayerMoneyCount = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money);
		}
		qianShanBiText.SetLocalText(m_PlayerMoneyCount.ToString());
		npcQianShanBiRoot.SetActivate(_ShopDealType == ShopDealType.Normal);
		if (m_JiaoYiItemId > 0)
		{
			npcQianShanBiNameText.SetLocalText(LocalString.shangren2, ItemPrototype.GetNameStr(m_JiaoYiItemId));
			if (m_ShopId > 0)
			{
				m_NpcMoneyCount = Singleton<ShopStoreSystem>.Instance.GetShopStoreData(entity.guid, m_ShopId).shopItemMoney;
				npcQianShanBiText.SetLocalText(m_NpcMoneyCount.ToString());
			}
			else
			{
				m_NpcMoneyCount = entity.m_itemStorage.GetItemCount(m_JiaoYiItemId);
				npcQianShanBiText.SetLocalText(m_NpcMoneyCount.ToString());
			}
		}
		else
		{
			npcQianShanBiNameText.SetLocalText(LocalString.shangrencoin);
			if (m_ShopId > 0)
			{
				m_NpcMoneyCount = Singleton<ShopStoreSystem>.Instance.GetShopStoreData(entity.guid, m_ShopId).shopMoney;
				npcQianShanBiText.SetLocalText(m_NpcMoneyCount.ToString());
			}
			else
			{
				m_NpcMoneyCount = entity.m_AttriManager.GetAttriResult(AttriType.Money);
				npcQianShanBiText.SetLocalText(m_NpcMoneyCount.ToString());
			}
		}
		ForceUpdateLayout();
	}

	private void CalSellPrice()
	{
		m_SellItemDanJia.Clear();
		int num = 0;
		int num2 = 0;
		List<ShopStoreViewItemModel> list = itemAdapter.Data.Where((ShopStoreViewItemModel e) => e.Selected).ToList();
		_ = list.Count;
		if (list.Count > 1 || (list.Count == 1 && list[0].m_PiLiang))
		{
			foreach (ShopStoreViewItemModel item in list)
			{
				num += item.m_TempItem.Amount_NOS;
				int num3 = 0;
				if (m_JiaoYiItemId > 0)
				{
					int m_IsCostAll = 0;
					int m_CostAllCount = 0;
					Dictionary<int, int> costItemDic = ItemPrototype.GetCostItemDic(item.m_TempItem.Proto_NOS().itemId, ref m_IsCostAll, ref m_CostAllCount);
					num3 = ((m_IsCostAll != 1) ? (item.selectedNum * costItemDic[m_JiaoYiItemId]) : (item.selectedNum * m_CostAllCount));
				}
				else
				{
					num3 = item.selectedNum * item.m_TempItem.GetSellPrice();
				}
				num2 += num3;
				if (!m_SellItemDanJia.ContainsKey(item))
				{
					m_SellItemDanJia[item] = num3 / item.m_TempItem.Amount_NOS;
				}
			}
		}
		else if (list.Count == 1 && !list[0].m_PiLiang)
		{
			ShopStoreViewItemModel shopStoreViewItemModel = (curPlayerModel = list.First());
			if (shopStoreViewItemModel.m_TempItem != null && m_SellCount > shopStoreViewItemModel.m_TempItem.Amount_NOS)
			{
				m_SellCount = shopStoreViewItemModel.m_TempItem.Amount_NOS;
			}
			m_SellCount = Mathf.Max(1, m_SellCount);
			shopStoreViewItemModel.selectedNum = m_SellCount;
			num = m_SellCount;
			int num4 = 0;
			if (m_JiaoYiItemId > 0)
			{
				int m_IsCostAll2 = 0;
				int m_CostAllCount2 = 0;
				Dictionary<int, int> costItemDic2 = ItemPrototype.GetCostItemDic(shopStoreViewItemModel.m_TempItem.Proto_NOS().itemId, ref m_IsCostAll2, ref m_CostAllCount2);
				num4 = ((m_IsCostAll2 != 1) ? (num * costItemDic2[m_JiaoYiItemId]) : (num * m_CostAllCount2));
			}
			else
			{
				num4 = num * shopStoreViewItemModel.m_TempItem.GetSellPrice();
			}
			num2 += num4;
			if (!m_SellItemDanJia.ContainsKey(shopStoreViewItemModel) && num != 0)
			{
				m_SellItemDanJia[shopStoreViewItemModel] = num4 / num;
			}
		}
		num2 += (int)WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.NpcChuShouGetMoreMoney, num2);
		int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.BuYeJingPoint);
		num2 += Mathf.CeilToInt((float)num2 * WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.UpShangDianShouJia, attriResult));
		m_ShangDaoPrice = Mathf.RoundToInt((float)(num2 * WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.ShangDao)) / 1000f * 0.2f);
		num2 += m_ShangDaoPrice;
		num2 = Mathf.Max(0, num2);
		if (m_ShangDaoPrice > 0)
		{
			changeText.SetLocalText(LocalString.shangdao, m_ShangDaoPrice);
		}
		else
		{
			changeText.SetLocalText("");
		}
		if (curPlayerModel != null)
		{
			num_input.SetTextWithoutNotify(curPlayerModel.selectedNum.ToString());
		}
		else
		{
			num_input.SetTextWithoutNotify("0");
		}
		zongJiaText.SetLocalText(num2.ToString());
		m_SellZongJia = num2;
		RefreshMoney();
	}

	private void OnNumInputValueChanged(string value)
	{
		if (isSell)
		{
			if (!int.TryParse(value, out m_SellCount))
			{
				return;
			}
			if (m_SellCount <= 0)
			{
				m_SellCount = 0;
			}
			if (curPlayerModel != null)
			{
				if (m_SellCount >= curPlayerModel.m_TempItem.Amount_NOS)
				{
					m_SellCount = curPlayerModel.m_TempItem.Amount_NOS;
				}
				curPlayerModel.selectedNum = m_SellCount;
				itemAdapter.RefreshAllVH();
			}
			CalSellPrice();
			num_input.SetTextWithoutNotify(m_SellCount.ToString());
			return;
		}
		if (int.TryParse(value, out m_BuyCount))
		{
			if (m_BuyCount <= 0)
			{
				m_BuyCount = 0;
			}
			if (curShopModel != null && m_BuyCount >= curShopModel.m_TempItem.Amount_NOS)
			{
				m_BuyCount = curShopModel.m_TempItem.Amount_NOS;
			}
			if (curShopModel != null)
			{
				curShopModel.selectedNum = m_BuyCount;
				itemAdapter.RefreshAllVH();
			}
		}
		CalBuyPrice();
		num_input.SetTextWithoutNotify(m_BuyCount.ToString());
	}

	private void OnClickSelectAll()
	{
		m_batch = !m_batch;
		if (isSell)
		{
			curPlayerModel = null;
			num_input.SetTextWithoutNotify("0");
			itemAdapter.SetAllSelect(m_batch);
			CalSellPrice();
		}
		else
		{
			curShopModel = null;
			num_input.SetTextWithoutNotify("1");
			itemAdapter.SetAllSelect(m_batch);
			CalBuyPrice();
		}
		RefreshBtnState();
	}

	private void OnClickSelectAllBook()
	{
		curPlayerModel = null;
		num_input.SetTextWithoutNotify("0");
		itemAdapter.SetAllBookSelect();
		CalSellPrice();
	}

	private void OnClickBatch()
	{
		m_clickbatch = !m_clickbatch;
		if (!m_clickbatch)
		{
			m_batch = false;
		}
		if (isSell)
		{
			curPlayerModel = null;
			num_input.SetTextWithoutNotify("0");
			itemAdapter.SetPiLiang(m_clickbatch);
			CalSellPrice();
		}
		else
		{
			curShopModel = null;
			num_input.SetTextWithoutNotify("1");
			itemAdapter.SetPiLiang(m_clickbatch);
			CalBuyPrice();
		}
		RefreshBtnState();
	}

	private void RefreshBtnState()
	{
		batchText.SetLocalText(m_clickbatch ? LocalString.exitbatchOp : LocalString.batchOp);
		btn_selectall.SetActivate(m_clickbatch);
		btn_selectallbook.SetActivate(m_clickbatch && isSell);
		selectallText.SetLocalText(m_batch ? LocalString.cancelselectall : LocalString.onekeyselectall);
	}

	public void RefreshPlayerBag()
	{
		List<ShopStoreViewItemModel> piliangModels = new List<ShopStoreViewItemModel>();
		if (m_batch)
		{
			piliangModels = itemAdapter.Data.Where((ShopStoreViewItemModel model) => model.m_PiLiang && model.Selected && model.m_TempItem.Amount_NOS > 0).ToList();
		}
		List<Item> allItemsAsItem = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetAllItemsAsItem(IncEqu: false);
		allItemsAsItem = allItemsAsItem.Where((Item e) => e.equipedNpcId == -1 || !TeamManager.Instance.IsInPlayerTeam(e.equipedNpcId)).ToList();
		if (m_JiaoYiItemId > 0)
		{
			allItemsAsItem = allItemsAsItem.Where(delegate(Item e)
			{
				int m_IsCostAll = 0;
				int m_CostAllCount = 0;
				Dictionary<int, int> costItemDic = ItemPrototype.GetCostItemDic(e.Proto_NOS().itemId, ref m_IsCostAll, ref m_CostAllCount);
				if (m_IsCostAll == 1)
				{
					return true;
				}
				return costItemDic.ContainsKey(m_JiaoYiItemId) ? true : false;
			}).ToList();
		}
		List<Item> itemsNew = GetItemsNew(allItemsAsItem);
		List<ShopStoreViewItemModel> source = (from e in itemsNew
			where e.Proto_NOS().cost != 0
			select new ShopStoreViewItemModel
			{
				m_Item = e,
				shopId = m_ShopId,
				isPlayer = true,
				m_PiLiang = m_batch
			}).ToList();
		HashSet<long> showItemIds = itemsNew.Select((Item e) => e.m_pProtoId).ToHashSet();
		source = source.Where((ShopStoreViewItemModel e) => showItemIds.Contains(e.m_Item.m_pProtoId)).ToList();
		source = source.Where((ShopStoreViewItemModel e) => !piliangModels.Exists((ShopStoreViewItemModel p) => p.m_TempItem.Proto_NOS().itemId == e.m_Item.Proto_NOS().itemId)).ToList();
		bool flag = false;
		foreach (ShopStoreViewItemModel item in source)
		{
			if (item.Selected)
			{
				flag = true;
				break;
			}
		}
		if (piliangModels.Count > 0)
		{
			piliangModels.AddRange(source);
			source = piliangModels;
		}
		Sort(source);
		ShopStoreViewItemModel shopStoreViewItemModel = null;
		if (!flag && source.Count > 0 && piliangModels.Count <= 0 && !m_batch)
		{
			shopStoreViewItemModel = source.FirstOrDefault();
			shopStoreViewItemModel.Selected = true;
			curPlayerModel = shopStoreViewItemModel;
		}
		SetItems(source);
		if (shopStoreViewItemModel != null)
		{
			CheckPiLiang(shopStoreViewItemModel);
			RefreshDetails(shopStoreViewItemModel.m_TempItem);
		}
	}

	public void RefreshNpcBag(long shopNpcId)
	{
		List<Item> allItemsAsItem = (WorldManager.Instance.GetEntity(shopNpcId) as NpcEntity).m_itemStorage.GetAllItemsAsItem(IncEqu: false);
		List<ShopStoreViewItemModel> source = allItemsAsItem.Select((Item e) => new ShopStoreViewItemModel
		{
			m_Item = e,
			shopId = m_ShopId,
			isPlayer = false
		}).ToList();
		List<Item> itemsNew = GetItemsNew(allItemsAsItem);
		HashSet<long> showItemIds = itemsNew.Select((Item e) => e.m_pProtoId).ToHashSet();
		source = source.Where((ShopStoreViewItemModel e) => showItemIds.Contains(e.m_Item.m_pProtoId)).ToList();
		Sort(source);
		SetItems(source);
	}

	public void RefreshShopBag(long shopNpcId, long shopId)
	{
		List<ShopStoreViewItemModel> piliangModels = new List<ShopStoreViewItemModel>();
		if (m_batch)
		{
			piliangModels = itemAdapter.Data.Where((ShopStoreViewItemModel model) => model.m_PiLiang && model.Selected && model.m_ShopStoreItemData.amount > 0).ToList();
		}
		List<ShopStoreViewItemModel> source = (from e in Singleton<ShopStoreSystem>.Instance.OnEnterShopMode(shopNpcId, shopId)
			where e.Amount > 0 || (ShopProto.GetInfoByShopAndItem(m_ShopId, e.ItemID) != null && ShopProto.GetInfoByShopAndItem(m_ShopId, e.ItemID).isQuota == 1)
			select new ShopStoreViewItemModel
			{
				m_ShopStoreItemData = e,
				shopId = m_ShopId,
				m_PiLiang = m_batch
			}).ToList();
		List<Item> allItems = source.Select((ShopStoreViewItemModel e) => e.m_TempItem).ToList();
		List<Item> itemsNew = GetItemsNew(allItems);
		HashSet<long> showItemIds = itemsNew.Select((Item e) => e.m_pProtoId).ToHashSet();
		source = source.Where((ShopStoreViewItemModel e) => showItemIds.Contains(e.m_ShopStoreItemData.itemid)).ToList();
		source = source.Where((ShopStoreViewItemModel e) => piliangModels.Find((ShopStoreViewItemModel p) => p.m_TempItem.Proto_NOS().itemId == e.m_ShopStoreItemData.itemid) == null).ToList();
		bool flag = false;
		foreach (ShopStoreViewItemModel item in source)
		{
			if (item.Selected)
			{
				flag = true;
				break;
			}
		}
		if (piliangModels.Count > 0)
		{
			piliangModels.AddRange(source);
			source = piliangModels;
		}
		Sort(source);
		ShopStoreViewItemModel shopStoreViewItemModel = null;
		if (!flag && source.Count > 0 && piliangModels.Count <= 0 && !m_batch)
		{
			shopStoreViewItemModel = source.FirstOrDefault((ShopStoreViewItemModel p) => p.m_TempItem.Amount_NOS > 0);
			if (shopStoreViewItemModel != null)
			{
				shopStoreViewItemModel.Selected = true;
			}
			curShopModel = shopStoreViewItemModel;
		}
		SetItems(source);
		if (shopStoreViewItemModel != null)
		{
			CheckPiLiang(shopStoreViewItemModel);
			RefreshDetails(shopStoreViewItemModel.m_TempItem);
		}
		else
		{
			RefreshDetails(null);
		}
	}

	private void ForceUpdateLayout()
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate(qianShanBiText.transform.parent as RectTransform);
		LayoutRebuilder.ForceRebuildLayoutImmediate(npcQianShanBiText.transform.parent as RectTransform);
		LayoutRebuilder.ForceRebuildLayoutImmediate(zongJiaText.transform.parent as RectTransform);
	}

	private List<Item> GetItemsNew(List<Item> allItems)
	{
		List<Item> list = new List<Item>();
		for (int i = 0; i < allItems.Count; i++)
		{
			if (CheckName(allItems[i]) && CheckFilter(allItems[i], smallTogIndex))
			{
				list.Add(allItems[i]);
			}
		}
		list = GetItemsForLevel(list);
		return GetItemsForSort(list);
	}

	private List<Item> GetItemsForLevel(List<Item> items)
	{
		int num = 0;
		num = level.value;
		bool flag = num == 0;
		List<Item> list = new List<Item>();
		foreach (Item item in items)
		{
			if (flag)
			{
				list.Add(item);
			}
			else if (item.m_Level == num - 1)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private List<Item> GetItemsForSort(List<Item> items)
	{
		int num = 0;
		num = sort.value;
		bool isAscending = num == 1;
		items.Sort(delegate(Item item1, Item item2)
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
			int num2 = item1.m_Level.CompareTo(item2.m_Level);
			if (num2 != 0)
			{
				if (!isAscending)
				{
					return -num2;
				}
				return num2;
			}
			int num3 = item1.m_Quality.CompareTo(item2.m_Quality);
			if (num3 != 0)
			{
				if (!isAscending)
				{
					return -num3;
				}
				return num3;
			}
			int num4 = item1.GetSellPrice().CompareTo(item2.GetSellPrice());
			return (!isAscending) ? (-num4) : num4;
		});
		return items;
	}

	private bool CheckName(Item item)
	{
		string text = findInput.text;
		if (string.IsNullOrEmpty(text))
		{
			return true;
		}
		if (isFullMatch)
		{
			if (item.Name_NOSNew.Equals(text))
			{
				return true;
			}
		}
		else if (item.Name_NOSNew.Contains(text))
		{
			return true;
		}
		return false;
	}

	private void OnFindInputValueChanged(string value)
	{
		if (!AppGame.Instance.m_MobileTest)
		{
			Init();
			RefreshAll();
		}
	}

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Shop);
	}

	protected override void Start()
	{
		base.Start();
		toggles[0].isOn = true;
	}

	private void OnClickLeftToggle(int subType, bool isOn)
	{
		if (!isOn)
		{
			return;
		}
		foreach (Toggle leftToggle in leftToggles)
		{
			SetColor(leftToggle, isOn: false);
		}
		SetColor(leftToggles[subType], isOn: true);
		smallTogIndex = subType;
		InitDropdown();
		RefreshAll();
	}

	public void RefreshAll()
	{
		Init();
		if (isSell)
		{
			RefreshPlayerBag();
		}
		else if (entity != null && m_ShopId > 0)
		{
			RefreshShopBag(entity.guid, m_ShopId);
		}
		else if (entity != null)
		{
			RefreshNpcBag(entity.guid);
		}
	}

	private void Sort(List<ShopStoreViewItemModel> datas)
	{
		bool isAscending = sort.value == 1;
		datas.Sort(delegate(ShopStoreViewItemModel a, ShopStoreViewItemModel b)
		{
			if (a == b)
			{
				return 0;
			}
			if (a == null)
			{
				if (!isAscending)
				{
					return 1;
				}
				return -1;
			}
			if (b == null)
			{
				if (!isAscending)
				{
					return -1;
				}
				return 1;
			}
			int num = a.m_TempItem.m_Level.CompareTo(b.m_TempItem.m_Level);
			if (num != 0)
			{
				if (!isAscending)
				{
					return -num;
				}
				return num;
			}
			int num2 = a.m_TempItem.m_Quality.CompareTo(b.m_TempItem.m_Quality);
			if (num2 != 0)
			{
				if (!isAscending)
				{
					return -num2;
				}
				return num2;
			}
			int num3 = a.m_TempItem.GetSellPrice().CompareTo(b.m_TempItem.GetSellPrice());
			return (!isAscending) ? (-num3) : num3;
		});
	}

	private void SetItems(List<ShopStoreViewItemModel> datas)
	{
		itemAdapter.SetItems(datas);
		if (datas.Count > 0)
		{
			itemAdapter.SetActivate(active: true);
		}
		else
		{
			selectedItem = null;
			itemAdapter.SetActivate(active: false);
		}
		SelectablePanel componentInParent = itemAdapter.GetComponentInParent<SelectablePanel>();
		if (componentInParent != null)
		{
			componentInParent.CurrentSelection(null);
			componentInParent.FirstSelectable = itemAdapter;
			componentInParent.OnFocus();
		}
	}

	private bool CheckFilter(Item item, int type)
	{
		if (type == 0)
		{
			return true;
		}
		item.InitFilterType();
		if (item.filterType == type)
		{
			return true;
		}
		return false;
	}

	public void RefreshDetails(Item item)
	{
		selectedItem = item;
		if (AppGame.Instance.m_MobileTest)
		{
			itemDetailView.MobileScrollLimit = 420f;
		}
		itemDetailView.ShowItem(item);
		itemDetailView.HidePriceAndButtons();
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Shop);
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_SHOP_STORE_VIEW_NEW;
	}

	public void OnClickClose()
	{
		if (!SafeClose())
		{
			Close();
		}
		(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ShowItemDetail(null, new Vector2(-210f, 40f));
		(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView).OnClickClose(isFinishNotClose: true);
	}

	public override void Close()
	{
		base.Close();
		AudioController.PlayBtn("system_tongyongguan");
	}
}
