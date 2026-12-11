using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.AuctionHouse;

public class ListingRecordPanel : MonoBehaviour
{
	[SerializeField]
	private Button btn_Close;

	[SerializeField]
	private UIItemGrid itemGrid;

	private AuctionHouseView BaseView;

	private void Awake()
	{
		btn_Close.onClick.AddListener(OnBtnCloseClick);
	}

	public void OpenPanel()
	{
		base.gameObject.SetActive(value: true);
		if (BaseView == null)
		{
			BaseView = GetComponentInParent<AuctionHouseView>();
		}
		List<UIItemData> list = new List<UIItemData>();
		foreach (ListingItemDealData dealInfo in BaseView.DealInfos)
		{
			list.Add(dealInfo);
		}
		itemGrid.DataProvider = list;
	}

	public void ClosePanel()
	{
		base.gameObject.SetActive(value: false);
	}

	private void OnBtnCloseClick()
	{
		ClosePanel();
	}
}
