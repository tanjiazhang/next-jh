using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.AuctionHouse;

public class PricePanel : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI txt_Title;

	[SerializeField]
	private Button btn_Close;

	[SerializeField]
	private Image img_Icon;

	[SerializeField]
	private Image img_Quality;

	[SerializeField]
	private TextMeshProUGUI txt_InputTitle;

	[SerializeField]
	private TMP_InputField input_Price;

	[SerializeField]
	private TextMeshProUGUI txt_InfoTitle;

	[SerializeField]
	private TextMeshProUGUI txt_PriceInfo;

	[SerializeField]
	private TextMeshProUGUI txt_ProbabilityTitle;

	[SerializeField]
	private TextMeshProUGUI txt_Probability;

	[SerializeField]
	private Button btn_OK;

	private bool m_IsBid;

	private Item m_Item;

	private AuctionHouseView BaseView;

	private Action<int> m_ConfirmCallback;

	private void Awake()
	{
		btn_Close.onClick.AddListener(OnBtnCloseClick);
		btn_OK.onClick.AddListener(OnBtnOKClick);
		input_Price.onValueChanged.AddListener(OnInputPriceValueChange);
	}

	public void OpenPanel(bool isBid, Item item, Action<int> confirmCallback)
	{
		base.gameObject.SetActive(value: true);
		m_ConfirmCallback = confirmCallback;
		if (BaseView == null)
		{
			BaseView = GetComponentInParent<AuctionHouseView>();
		}
		m_IsBid = isBid;
		m_Item = item;
		txt_Title.SetLocalText(isBid ? LocalString.price4 : LocalString.setprice);
		img_Icon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, item.GetItemPro().icon);
		img_Quality.sprite = Tools.GetIconByQua(item.m_Quality);
		int price = item.GetPrice();
		txt_InputTitle.SetLocalText(isBid ? LocalString.price5 : LocalString.price2);
		input_Price.text = price.ToString();
		txt_InfoTitle.SetLocalText(isBid ? LocalString.price2 : LocalString.price3);
		txt_PriceInfo.SetLocalText(price.ToString());
		txt_ProbabilityTitle.SetLocalText(isBid ? LocalString.sellratio2 : LocalString.sellratio);
		OnInputPriceValueChange(input_Price.text);
	}

	public void ClosePanel()
	{
		m_Item = null;
		m_ConfirmCallback = null;
		base.gameObject.SetActive(value: false);
	}

	private void OnBtnCloseClick()
	{
		ClosePanel();
	}

	private void OnBtnOKClick()
	{
		int num = int.Parse(input_Price.text);
		if (m_IsBid && !BaseView.CheckPlayerMoney(num))
		{
			Tools.ShowItemUsedPop(LocalString.nomoney);
			return;
		}
		m_ConfirmCallback?.Invoke(num);
		ClosePanel();
	}

	private void OnInputPriceValueChange(string value)
	{
		int num = int.Parse(value);
		int price = m_Item.GetPrice();
		if (num > price * 10)
		{
			input_Price.text = (price * 10).ToString();
			return;
		}
		float num2 = BaseView.GetSuccessRate(m_Item, price, num, m_IsBid) * 100f;
		txt_Probability.SetLocalText(num2.ToString("#0.00") + "%");
	}
}
