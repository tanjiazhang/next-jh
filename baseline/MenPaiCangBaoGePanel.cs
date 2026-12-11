using System.Collections.Generic;
using System.Linq;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class MenPaiCangBaoGePanel : MonoBehaviour
{
	public class AdapterItem
	{
		public long itemId;

		public int moneyType;

		public int costMoney;

		public int sliderCount;

		public bool isShopType;

		public int GetPrice()
		{
			float num = (isShopType ? 1f : 0.25f);
			return (int)((float)(costMoney * sliderCount) * num);
		}
	}

	[SerializeField]
	private Button btn_Close;

	[SerializeField]
	private TextMeshProUGUI text_AttriInfo;

	[SerializeField]
	private TextMeshProUGUI text_KuangShi;

	[SerializeField]
	private TextMeshProUGUI text_CaoYao;

	[SerializeField]
	private MenPaiCangBaoGeListAdapter m_PlayerAdapter;

	[SerializeField]
	private Button btn_Sell;

	[SerializeField]
	private MenPaiCangBaoGeListAdapter m_ShopAdapter;

	[SerializeField]
	private Button btn_Buy;

	private MenPaiView BaseView;

	private MenPaiShopStoreData data;

	private List<MenPaiCangBaoGeListAdapterModle> modlesList;

	public AdapterItem ItemBuy { get; private set; }

	public AdapterItem ItemSell { get; private set; }

	private void Awake()
	{
		btn_Close.onClick.AddListener(OnButtonCloseClick);
		btn_Sell.onClick.AddListener(SellItem);
		btn_Buy.onClick.AddListener(BuyItem);
	}

	public void OpenPanel()
	{
		if (BaseView == null)
		{
			BaseView = GetComponentInParent<MenPaiView>();
		}
		BaseView.SetBuildScrollState(enable: false);
		base.gameObject.SetActivate(active: true);
		ItemSell = null;
		ItemBuy = null;
		RefreshShopItemList(isInit: true);
		RefreshPlayerBag();
	}

	public void ClosePanel()
	{
		base.gameObject.SetActivate(active: false);
		if (BaseView != null)
		{
			BaseView.SetBuildScrollState(enable: true);
		}
	}

	private void OnButtonCloseClick()
	{
		ClosePanel();
		BaseView.OnSubPanelClose();
	}

	public bool ProcessEscKey()
	{
		OnButtonCloseClick();
		return true;
	}

	public void OnSelectItem(MenPaiCangBaoGeListAdapterHolder data)
	{
		if (data.m_Adapter.m_ShopType)
		{
			if (ItemBuy == null)
			{
				ItemBuy = new AdapterItem();
			}
			ItemBuy.itemId = data.m_Model.proto.itemId;
			ItemBuy.costMoney = data.m_Model.data.shopProto.costMoney;
			ItemBuy.moneyType = data.m_Model.data.shopProto.moneyType;
			ItemBuy.sliderCount = data.m_Model.count;
			ItemBuy.isShopType = true;
		}
		else
		{
			if (ItemSell == null)
			{
				ItemSell = new AdapterItem();
			}
			ItemSell.itemId = data.m_Model.proto.itemId;
			ItemSell.costMoney = data.m_Model.data.shopProto.costMoney;
			ItemSell.moneyType = data.m_Model.data.shopProto.moneyType;
			ItemSell.sliderCount = data.m_Model.count;
			ItemSell.isShopType = false;
		}
	}

	public void OnItemCountChange(MenPaiCangBaoGeListAdapterHolder data)
	{
		if (data.m_Adapter.m_ShopType)
		{
			if (ItemBuy != null)
			{
				if (ItemBuy.itemId != data.m_Model.proto.itemId)
				{
					ItemBuy.itemId = data.m_Model.proto.itemId;
					ItemBuy.costMoney = data.m_Model.data.shopProto.costMoney;
					ItemBuy.moneyType = data.m_Model.data.shopProto.moneyType;
				}
				ItemBuy.sliderCount = data.m_Model.count;
			}
		}
		else if (ItemSell != null)
		{
			if (ItemSell.itemId != data.m_Model.proto.itemId)
			{
				ItemSell.itemId = data.m_Model.proto.itemId;
				ItemSell.costMoney = data.m_Model.data.shopProto.costMoney;
				ItemSell.moneyType = data.m_Model.data.shopProto.moneyType;
			}
			ItemSell.sliderCount = data.m_Model.count;
		}
	}

	private void SellItem()
	{
		if (ItemSell != null && ItemSell.sliderCount != 0)
		{
			int price = ItemSell.GetPrice();
			MenPaiView.Instance.ModAttri((MenPaiAttriType)ItemSell.moneyType, price);
			PlayerController.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(ItemSell.itemId, ItemSell.sliderCount);
			if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(ItemSell.itemId) <= 0)
			{
				ItemSell = null;
			}
			RefreshPlayerBag();
		}
	}

	private void BuyItem()
	{
		if (ItemBuy != null && ItemBuy.sliderCount != 0)
		{
			int price = ItemBuy.GetPrice();
			if (MenPaiView.Instance.GetCurAttri((MenPaiAttriType)ItemBuy.moneyType) < price)
			{
				HintUILayer.Instance.PopMsgBox(LocalString.nozijin);
				return;
			}
			MenPaiView.Instance.ModAttri((MenPaiAttriType)ItemBuy.moneyType, -price);
			PlayerController.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(ItemBuy.itemId, ItemBuy.sliderCount);
			ItemBuy.sliderCount = 0;
			RefreshPlayerBag();
			m_ShopAdapter.Refresh();
		}
	}

	private void RefreshShopItemList(bool isInit = false)
	{
		data = Singleton<ShopStoreSystem>.Instance.GetMenPaiStoreData(MenPai.GetInfoById(MenPaiView.MenPaiEntity.m_MenPaiId).shop);
		List<MenPaiShopStoreItemData> list = new List<MenPaiShopStoreItemData>();
		foreach (KeyValuePair<int, List<MenPaiShopStoreItemData>> item in data.shopProtoDir)
		{
			for (int i = 0; i < item.Value.Count; i++)
			{
				list.Add(item.Value[i]);
			}
		}
		modlesList = list.Select((MenPaiShopStoreItemData e) => new MenPaiCangBaoGeListAdapterModle(e)).ToList();
		modlesList.Sort((MenPaiCangBaoGeListAdapterModle a, MenPaiCangBaoGeListAdapterModle b) => (a.level >= b.level) ? 1 : (-1));
		if (modlesList.Count > 0)
		{
			m_ShopAdapter.SetItems(modlesList);
			if (isInit)
			{
				m_ShopAdapter.AutoSelectFirst();
			}
		}
	}

	private void RefreshPlayerBag()
	{
		ItemSell = null;
		List<MenPaiCangBaoGeListAdapterModle> list = new List<MenPaiCangBaoGeListAdapterModle>();
		for (int i = 0; i < modlesList.Count; i++)
		{
			if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(modlesList[i].data.shopProto.itemid) > 0)
			{
				MenPaiCangBaoGeListAdapterModle item = new MenPaiCangBaoGeListAdapterModle(modlesList[i].data);
				list.Add(item);
			}
		}
		m_PlayerAdapter.SetItems(list);
		if (list.Count > 0)
		{
			m_PlayerAdapter.AutoSelectFirst();
		}
		text_AttriInfo.SetLocalText(MenPaiView.Instance.GetCurAttri(MenPaiAttriType.商业).ToString());
		text_KuangShi.SetLocalText(MenPaiView.Instance.GetCurAttri(MenPaiAttriType.矿石).ToString());
		text_CaoYao.SetLocalText(MenPaiView.Instance.GetCurAttri(MenPaiAttriType.药粮).ToString());
	}

	public int CheckDataCount(int _count, MenPaiCangBaoGeListAdapterModle modle)
	{
		int curAttri = MenPaiView.Instance.GetCurAttri((MenPaiAttriType)modle.data.shopProto.moneyType);
		Mathf.Clamp(_count, 0, Mathf.CeilToInt((float)curAttri / ((float)modle.data.shopProto.costMoney * 1f)));
		return _count;
	}

	public int GetMaxCount(MenPaiCangBaoGeListAdapterModle modle)
	{
		return Mathf.Clamp(Mathf.FloorToInt((float)MenPaiView.Instance.GetCurAttri((MenPaiAttriType)modle.data.shopProto.moneyType) / ((float)modle.data.shopProto.costMoney * 1f)), 0, 99);
	}
}
