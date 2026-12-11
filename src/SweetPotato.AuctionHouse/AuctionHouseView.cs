using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Excalibur;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.AuctionHouse;

public class AuctionHouseView : Form
{
	[Header("Self")]
	[SerializeField]
	private TextMeshProUGUI txt_Money;

	[SerializeField]
	private Button btn_Close;

	[Header("TypeSelect")]
	[SerializeField]
	private AuctionTypeSelectPanel panel_Select;

	[Header("Auction")]
	[SerializeField]
	private AuctionPanel panel_Auction;

	[SerializeField]
	private AuctionDetailPanel panel_AuctionDetail;

	[Header("Listing")]
	[SerializeField]
	private ListingPanel panel_Listing;

	[SerializeField]
	private GameObject go_BagMask;

	[SerializeField]
	private ListingRecordPanel panel_ListingRecord;

	[Header("ItemDetail")]
	[SerializeField]
	private RectTransform rect_Detail;

	[SerializeField]
	private ItemDetailView panel_Detail_PC;

	[SerializeField]
	private ItemDetailView panel_Detail_Mobile;

	[SerializeField]
	private float detailTweenDuration = 1f;

	[Header("Price")]
	[SerializeField]
	private PricePanel panel_Price;

	private float m_DetailOriginalX;

	private Tweener m_DetailTween;

	private ItemDetailView m_DetailPanel;

	private NpcChatView ChatView;

	private AnswerViewNew AnswerView;

	private List<Action> answerCallbackList = new List<Action>();

	private BagTipView BagView;

	private static AuctionHouseView _instance;

	private static List<int> GradeIncreaseList = new List<int> { 2000, 3000, 5000 };

	public static AuctionHouseView Instance => _instance;

	private BuYeJingManager BuYeJing => Singleton<BuYeJingManager>.Instance;

	private PlayerEntity Player => WorldManager.Instance.m_PlayerEntity;

	public float DetailTweenDuration => detailTweenDuration;

	public BuYeJingManager.AuctionType AuctionType => BuYeJing.auctionType;

	public List<Item> AuctionItemList => BuYeJing.auctionItemList;

	public Item FinalAuctionItem => BuYeJing.finalAuctionItem;

	public List<Item> ListingItem => BuYeJing.m_ListingItems;

	public bool IsPlayerCheckedRecord => BuYeJing.hasChecked;

	public List<ListingItemDealData> DealInfos => BuYeJing.listingItemDealInfos;

	private new void Awake()
	{
		_instance = this;
		btn_Close.onClick.AddListener(OnButtonCloseClick);
		m_DetailOriginalX = rect_Detail.anchoredPosition.x;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		WorldManager.Instance.FreezeTime();
		btn_Close.SetActivate(active: true);
		RefreshMoney();
		CloseAllSubPanel();
		m_DetailPanel = (AppGame.Instance.m_MobileTest ? panel_Detail_Mobile : panel_Detail_PC);
		m_DetailPanel.SetActivate(active: true);
		if (!BuYeJing.InAuctionProgress)
		{
			panel_Listing.OpenPanel();
		}
		else if (AuctionType == BuYeJingManager.AuctionType.NONE)
		{
			panel_Select.OpenPanel();
		}
		else
		{
			OpenWithAuctionType();
		}
	}

	private void CloseAllSubPanel()
	{
		panel_Select.ClosePanel();
		panel_Auction.ClosePanel();
		panel_AuctionDetail.ClosePanel();
		panel_Listing.ClosePanel();
		panel_ListingRecord.ClosePanel();
		go_BagMask.SetActivate(active: false);
		panel_Detail_PC.SetActivate(active: false);
		panel_Detail_Mobile.SetActivate(active: false);
		rect_Detail.SetActivate(active: false);
	}

	private void OpenWithAuctionType()
	{
		panel_Auction.OpenPanel();
		btn_Close.SetActivate(AuctionType != BuYeJingManager.AuctionType.FULL);
	}

	public void RefreshMoney()
	{
		int playerMoney = GetPlayerMoney();
		string empty = string.Empty;
		txt_Money.SetLocalText(playerMoney + empty);
	}

	public void OnButtonCloseClick()
	{
		if (AuctionType == BuYeJingManager.AuctionType.PARTIAL)
		{
			ShowNpcTalk(884752L, BuYeJingManager.m_YunYanNpcId, OnAuctionFinish);
		}
		else
		{
			CloseView();
		}
	}

	public void CloseView()
	{
		if (!SafeClose())
		{
			Close();
		}
		WorldManager.Instance.UnFreezeTime();
	}

	public void OnAuctionTypeSelect(BuYeJingManager.AuctionType auctionType)
	{
		BuYeJing.OnAuctionTypeSelect(auctionType);
		panel_Select.ClosePanel();
		OpenWithAuctionType();
	}

	private void TweenDetailPanelToCenter()
	{
		if (m_DetailTween != null)
		{
			m_DetailTween.Kill();
		}
		ResetDetailPanelPos(bShow: true);
		m_DetailTween = rect_Detail.DOAnchorPosX(0f, detailTweenDuration).SetEase(Ease.Linear).SetUpdate(isIndependentUpdate: true);
	}

	private void ResetDetailPanelPos(bool bShow = false)
	{
		rect_Detail.anchoredPosition = new Vector2(m_DetailOriginalX, 0f);
		rect_Detail.SetActivate(bShow);
	}

	public void ShowItemDetail(Item item, bool isFinal = false)
	{
		if (isFinal && !panel_Auction.FinalAuctionItemShowed)
		{
			rect_Detail.SetActivate(active: false);
			return;
		}
		rect_Detail.SetActivate(active: true);
		m_DetailPanel.ShowItem(item);
		m_DetailPanel.HidePriceAndButtons();
	}

	public static int GetIncreasePrice(int auctionGrade)
	{
		if (auctionGrade > GradeIncreaseList.Count)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError($"当前拍卖等阶{auctionGrade}没有配置加价");
			}
			return -1;
		}
		return GradeIncreaseList[auctionGrade - 1];
	}

	public static int GetIncreasePriceByItemId(long itemId)
	{
		if (!AuctionItemPrototype.itemDict.ContainsKey(itemId))
		{
			return -1;
		}
		return GetIncreasePrice(AuctionItemPrototype.itemDict[itemId].auctionGrade);
	}

	public bool CheckDialogueValid(out Dialoguelist dialogue, Dialoguelist.AuctionDialogueGroup group, int modelId = 0, Action failedCallback = null)
	{
		dialogue = Dialoguelist.GetAuctionDialogue(group, modelId);
		if (dialogue == null)
		{
			if (failedCallback == null)
			{
				OneItemAuctionFinished();
			}
			else
			{
				failedCallback();
			}
			return false;
		}
		return true;
	}

	public void ShowNpcTalk(long dialogueId, long npcId, Action closeCallback = null, Dictionary<string, string> replaceParams = null, Action showCallback = null)
	{
		StartCoroutine(AwaitToNextTalk(dialogueId, npcId, closeCallback, replaceParams, showCallback));
	}

	private IEnumerator AwaitToNextTalk(long dialogueId, long npcId, Action closeCallback = null, Dictionary<string, string> replaceParams = null, Action showCallback = null)
	{
		if (ChatView != null)
		{
			yield return new WaitUntil(() => ChatView == null);
		}
		ChatView = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
		ChatView.ClearCustomReplaceParam();
		ChatView.SetCustomReplaceParams(replaceParams);
		ChatView.ShowNpcTalk(dialogueId, npcId, showInteract: false, useNpcName: true);
		ChatView.OnDialogClose = closeCallback;
		showCallback?.Invoke();
	}

	public void ShowAnswerView(Dictionary<long, Action> optionDict, List<bool> interactList = null)
	{
		answerCallbackList.Clear();
		if (optionDict == null || optionDict.Count <= 0)
		{
			return;
		}
		AnswerView = MainUILayer.Instance.FindOrElsePushForm("AnswerViewNew") as AnswerViewNew;
		AnswerView.StartView();
		int num = 0;
		foreach (KeyValuePair<long, Action> item in optionDict)
		{
			if (interactList != null && interactList.Count == optionDict.Count)
			{
				AnswerView.InitAnswerOld(num, item.Key, 1L, 0, 0, interactList[num]);
			}
			else
			{
				AnswerView.InitAnswerOld(num, item.Key, 1L, 0, 0);
			}
			answerCallbackList.Add(item.Value);
			num++;
		}
		AnswerView.PopAnswer();
	}

	private void InvokeAnswerCallback()
	{
		int answerSelectId = AnswerViewNew.m_answerSelectId;
		if (answerSelectId >= 0 && answerSelectId < answerCallbackList.Count)
		{
			answerCallbackList[answerSelectId]?.Invoke();
		}
	}

	public void OneItemAuctionStart(Item auctionItem)
	{
		TweenDetailPanelToCenter();
		panel_AuctionDetail.OpenPanel(auctionItem);
	}

	public void OneItemAuctionFinished(long npcId, Item auctionItem, int costMoney)
	{
		if (!CheckDialogueValid(out var dialogue, Dialoguelist.AuctionDialogueGroup.ITEM_FINISH) && WorldManager.Instance.IsPlayer(npcId))
		{
			SomeoneGetAuctionItem(Player.guid, auctionItem, costMoney);
			ContinueAuction();
			return;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary["E"] = auctionItem.Name_NOS;
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcId) as NpcEntity;
		dictionary["F"] = npcEntity.GetNpcName();
		if (WorldManager.Instance.IsPlayer(npcId))
		{
			ShowNpcTalk(dialogue.id, BuYeJingManager.m_YunYanNpcId, delegate
			{
				SomeoneGetAuctionItem(Player.guid, auctionItem, costMoney);
				ContinueAuction();
			}, dictionary);
		}
		else
		{
			ShowNpcTalk(dialogue.id, BuYeJingManager.m_YunYanNpcId, delegate
			{
				OnPlayerBidFailed(npcId, auctionItem);
			}, dictionary);
		}
		OneItemAuctionFinished();
	}

	private void SomeoneGetAuctionItem(long npcId, Item auctionItem, int costMoney = 0)
	{
		Item item = null;
		if (WorldManager.Instance.IsPlayer(npcId))
		{
			if (costMoney != 0)
			{
				ModPlayerMoney(-costMoney);
				RefreshMoney();
			}
			item = Player.m_itemStorage.CreateAndAddByItemId(auctionItem.m_pProtoId, 1);
			item.CreateData(auctionItem);
		}
		else
		{
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcId) as NpcEntity;
			npcEntity.isActive = true;
			List<SpawnPointPrototype> list = WorldManager.Instance.RandomMinDistanceSpawnPointList(npcEntity.savePos, 100);
			SpawnPointPrototype spawnPointPrototype = list[UnityEngine.Random.Range(0, list.Count)];
			npcEntity.savePos = spawnPointPrototype.pos;
			if (npcEntity.m_UnitController != null)
			{
				npcEntity.m_UnitController.transform.position = spawnPointPrototype.pos;
			}
			if (npcEntity.m_itemStorage == null)
			{
				BuYeJing.NpcAddItemFailed(npcId, auctionItem);
			}
			else
			{
				item = npcEntity.m_itemStorage.CreateAndAddByItemId(auctionItem.m_pProtoId, 1, mbPopMsgBox: false);
				BuYeJing.OnAuctionRobQuestItemCreate(npcEntity.guid, auctionItem.m_pProtoId);
			}
		}
		item.CreateData(auctionItem);
	}

	public void OneItemAuctionFinished()
	{
		ResetDetailPanelPos();
		panel_Auction.ItemAuctionFinished();
		panel_AuctionDetail.ClosePanel();
	}

	private void ContinueAuction()
	{
		if (panel_Auction.IsFinalAuction && !panel_Auction.FinalAuctionItemShowed)
		{
			HalftimeTalk();
		}
		else if (panel_Auction.IsItemAllAuctioned)
		{
			AuctionFinishTalk();
		}
		else if (AuctionType == BuYeJingManager.AuctionType.FULL)
		{
			panel_Auction.FullAuctionNext();
		}
		else if (panel_Auction.IsFinalAuction && AuctionType == BuYeJingManager.AuctionType.PARTIAL)
		{
			panel_Auction.AuctionFinalItem();
		}
	}

	private void OnPlayerBidFailed(long npcId, Item auctionItem)
	{
		Dictionary<long, Action> optionDict = new Dictionary<long, Action>
		{
			{ 885307L, ContinueAuction },
			{
				885306L,
				delegate
				{
					CreateRobQuest(npcId, auctionItem);
				}
			}
		};
		ShowNpcTalk(885308L, Player.guid, null, null, delegate
		{
			ShowAnswerView(optionDict);
		});
	}

	private void CreateRobQuest(long npcId, Item auctionItem)
	{
		SomeoneGetAuctionItem(npcId, auctionItem);
		long questPrototypeId = UnityEngine.Random.Range(10001, 10004);
		Singleton<XuanShangManager>.Instance.GenerateAuctionRobQuest(questPrototypeId, npcId, auctionItem.m_pProtoId);
		ContinueAuction();
	}

	private void HalftimeTalk()
	{
		if (CheckDialogueValid(out var dialogue, Dialoguelist.AuctionDialogueGroup.HALFTIME))
		{
			Dictionary<long, Action> optionDict = new Dictionary<long, Action>
			{
				{ 885304L, ContinueAuction },
				{ 885303L, TalkingToShopkepper }
			};
			ShowNpcTalk(dialogue.id, BuYeJingManager.m_YunYanNpcId, null, null, delegate
			{
				ShowAnswerView(optionDict);
				AnswerView.SetActivate(active: false);
				panel_Auction.ShowFinalItem();
			});
		}
	}

	public void FinalItemShowed()
	{
		AnswerView.SetActivate(active: true);
	}

	private void TalkingToShopkepper()
	{
		if (CheckDialogueValid(out var dialogue, Dialoguelist.AuctionDialogueGroup.BACKDOOR_TALK))
		{
			Dictionary<long, Action> optionDict = new Dictionary<long, Action>
			{
				{ 885285L, HighPriceTalk },
				{ 885284L, RealmThreatenTalk },
				{ 885283L, StatusThreatenTalk },
				{ 885282L, NeverMindTalk }
			};
			List<bool> interactList = new List<bool>();
			bool item = CheckPlayerMoney(FinalAuctionItem.GetPrice() * 4);
			interactList.Add(item);
			item = Player.jingjieGangLevel >= 13;
			interactList.Add(item);
			item = Player.IsMenPaiZhangMen();
			interactList.Add(item);
			interactList.Add(item: true);
			ShowNpcTalk(dialogue.id, BuYeJingManager.m_YunYanNpcId, null, null, delegate
			{
				ShowAnswerView(optionDict, interactList);
			});
		}
	}

	private void HighPriceTalk()
	{
		if (CheckDialogueValid(out var dialogue, Dialoguelist.AuctionDialogueGroup.BACKDOOR_HIGH_PRICE))
		{
			int cost = FinalAuctionItem.GetPrice() * 4;
			ShowNpcTalk(dialogue.id, BuYeJingManager.m_YunYanNpcId, delegate
			{
				PlayerGetFinalItem(cost);
			});
		}
	}

	private void RealmThreatenTalk()
	{
		if (CheckDialogueValid(out var dialogue, Dialoguelist.AuctionDialogueGroup.BACKDOOR_REALM_THREATEN))
		{
			ShowNpcTalk(dialogue.id, BuYeJingManager.m_YunYanNpcId, PlayerGetFinalItem);
		}
	}

	private void StatusThreatenTalk()
	{
		if (CheckDialogueValid(out var dialogue, Dialoguelist.AuctionDialogueGroup.BACKDOOR_STATUS_THREATEN))
		{
			ShowNpcTalk(dialogue.id, BuYeJingManager.m_YunYanNpcId, PlayerGetFinalItem);
		}
	}

	private void NeverMindTalk()
	{
		if (CheckDialogueValid(out var dialogue, Dialoguelist.AuctionDialogueGroup.BACKDOOR_NEVER_MIND))
		{
			ShowNpcTalk(dialogue.id, BuYeJingManager.m_YunYanNpcId, ContinueAuction);
		}
	}

	private void PlayerGetFinalItem(int costMoney)
	{
		SomeoneGetAuctionItem(Player.guid, BuYeJing.finalAuctionItem, costMoney);
		BackDoorSuccessTalk();
	}

	private void PlayerGetFinalItem()
	{
		SomeoneGetAuctionItem(Player.guid, BuYeJing.finalAuctionItem);
		BackDoorSuccessTalk();
	}

	private void BackDoorSuccessTalk()
	{
		if (CheckDialogueValid(out var dialogue, Dialoguelist.AuctionDialogueGroup.BACKDOOR_SUCCESS, 0, OnAuctionFinish))
		{
			ShowNpcTalk(dialogue.id, BuYeJingManager.m_YunYanNpcId, AuctionFinishTalk);
		}
	}

	private void AuctionFinishTalk()
	{
		ShowNpcTalk(884752L, BuYeJingManager.m_YunYanNpcId, OnAuctionFinish);
	}

	public void OnAuctionFinish()
	{
		CloseView();
		BuYeJing.OnAuctionFinish();
	}

	public void ShowBidPricePanel(Item item, Action<int> confirmCallback)
	{
		panel_Price.OpenPanel(isBid: true, item, confirmCallback);
	}

	public int GetNpcHaoGan()
	{
		return RelationShipManager.Instance.GetHaoganValue(Player.guid, BuYeJingManager.m_YunYanNpcId);
	}

	public int GetPlayerBuYeJingPoint()
	{
		return Player.m_AttriManager.GetAttriResult(AttriType.BuYeJingPoint);
	}

	public void ShowBagView()
	{
		BagView = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_BAG_TIP_VIEW, "BagTipView") as BagTipView;
		if (!(BagView == null))
		{
			go_BagMask.SetActivate(active: true);
			BagView.SetFiltrate();
			ChooseItemData paiMaiHangData = new ChooseItemData();
			BagView.SetPaiMaiHangData(paiMaiHangData);
			BagView.SetHoverToSelectItem(hoverToSelectItem: true);
			BagView.ShowBag(PlayerController.Instance.guid, new Vector2((float)Screen.width * 0.2f, (float)Screen.height * 0.5f), autoSelect: false);
			BagView.OnChooseItemCallBack = OnBagItemChoose;
			BagView.OnCloseFormCallBack = delegate
			{
				go_BagMask.SetActivate(active: false);
			};
		}
	}

	private void OnBagItemChoose(BagNewNewItemUI bagItem)
	{
		panel_Listing.OnListingItemChoose(bagItem.data);
		go_BagMask.SetActivate(active: false);
		if (!BagView.SafeClose())
		{
			BagView.Close();
		}
	}

	public void ShowListingPricePanel(Item item, Action<int> confirmCallback)
	{
		panel_Price.OpenPanel(isBid: false, item, confirmCallback);
	}

	public void OnListingItemChange(Item item, bool isAdd)
	{
		if (isAdd)
		{
			item.SetUniqueId();
			Item item2 = new Item();
			item2.CreateData(item);
			item2.m_IsPaiMaiItem = true;
			item2.m_GuaPaiJiaGe = item.m_GuaPaiJiaGe;
			item2.m_GuaPaiShiJian = PlayerQuest.mainQuestTimeSecond;
			item2.m_GuaPaiChengJiaoRate = GetSuccessRate(item, item.GetPrice(), item.m_GuaPaiJiaGe, isBid: false);
			item2.m_GuaPaiChengJiaoShiJian = 0.0;
			item2.m_GuaPaiChengJiao = false;
			BuYeJing.OnListingItemStateChange(item2, DealType.Listing);
			int num = 0;
			int attriResult = PlayerController.Instance.m_Entity.m_AttriManager.GetAttriResult(AttriType.BuYeJingPoint);
			num -= Mathf.CeilToInt((float)num * Player.m_StuntManager.GetStuntEffectValue(StuntCustomType.PaiMaiShouXuFei, attriResult));
			if (num > 0)
			{
				ModPlayerMoney(-num);
			}
			Player.m_itemStorage.RemoveItem(item, 1);
		}
		else
		{
			Player.m_itemStorage.CreateAndAddByItemId(item.m_pProtoId, 1).CreateData(item);
			BuYeJing.OnListingItemStateChange(item, DealType.Remove);
		}
	}

	public void DealListingItem(Item item)
	{
		if (item.m_GuaPaiChengJiao)
		{
			ModPlayerMoney(item.m_GuaPaiJiaGe);
			BuYeJing.OnListingItemStateChange(item, DealType.Sold);
		}
		else
		{
			OnListingItemChange(item, isAdd: false);
		}
	}

	public void ShowListingRecordPanel()
	{
		panel_ListingRecord.OpenPanel();
		BuYeJing.hasChecked = true;
	}

	public bool CheckPlayerMoney(int itemCost)
	{
		return Player.m_AttriManager.GetAttriResult(AttriType.Money) >= itemCost;
	}

	public int GetPlayerMoney()
	{
		return Player.m_AttriManager.GetAttriResult(AttriType.Money);
	}

	public void ModPlayerMoney(int money)
	{
		Player.m_AttriManager.ModAttriField(AttriType.Money, money);
	}

	public float GetSuccessRate(Item item, int basePrice, int curPrice, bool isBid)
	{
		float num = 0f;
		num = ((item.m_Level > 5) ? 0.1f : 0.2f);
		float t = (float)(curPrice - basePrice) / ((float)basePrice * 9f);
		float result = Mathf.Lerp(num, 0.99f, t);
		if (!isBid)
		{
			result = Mathf.Lerp(0.99f, num, t);
		}
		return result;
	}

	protected override bool OnMPEventHandler(MPEventArgs args)
	{
		base.OnMPEventHandler(args);
		if (args.Type == MPETypes.AnswerIndexSelect)
		{
			InvokeAnswerCallback();
		}
		return true;
	}

	public override bool ProcessEscKey()
	{
		if (AuctionType == BuYeJingManager.AuctionType.FULL)
		{
			return false;
		}
		if (AuctionType == BuYeJingManager.AuctionType.PARTIAL)
		{
			OnButtonCloseClick();
			return false;
		}
		if (panel_Price.gameObject.activeInHierarchy)
		{
			panel_Price.ClosePanel();
			return false;
		}
		if (BagView != null)
		{
			if (!BagView.SafeClose())
			{
				BagView.Close();
			}
			go_BagMask.SetActive(value: false);
			return false;
		}
		if (panel_ListingRecord.gameObject.activeInHierarchy)
		{
			panel_ListingRecord.ClosePanel();
			return false;
		}
		if (MessageBox.Instance != null && MessageBox.Instance.gameObject.activeInHierarchy)
		{
			if (!MessageBox.Instance.SafeClose())
			{
				MessageBox.Instance.Close();
			}
			return false;
		}
		CloseView();
		return true;
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_AUCTIONHOUSEVIEW;
	}
}
