using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine.UI;

public class PaiMaiHangDealListItem : UIItemSlot
{
	public TextMeshProUGUI titleText;

	public Button huishouBtn;

	public TextMeshProUGUI costText;

	public TextMeshProUGUI moneyText;

	private PaiMaiHangView m_PaiMaiHangView;

	private Item m_item;

	protected override void Awake()
	{
		base.Awake();
		huishouBtn.onClick.AddListener(OnClickHuiShou);
	}

	protected override void OnReset()
	{
		base.OnReset();
		m_PaiMaiHangView = PaiMaiHangView.Instance;
		m_item = GetItemData<Item>();
		Refresh();
	}

	private void Refresh()
	{
		if (m_item.m_GuaPaiShiJian > 0.0)
		{
			if (m_item.m_GuaPaiChengJiaoShiJian > 0.0)
			{
				if (!m_item.m_GuaPaiChengJiao)
				{
					moneyText.transform.parent.SetActivate(active: false);
					huishouBtn.SetActivate(active: true);
					titleText.SetLocalText(LocalString.guapaifail, m_item.Name_NOSNew);
				}
				else
				{
					moneyText.transform.parent.SetActivate(active: true);
					huishouBtn.SetActivate(active: false);
					titleText.SetLocalText(LocalString.sell, m_item.Name_NOSNew);
					costText.SetLocalText(LocalString.income);
					moneyText.SetLocalText($"{m_item.m_GuaPaiJiaGe}");
				}
			}
		}
		else
		{
			if (m_item.m_ChengJiaoSuccess)
			{
				titleText.SetLocalText(LocalString.buy2, m_item.Name_NOSNew);
			}
			else
			{
				titleText.SetLocalText(LocalString.jingpaifail, m_item.Name_NOSNew);
			}
			moneyText.transform.parent.SetActivate(active: true);
			huishouBtn.SetActivate(active: false);
			costText.SetLocalText(LocalString.spend);
			moneyText.SetLocalText($"{m_item.GetPrice()}");
		}
	}

	private void OnClickHuiShou()
	{
		if (m_item != null)
		{
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(m_item.m_pProtoId, 1).CreateData(m_item);
			Singleton<BuYeJingManager>.Instance.m_ListingItems.Remove(m_item);
			m_PaiMaiHangView.RefreshPanelList();
			m_PaiMaiHangView.RefreshRecord();
		}
	}
}
