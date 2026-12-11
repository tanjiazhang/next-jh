using System;
using System.Linq;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenPaiShopRewardItem : Form
{
	private int _menPaiId;

	private int _duiHuanZuId;

	private ShopProto _shopProto;

	private Item _item;

	public Image mQuality;

	public Image mIcon;

	public Image mType;

	public TextMeshProUGUI mName;

	public TextMeshProUGUI mPrice;

	public TextMeshProUGUI mAmount;

	public Image mCurrencyIcon;

	public Toggle mToggle;

	public Image mLock;

	public static readonly int[] MduiHuanZuUnlockHanGan = new int[7] { 60, 75, 90, 60, 75, 90, 50 };

	public Action<MenPaiShopRewardItem> MOnClickBuy;

	protected override void Awake()
	{
		HideDontNeed();
		if (mToggle != null)
		{
			mToggle.onValueChanged.AddListener(delegate
			{
				OnToggleValueChanged(mToggle);
			});
		}
	}

	private void HideDontNeed()
	{
		Transform transform = base.transform.Find("Item/Views/select");
		if (transform != null)
		{
			transform.gameObject.SetActive(value: false);
		}
		transform = base.transform.Find("Item/Views/gouxuan");
		if (transform != null)
		{
			transform.gameObject.SetActive(value: false);
		}
		transform = base.transform.Find("Item/Views/YiXueXiBg");
		if (transform != null)
		{
			transform.gameObject.SetActive(value: false);
		}
		transform = base.transform.Find("Item/Views/yixuexi");
		if (transform != null)
		{
			transform.gameObject.SetActive(value: false);
		}
		transform = base.transform.Find("Item/Views/level");
		if (transform != null)
		{
			transform.gameObject.SetActive(value: false);
		}
	}

	public void SetData(int menpaiId, int duiHuanZuId, ShopProto shopProto, Item item)
	{
		_menPaiId = menpaiId;
		_duiHuanZuId = duiHuanZuId;
		_shopProto = shopProto;
		_item = item;
		SetItemData(_shopProto, _item);
		SetLockState(_menPaiId, _duiHuanZuId);
	}

	private void SetItemData(ShopProto shopProto, Item item)
	{
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(shopProto.itemid);
		if (itemPrototype == null)
		{
			return;
		}
		if (mQuality != null)
		{
			mQuality.sprite = Tools.GetShopItemIconByQuality(item.m_Quality);
		}
		if (mIcon != null)
		{
			mIcon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemPrototype.icon);
		}
		if (mType != null)
		{
			if (item.IsEquip_NOS)
			{
				mType.sprite = item.WeaponTypeIcon_NOS();
			}
			else
			{
				mType.sprite = item.ItemTypeIcon_NOS();
			}
		}
		if (mName != null)
		{
			mName.SetLocalText(ItemPrototype.GetNameStr(shopProto.itemid, mbUseQuaColor: false));
		}
		if (mPrice != null)
		{
			mPrice.SetLocalText(shopProto.costItemCount.ToString());
		}
		if (mCurrencyIcon != null)
		{
			MenPai infoById = MenPai.GetInfoById(_menPaiId);
			if (infoById != null)
			{
				ItemPrototype itemPrototype2 = ItemPrototype.GetItemPrototype(infoById.menpaidaibiItemId);
				if (itemPrototype2 != null)
				{
					mCurrencyIcon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemPrototype2.icon);
				}
			}
		}
		RefreshItemCount();
	}

	private void SetLockState(int menPaiId, int duiHuanZuId)
	{
		if (mLock == null || !MenPaiPaiBie.m_MenPaiPaiBieDic.TryGetValue(menPaiId, out var value))
		{
			return;
		}
		MenPaiPaiBie[] array = value.ToArray();
		if (array.Length != 2)
		{
			return;
		}
		MenPaiEntity menPaiEntity = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(menPaiId);
		if (menPaiEntity == null)
		{
			mLock.gameObject.SetActive(value: true);
			return;
		}
		MenPaiMenType npcMenPaiMenType = menPaiEntity.GetNpcMenPaiMenType(WorldManager.Instance.m_PlayerEntity.guid);
		bool flag = false;
		switch (duiHuanZuId)
		{
		case 1:
		case 4:
			flag = npcMenPaiMenType >= MenPaiMenType.内门;
			break;
		case 2:
		case 5:
			flag = npcMenPaiMenType >= MenPaiMenType.关门;
			break;
		case 3:
		case 6:
			flag = npcMenPaiMenType >= MenPaiMenType.亲传;
			break;
		case 7:
			flag = npcMenPaiMenType >= MenPaiMenType.掌门;
			break;
		}
		if (!flag)
		{
			mLock.gameObject.SetActive(value: true);
			return;
		}
		int num = Singleton<MenPaiManager>.Instance.GetPaiBieHaoGan(menPaiId, array[1].id);
		if (duiHuanZuId <= 3)
		{
			num = Mathf.Clamp(100 - num, 0, 100);
		}
		if (duiHuanZuId == 7)
		{
			mLock.gameObject.SetActive(num != MduiHuanZuUnlockHanGan[duiHuanZuId - 1]);
		}
		else
		{
			mLock.gameObject.SetActive(num < MduiHuanZuUnlockHanGan[duiHuanZuId - 1]);
		}
	}

	private void OnToggleValueChanged(Toggle toggle)
	{
		if (toggle.isOn && MOnClickBuy != null)
		{
			MOnClickBuy(this);
		}
	}

	public ShopProto GetShopProto()
	{
		return _shopProto;
	}

	public void RefreshItemCount()
	{
		if (mAmount == null)
		{
			return;
		}
		mAmount.SetLocalText("0");
		if (_shopProto != null)
		{
			MenPaiEntity menPaiEntity = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(_menPaiId);
			if (menPaiEntity != null)
			{
				mAmount.SetLocalText(menPaiEntity.GetPaiBieXuanShangRewardCount(_shopProto.id).ToString());
			}
		}
	}
}
