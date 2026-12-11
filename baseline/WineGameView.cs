using System.Collections;
using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class WineGameView : Form
{
	private static WineGameView instance;

	public Image img_player;

	public Image img_NpcIcon;

	public Button btn_AddItem;

	public Button btn_AddWine;

	public Button btn_CountUp;

	public Button btn_CountDown;

	public Button btn_PointUp;

	public Button btn_PointDown;

	public Button btn_OK;

	public Button btn_Set;

	public Button btn_One;

	public GameObject go_SelfTalk;

	public GameObject go_NpcTalk;

	public TextMeshProUGUI txt_SelfTalk;

	public TextMeshProUGUI txt_NpcTalk;

	public Sprite[] pointList;

	public Sprite[] wineList;

	public Image img_SelfWine;

	public Image img_NpcWine;

	public Image[] selfTouziList;

	public Image[] npcTouziList;

	public Transform selfContent;

	public Transform npcContent;

	public TextMeshProUGUI txt_Index;

	public TextMeshProUGUI txt_Count;

	private long npcid;

	public int[] selfPoint = new int[5];

	public int[] npcPoint = new int[5];

	public Button btn_Close;

	public Button btn_Begin;

	public GameObject go_Eye;

	public GameObject go_Mask;

	private bool isBegin;

	private bool isOne;

	public int self_Index;

	public int self_Count;

	public int npc_Index;

	public int npc_Count;

	public int cur_Index;

	public int cur_Count;

	private int minIndex = 2;

	private int maxIndex = 6;

	private int minCount = 3;

	private int maxCount = 12;

	private int roundIndex;

	private WineState m_State;

	public Item m_wineItem;

	public Item m_item;

	public Image wineIcon;

	public Image npcItemIcon;

	public TextMeshProUGUI txt_npcItem;

	public Image npcItemBg;

	public Image wineItemBg;

	public Button btn_tip;

	public GameObject go_tip;

	public int result;

	public bool isGambling;

	public Image img_Title;

	public Sprite[] sp_Title;

	public Sprite[] sp_GambleIcon;

	public static WineGameView Instance => instance;

	private new void Awake()
	{
		instance = this;
		btn_OK.onClick.AddListener(OnClickCheck);
		btn_Set.onClick.AddListener(OnSet);
		btn_Close.onClick.AddListener(OnCloseBtnClick);
		btn_Begin.onClick.AddListener(OnGameBegin);
		btn_CountUp.onClick.AddListener(UpCount);
		btn_CountDown.onClick.AddListener(DownCount);
		btn_PointUp.onClick.AddListener(UpIndex);
		btn_PointDown.onClick.AddListener(DownIndex);
		btn_One.onClick.AddListener(OnOpenOne);
		btn_OK.SetActivate(active: false);
		btn_Set.SetActivate(active: false);
		selfContent.SetActivate(active: false);
		npcContent.SetActivate(active: false);
		txt_SelfTalk.SetActivate(active: false);
		txt_NpcTalk.SetActivate(active: false);
		go_Mask.SetActivate(active: false);
		btn_Begin.SetActivate(active: false);
		btn_One.SetActivate(active: false);
		npcItemBg.SetActivate(active: false);
		wineItemBg.SetActivate(active: false);
		btn_AddWine.onClick.AddListener(delegate
		{
			CommonTipView.Instance.OpenXsySelect(npcid, XsySelectItemType.Wine);
		});
		btn_tip.onClick.AddListener(delegate
		{
			go_tip.SetActivate(!go_tip.activeInHierarchy);
		});
	}

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Game);
	}

	private new void OnDisable()
	{
		SetNpcState(chat: false);
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Game);
		WorldManager.Instance.m_PlayerEntity.m_ItemActionType = ItemActionType.None;
		isGambling = false;
	}

	private new void Start()
	{
		PointerInOutClickComponnet orAddComponent = go_Eye.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = OnMouseInEye;
		orAddComponent.On_MouseOut = OnMouseOutEye;
	}

	private void OnMouseOutItem(PointerEventData obj)
	{
		(FormManager.Instance.GetForm(FormType.FORM_TYPE_COMMON_TIP_VIEW) as CommonTipView)?.HideQuestRewardItem();
	}

	private void OnMouseInItem(PointerEventData obj)
	{
		if (m_item != null)
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView)?.ShowQuestRewardItem(m_item, mbFromDaTing: true);
		}
	}

	private void OnMouseOutWine(PointerEventData obj)
	{
		(FormManager.Instance.GetForm(FormType.FORM_TYPE_COMMON_TIP_VIEW) as CommonTipView)?.HideQuestRewardItem();
	}

	private void OnMouseInWine(PointerEventData obj)
	{
		if (m_wineItem != null)
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView)?.ShowQuestRewardItem(m_wineItem, mbFromDaTing: true);
		}
	}

	private void OnMouseOutEye(PointerEventData obj)
	{
		selfContent.SetActivate(active: false);
	}

	private void OnMouseInEye(PointerEventData obj)
	{
		selfContent.SetActivate(isBegin);
	}

	private void SetNpcState(bool chat)
	{
		NpcController npcController = (WorldManager.Instance.GetEntity(npcid) as NpcEntity).m_Controller as NpcController;
		if (chat)
		{
			npcController?.EnterChat();
		}
		else
		{
			npcController?.LeaveChat();
		}
	}

	public void OnInitByScript(long npcID, int wineid, int rewardid, bool isGamble = false)
	{
		isGambling = isGamble;
		OnInit(npcID);
		Item item = new Item();
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(wineid);
		item.Create(itemPrototype);
		Item item2 = new Item();
		itemPrototype = ItemPrototype.GetItemPrototype(rewardid);
		item2.Create(itemPrototype);
		GameStart(item, item2);
	}

	public void OnInitByShow(long npcID, Item wine, Item item)
	{
		OnInit(npcID);
		GameStart(wine, item);
	}

	public void OnInit(long npcID)
	{
		img_Title.sprite = sp_Title[isGambling ? 1 : 0];
		img_SelfWine.sprite = (isGambling ? sp_GambleIcon[0] : wineList[0]);
		img_NpcWine.sprite = (isGambling ? sp_GambleIcon[0] : wineList[0]);
		npcid = npcID;
		SetNpcState(chat: true);
		OnRefresh();
	}

	public void OnAddWine(Item item)
	{
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcid) as NpcEntity;
		int level = item.m_Level;
		int jingjieGangLevel = npcEntity.jingjieGangLevel;
		if (item.Proto_NOS().useCondition != null)
		{
			List<AnswerViewNew.MatchResult> matchResults = new List<AnswerViewNew.MatchResult>();
			if (!AnswerViewNew.IsMatchMultCondition(item.Proto_NOS().useCondition, matchResults))
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.DoMatchResultsTip(matchResults, item);
				return;
			}
		}
		if ((level + 1) * 2 < jingjieGangLevel)
		{
			string jiuliangcha = LocalString.jiuliangcha;
			OnRefreshInfo(txt_NpcTalk, jiuliangcha);
			return;
		}
		List<Item> list = new List<Item>();
		List<UIItemData> allItems = npcEntity.m_itemStorage.GetAllItems(IncEqu: false);
		for (int i = 0; i < allItems.Count; i++)
		{
			Item item2 = allItems[i] as Item;
			if ((float)item2.Proto_NOS().cost < (float)item.Proto_NOS().cost * 1.5f)
			{
				list.Add(item2);
			}
		}
		if (list.Count == 0)
		{
			string noitemtoyou = LocalString.noitemtoyou2;
			OnRefreshInfo(txt_NpcTalk, noitemtoyou);
		}
		else
		{
			m_item = list[Random.Range(0, list.Count)];
			GameStart(item, m_item);
		}
	}

	private void GameStart(Item wine, Item items)
	{
		WorldManager.Instance.m_PlayerEntity.m_ItemActionType = ItemActionType.Wine;
		m_item = items;
		m_wineItem = wine;
		txt_npcItem.SetLocalText(items.Name_NOS);
		npcItemIcon.sprite = items.Icon_NOS();
		npcItemBg.SetActivate(active: true);
		npcItemBg.sprite = Tools.GetIconByQua(items.m_Quality);
		btn_Begin.SetActivate(active: true);
		btn_AddWine.interactable = false;
		wineIcon.sprite = wine.Icon_NOS();
		wineItemBg.SetActivate(active: true);
		wineItemBg.sprite = Tools.GetIconByQua(wine.m_Quality);
		PointerInOutClickComponnet orAddComponent = wineIcon.GetOrAddComponent<PointerInOutClickComponnet>();
		PointerInOutClickComponnet orAddComponent2 = npcItemIcon.GetOrAddComponent<PointerInOutClickComponnet>();
		if (AppGame.Instance.m_MobileTest)
		{
			orAddComponent.On_MouseClick = OnMouseInWine;
			orAddComponent2.On_MouseClick = OnMouseInItem;
			return;
		}
		orAddComponent.On_MouseIn = OnMouseInWine;
		orAddComponent.On_MouseOut = OnMouseOutWine;
		orAddComponent2.On_MouseIn = OnMouseInItem;
		orAddComponent2.On_MouseOut = OnMouseOutItem;
	}

	private void OnGameBegin()
	{
		isBegin = true;
		btn_Begin.SetActivate(active: false);
		btn_OK.SetActivate(active: true);
		btn_Set.SetActivate(active: true);
		btn_One.SetActivate(!AppGame.Instance.m_MobileTest);
		RandomPoint();
	}

	private void OnRefresh()
	{
		if (img_player != null)
		{
			string iconName = $"{-WorldManager.Instance.m_PlayerEntity.guid}_{WorldManager.Instance.m_PlayerEntity.modelClothesId}";
			Sprite iconSprite = Tools.GetIconSprite(IconType.IT_NPCPortrait, iconName);
			img_player.sprite = iconSprite;
		}
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcid) as NpcEntity;
		img_NpcIcon.sprite = Tools.GetIconSprite(IconType.IT_CHATPORTRAIT, npcEntity.GetHeadIcon().ToString());
	}

	public void RandomPoint()
	{
		for (int i = 0; i < selfPoint.Length; i++)
		{
			int num = Random.Range(1, 7);
			selfPoint[i] = num;
			selfTouziList[i].sprite = pointList[num - 1];
		}
		for (int j = 0; j < npcPoint.Length; j++)
		{
			int num2 = Random.Range(1, 7);
			npcPoint[j] = num2;
			npcTouziList[j].sprite = pointList[num2 - 1];
		}
		self_Index = 2;
		self_Count = 3;
		OnRefreshInfo(txt_Count, self_Count.ToString());
		OnRefreshInfo(txt_Index, self_Index.ToString());
	}

	private IEnumerator OnNpcThink()
	{
		go_Mask.SetActivate(active: true);
		string des = LocalString.letmethink;
		OnRefreshInfo(txt_NpcTalk, des);
		yield return new WaitForSeconds(0.5f);
		for (int i = 0; i < 6; i++)
		{
			des += ".";
			OnRefreshInfo(txt_NpcTalk, des);
			yield return new WaitForSeconds(0.5f);
		}
		OnNpcAdd();
		go_Mask.SetActivate(active: false);
	}

	private int GetPointCount(int index, int[] list)
	{
		List<int> list2 = new List<int>();
		bool flag = true;
		int num = 0;
		for (int i = 0; i < list.Length; i++)
		{
			if (list2.Contains(list[i]))
			{
				flag = false;
			}
			else
			{
				list2.Add(list[i]);
			}
			if (list[i] == index)
			{
				num++;
			}
			else if (list[i] == 1 && !isOne)
			{
				num++;
			}
		}
		if (num == 5)
		{
			num = 6;
		}
		if (flag)
		{
			num = 0;
		}
		return num;
	}

	private int GetMaxPointCount(int index, int[] list)
	{
		int num = index;
		int num2 = 0;
		for (int i = index; i < list.Length + 1; i++)
		{
			if (GetPointCount(i, list) > num2)
			{
				num = i;
				num2 = GetPointCount(i, list);
			}
		}
		return num;
	}

	private void OnClickCheck()
	{
		if (m_State != WineState.Player)
		{
			OnRefreshInfo(txt_SelfTalk, LocalString.kai);
			go_Mask.SetActivate(active: true);
			StartCoroutine(CheckResult());
		}
	}

	private IEnumerator CheckResult()
	{
		btn_Set.SetActivate(active: false);
		btn_OK.SetActivate(active: false);
		btn_One.SetActivate(active: false);
		go_Eye.SetActivate(active: false);
		yield return new WaitForSeconds(2f);
		int pointCount = GetPointCount(minIndex, npcPoint);
		int pointCount2 = GetPointCount(minIndex, selfPoint);
		npcContent.SetActivate(active: true);
		selfContent.SetActivate(active: true);
		img_SelfWine.sprite = (isGambling ? sp_GambleIcon[1] : wineList[1]);
		img_NpcWine.sprite = (isGambling ? sp_GambleIcon[1] : wineList[1]);
		if (pointCount + pointCount2 < minCount)
		{
			if (m_State == WineState.Player)
			{
				OnRefreshInfo(txt_NpcTalk, LocalString.hewin);
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.lose);
				result = -1;
			}
			else
			{
				OnRefreshInfo(txt_SelfTalk, LocalString.hewin);
				CommonTipView.Instance.ItemUseResultPop.ShowPop(string.Format(LocalString.wintoget, m_item.Name_NOS));
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(m_item.m_pProtoId, 1);
				(WorldManager.Instance.GetEntity(npcid) as NpcEntity).m_itemStorage.RemoveItem(m_item.m_pProtoId, 1);
				result = 1;
			}
		}
		else if (m_State == WineState.Player)
		{
			OnRefreshInfo(txt_NpcTalk, LocalString.helose);
			CommonTipView.Instance.ItemUseResultPop.ShowPop(string.Format(LocalString.wintoget, m_item.Name_NOS));
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(m_item.m_pProtoId, 1);
			(WorldManager.Instance.GetEntity(npcid) as NpcEntity).m_itemStorage.RemoveItem(m_item.m_pProtoId, 1);
			result = 1;
		}
		else
		{
			OnRefreshInfo(txt_SelfTalk, LocalString.helose);
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.lose);
			result = -1;
		}
		WorldManager.Instance.m_PlayerEntity.m_ItemActionType = ItemActionType.None;
		if (result == 1)
		{
			int num = LivingAssemblyskillGrouthDefine.GetByAttriType(AttriType.JiuLiang)?.skillPoint ?? 1;
			num += (int)WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.GetShuXingTiSheng, num);
			Tools.CalculateArtistryValue(ref num);
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.JiuLiang, num);
		}
	}

	private void OnNpcAdd()
	{
		int pointCount = GetPointCount(minIndex, npcPoint);
		int pointCount2 = GetPointCount(minIndex, selfPoint);
		m_State = WineState.Npc;
		if (isOne)
		{
			int num = pointCount + pointCount2;
			if (num - minCount > 0)
			{
				minCount = num;
			}
			else
			{
				if (num - minCount < 0)
				{
					m_State = WineState.Player;
					OnRefreshInfo(txt_NpcTalk, LocalString.kai);
					StartCoroutine(CheckResult());
					return;
				}
				int maxPointCount = GetMaxPointCount(minIndex, npcPoint);
				int pointCount3 = GetPointCount(maxPointCount, npcPoint);
				if (minCount - pointCount3 > 1)
				{
					m_State = WineState.Player;
					OnRefreshInfo(txt_NpcTalk, LocalString.kai);
					StartCoroutine(CheckResult());
					return;
				}
				minIndex = maxPointCount;
			}
		}
		else if (roundIndex < 100)
		{
			if (pointCount - minCount > 0)
			{
				minCount++;
			}
			else if (minCount - pointCount <= 2)
			{
				minCount++;
			}
			else if (minCount - pointCount > 2)
			{
				int maxPointCount2 = GetMaxPointCount(minIndex, npcPoint);
				int pointCount4 = GetPointCount(maxPointCount2, npcPoint);
				if (minCount - pointCount4 > 2)
				{
					m_State = WineState.Player;
					OnRefreshInfo(txt_NpcTalk, LocalString.kai);
					StartCoroutine(CheckResult());
					return;
				}
				minIndex = maxPointCount2;
			}
		}
		if (self_Index == minIndex && self_Count == minCount)
		{
			minCount++;
		}
		string des = string.Format(LocalString.numtonum, Tools.NumberToChinese(minCount), Tools.NumberToChinese(minIndex));
		OnRefreshInfo(txt_NpcTalk, des);
		npc_Index = minIndex;
		npc_Count = minCount;
	}

	private void OnOpenOne()
	{
		isOne = true;
		minIndex = 1;
		minCount = 2;
		self_Count = 2;
		self_Index = 1;
		roundIndex = 0;
		OnRefreshInfo(txt_Count, self_Count.ToString());
		OnRefreshInfo(txt_Index, self_Index.ToString());
		btn_One.SetActivate(active: false);
	}

	private void OnSet()
	{
		bool flag = true;
		if (roundIndex != 0 && self_Count <= minCount && self_Index <= minIndex)
		{
			flag = false;
		}
		if (!flag)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.addnumorpoint);
			return;
		}
		m_State = WineState.Player;
		string des = string.Format(LocalString.numtonum, Tools.NumberToChinese(self_Count), Tools.NumberToChinese(self_Index));
		OnRefreshInfo(txt_SelfTalk, des);
		minIndex = self_Index;
		minCount = self_Count;
		roundIndex++;
		StartCoroutine(OnNpcThink());
	}

	private void OnRefreshInfo(TextMeshProUGUI text, string des)
	{
		text.SetActivate(active: true);
		text.SetLocalText(des);
	}

	private void UpCount()
	{
		if (isBegin)
		{
			self_Count++;
			if (!isOne && self_Count > maxCount)
			{
				self_Count = maxCount;
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.thrive);
			}
			else if (isOne && self_Count > 10)
			{
				self_Count = maxCount;
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.thrive);
			}
			OnRefreshInfo(txt_Count, self_Count.ToString());
		}
	}

	private void UpIndex()
	{
		if (isBegin)
		{
			self_Index++;
			if (self_Index > maxIndex)
			{
				self_Index = minIndex;
			}
			OnRefreshInfo(txt_Index, self_Index.ToString());
		}
	}

	private void DownCount()
	{
		if (isBegin)
		{
			self_Count--;
			if (self_Count <= 0)
			{
				self_Count = maxCount;
			}
			OnRefreshInfo(txt_Count, self_Count.ToString());
		}
	}

	private void DownIndex()
	{
		if (isBegin)
		{
			self_Index--;
			if (self_Index <= 0)
			{
				self_Index = maxIndex;
			}
			OnRefreshInfo(txt_Index, self_Index.ToString());
		}
	}

	private void OnCloseBtnClick()
	{
		base.Close();
	}
}
