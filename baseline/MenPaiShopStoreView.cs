using System;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenPaiShopStoreView : Form
{
	public Dictionary<int, List<MenPaiShopStoreItemData>> shopProtoDir = new Dictionary<int, List<MenPaiShopStoreItemData>>();

	[SerializeField]
	private RectTransform firstContent;

	[SerializeField]
	private RectTransform secondContent;

	[SerializeField]
	private RectTransform thirdContent;

	[SerializeField]
	private MenPaiBuyPanel menPaiBuyPanel;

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
	private TextMeshProUGUI txt_FirstIndex;

	[SerializeField]
	private TextMeshProUGUI txt_SecondIndex;

	[SerializeField]
	private TextMeshProUGUI txt_ThirdIndex;

	[SerializeField]
	private Button btn_Up_First;

	[SerializeField]
	private Button btn_Down_First;

	[SerializeField]
	private Button btn_Up_Second;

	[SerializeField]
	private Button btn_Down_Second;

	[SerializeField]
	private Button btn_Up_Third;

	[SerializeField]
	private Button btn_Down_Third;

	[SerializeField]
	private Button btn_UpLevel;

	[SerializeField]
	private Button btn_DownLevel;

	[SerializeField]
	private TextMeshProUGUI txt_SecondLevel;

	[SerializeField]
	private TextMeshProUGUI txt_ThirdLevel;

	public List<MenPaiItem> firstItemList = new List<MenPaiItem>();

	public List<MenPaiItem> secondItemList = new List<MenPaiItem>();

	public List<MenPaiItem> thirdItemList = new List<MenPaiItem>();

	private int curFirstIndex;

	private int maxFirstIndex;

	private int curSecondIndex;

	private int maxSecondIndex;

	private int curThirdIndex;

	private int maxThirdIndex;

	private int curLevelIndex;

	public List<int> levelIndexList = new List<int>();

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
		btn_Up_First.onClick.AddListener(UpFirstIndex);
		btn_Down_First.onClick.AddListener(DownFirstIndex);
		btn_Up_Second.onClick.AddListener(UpSecondIndex);
		btn_Down_Second.onClick.AddListener(DownSecondIndex);
		btn_Up_Third.onClick.AddListener(UpThirdIndex);
		btn_Down_Third.onClick.AddListener(DownThirdIndex);
		btn_UpLevel.onClick.AddListener(UpLevelIndex);
		btn_DownLevel.onClick.AddListener(DownLevelIndex);
		menpaiNameList = LocalStringArray.menpaiNameList;
	}

	public void OnClickClose()
	{
		SafeClose();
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
		Refresh();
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
		CheckLevelObj();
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
		int count = firstItemList.Count;
		maxFirstIndex = (int)Math.Ceiling((float)shopProtoDir[4].Count / ((float)count * 1f));
		for (int i = 0; i < count; i++)
		{
			if (shopProtoDir[4].Count - curFirstIndex * count <= i)
			{
				firstItemList[i].SetActivate(active: false);
				continue;
			}
			firstItemList[i].SetActivate(active: true);
			firstItemList[i].OnInit(shopProtoDir[4][i + curFirstIndex * count]);
		}
		txt_FirstIndex.SetLocalText($"{curFirstIndex + 1}/{maxFirstIndex}");
	}

	public void RefreshSecond()
	{
		int count = secondItemList.Count;
		if (count == 0)
		{
			return;
		}
		int num = curLevelIndex + 1;
		if (!shopProtoDir.ContainsKey(num))
		{
			return;
		}
		maxSecondIndex = (int)Math.Ceiling((float)shopProtoDir[num].Count / ((float)count * 1f));
		curSecondIndex = Mathf.Clamp(curSecondIndex, 0, maxSecondIndex - 1);
		for (int i = 0; i < count; i++)
		{
			if (shopProtoDir[num].Count - curSecondIndex * count <= i)
			{
				secondItemList[i].SetActivate(active: false);
				continue;
			}
			secondItemList[i].SetActivate(active: true);
			if (shopProtoDir[num].Count > i + curSecondIndex * count)
			{
				secondItemList[i].OnInit(shopProtoDir[num][i + curSecondIndex * count]);
			}
		}
		txt_SecondIndex.SetLocalText($"{curSecondIndex + 1}/{maxSecondIndex}");
		if (menpaiNameList.Length > num)
		{
			txt_SecondLevel.SetLocalText(menpaiNameList[num]);
		}
	}

	public void RefreshThird()
	{
		int count = thirdItemList.Count;
		int num = curLevelIndex;
		maxThirdIndex = (int)Math.Ceiling((float)shopProtoDir[num].Count / ((float)count * 1f));
		curThirdIndex = Mathf.Clamp(curThirdIndex, 0, maxThirdIndex - 1);
		for (int i = 0; i < count; i++)
		{
			if (shopProtoDir[num].Count - curThirdIndex * count <= i)
			{
				thirdItemList[i].SetActivate(active: false);
				continue;
			}
			thirdItemList[i].SetActivate(active: true);
			thirdItemList[i].OnInit(shopProtoDir[num][i + curThirdIndex * count]);
		}
		txt_ThirdIndex.SetLocalText($"{curThirdIndex + 1}/{maxThirdIndex}");
		txt_ThirdLevel.SetLocalText(menpaiNameList[num]);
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

	private void UpFirstIndex()
	{
		curFirstIndex++;
		curFirstIndex = Mathf.Clamp(curFirstIndex, 0, maxFirstIndex - 1);
		RefreshFirst();
	}

	private void DownFirstIndex()
	{
		curFirstIndex--;
		curFirstIndex = Mathf.Clamp(curFirstIndex, 0, maxFirstIndex - 1);
		RefreshFirst();
	}

	private void UpSecondIndex()
	{
		curSecondIndex++;
		RefreshSecond();
	}

	private void DownSecondIndex()
	{
		curSecondIndex--;
		RefreshSecond();
	}

	private void UpThirdIndex()
	{
		curThirdIndex++;
		RefreshThird();
	}

	private void DownThirdIndex()
	{
		curThirdIndex--;
		RefreshThird();
	}

	private void CheckLevelObj()
	{
		btn_UpLevel.SetActivate(curLevelIndex != 2);
		btn_DownLevel.SetActivate(curLevelIndex != 0);
	}

	private void UpLevelIndex()
	{
		curLevelIndex++;
		curLevelIndex = Mathf.Clamp(curLevelIndex, 0, 2);
		curThirdIndex = curSecondIndex;
		curSecondIndex = 0;
		RefreshSecond();
		RefreshThird();
		CheckLevelObj();
	}

	private void DownLevelIndex()
	{
		curLevelIndex--;
		curLevelIndex = Mathf.Clamp(curLevelIndex, 0, 2);
		curSecondIndex = curThirdIndex;
		curThirdIndex = 0;
		RefreshSecond();
		RefreshThird();
		CheckLevelObj();
	}
}
