using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ButtonScrollPage : MonoBehaviour
{
	public delegate void RefreshItemUI(List<UIItemData> datas);

	[SerializeField]
	private TextMeshProUGUI txt_Page;

	[SerializeField]
	private Button btn_Last;

	[SerializeField]
	private Button btn_Next;

	[SerializeField]
	private int _row;

	[SerializeField]
	private int _column;

	private List<UIItemData> _itemData;

	private int _startIndex;

	private int _endIndex;

	private int _tempPage;

	private int _pageCount;

	private int _countPerPage;

	private int _itemCount;

	public event RefreshItemUI refreshItemUI;

	private void Start()
	{
		if (btn_Last != null)
		{
			btn_Last.onClick.AddListener(OnLastBtnClick);
		}
		if (btn_Next != null)
		{
			btn_Next.onClick.AddListener(OnNextBtnClick);
		}
	}

	public void InitData(List<UIItemData> itemData)
	{
		_itemData = itemData;
		_itemCount = _itemData.Count;
		_countPerPage = _row * _column;
		_pageCount = Mathf.CeilToInt((float)_itemCount / (float)_countPerPage);
		_startIndex = 0;
		FreshItemUI();
	}

	private void OnLastBtnClick()
	{
		int num = _startIndex - _countPerPage;
		_startIndex = ((num >= 0) ? num : ((_pageCount - 1) * _countPerPage));
		FreshItemUI();
	}

	private void OnNextBtnClick()
	{
		int num = _startIndex + _countPerPage;
		_startIndex = ((num <= _itemCount - 1) ? num : 0);
		FreshItemUI();
	}

	private void CalculateEndIndex()
	{
		int num = _startIndex + _countPerPage - 1;
		_endIndex = ((num <= _itemCount - 1) ? num : (_itemCount - 1));
	}

	public void FreshItemUI()
	{
		CalculateEndIndex();
		List<UIItemData> list = new List<UIItemData>();
		for (int i = _startIndex; i <= _endIndex; i++)
		{
			list.Add(_itemData[i]);
		}
		this.refreshItemUI?.Invoke(list);
		UpdateText();
	}

	private void UpdateText()
	{
		if (txt_Page != null)
		{
			_tempPage = _startIndex / _countPerPage + 1;
			int num = ((_pageCount <= 0) ? 1 : _pageCount);
			txt_Page.text = $"{_tempPage} / {num}";
		}
	}

	public void ScrollToItemPage(UIItemData target)
	{
		if (target == null)
		{
			return;
		}
		bool flag = true;
		Item item = target as Item;
		while (flag)
		{
			for (int i = _startIndex; i <= _endIndex; i++)
			{
				if (_itemData[i] as Item == item)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				OnNextBtnClick();
			}
		}
	}
}
