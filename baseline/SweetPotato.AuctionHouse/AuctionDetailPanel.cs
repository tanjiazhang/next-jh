using System;
using System.Collections.Generic;
using DG.Tweening;
using Excalibur;
using TMPro;
using UnityEngine;

namespace SweetPotato.AuctionHouse;

public class AuctionDetailPanel : MonoBehaviour
{
	[SerializeField]
	private AuctionItemSlot auctionItemSlot;

	[SerializeField]
	private TextMeshProUGUI txt_CurPrice;

	[SerializeField]
	private RectTransform rect_Operate;

	[SerializeField]
	private RectTransform btn_One;

	[SerializeField]
	private RectTransform btn_Two;

	[SerializeField]
	private RectTransform btn_Three;

	[SerializeField]
	private RectTransform btn_Pass;

	private CanvasGroup m_CanvasGP;

	private Tweener m_CanvasGPTween;

	private Tweener m_OperateTween;

	private AuctionHouseView BaseView;

	private int m_BasePrice;

	private int m_IncreasePrice;

	private int m_BidCount;

	private int m_NpcTotalBidRound;

	private List<long> talkNpcList = new List<long>();

	private NpcEntity m_LastBidNpc;

	private bool m_PlayerCallThreeInFirstRound;

	private void Awake()
	{
		InitButton(btn_One, 1);
		InitButton(btn_Two, 2);
		InitButton(btn_Three, 3);
		InitButton(btn_Pass, -1, "#cd5c49");
	}

	public void OpenPanel(Item auctionItem)
	{
		base.gameObject.SetActivate(active: true);
		if (BaseView == null)
		{
			BaseView = GetComponentInParent<AuctionHouseView>();
		}
		auctionItemSlot.InitByFocusePanel(auctionItem);
		m_BasePrice = auctionItem.GetPrice();
		m_IncreasePrice = AuctionHouseView.GetIncreasePriceByItemId(auctionItem.m_pProtoId);
		if (m_BasePrice == -1 || m_IncreasePrice == -1)
		{
			BaseView.OneItemAuctionFinished();
			return;
		}
		txt_CurPrice.SetLocalText(m_BasePrice.ToString());
		m_PlayerCallThreeInFirstRound = false;
		m_BidCount = 0;
		m_NpcTotalBidRound = 0;
		m_LastBidNpc = null;
		TweenCanvasGP(isShow: true);
		rect_Operate.anchoredPosition = new Vector2(rect_Operate.sizeDelta.x, 0f);
	}

	public void ClosePanel()
	{
		base.gameObject.SetActivate(active: false);
	}

	private PointerInOutClickComponnet InitButton(RectTransform buttonRect, int priceRate, string defaultColor = "#f0f0f0")
	{
		PointerInOutClickComponnet orAddComponent = buttonRect.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = delegate
		{
			OnButtonMouseIn(buttonRect);
		};
		orAddComponent.On_MouseOut = delegate
		{
			OnButtonMouseOut(buttonRect, defaultColor);
		};
		orAddComponent.On_MouseClick = delegate
		{
			OnPriceButtonClick(priceRate);
		};
		return orAddComponent;
	}

	private void OnButtonMouseIn(RectTransform buttonRect)
	{
		ColorUtility.TryParseHtmlString("#141313", out var color);
		TextMeshProUGUI[] componentsInChildren = buttonRect.GetComponentsInChildren<TextMeshProUGUI>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].color = color;
		}
	}

	private void OnButtonMouseOut(RectTransform buttonRect, string defaultColor)
	{
		ColorUtility.TryParseHtmlString(defaultColor, out var color);
		TextMeshProUGUI[] componentsInChildren = buttonRect.GetComponentsInChildren<TextMeshProUGUI>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].color = color;
		}
	}

	private void OnPriceButtonClick(int bidRate)
	{
		if (bidRate == -1)
		{
			if (m_LastBidNpc == null)
			{
				BaseView.OneItemAuctionFinished();
				if (Debuger.EnableLog)
				{
					Debuger.LogError("Auction Error: auction npc is null");
				}
			}
			else
			{
				OnPlayerPass();
			}
		}
		else
		{
			m_BidCount += bidRate;
			if (bidRate == 3 && m_NpcTotalBidRound == 1)
			{
				m_PlayerCallThreeInFirstRound = true;
			}
			OnPlayerBid();
		}
	}

	private void RefreshMoenyText()
	{
		txt_CurPrice.SetLocalText(GetCurPrice().ToString());
	}

	private void TweenCanvasGP(bool isShow)
	{
		if (m_CanvasGP == null)
		{
			m_CanvasGP = base.gameObject.GetOrAddComponent<CanvasGroup>();
		}
		if (m_CanvasGPTween != null)
		{
			m_CanvasGPTween.Kill();
		}
		m_CanvasGP.alpha = ((!isShow) ? 1 : 0);
		m_CanvasGPTween = m_CanvasGP.DOFade(isShow ? 1 : 0, BaseView.DetailTweenDuration).SetUpdate(isIndependentUpdate: true);
		if (isShow)
		{
			m_CanvasGPTween.OnComplete(AuctionStartTalk);
		}
	}

	private void TweenRectOperate(bool isShow, Action completeCallback = null)
	{
		if (m_OperateTween != null)
		{
			m_OperateTween.Kill();
		}
		m_CanvasGP.interactable = false;
		rect_Operate.anchoredPosition = new Vector2(isShow ? rect_Operate.sizeDelta.x : 0f, 0f);
		m_OperateTween = rect_Operate.DOAnchorPosX(isShow ? 0f : rect_Operate.sizeDelta.x, 0.3f).SetEase(Ease.Linear).SetUpdate(isIndependentUpdate: true)
			.OnComplete(delegate
			{
				m_CanvasGP.interactable = true;
				completeCallback?.Invoke();
			});
	}

	private int GetCurPrice()
	{
		return m_BasePrice + m_BidCount * m_IncreasePrice;
	}

	private void OnPlayerBid()
	{
		if (!BaseView.CheckPlayerMoney(GetCurPrice()))
		{
			PlayerExpelTalk();
			return;
		}
		RefreshMoenyText();
		TweenRectOperate(isShow: false, BeginNpcBidTalk);
	}

	private void OnPlayerPass()
	{
		BaseView.OneItemAuctionFinished(m_LastBidNpc.guid, auctionItemSlot.AuctionItem, GetCurPrice());
	}

	private void PlayerBidSuccess()
	{
		BaseView.OneItemAuctionFinished(WorldManager.Instance.m_PlayerEntity.guid, auctionItemSlot.AuctionItem, GetCurPrice());
	}

	private void AuctionStartTalk()
	{
		if (BaseView.CheckDialogueValid(out var dialogue, Dialoguelist.AuctionDialogueGroup.ITEM_BEGIN))
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary["A"] = auctionItemSlot.AuctionItem.Name_NOS;
			dictionary["B"] = m_BasePrice.ToString();
			dictionary["C"] = m_IncreasePrice.ToString();
			BaseView.ShowNpcTalk(dialogue.id, BuYeJingManager.m_YunYanNpcId, BeginNpcBidTalk, dictionary);
		}
	}

	private void BeginNpcBidTalk()
	{
		if (m_NpcTotalBidRound > 0)
		{
			bool flag = false;
			if (auctionItemSlot.AuctionItem.m_Level < 4)
			{
				flag = true;
			}
			else if (!auctionItemSlot.IsFinalItem)
			{
				if (m_PlayerCallThreeInFirstRound || m_NpcTotalBidRound >= 2)
				{
					flag = true;
				}
			}
			else if ((m_PlayerCallThreeInFirstRound && m_NpcTotalBidRound >= 2) || m_NpcTotalBidRound >= 3)
			{
				flag = true;
			}
			if (flag)
			{
				NpcPassTalk();
				return;
			}
		}
		talkNpcList = Singleton<BuYeJingManager>.Instance.GetTalkNpcList();
		NpcBidTalk();
	}

	private void NpcBidTalk()
	{
		int index = UnityEngine.Random.Range(0, talkNpcList.Count);
		long guid = talkNpcList[index];
		talkNpcList.RemoveAt(index);
		Dialoguelist dialogue;
		if (!(WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity))
		{
			BaseView.OneItemAuctionFinished();
			if (Debuger.EnableLog)
			{
				Debuger.LogError("Auction Error: auction npc has been removed");
			}
		}
		else if (BaseView.CheckDialogueValid(out dialogue, Dialoguelist.AuctionDialogueGroup.NPC_BID, npcEntity.m_NpcPrototypeBase.modelid))
		{
			m_BidCount++;
			m_LastBidNpc = npcEntity;
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary["D"] = GetCurPrice().ToString();
			BaseView.ShowNpcTalk(dialogue.id, npcEntity.guid, OnNextNpcBidTalk, dictionary);
		}
	}

	private void OnNextNpcBidTalk()
	{
		if (talkNpcList.Count <= 0)
		{
			m_NpcTotalBidRound++;
			OnNpcBidTalkFinish();
		}
		else
		{
			RefreshMoenyText();
			NpcBidTalk();
		}
	}

	private void OnNpcBidTalkFinish()
	{
		RefreshMoenyText();
		TweenRectOperate(isShow: true);
	}

	private void NpcPassTalk()
	{
		if (BaseView.CheckDialogueValid(out var dialogue, Dialoguelist.AuctionDialogueGroup.NPC_PASS, m_LastBidNpc.m_NpcPrototypeBase.modelid))
		{
			BaseView.ShowNpcTalk(dialogue.id, m_LastBidNpc.guid, PlayerBidSuccess);
		}
	}

	private void PlayerExpelTalk()
	{
		if (BaseView.CheckDialogueValid(out var dialogue, Dialoguelist.AuctionDialogueGroup.PLAYER_EXPEL, 0, BaseView.OnAuctionFinish))
		{
			BaseView.ShowNpcTalk(dialogue.id, BuYeJingManager.m_YunYanNpcId, BaseView.OnAuctionFinish);
			ClosePanel();
		}
	}
}
