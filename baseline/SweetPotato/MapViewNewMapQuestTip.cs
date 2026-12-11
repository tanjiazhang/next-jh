using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class MapViewNewMapQuestTip : MonoBehaviour
{
	private CanvasScaler canvasScaler;

	private RectTransform _rectTransform;

	private CanvasGroup _canvasGroup;

	private object m_Data;

	public TextMeshProUGUI m_TitleText;

	public TextMeshProUGUI m_ConditionPrefab;

	private List<RectTransform> m_CreatedConditionPrefab = new List<RectTransform>();

	private void Awake()
	{
		_canvasGroup = this.GetOrAddComponent<CanvasGroup>();
		_rectTransform = GetComponent<RectTransform>();
		canvasScaler = base.transform.GetComponentInParent<CanvasScaler>();
		m_ConditionPrefab.SetActivate(active: false);
	}

	private void LateUpdate()
	{
		if (base.gameObject.activeSelf)
		{
			SetMouseFollow();
		}
	}

	public void Show()
	{
		this.SetActivate(active: true);
		SetMouseFollow();
		StartCoroutine(WaitToSetAlpha());
	}

	private IEnumerator WaitToSetAlpha()
	{
		yield return null;
		_canvasGroup = this.GetOrAddComponent<CanvasGroup>();
		if ((bool)_canvasGroup)
		{
			_canvasGroup.alpha = 1f;
		}
	}

	public void Hide()
	{
		m_Data = null;
		_canvasGroup = this.GetOrAddComponent<CanvasGroup>();
		if ((bool)_canvasGroup)
		{
			_canvasGroup.alpha = 0f;
		}
		this.SetActivate(active: false);
	}

	public void SetData(object data)
	{
		m_Data = data;
		RefreshUI();
	}

	public void RefreshUI()
	{
		foreach (RectTransform item in m_CreatedConditionPrefab)
		{
			item.SetActivate(active: false);
		}
		if (m_Data is QuestLog)
		{
			QuestLog questLog = m_Data as QuestLog;
			m_TitleText.SetLocalText(QuestPrototype.GetNameStr(questLog.m_questPro));
			ColorUtility.TryParseHtmlString("#ffd145", out var color);
			m_TitleText.color = color;
			if (questLog.m_questPro.questType == QUEST_TYPE.QUEST_TYPE_MAIN)
			{
				ColorUtility.TryParseHtmlString("#ffd145", out color);
				m_TitleText.color = color;
			}
			else if (questLog.m_questPro.questType == QUEST_TYPE.QUEST_TYPE_BRANCH)
			{
				ColorUtility.TryParseHtmlString("#87fc2e", out color);
				m_TitleText.color = color;
			}
			foreach (ConditionPrototype finishGroupCondition in questLog.GetFinishGroupConditions())
			{
				if (finishGroupCondition.IsActiveIgnoreScript() && finishGroupCondition.IsCanShow() && !finishGroupCondition.IsAchievedIngoreScript())
				{
					RectTransform rectTransform = CreatedOneConditionItem();
					rectTransform.GetComponent<Image>();
					rectTransform.GetComponent<TextMeshProUGUI>().SetLocalText(Stringlang.GetStr(finishGroupCondition.desc));
				}
			}
		}
		else if (m_Data is EntrustManager)
		{
			EntrustInfo entrustInfo = Singleton<EntrustGlobalManager>.Instance.EntrstManagerToEntrustInfo(m_Data as EntrustManager);
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(entrustInfo.m_NpcId) as NpcEntity;
			EntrustEventPrototype infoById = EntrustEventPrototype.GetInfoById(entrustInfo.m_EntrustId);
			string text = "";
			text = ((npcEntity == null) ? entrustInfo.m_NpcName : npcEntity.GetNpcName());
			TextMeshProUGUI titleText = m_TitleText;
			titleText.SetLocalText(string.Format(LocalString.weituo3, text));
			if (!string.IsNullOrEmpty(infoById.GetCustomShowName()))
			{
				titleText.SetLocalText($"{infoById.GetCustomShowName()}");
			}
			ColorUtility.TryParseHtmlString("#50bae6", out var color2);
			titleText.color = color2;
			string muBiaoDes = EntrustManager.GetMuBiaoDes(entrustInfo);
			if (!string.IsNullOrEmpty(muBiaoDes))
			{
				RectTransform rectTransform2 = CreatedOneConditionItem();
				rectTransform2.GetComponent<Image>();
				TextMeshProUGUI component = rectTransform2.GetComponent<TextMeshProUGUI>();
				component.SetLocalText(muBiaoDes);
				color2 = component.color;
			}
		}
		else if (m_Data is XuanShangQuest)
		{
			if (!(m_Data is XuanShangQuest xuanShangQuest))
			{
				this.SetActivate(active: false);
				return;
			}
			TextMeshProUGUI titleText2 = m_TitleText;
			XuanShangQuest xuanShangQuest2 = xuanShangQuest;
			string text2 = "";
			text2 = Singleton<SectSystem>.Instance.GetEntitySectName(xuanShangQuest2.m_NpcId);
			string arg = "";
			if (xuanShangQuest2.m_CurrentXuanShangLevel >= 0 && xuanShangQuest2.m_CurrentXuanShangLevel < LocalStringArray.m_StarStr.Length)
			{
				arg = LocalStringArray.m_StarStr[xuanShangQuest2.m_CurrentXuanShangLevel];
			}
			titleText2.SetLocalText(string.Format(LocalString.level3, text2, arg, LocalString.xuanshang));
			if (!string.IsNullOrEmpty(xuanShangQuest2.Prototype.GetCustomShowName()))
			{
				titleText2.SetLocalText(xuanShangQuest2.Prototype.GetCustomShowName());
			}
			ColorUtility.TryParseHtmlString("#F39C12", out var color3);
			titleText2.color = color3;
			string muBiaoDes2 = xuanShangQuest2.GetMuBiaoDes();
			if (!string.IsNullOrEmpty(muBiaoDes2))
			{
				RectTransform rectTransform3 = CreatedOneConditionItem();
				rectTransform3.GetComponent<Image>();
				TextMeshProUGUI componentInChildren = rectTransform3.GetComponentInChildren<TextMeshProUGUI>();
				componentInChildren.SetLocalText(muBiaoDes2);
				color3 = componentInChildren.color;
			}
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(_rectTransform);
	}

	private RectTransform CreatedOneConditionItem()
	{
		RectTransform rectTransform = m_CreatedConditionPrefab.Where((RectTransform e) => !e.gameObject.activeSelf).FirstOrDefault();
		if (rectTransform == null)
		{
			rectTransform = Object.Instantiate(m_ConditionPrefab, m_ConditionPrefab.transform.parent).GetComponent<RectTransform>();
			m_CreatedConditionPrefab.Add(rectTransform);
		}
		rectTransform.SetActivate(active: true);
		return rectTransform;
	}

	private void SetMouseFollow()
	{
		RectTransform component = MapViewNew.Instance.GetComponent<RectTransform>();
		Vector2 screenPoint = Input.mousePosition;
		_ = component.sizeDelta;
		AppGame.ScreenPointToLocalPointInRectangle(component, screenPoint, out var localPoint);
		_rectTransform.anchoredPosition = localPoint;
		Tools.SetUIInScreen(_rectTransform);
	}
}
