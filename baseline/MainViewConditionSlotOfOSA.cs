using System;
using DG.Tweening;
using Excalibur;
using SweetPotato;
using SweetPotato.Identity;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class MainViewConditionSlotOfOSA : MonoBehaviour
{
	public MainViewConditionItemData itemData;

	public TextMeshProUGUI textDesc;

	public GameObject gbLine;

	public Image m_ZuiZhongImg;

	public Sprite[] zuiZhongSprites;

	public Image m_Icon;

	public Sprite[] questIconSprites;

	public MainViewQuestListAdapter m_Adapter;

	public RectTransform viewport;

	public bool m_DoingDeleteAnim;

	private bool m_ZuiZhong;

	private float m_SizeY;

	private Sequence m_TweenSequence;

	private RectTransform m_rectTrans;

	private void Awake()
	{
		m_rectTrans = GetComponent<RectTransform>();
		m_SizeY = m_rectTrans.sizeDelta.y;
		PointerInOutComponnet orAddComponent = textDesc.GetOrAddComponent<PointerInOutComponnet>();
		orAddComponent.On_MouseIn = delegate
		{
			if (!AppGame.Instance.m_MobileTest || !(JoystickView.Instance != null) || !JoystickView.Instance.IsOperate)
			{
				QuestViewNew.CheckTextLink(textDesc);
			}
		};
		orAddComponent.On_MouseOut = delegate
		{
			CloseTip();
		};
	}

	private void OnDisable()
	{
		if (m_TweenSequence != null)
		{
			m_TweenSequence.Kill();
		}
		m_rectTrans.sizeDelta = new Vector2(m_rectTrans.sizeDelta.x, m_SizeY);
		m_rectTrans.localScale = Vector3.one;
	}

	public void DoDeleteAnim(Action callBack)
	{
		m_DoingDeleteAnim = true;
		if (m_Adapter != null)
		{
			Reset(m_Adapter);
		}
		m_TweenSequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(m_rectTrans.DOSizeDelta(new Vector2(m_rectTrans.sizeDelta.x, 0f), 1f))
			.Join(m_rectTrans.DOScaleY(0f, 1f))
			.OnComplete(delegate
			{
				m_DoingDeleteAnim = false;
				callBack?.Invoke();
			});
	}

	private void CloseTip()
	{
		CommonTipView commonTipView = FormManager.Instance.GetForm(FormType.FORM_TYPE_COMMON_TIP_VIEW) as CommonTipView;
		if (commonTipView != null)
		{
			commonTipView.m_TextMeshLinkTip.HideTip();
			commonTipView.HideQuestRewardItem();
		}
	}

	public void Reset(MainViewQuestListAdapter adapter)
	{
		m_Adapter = adapter;
		this.SetActivate(active: true);
		if (itemData != null)
		{
			OnResetRoutine();
		}
	}

	private void OnResetRoutine()
	{
		ColorUtility.TryParseHtmlString("#f0f0f0", out var color);
		textDesc.color = color;
		m_ZuiZhong = false;
		m_ZuiZhongImg.SetActivate(active: false);
		gbLine.SetActive(value: false);
		m_Icon.sprite = questIconSprites[0];
		if (itemData.condition != null)
		{
			textDesc.SetLocalText(Stringlang.GetStr(itemData.condition.desc));
			if (itemData.questLog != null)
			{
				textDesc.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = OnQuestLogClick;
				m_Icon.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = OnQuestLogClick;
				if (itemData.questLog.m_ZhuiZhongCondId == itemData.condition.id)
				{
					m_ZuiZhong = true;
					switch (itemData.questLog.m_questPro.questType)
					{
					case QUEST_TYPE.QUEST_TYPE_MAIN:
						m_ZuiZhongImg.sprite = zuiZhongSprites[0];
						break;
					case QUEST_TYPE.QUEST_TYPE_BRANCH:
						m_ZuiZhongImg.sprite = zuiZhongSprites[1];
						break;
					case QUEST_TYPE.QUEST_TYPE_MENPAI:
					case QUEST_TYPE.QUEST_TYPE_GUSHI:
						m_ZuiZhongImg.sprite = zuiZhongSprites[3];
						break;
					}
					m_ZuiZhongImg.SetActivate(active: true);
					m_Icon.sprite = questIconSprites[1];
				}
			}
			if (itemData.condition.IsAchievedIngoreScript())
			{
				gbLine.SetActive(value: true);
				ColorUtility.TryParseHtmlString("#777b7b", out color);
				textDesc.color = color;
			}
		}
		else if (itemData.questJieMi != null)
		{
			textDesc.SetLocalText(Stringlang.GetStr(itemData.questJieMi.nameId));
			textDesc.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
			{
				(HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.cantguide);
			};
		}
		else if (itemData.qiyuCondition != null)
		{
			textDesc.SetLocalText(itemData.qiyuCondition.desc1);
			textDesc.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
			{
				(HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.cantguide);
			};
		}
		else if (itemData.WeituoDialoguelist != null)
		{
			DataManager.m_ReplaceIStr = itemData.m_ReplaceIStr;
			DataManager.m_ReplaceEStr = itemData.m_ReplaceEStr;
			DataManager.m_ReplaceAStr = itemData.m_ReplaceAStr;
			DataManager.m_ReplaceNStr = itemData.m_ReplaceNStr;
			string str = Stringlang.GetStr(itemData.WeituoDialoguelist.id);
			textDesc.SetLocalText(DataManager.ParseString(null, DataManager.GetOrigStringLangByStr(str)));
			DataManager.m_ReplaceIStr = "";
			DataManager.m_ReplaceEStr = "";
			DataManager.m_ReplaceAStr = "";
			DataManager.m_ReplaceNStr = "";
			textDesc.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = OnWeiTuoDialogueClick;
			m_Icon.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = OnWeiTuoDialogueClick;
			if (itemData.m_EntrustInfo != null && itemData.m_EntrustInfo.m_EntrustManager != null && itemData.m_EntrustInfo.m_EntrustManager.m_IsZhiYing)
			{
				m_ZuiZhong = true;
				m_ZuiZhongImg.sprite = zuiZhongSprites[2];
				m_ZuiZhongImg.SetActivate(active: true);
				m_Icon.sprite = questIconSprites[1];
			}
		}
		else if (!string.IsNullOrEmpty(itemData.weituoStr))
		{
			textDesc.SetLocalText(itemData.weituoStr);
			textDesc.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = OnWeiTuoStrClick;
			m_Icon.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = OnWeiTuoStrClick;
			if (itemData.m_EntrustInfo != null && itemData.m_EntrustInfo.m_EntrustManager != null && itemData.m_EntrustInfo.m_EntrustManager.m_IsZhiYing)
			{
				m_ZuiZhong = true;
				m_ZuiZhongImg.sprite = zuiZhongSprites[2];
				m_ZuiZhongImg.SetActivate(active: true);
				m_Icon.sprite = questIconSprites[1];
			}
		}
		else if (!string.IsNullOrEmpty(itemData.xuanshangStr))
		{
			textDesc.SetLocalText(itemData.xuanshangStr);
			textDesc.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = OnXuanShangClick;
			m_Icon.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = OnXuanShangClick;
			if (itemData.m_XuanShangQuest != null && itemData.m_XuanShangQuest.m_IsZhiYing)
			{
				m_ZuiZhong = true;
				m_ZuiZhongImg.sprite = zuiZhongSprites[4];
				m_ZuiZhongImg.SetActivate(active: true);
				m_Icon.sprite = questIconSprites[1];
			}
		}
		else if (itemData.m_MapAreaEvent != null)
		{
			textDesc.SetLocalText(itemData.m_MapAreaEventStr);
			textDesc.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = OnMapAreaEventClick;
			m_Icon.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = OnMapAreaEventClick;
			if (itemData.m_MapAreaEvent != null && itemData.m_MapAreaEvent.m_IsZhiYing)
			{
				m_ZuiZhong = true;
				m_ZuiZhongImg.sprite = zuiZhongSprites[1];
				m_ZuiZhongImg.SetActivate(active: true);
				m_Icon.sprite = questIconSprites[1];
			}
		}
		RectTransform component = gbLine.GetComponent<RectTransform>();
		RectTransform component2 = GetComponent<RectTransform>();
		float y = textDesc.GetPreferredValues(textDesc.text, 365f, 0f).y;
		component2.sizeDelta = new Vector2(component2.sizeDelta.x, y);
		component2.localScale = Vector3.one;
		component.sizeDelta = new Vector2(textDesc.GetPreferredValues(textDesc.text, 365f, 0f).x, component.sizeDelta.y);
	}

	private void ClearAllZhiYing()
	{
		WorldManager.Instance.m_PlayerEntity.m_IsGuideToDaZuoPoint = false;
		WorldManager.Instance.m_PlayerEntity.m_Quest.ClearQuestZuiZhongCondId();
		Singleton<EntrustGlobalManager>.Instance.SetEntrustZhiYing(null);
		Singleton<XuanShangManager>.Instance.SetXuanShangQuestZhiYing(null);
		Singleton<MapAreaEventManager>.Instance.SetZhiYing(null);
		Singleton<XiangShi>.Instance?.CancelSelectClosestPoint();
	}

	private void NotifyZuiZhong()
	{
		MainViewQuestView componentInParent = GetComponentInParent<MainViewQuestView>();
		if (componentInParent != null)
		{
			componentInParent.OnZuiZhongCondition();
		}
	}

	public void OnZuiZhongCondition()
	{
		m_ZuiZhong = false;
		m_ZuiZhongImg.SetActivate(active: false);
		m_Icon.sprite = questIconSprites[0];
		if (itemData.condition != null)
		{
			if (itemData.questLog != null && itemData.questLog.m_ZhuiZhongCondId == itemData.condition.id)
			{
				m_ZuiZhong = true;
				switch (itemData.questLog.m_questPro.questType)
				{
				case QUEST_TYPE.QUEST_TYPE_MAIN:
					m_ZuiZhongImg.sprite = zuiZhongSprites[0];
					break;
				case QUEST_TYPE.QUEST_TYPE_BRANCH:
					m_ZuiZhongImg.sprite = zuiZhongSprites[1];
					break;
				case QUEST_TYPE.QUEST_TYPE_MENPAI:
				case QUEST_TYPE.QUEST_TYPE_GUSHI:
					m_ZuiZhongImg.sprite = zuiZhongSprites[3];
					break;
				}
				m_ZuiZhongImg.SetActivate(active: true);
				m_Icon.sprite = questIconSprites[1];
			}
		}
		else if (itemData.WeituoDialoguelist != null)
		{
			if (itemData.m_EntrustInfo != null && itemData.m_EntrustInfo.m_EntrustManager != null && itemData.m_EntrustInfo.m_EntrustManager.m_IsZhiYing)
			{
				m_ZuiZhong = true;
				m_ZuiZhongImg.sprite = zuiZhongSprites[2];
				m_ZuiZhongImg.SetActivate(active: true);
				m_Icon.sprite = questIconSprites[1];
			}
		}
		else if (!string.IsNullOrEmpty(itemData.weituoStr))
		{
			if (itemData.m_EntrustInfo != null && itemData.m_EntrustInfo.m_EntrustManager != null && itemData.m_EntrustInfo.m_EntrustManager.m_IsZhiYing)
			{
				m_ZuiZhong = true;
				m_ZuiZhongImg.sprite = zuiZhongSprites[2];
				m_ZuiZhongImg.SetActivate(active: true);
				m_Icon.sprite = questIconSprites[1];
			}
		}
		else if (!string.IsNullOrEmpty(itemData.xuanshangStr))
		{
			if (itemData.m_XuanShangQuest != null && itemData.m_XuanShangQuest.m_IsZhiYing)
			{
				m_ZuiZhong = true;
				m_ZuiZhongImg.sprite = zuiZhongSprites[4];
				m_ZuiZhongImg.SetActivate(active: true);
				m_Icon.sprite = questIconSprites[1];
			}
		}
		else if (itemData.m_MapAreaEvent != null && itemData.m_MapAreaEvent != null && itemData.m_MapAreaEvent.m_IsZhiYing)
		{
			m_ZuiZhong = true;
			m_ZuiZhongImg.sprite = zuiZhongSprites[1];
			m_ZuiZhongImg.SetActivate(active: true);
			m_Icon.sprite = questIconSprites[1];
		}
	}

	private void OnQuestLogClick(PointerEventData eventData)
	{
		if (itemData.questLog == null)
		{
			return;
		}
		ConditionPrototype infoById = ConditionPrototype.GetInfoById(itemData.condition.id);
		if ((infoById != null && infoById.type == conditiontype.qiyuCondition && infoById.sourcePos == Vector3.zero) || infoById.type == conditiontype.CheckUnitJingJie || infoById.type == conditiontype.CheckPlayerMakeItem)
		{
			(HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.cantguide);
			return;
		}
		ClearAllZhiYing();
		WorldManager.Instance.m_PlayerEntity.m_Quest.SetQuestZuiZhongCondId(itemData.questLog, itemData.condition.id);
		WorldManager.Instance.m_PlayerEntity.m_Quest.FollowMain = itemData.questLog.m_questPro.questType;
		if (m_Adapter != null)
		{
			m_Adapter.UpdateUI();
		}
		else if (!m_ZuiZhong)
		{
			NotifyZuiZhong();
		}
	}

	private void OnWeiTuoDialogueClick(PointerEventData eventData)
	{
		if (itemData.m_EntrustInfo != null && itemData.m_EntrustInfo.m_EntrustManager != null && itemData.m_EntrustInfo.m_EntrustManager.GetZhiYingTargetPos(out var _))
		{
			ClearAllZhiYing();
			Singleton<EntrustGlobalManager>.Instance.SetEntrustZhiYing(itemData.m_EntrustInfo.m_EntrustManager);
			if (m_Adapter != null)
			{
				m_Adapter.UpdateUI();
			}
			else if (!m_ZuiZhong)
			{
				NotifyZuiZhong();
			}
		}
		else
		{
			(HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.cantguide);
		}
	}

	private void OnWeiTuoStrClick(PointerEventData eventData)
	{
		if (itemData.m_EntrustInfo != null && itemData.m_EntrustInfo.m_EntrustManager != null)
		{
			Vector3 targetPos;
			if (MenPaiEntrustPrototype.CheckMenPaiEntrust(itemData.m_EntrustInfo.m_EntrustId) && itemData.m_EntrustInfo.m_CanFinish)
			{
				(MainUILayer.Instance.FindOrElsePushForm(FormType.MenPaiView, "MenPaiView") as MenPaiView).OnOpen(BuildType.宗门考核);
				CommonTipView.Instance?.HideQuestRewardItem();
			}
			else if (itemData.m_EntrustInfo.m_EntrustManager.GetZhiYingTargetPos(out targetPos))
			{
				ClearAllZhiYing();
				Singleton<EntrustGlobalManager>.Instance.SetEntrustZhiYing(itemData.m_EntrustInfo.m_EntrustManager);
			}
			if (m_Adapter != null)
			{
				m_Adapter.UpdateUI();
			}
			else if (!m_ZuiZhong)
			{
				NotifyZuiZhong();
			}
		}
		else
		{
			(HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.cantguide);
		}
	}

	private void OnXuanShangClick(PointerEventData eventData)
	{
		if (itemData.m_XuanShangQuest != null && itemData.m_XuanShangQuest.GetZhiYingTargetPos(out var _))
		{
			ClearAllZhiYing();
			Singleton<XuanShangManager>.Instance.SetXuanShangQuestZhiYing(itemData.m_XuanShangQuest);
			if (m_Adapter != null)
			{
				m_Adapter.UpdateUI();
			}
			else if (!m_ZuiZhong)
			{
				NotifyZuiZhong();
			}
		}
		else
		{
			(HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.cantguide);
		}
	}

	private void OnMapAreaEventClick(PointerEventData eventData)
	{
		if (itemData.m_MapAreaEvent != null && itemData.m_MapAreaEvent.Prototype != null)
		{
			ClearAllZhiYing();
			Singleton<MapAreaEventManager>.Instance.SetZhiYing(itemData.m_MapAreaEvent);
			if (m_Adapter != null)
			{
				m_Adapter.UpdateUI();
			}
			else if (!m_ZuiZhong)
			{
				NotifyZuiZhong();
			}
		}
	}
}
