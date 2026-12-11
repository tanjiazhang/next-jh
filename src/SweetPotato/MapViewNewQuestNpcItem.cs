using System;
using System.Collections.Generic;
using DG.Tweening;
using Excalibur;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class MapViewNewQuestNpcItem : MonoBehaviour
{
	public TextMeshProUGUI m_TitleText;

	public RectTransform m_ConditionLayout;

	public RectTransform m_ConditionItemPrefab;

	public List<Sprite> m_ConditionBG = new List<Sprite>();

	private List<RectTransform> m_CreatedConditionItems = new List<RectTransform>();

	public object m_Data;

	private Dictionary<RectTransform, Vector2> m_MapNpcCursorTransOriginScale = new Dictionary<RectTransform, Vector2>();

	private bool LaoBanZhenTaMaShaBi = true;

	private bool ZheGeJianMianWoGaiLe4CiLeZhenDeShaBiHuoGaiBeiPianQian;

	private void Awake()
	{
		m_ConditionItemPrefab.SetActivate(active: false);
	}

	private void Update()
	{
	}

	public void SetData(object data)
	{
		m_Data = data;
		ResetUI();
	}

	public void ResetUI()
	{
		m_CreatedConditionItems.ClearListGameObject();
		if (m_Data == null)
		{
			this.SetActivate(active: false);
			return;
		}
		if (m_Data is QuestLog)
		{
			ResetUIQuestLog();
		}
		if (m_Data is XuanShangQuest)
		{
			ResetUIXuanShangQuest();
		}
		if (m_Data is EntrustInfo)
		{
			ResetUIEntrustInfo();
		}
		if (m_Data is MapViewNewQuestNpcItemNpcData)
		{
			ResetUINpcController();
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_ConditionLayout);
		CanvasGroup canvasGroup = base.transform.GetOrAddComponent<CanvasGroup>();
		canvasGroup.alpha = 0f;
		AppGame.Instance.WaitFrameDo(2, delegate
		{
			if ((bool)canvasGroup)
			{
				canvasGroup.DOFade(1f, 0.5f).SetUpdate(isIndependentUpdate: true);
			}
		});
	}

	private void ResetUIQuestLog()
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
		foreach (ConditionPrototype conItem in questLog.GetFinishGroupConditions())
		{
			if (!conItem.IsActiveIgnoreScript() || !conItem.IsCanShow() || conItem.IsAchievedIngoreScript())
			{
				continue;
			}
			RectTransform rectTransform = CreatedOneConditionItem();
			Image ConditionItemBg = rectTransform.GetComponent<Image>();
			TextMeshProUGUI textMeshProUGUI = rectTransform.GetComponentInChildren<TextMeshProUGUI>();
			textMeshProUGUI.SetLocalText(Stringlang.GetStr(conItem.desc));
			Color color2 = textMeshProUGUI.color;
			SetConditionItemMouseEvent(rectTransform, delegate
			{
				ConditionItemBg.sprite = m_ConditionBG[1];
				ColorUtility.TryParseHtmlString("#141313", out color2);
				textMeshProUGUI.color = color2;
			}, delegate
			{
				ConditionItemBg.sprite = m_ConditionBG[0];
				ColorUtility.TryParseHtmlString("#f0f0f0", out color2);
				textMeshProUGUI.color = color2;
			}, delegate
			{
				Vector3 targetPos = conItem.GetTargetPos();
				if (targetPos.magnitude != 0f)
				{
					MapViewNew.Instance.SetShowWorldPos2(targetPos, smooth: true);
				}
				else
				{
					(HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.cantguide2);
				}
			});
		}
	}

	private void ResetUIXuanShangQuest()
	{
		if (!(m_Data is XuanShangQuest xuanShangQuest))
		{
			this.SetActivate(active: false);
			return;
		}
		TextMeshProUGUI titleText = m_TitleText;
		XuanShangQuest _XuanShangQuest = xuanShangQuest;
		string text = "";
		text = Singleton<SectSystem>.Instance.GetEntitySectName(_XuanShangQuest.m_NpcId);
		string arg = "";
		if (_XuanShangQuest.m_CurrentXuanShangLevel >= 0 && _XuanShangQuest.m_CurrentXuanShangLevel < LocalStringArray.m_StarStr.Length)
		{
			arg = LocalStringArray.m_StarStr[_XuanShangQuest.m_CurrentXuanShangLevel];
		}
		titleText.SetLocalText(string.Format(LocalString.level3, text, arg, LocalString.xuanshang));
		if (!string.IsNullOrEmpty(_XuanShangQuest.Prototype.GetCustomShowName()))
		{
			titleText.SetLocalText(_XuanShangQuest.Prototype.GetCustomShowName());
		}
		ColorUtility.TryParseHtmlString("#F39C12", out var color);
		titleText.color = color;
		string muBiaoDes = _XuanShangQuest.GetMuBiaoDes();
		if (string.IsNullOrEmpty(muBiaoDes))
		{
			return;
		}
		RectTransform rectTransform = CreatedOneConditionItem();
		Image ConditionItemBg = rectTransform.GetComponent<Image>();
		TextMeshProUGUI textMeshProUGUI = rectTransform.GetComponentInChildren<TextMeshProUGUI>();
		textMeshProUGUI.SetLocalText(muBiaoDes);
		color = textMeshProUGUI.color;
		SetConditionItemMouseEvent(rectTransform, delegate
		{
			ConditionItemBg.sprite = m_ConditionBG[1];
			ColorUtility.TryParseHtmlString("#141313", out color);
			textMeshProUGUI.color = color;
		}, delegate
		{
			ConditionItemBg.sprite = m_ConditionBG[0];
			ColorUtility.TryParseHtmlString("#f0f0f0", out color);
			textMeshProUGUI.color = color;
		}, delegate
		{
			Vector3 targetPos = Vector3.zero;
			_XuanShangQuest.GetZhiYingTargetPos(out targetPos);
			if (targetPos.magnitude != 0f)
			{
				MapViewNew.Instance.SetShowWorldPos2(targetPos, smooth: true);
			}
			else
			{
				(HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.cantguide2);
			}
		});
	}

	private void ResetUIEntrustInfo()
	{
		EntrustInfo entrustInfo = m_Data as EntrustInfo;
		if (entrustInfo.m_EntrustManager == null)
		{
			this.SetActivate(active: false);
			return;
		}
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
		ColorUtility.TryParseHtmlString("#50bae6", out var color);
		titleText.color = color;
		string muBiaoDes = EntrustManager.GetMuBiaoDes(entrustInfo);
		if (string.IsNullOrEmpty(muBiaoDes))
		{
			return;
		}
		RectTransform rectTransform = CreatedOneConditionItem();
		Image ConditionItemBg = rectTransform.GetComponent<Image>();
		TextMeshProUGUI textMeshProUGUI = rectTransform.GetComponentInChildren<TextMeshProUGUI>();
		textMeshProUGUI.SetLocalText(muBiaoDes);
		color = textMeshProUGUI.color;
		SetConditionItemMouseEvent(rectTransform, delegate
		{
			ConditionItemBg.sprite = m_ConditionBG[1];
			ColorUtility.TryParseHtmlString("#141313", out color);
			textMeshProUGUI.color = color;
		}, delegate
		{
			ConditionItemBg.sprite = m_ConditionBG[0];
			ColorUtility.TryParseHtmlString("#f0f0f0", out color);
			textMeshProUGUI.color = color;
		}, delegate
		{
			Vector3 targetPos = Vector3.zero;
			entrustInfo.m_EntrustManager.GetZhiYingTargetPos(out targetPos);
			if (targetPos.magnitude != 0f)
			{
				MapViewNew.Instance.SetShowWorldPos2(targetPos, smooth: true);
			}
			else
			{
				(HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.cantguide2);
			}
		});
	}

	private void ResetUINpcController()
	{
		MapViewNewQuestNpcItemNpcData mapViewNewQuestNpcItemNpcData = m_Data as MapViewNewQuestNpcItemNpcData;
		m_TitleText.SetLocalText(mapViewNewQuestNpcItemNpcData.m_Title);
		foreach (NpcController npcController in mapViewNewQuestNpcItemNpcData.m_Npcs)
		{
			RectTransform rectTransform = CreatedOneConditionItem();
			Image ConditionItemBg = rectTransform.GetComponent<Image>();
			TextMeshProUGUI textMeshProUGUI = rectTransform.GetComponentInChildren<TextMeshProUGUI>();
			if (npcController.m_NpcEntity.titleId == 0L)
			{
				textMeshProUGUI.SetLocalText(npcController.m_NpcEntity.GetNpcName());
			}
			else
			{
				textMeshProUGUI.SetLocalText(npcController.m_NpcEntity.GetNpcName() + "[" + Stringlang.GetStr(npcController.m_NpcEntity.titleId) + "]");
			}
			Color color;
			SetConditionItemMouseEvent(rectTransform, delegate
			{
				ConditionItemBg.sprite = m_ConditionBG[1];
				ColorUtility.TryParseHtmlString("#141313", out color);
				textMeshProUGUI.color = color;
			}, delegate
			{
				ConditionItemBg.sprite = m_ConditionBG[0];
				ColorUtility.TryParseHtmlString("#f0f0f0", out color);
				textMeshProUGUI.color = color;
			}, delegate
			{
				RectTransform rectTransform2 = null;
				Vector3 position = npcController.Position;
				if (position.magnitude != 0f)
				{
					MapViewNew.Instance.SetShowWorldPos2(position, smooth: true);
					if (MapViewNew.Instance.m_MapNpcCursorTrans.ContainsKey(npcController.guid))
					{
						rectTransform2 = MapViewNew.Instance.m_MapNpcCursorTrans[npcController.guid];
						Vector2 vector = rectTransform2.localScale;
						if (!m_MapNpcCursorTransOriginScale.ContainsKey(rectTransform2))
						{
							m_MapNpcCursorTransOriginScale[rectTransform2] = rectTransform2.localScale;
						}
						vector = m_MapNpcCursorTransOriginScale[rectTransform2];
						DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(rectTransform2.DOScale(vector * 2f, 0.25f))
							.Append(rectTransform2.DOScale(vector, 0.25f));
					}
				}
				else
				{
					(HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.cantguide2);
				}
			});
		}
	}

	private RectTransform CreatedOneConditionItem()
	{
		RectTransform rectTransform = UnityEngine.Object.Instantiate(m_ConditionItemPrefab, m_ConditionLayout);
		rectTransform.SetActivate(active: true);
		m_CreatedConditionItems.Add(rectTransform);
		return rectTransform;
	}

	private void SetConditionItemMouseEvent(RectTransform ConditionItem, Action mouseIn, Action mouseOut, Action mouseClick)
	{
		PointerInOutClickComponnet orAddComponent = ConditionItem.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = delegate
		{
			mouseIn?.Invoke();
		};
		orAddComponent.On_MouseOut = delegate
		{
			mouseOut?.Invoke();
		};
		orAddComponent.On_MouseClick = delegate
		{
			mouseClick?.Invoke();
		};
	}
}
