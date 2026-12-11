using System;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopBuyItemView : Form
{
	private ShopProto _shopProto;

	public TextMeshProUGUI mItemName;

	public Image mItemIcon;

	public Image[] mCurrencyIcon;

	public TextMeshProUGUI mItemPrice;

	public TextMeshProUGUI mItemTotalPrice;

	public TextMeshProUGUI mOwnedCurrency;

	public TMP_InputField mInputBuyCount;

	public Button mConfirmButton;

	public Button mCancelButton;

	public Button mIncreaseButton;

	public Button mDecreaseButton;

	public Action<int> MOnConfirm;

	private int _minCount;

	private int _maxCount;

	private int _currentCount;

	private int _totalPrice;

	protected override void Awake()
	{
		if (mInputBuyCount != null)
		{
			mInputBuyCount.onValueChanged.AddListener(OnInputValueChanged);
		}
		if (mConfirmButton != null)
		{
			mConfirmButton.onClick.AddListener(OnClickConfirm);
		}
		if (mCancelButton != null)
		{
			mCancelButton.onClick.AddListener(OnClickCancel);
		}
		if (mIncreaseButton != null)
		{
			mIncreaseButton.onClick.AddListener(OnClickIncrease);
		}
		if (mDecreaseButton != null)
		{
			mDecreaseButton.onClick.AddListener(OnClickDecrease);
		}
	}

	private new void OnEnable()
	{
		base.OnOpen();
	}

	private new void OnDisable()
	{
		base.OnClose();
	}

	protected override bool OnMPEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.RefreshMenPaiCurrency && mOwnedCurrency != null)
		{
			mOwnedCurrency.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(_shopProto.costItem).ToString());
		}
		return true;
	}

	public void SetData(ShopProto shopProto, int maxCount)
	{
		_shopProto = shopProto;
		_maxCount = ((maxCount > 0) ? maxCount : 0);
		_minCount = ((_maxCount != 0) ? 1 : 0);
		InitItemInfo(_shopProto);
	}

	private void InitItemInfo(ShopProto shopProto)
	{
		if (shopProto != null)
		{
			ItemPrototype.GetItemPrototype(shopProto.itemid);
			if (mItemName != null)
			{
				mItemName.SetLocalText(ItemPrototype.GetNameStr(shopProto.itemid));
			}
			if (mItemIcon != null)
			{
				mItemIcon.sprite = ItemPrototype.GetIcon(shopProto.itemid);
			}
			Image[] array = mCurrencyIcon;
			foreach (Image image in array)
			{
				if (image != null)
				{
					image.sprite = ItemPrototype.GetIcon(shopProto.costItem);
				}
			}
			if (mItemPrice != null)
			{
				mItemPrice.SetLocalText(shopProto.costItemCount.ToString());
			}
			if (mOwnedCurrency != null)
			{
				mOwnedCurrency.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(shopProto.costItem).ToString());
			}
		}
		if (mInputBuyCount != null)
		{
			mInputBuyCount.text = _minCount.ToString();
		}
	}

	private void OnInputValueChanged(string value)
	{
		if (int.TryParse(value, out _currentCount))
		{
			_currentCount = Mathf.Clamp(_currentCount, _minCount, _maxCount);
			RefreshBuyInfo();
		}
	}

	private void RefreshBuyInfo()
	{
		if (_shopProto != null && !(mItemTotalPrice == null))
		{
			_totalPrice = _currentCount * _shopProto.costItemCount;
			mItemTotalPrice.SetLocalText(_totalPrice.ToString());
		}
	}

	private void OnClickConfirm()
	{
		if (_shopProto == null)
		{
			return;
		}
		if (PlayerController.Instance.m_Entity.m_itemStorage.GetItemCount(_shopProto.costItem) < _totalPrice)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.nolingpai);
			return;
		}
		MOnConfirm(_currentCount);
		if (_currentCount == _maxCount)
		{
			base.gameObject.SetActive(value: false);
			return;
		}
		_maxCount -= _currentCount;
		_maxCount = Mathf.Max(0, _maxCount);
		_currentCount = Mathf.Clamp(_currentCount, _minCount, _maxCount);
		mInputBuyCount.text = _currentCount.ToString();
	}

	private void OnClickCancel()
	{
		base.gameObject.SetActive(value: false);
	}

	private void OnClickIncrease()
	{
		_currentCount++;
		_currentCount = Mathf.Clamp(_currentCount, _minCount, _maxCount);
		if (mInputBuyCount != null)
		{
			mInputBuyCount.text = _currentCount.ToString();
		}
	}

	private void OnClickDecrease()
	{
		_currentCount--;
		_currentCount = Mathf.Clamp(_currentCount, _minCount, _maxCount);
		if (mInputBuyCount != null)
		{
			mInputBuyCount.text = _currentCount.ToString();
		}
	}
}
