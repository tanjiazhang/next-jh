using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PaiBieXuanShangRewardView : Form
{
	private int _menPaiId;

	public TextMeshProUGUI mPaiBieOneName;

	public TextMeshProUGUI mPaiBieOneHaoGanDu;

	public TextMeshProUGUI mPaiBieTwoName;

	public TextMeshProUGUI mPaiBieTwoHaoGanDu;

	public TextMeshProUGUI mRefreshTime;

	public MenPaiShopRewardItem[] mMenPaiShopRewardItems;

	private int _currentBuyCount;

	private int _buyItemMinCount;

	private int _buyItemMaxCount;

	private MenPaiShopRewardItem _currentBuyRewardItem;

	public ShopBuyItemView mShopBuyItemView;

	public PaiBieXuanShangView mPaiBieXuanShangView;

	private bool _bUpdateRefreshTime;

	public RectTransform mLockPanel;

	public RectTransform mUnlockTextPanel;

	public RectTransform mUnlockImagePanel;

	public TextMeshProUGUI[] mLockTexts;

	public TextMeshProUGUI[] mUnlockTexts;

	public Image[] mUnlockImages;

	public TextMeshProUGUI mZhangMenTitle;

	private Color _lockTextColor = new Color(0.56f, 0.56f, 0.56f);

	private Color _unlockTextColor = new Color(0.92f, 0.725f, 0.396f);

	private Coroutine _refreshTimeCoroutine;

	protected override void Awake()
	{
		MenPaiShopRewardItem[] array = mMenPaiShopRewardItems;
		foreach (MenPaiShopRewardItem menPaiShopRewardItem in array)
		{
			if (menPaiShopRewardItem != null)
			{
				menPaiShopRewardItem.MOnClickBuy = delegate(MenPaiShopRewardItem rewardItem)
				{
					OnClickBuyItem(rewardItem);
				};
			}
		}
	}

	private new void OnEnable()
	{
		_bUpdateRefreshTime = true;
		StartRefreshTime();
		base.OnOpen();
	}

	private new void OnDisable()
	{
		_bUpdateRefreshTime = false;
		if (_refreshTimeCoroutine != null)
		{
			StopCoroutine(_refreshTimeCoroutine);
		}
		base.OnClose();
	}

	protected override bool OnMPEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.REFRESH_XUANSHANGBANG)
		{
			SetPaiBieHaoGan(_menPaiId);
		}
		return true;
	}

	public void SetData(int menPaiId)
	{
		_menPaiId = menPaiId;
		SetPaiBieHaoGan(_menPaiId);
		StartRefreshTime();
		InitRewardItems(_menPaiId);
		SetLockState(_menPaiId);
	}

	private void SetPaiBieHaoGan(int menPaiId)
	{
		if (MenPaiPaiBie.m_MenPaiPaiBieDic.TryGetValue(menPaiId, out var value))
		{
			MenPaiPaiBie[] array = value.ToArray();
			if (array.Length == 2)
			{
				mPaiBieOneName.SetLocalText(Stringlang.GetStr(array[0].name));
				int paiBieHaoGan = Singleton<MenPaiManager>.Instance.GetPaiBieHaoGan(menPaiId, array[0].id);
				paiBieHaoGan = Mathf.Clamp(paiBieHaoGan, 0, 100);
				mPaiBieOneHaoGanDu.SetLocalText(paiBieHaoGan + "%");
				mPaiBieTwoName.SetLocalText(Stringlang.GetStr(array[1].name));
				mPaiBieTwoHaoGanDu.SetLocalText(100 - paiBieHaoGan + "%");
			}
		}
	}

	public void StartRefreshTime()
	{
		if (_refreshTimeCoroutine != null)
		{
			StopCoroutine(_refreshTimeCoroutine);
		}
		_refreshTimeCoroutine = StartCoroutine(SetRefreshTime());
	}

	private IEnumerator SetRefreshTime()
	{
		if (mRefreshTime == null)
		{
			StopCoroutine(SetRefreshTime());
			yield break;
		}
		MenPaiEntity menPaiEntity = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(_menPaiId);
		if (menPaiEntity != null)
		{
			mRefreshTime.SetLocalText(Tools.GetRemainTimeDate(menPaiEntity.GetPaiBieXuanShangRewardsRefreshRemainTime()));
			yield return null;
			while (_bUpdateRefreshTime)
			{
				mRefreshTime.SetLocalText(Tools.GetRemainTimeDate(menPaiEntity.GetPaiBieXuanShangRewardsRefreshRemainTime()));
				yield return new WaitForSeconds(60f);
			}
		}
	}

	private void InitRewardItems(int menPaiId)
	{
		if (mMenPaiShopRewardItems.Length == 0)
		{
			return;
		}
		MenPaiEntity menPaiEntity = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(_menPaiId);
		if (menPaiEntity == null)
		{
			return;
		}
		Dictionary<long, Item> paiBieXuanShangRewards = menPaiEntity.GetPaiBieXuanShangRewards();
		if (paiBieXuanShangRewards.Count != 7 || !MenPaiShopTable.MMenPaiShopDic.TryGetValue(menPaiId, out var _))
		{
			return;
		}
		int num = -1;
		foreach (KeyValuePair<long, Item> item in paiBieXuanShangRewards)
		{
			num++;
			if (num < mMenPaiShopRewardItems.Length && !(mMenPaiShopRewardItems[num] == null))
			{
				ShopProto infoById = ShopProto.GetInfoById(item.Key);
				if (infoById != null)
				{
					int duiHuanZuId = num + 1;
					mMenPaiShopRewardItems[num].SetData(_menPaiId, duiHuanZuId, infoById, item.Value);
				}
			}
		}
	}

	public void OnClickBuyItem(MenPaiShopRewardItem menPaiShopRewardItem)
	{
		_currentBuyRewardItem = menPaiShopRewardItem;
		if (!(mShopBuyItemView != null))
		{
			return;
		}
		mShopBuyItemView.gameObject.SetActive(value: true);
		ShopProto shopProto = _currentBuyRewardItem.GetShopProto();
		if (shopProto == null)
		{
			return;
		}
		MenPaiEntity menPaiEntity = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(_menPaiId);
		if (menPaiEntity == null)
		{
			return;
		}
		menPaiEntity.GetPaiBieXuanShangRewards().TryGetValue(shopProto.id, out var value);
		mShopBuyItemView.SetData(_currentBuyRewardItem.GetShopProto(), value.GetOverlap());
		mShopBuyItemView.MOnConfirm = delegate(int buyCount)
		{
			menPaiEntity.ChangePaiBieXuanShangReward(shopProto.id, -buyCount);
			Item item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(shopProto.itemid, buyCount);
			if (item != null)
			{
				item.CreateData();
				item.SetOverlap(buyCount);
			}
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(shopProto.costItem, shopProto.costItemCount * buyCount);
			if (mPaiBieXuanShangView != null)
			{
				mPaiBieXuanShangView.RefreshCurrency();
			}
			_currentBuyRewardItem.RefreshItemCount();
		};
	}

	private void SetLockState(int menPaiId)
	{
		ResetLockState();
		if (!CheckLockObject())
		{
			return;
		}
		MenPaiEntity menPaiEntity = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(menPaiId);
		if (menPaiEntity == null || !MenPaiPaiBie.m_MenPaiPaiBieDic.TryGetValue(menPaiId, out var value))
		{
			return;
		}
		MenPaiPaiBie[] array = value.ToArray();
		if (array.Length != 2)
		{
			return;
		}
		MenPaiMenType npcMenPaiMenType = menPaiEntity.GetNpcMenPaiMenType(WorldManager.Instance.m_PlayerEntity.guid);
		int paiBieHaoGan = Singleton<MenPaiManager>.Instance.GetPaiBieHaoGan(menPaiId, array[0].id);
		paiBieHaoGan = Mathf.Clamp(paiBieHaoGan, 0, 100);
		if (paiBieHaoGan == 50)
		{
			if (mZhangMenTitle != null && npcMenPaiMenType >= MenPaiMenType.掌门)
			{
				mZhangMenTitle.color = _unlockTextColor;
			}
			return;
		}
		SetLockPosition(paiBieHaoGan > 50);
		bool num = (paiBieHaoGan >= 60 && paiBieHaoGan < 75) || (paiBieHaoGan <= 40 && paiBieHaoGan > 25);
		bool flag = (paiBieHaoGan >= 75 && paiBieHaoGan < 90) || (paiBieHaoGan <= 25 && paiBieHaoGan > 10);
		bool flag2 = paiBieHaoGan >= 90 || paiBieHaoGan <= 10;
		int num2 = 0;
		if (num && npcMenPaiMenType >= MenPaiMenType.内门)
		{
			num2 = 1;
		}
		else if (flag && npcMenPaiMenType >= MenPaiMenType.关门)
		{
			num2 = 2;
		}
		else if (flag2 && npcMenPaiMenType >= MenPaiMenType.亲传)
		{
			num2 = 3;
		}
		for (int num3 = 2; num3 >= num2; num3--)
		{
			mLockTexts[num3].gameObject.SetActive(value: true);
		}
		for (int i = 0; i < num2; i++)
		{
			mUnlockImages[i].gameObject.SetActive(value: true);
			mUnlockTexts[i].gameObject.SetActive(value: true);
		}
	}

	private void SetLockPosition(bool paiBieOne)
	{
		if (!CheckLockObject())
		{
			return;
		}
		float y = -10f;
		float y2 = 10f;
		if (paiBieOne)
		{
			Image[] array = mUnlockImages;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].rectTransform.eulerAngles = new Vector3(0f, 0f, 0f);
			}
		}
		else
		{
			y = -100f;
			y2 = -82f;
			Image[] array = mUnlockImages;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].rectTransform.eulerAngles = new Vector3(0f, 0f, 180f);
			}
		}
		Vector2 anchoredPosition = mLockPanel.anchoredPosition;
		anchoredPosition.y = y;
		mLockPanel.anchoredPosition = anchoredPosition;
		anchoredPosition = mUnlockTextPanel.anchoredPosition;
		anchoredPosition.y = y;
		mUnlockTextPanel.anchoredPosition = anchoredPosition;
		anchoredPosition = mUnlockImagePanel.anchoredPosition;
		anchoredPosition.y = y2;
		mUnlockImagePanel.anchoredPosition = anchoredPosition;
	}

	private void ResetLockState()
	{
		TextMeshProUGUI[] array = mLockTexts;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].gameObject.SetActive(value: false);
		}
		array = mUnlockTexts;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].gameObject.SetActive(value: false);
		}
		Image[] array2 = mUnlockImages;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].gameObject.SetActive(value: false);
		}
		if (mZhangMenTitle != null)
		{
			mZhangMenTitle.color = _lockTextColor;
		}
	}

	private bool CheckLockObject()
	{
		if (mLockPanel == null || mUnlockTextPanel == null || mUnlockImagePanel == null)
		{
			return false;
		}
		TextMeshProUGUI[] array = mLockTexts;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == null)
			{
				return false;
			}
		}
		Image[] array2 = mUnlockImages;
		for (int i = 0; i < array2.Length; i++)
		{
			if (array2[i] == null)
			{
				return false;
			}
		}
		array = mUnlockTexts;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == null)
			{
				return false;
			}
		}
		if (mLockTexts.Length == 3 && mUnlockTexts.Length == 3)
		{
			return mUnlockImages.Length == 3;
		}
		return false;
	}
}
