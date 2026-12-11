using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenPaiBuyPanel_mobile : MonoBehaviour
{
	public MenPaiShopStoreView_mobile menPaiShopStoreView;

	[SerializeField]
	private TMP_InputField m_InputField;

	private ShopProto shopProto;

	[SerializeField]
	private MenPaiItem menpaiItem;

	[SerializeField]
	private TextMeshProUGUI text_BuyMoney;

	[SerializeField]
	private TextMeshProUGUI text_SelfMoney;

	[SerializeField]
	private Button btn_Up;

	[SerializeField]
	private Button btn_Down;

	[SerializeField]
	private Button btn_Buy;

	[SerializeField]
	private Button btn_Cancel;

	private int max;

	private int min = 1;

	private int curCount;

	private MenPaiItem buyItemData;

	private void Awake()
	{
		m_InputField.onValueChanged.AddListener(InputChange);
		btn_Up.onClick.AddListener(UpCount);
		btn_Down.onClick.AddListener(DownCount);
		btn_Cancel.onClick.AddListener(OnHide);
		btn_Buy.onClick.AddListener(OnBuyItem);
	}

	public void OnShow(MenPaiItem _menPaiItem)
	{
		buyItemData = _menPaiItem;
		this.SetActivate(active: true);
		menpaiItem.OnInit(_menPaiItem.data);
		shopProto = menpaiItem.shopProto;
		OnRefreshInfo();
	}

	public void OnHide()
	{
		this.SetActivate(active: false);
	}

	private int GetMoney()
	{
		return PlayerController.Instance.m_Entity.m_itemStorage.GetItemCount(menPaiShopStoreView.menPai.menpaidaibiItemId);
	}

	private void OnRefreshInfo()
	{
		max = buyItemData.data.count;
		curCount = Mathf.Clamp(curCount, min, max);
		m_InputField.text = curCount.ToString();
		if (menPaiShopStoreView.menpaiLevel == 5)
		{
			text_BuyMoney.SetLocalText("0");
		}
		else
		{
			text_BuyMoney.SetLocalText((shopProto.costItemCount * curCount).ToString());
		}
		text_SelfMoney.SetLocalText(GetMoney().ToString());
	}

	public void InputChange(string value)
	{
		int.TryParse(value, out curCount);
		curCount = Mathf.Clamp(curCount, min, max);
		OnRefreshInfo();
	}

	public void UpCount()
	{
		curCount++;
		curCount = Mathf.Clamp(curCount, min, max);
		OnRefreshInfo();
	}

	public void DownCount()
	{
		curCount--;
		curCount = Mathf.Clamp(curCount, min, max);
		OnRefreshInfo();
	}

	private bool CheckBuy()
	{
		return GetMoney() >= shopProto.costItemCount * curCount;
	}

	public void OnBuyItem()
	{
		if (menPaiShopStoreView.menpaiLevel != 5 && !CheckBuy())
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.nolingpai);
			return;
		}
		menPaiShopStoreView.data.OnBuyItem(menpaiItem.data, curCount);
		Item item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(menpaiItem.data.item.m_pProtoId, curCount);
		if (item != null)
		{
			item.CreateData(menpaiItem.data.item);
			item.SetOverlap(curCount);
		}
		if (menPaiShopStoreView.menpaiLevel != 5)
		{
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(menPaiShopStoreView.menPai.menpaidaibiItemId, shopProto.costItemCount * curCount);
		}
		menpaiItem.OnInit(menpaiItem.data);
		buyItemData.OnInit(menpaiItem.data);
		if (!WorldManager.Instance.m_PlayerEntity.m_ShopBuyCountDic.ContainsKey(menPaiShopStoreView.entity.guid))
		{
			WorldManager.Instance.m_PlayerEntity.m_ShopBuyCountDic.Add(menPaiShopStoreView.entity.guid, curCount);
		}
		else
		{
			WorldManager.Instance.m_PlayerEntity.m_ShopBuyCountDic[menPaiShopStoreView.entity.guid] += curCount;
		}
		if (menpaiItem.data.count <= 0)
		{
			OnHide();
		}
		menPaiShopStoreView.RefreshInfo();
		OnRefreshInfo();
	}
}
