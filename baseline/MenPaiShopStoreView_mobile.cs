using System;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenPaiShopStoreView_mobile : Form
{
	public Dictionary<int, List<MenPaiShopStoreItemData>> shopProtoDir = new Dictionary<int, List<MenPaiShopStoreItemData>>();

	[SerializeField]
	private RectTransform firstRoot;

	[SerializeField]
	private RectTransform secondRoot;

	[SerializeField]
	private RectTransform thirdRoot;

	[SerializeField]
	private RectTransform firstContent;

	[SerializeField]
	private RectTransform secondContent;

	[SerializeField]
	private RectTransform thirdContent;

	[SerializeField]
	private MenPaiBuyPanel_mobile menPaiBuyPanel;

	[SerializeField]
	private Button btn_Buy;

	[SerializeField]
	private Button btn_Close;

	[SerializeField]
	private TextMeshProUGUI txt_SelfMoney;

	[SerializeField]
	private TextMeshProUGUI txt_MenPaiTitle;

	[SerializeField]
	private TextMeshProUGUI txt_MoneyTitle;

	[SerializeField]
	private TextMeshProUGUI txt_Level;

	[SerializeField]
	private TextMeshProUGUI txt_Time;

	[SerializeField]
	private TextMeshProUGUI txt_SecondLevel;

	[SerializeField]
	private TextMeshProUGUI txt_ThirdLevel;

	[SerializeField]
	private Toggle toggle1;

	[SerializeField]
	private Toggle toggle2;

	[SerializeField]
	private Toggle toggle3;

	public List<MenPaiItem> firstItemList = new List<MenPaiItem>();

	public List<MenPaiItem> secondItemList = new List<MenPaiItem>();

	public List<MenPaiItem> thirdItemList = new List<MenPaiItem>();

	private int curLevelIndex;

	public MenPaiItem selectItem;

	public MenPai menPai;

	public NpcEntity entity;

	public long shopid;

	public string[] menpaiNameList;

	public MenPaiShopStoreData data;

	public int menpaiLevel;

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.MenPaiShop);
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.MenPaiShop);
	}

	private new void Awake()
	{
		btn_Buy.onClick.AddListener(OnBuyClick);
		btn_Close.onClick.AddListener(OnClickClose);
		toggle1.onValueChanged.AddListener(delegate(bool isOn)
		{
			if (isOn)
			{
				curLevelIndex = 0;
				Refresh();
			}
		});
		toggle2.onValueChanged.AddListener(delegate(bool isOn)
		{
			if (isOn)
			{
				curLevelIndex = 1;
				Refresh();
			}
		});
		toggle3.onValueChanged.AddListener(delegate(bool isOn)
		{
			if (isOn)
			{
				curLevelIndex = 2;
				Refresh();
			}
		});
	}

	public void OnClickClose()
	{
		SafeClose();
	}

	private void SetActivate()
	{
		firstRoot.SetActivate(curLevelIndex == 2);
		secondRoot.SetActivate(curLevelIndex != 2);
		thirdRoot.SetActivate(curLevelIndex != 2);
	}

	public new void Update()
	{
		UpdateShopRefreshTime();
	}

	private void UpdateShopRefreshTime()
	{
		if (shopid > 0 && data != null)
		{
			float refreshRemainTime = data.GetRefreshRemainTime();
			TimeSpan timeSpan = TimeSpan.FromSeconds(refreshRemainTime);
			_ = timeSpan.Minutes;
			_ = timeSpan.Seconds;
			_ = timeSpan.Hours;
			txt_Time.SetLocalText(Tools.GetGameTimeDate(PlayerQuest.mainQuestTimeSecond + (double)refreshRemainTime));
			if (timeSpan.TotalSeconds <= 0.0)
			{
				RefreshShop();
			}
		}
	}

	public void OnSelect(MenPaiItem _selectItem)
	{
		selectItem = _selectItem;
	}

	public void OnBuyClick()
	{
		if (!(selectItem == null))
		{
			if (selectItem.shopProto.level > menpaiLevel)
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.menpailv);
			}
			else if (selectItem.data.count <= 0)
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.sellout);
			}
			else
			{
				menPaiBuyPanel.OnShow(selectItem);
			}
		}
	}

	public void RefreshShop()
	{
		data = Singleton<ShopStoreSystem>.Instance.RefreshStoreData(shopid);
		shopProtoDir = data.shopProtoDir;
		Refresh();
	}

	public void OpenShop(NpcEntity npcEntity, long shopId)
	{
		shopid = shopId;
		entity = npcEntity;
		int[] sectGenreValue = npcEntity.m_NpcPrototype.sectGenreValue;
		menPai = MenPai.GetInfoById(sectGenreValue[0]);
		data = Singleton<ShopStoreSystem>.Instance.GetMenPaiStoreData(shopId);
		shopProtoDir = data.shopProtoDir;
		MenPaiMenType npcMenPaiMenType = Singleton<MenPaiManager>.Instance.GetNpcMenPai(entity).GetNpcMenPaiMenType(PlayerController.Instance.guid);
		curLevelIndex = Mathf.Clamp(curLevelIndex, 0, 2);
		menpaiLevel = GetMenPaiLevel(npcMenPaiMenType);
		toggle1.isOn = true;
	}

	private int GetMenPaiLevel(MenPaiMenType level)
	{
		List<UIItemData> itemByType = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemByType(2, 8);
		int num = (int)level;
		for (int i = 0; i < itemByType.Count; i++)
		{
			Item item = itemByType[i] as Item;
			int.TryParse(item.Proto_NOS().miscvalue1, out var result);
			if (result == menPai.gangtype)
			{
				int.TryParse(item.Proto_NOS().miscvalue2, out var result2);
				num = ((result2 > num) ? result2 : num);
			}
		}
		return num;
	}

	private void Refresh()
	{
		selectItem = null;
		menPaiBuyPanel.OnHide();
		RefreshInfo();
		RefreshFirst();
		RefreshSecond();
		RefreshThird();
		SetActivate();
	}

	public void RefreshInfo()
	{
		txt_MenPaiTitle.SetLocalText(menPai.name);
		txt_MoneyTitle.SetLocalText(string.Format(LocalString.lingpai, menPai.name));
		txt_Level.SetLocalText(menpaiNameList[menpaiLevel]);
		txt_SelfMoney.SetLocalText(PlayerController.Instance.m_Entity.m_itemStorage.GetItemCount(menPai.menpaidaibiItemId).ToString());
	}

	public void RefreshFirst()
	{
		int count = shopProtoDir[4].Count;
		for (int i = firstItemList.Count; i < count; i++)
		{
			MenPaiItem item = UnityEngine.Object.Instantiate(firstItemList[0], firstContent);
			firstItemList.Add(item);
		}
		for (int j = 0; j < firstItemList.Count; j++)
		{
			if (j >= count)
			{
				firstItemList[j].SetActivate(active: false);
				continue;
			}
			firstItemList[j].SetActivate(active: true);
			firstItemList[j].OnInit(shopProtoDir[4][j]);
		}
	}

	public void RefreshSecond()
	{
		MenPaiMenType menPaiMenType = ((curLevelIndex != 0) ? MenPaiMenType.内门 : MenPaiMenType.没加入);
		int count = shopProtoDir[(int)menPaiMenType].Count;
		for (int i = secondItemList.Count; i < count; i++)
		{
			MenPaiItem item = UnityEngine.Object.Instantiate(secondItemList[0], secondContent);
			secondItemList.Add(item);
		}
		for (int j = 0; j < secondItemList.Count; j++)
		{
			if (j >= count)
			{
				secondItemList[j].SetActivate(active: false);
				continue;
			}
			secondItemList[j].SetActivate(active: true);
			secondItemList[j].OnInit(shopProtoDir[(int)menPaiMenType][j]);
		}
		txt_SecondLevel.SetLocalText(menpaiNameList[(int)menPaiMenType]);
	}

	public void RefreshThird()
	{
		MenPaiMenType menPaiMenType = ((curLevelIndex == 0) ? MenPaiMenType.外门 : MenPaiMenType.关门);
		int count = shopProtoDir[(int)menPaiMenType].Count;
		for (int i = thirdItemList.Count; i < count; i++)
		{
			MenPaiItem item = UnityEngine.Object.Instantiate(thirdItemList[0], thirdContent);
			thirdItemList.Add(item);
		}
		for (int j = 0; j < thirdItemList.Count; j++)
		{
			if (j >= count)
			{
				thirdItemList[j].SetActivate(active: false);
				continue;
			}
			thirdItemList[j].SetActivate(active: true);
			thirdItemList[j].OnInit(shopProtoDir[(int)menPaiMenType][j]);
		}
		txt_ThirdLevel.SetLocalText(menpaiNameList[(int)menPaiMenType]);
	}

	public void OnSelectAllHide()
	{
		for (int i = 0; i < firstItemList.Count; i++)
		{
			firstItemList[i].UnSelect();
		}
		for (int j = 0; j < secondItemList.Count; j++)
		{
			secondItemList[j].UnSelect();
		}
		for (int k = 0; k < thirdItemList.Count; k++)
		{
			thirdItemList[k].UnSelect();
		}
	}
}
