using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.AuctionHouse;

public class AuctionTypeSelectPanel : MonoBehaviour
{
	[SerializeField]
	private RectTransform btn_Full;

	[SerializeField]
	private RectTransform btn_Partial;

	[SerializeField]
	private RectTransform btn_Entrust;

	[SerializeField]
	private Color[] color_TitleFont;

	private AuctionHouseView BaseView;

	private void Awake()
	{
		InitButton(btn_Full, BuYeJingManager.AuctionType.FULL);
		InitButton(btn_Partial, BuYeJingManager.AuctionType.PARTIAL);
		InitButton(btn_Entrust, BuYeJingManager.AuctionType.ENTRUST);
	}

	public void OpenPanel()
	{
		if (BaseView == null)
		{
			BaseView = GetComponentInParent<AuctionHouseView>();
		}
		base.gameObject.SetActivate(active: true);
	}

	public void ClosePanel()
	{
		base.gameObject.SetActivate(active: false);
	}

	private PointerInOutClickComponnet InitButton(RectTransform btnRect, BuYeJingManager.AuctionType auctionType)
	{
		SetButtonStyle(btnRect, isHighlight: false);
		PointerInOutClickComponnet orAddComponent = btnRect.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = delegate
		{
			OnButtonIn(btnRect);
		};
		orAddComponent.On_MouseOut = delegate
		{
			OnButtonOut(btnRect);
		};
		orAddComponent.On_MouseClick = delegate
		{
			OnAuctionTypeButtonClick(auctionType);
		};
		return orAddComponent;
	}

	private void OnButtonIn(RectTransform btnRect)
	{
		SetButtonStyle(btnRect, isHighlight: true);
	}

	private void OnButtonOut(RectTransform btnRect)
	{
		SetButtonStyle(btnRect, isHighlight: false);
	}

	private void SetButtonStyle(RectTransform btnRect, bool isHighlight)
	{
		Image component = btnRect.GetComponent<Image>();
		Color color = component.color;
		component.color = new Color(color.r, color.g, color.b, isHighlight ? 1f : 0.6f);
		btnRect.Find("Txt_Title").GetComponent<TextMeshProUGUI>().color = color_TitleFont[isHighlight ? 1 : 0];
	}

	private void OnAuctionTypeButtonClick(BuYeJingManager.AuctionType auctionType)
	{
		BaseView.OnAuctionTypeSelect(auctionType);
	}
}
