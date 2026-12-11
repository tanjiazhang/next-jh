using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class QuestViewTimePointItem : ScrollViewItem, ISelectHandler, IEventSystemHandler
{
	public Image m_TimeLineImage;

	public Image m_Icon;

	public Button m_IconBtn;

	public Image m_IconSelect;

	public Image m_IconFinised;

	public Image m_IconFinisedMask;

	public Image m_IconRuning;

	public RectTransform m_TopScrollView;

	public RectTransform m_TopContent;

	public RectTransform m_TopPrefab;

	public RectTransform m_TopDongTaiMiaoShuPrefab;

	public RectTransform m_DownScrollView;

	public RectTransform m_DownContent;

	public RectTransform m_DownPrefab;

	public RectTransform m_DownDongTaiMiaoShuPrefab;

	public RectTransform m_ButtonScrollViewUP;

	public RectTransform m_ButtonsContentUP;

	public RectTransform m_ButtonPrefabUP;

	public RectTransform m_NamePrefabUP;

	public RectTransform m_ButtonScrollViewDOWN;

	public RectTransform m_ButtonsContentDOWN;

	public RectTransform m_ButtonPrefabDOWN;

	public RectTransform m_NamePrefabDOWN;

	public Image m_StartIcon;

	public TextMeshProUGUI m_StartTimeText;

	public List<Sprite> m_Icons;

	public Sprite m_EntrustIconSprite;

	public Sprite m_XuanShangQuestIconSprite;

	public QuestLog _questLog;

	public EntrustInfo _EntrustInfo;

	public XuanShangQuest _XuanShangQuest;

	private List<RectTransform> m_CreatedMiaoShuItems = new List<RectTransform>();

	public override void GetComponent()
	{
		base.GetComponent();
		m_IconBtn.onClick.RemoveAllListeners();
		m_IconBtn.onClick.AddListener(OnClick);
		m_TopPrefab.SetActivate(active: false);
		m_TopDongTaiMiaoShuPrefab.SetActivate(active: false);
		m_DownPrefab.SetActivate(active: false);
		m_DownDongTaiMiaoShuPrefab.SetActivate(active: false);
		m_ButtonPrefabUP.SetActivate(active: false);
		m_NamePrefabUP.SetActivate(active: false);
		m_ButtonPrefabDOWN.SetActivate(active: false);
		m_NamePrefabDOWN.SetActivate(active: false);
	}

	public override void Reset()
	{
		base.Reset();
		QuestViewTimePointItemData data = GetData<QuestViewTimePointItemData>();
		if (data != null)
		{
			Selectable component = GetComponent<Selectable>();
			Navigation navigation = component.navigation;
			navigation.mode = Navigation.Mode.Horizontal;
			if (data.m_QuestLog != null)
			{
				SetData(data.m_QuestLog);
			}
			else if (data.m_EntrustInfo != null)
			{
				SetData(data.m_EntrustInfo);
			}
			else if (data.m_XuanShangQuest != null)
			{
				SetData(data.m_XuanShangQuest);
			}
			else if (data.m_TimeStr != null)
			{
				SetStartData(data.m_TimeStr);
				navigation.mode = Navigation.Mode.None;
			}
			component.navigation = navigation;
		}
	}

	private void OnClick()
	{
		QuestViewNew questViewNew = m_View as QuestViewNew;
		if (questViewNew != null)
		{
			questViewNew.OnQuestLogSelect(this);
		}
	}

	public void OnSelect(bool select)
	{
		m_IconSelect.SetActivate(select);
	}

	public void ClearData()
	{
		_EntrustInfo = null;
		_questLog = null;
	}

	public void SetData(EntrustInfo entrustInfo)
	{
		ClearData();
		_EntrustInfo = entrustInfo;
		m_Icon.SetActivate(active: true);
		m_TopScrollView.SetActivate(active: true);
		m_DownScrollView.SetActivate(active: true);
		m_StartIcon.SetActivate(active: false);
		m_StartTimeText.SetActivate(active: false);
		m_ButtonScrollViewUP.SetActivate(active: false);
		m_ButtonScrollViewDOWN.SetActivate(active: false);
		m_Icon.sprite = m_EntrustIconSprite;
		if (entrustInfo.m_FinishTime > 0.0)
		{
			m_IconFinised.SetActivate(active: true);
			m_IconFinisedMask.SetActivate(active: true);
			m_IconRuning.SetActivate(active: false);
		}
		else
		{
			m_IconFinised.SetActivate(active: false);
			m_IconFinisedMask.SetActivate(active: false);
			m_IconRuning.SetActivate(active: true);
		}
		foreach (RectTransform createdMiaoShuItem in m_CreatedMiaoShuItems)
		{
			if (createdMiaoShuItem != null)
			{
				UnityEngine.Object.Destroy(createdMiaoShuItem.gameObject);
			}
		}
		m_CreatedMiaoShuItems.Clear();
		if (m_ItemIndex % 2 == 0)
		{
			m_TopScrollView.SetActivate(active: true);
			m_DownScrollView.SetActivate(active: false);
			_ = m_TopPrefab;
			_ = m_TopContent;
		}
		else
		{
			m_TopScrollView.SetActivate(active: false);
			m_DownScrollView.SetActivate(active: true);
			_ = m_DownPrefab;
			_ = m_DownContent;
		}
		EntrustEventPrototype infoById = EntrustEventPrototype.GetInfoById(_EntrustInfo.m_EntrustId);
		if (infoById != null && !string.IsNullOrEmpty(Stringlang.GetStr(infoById.name)))
		{
			AddMiaoSuName(string.Format(LocalString.weituo3, _EntrustInfo.m_NpcName));
		}
		QuestViewNew questViewNew = m_View as QuestViewNew;
		if (questViewNew != null && questViewNew.m_CurrentSelectQuestLog != null)
		{
			m_IconSelect.SetActivate(questViewNew.m_CurrentSelectQuestLog._EntrustInfo == _EntrustInfo);
		}
		else
		{
			m_IconSelect.SetActivate(active: false);
		}
		if (m_ItemIndex == m_Grid.m_ItemCount - 1)
		{
			m_TimeLineImage.SetActivate(active: false);
		}
		else
		{
			m_TimeLineImage.SetActivate(active: true);
		}
	}

	public void SetData(QuestLog questLog)
	{
		ClearData();
		_questLog = questLog;
		m_Icon.SetActivate(active: true);
		m_TopScrollView.SetActivate(active: true);
		m_DownScrollView.SetActivate(active: true);
		m_StartIcon.SetActivate(active: false);
		m_StartTimeText.SetActivate(active: false);
		m_ButtonScrollViewUP.SetActivate(active: false);
		m_ButtonScrollViewDOWN.SetActivate(active: false);
		switch (questLog.m_questPro.questType)
		{
		case QUEST_TYPE.QUEST_TYPE_MAIN:
			m_Icon.sprite = m_Icons[0];
			break;
		case QUEST_TYPE.QUEST_TYPE_BRANCH:
			m_Icon.sprite = m_Icons[1];
			break;
		case QUEST_TYPE.QUEST_TYPE_QIYU:
			m_Icon.sprite = m_Icons[2];
			break;
		case QUEST_TYPE.QUEST_TYPE_XUANSHANGJIEMI:
			m_Icon.sprite = m_Icons[3];
			break;
		}
		if (questLog.m_QuestIsFinised)
		{
			m_IconFinised.SetActivate(active: true);
			m_IconFinisedMask.SetActivate(active: true);
			m_IconRuning.SetActivate(active: false);
		}
		else
		{
			m_IconFinised.SetActivate(active: false);
			m_IconFinisedMask.SetActivate(active: false);
			m_IconRuning.SetActivate(active: true);
		}
		foreach (RectTransform createdMiaoShuItem in m_CreatedMiaoShuItems)
		{
			if (createdMiaoShuItem != null)
			{
				UnityEngine.Object.Destroy(createdMiaoShuItem.gameObject);
			}
		}
		m_CreatedMiaoShuItems.Clear();
		RectTransform rectTransform = null;
		RectTransform rectTransform2 = null;
		bool flag = m_ItemIndex % 2 == 0;
		if (flag)
		{
			m_TopScrollView.SetActivate(active: true);
			m_DownScrollView.SetActivate(active: false);
			rectTransform = m_TopPrefab;
			rectTransform2 = m_TopContent;
		}
		else
		{
			m_TopScrollView.SetActivate(active: false);
			m_DownScrollView.SetActivate(active: true);
			rectTransform = m_DownPrefab;
			rectTransform2 = m_DownContent;
		}
		switch (_questLog.m_questPro.questType)
		{
		case QUEST_TYPE.QUEST_TYPE_QIYU:
		{
			string nameStr2 = QuestPrototype.GetNameStr(_questLog.m_questPro);
			if (!string.IsNullOrEmpty(nameStr2))
			{
				AddMiaoSuName(nameStr2);
			}
			break;
		}
		case QUEST_TYPE.QUEST_TYPE_XUANSHANGJIEMI:
		{
			string nameStr = QuestPrototype.GetNameStr(_questLog.m_questPro);
			if (!string.IsNullOrEmpty(nameStr))
			{
				AddMiaoSuName(nameStr);
			}
			AddMiaoSuBcutton(LocalString.investigate, delegate
			{
				OnDiaoChaClick();
			});
			break;
		}
		default:
		{
			List<ConditionPrototype> list = (from e in questLog.GetFinishGroupConditions()
				where e.IsActive()
				select e).ToList();
			if (flag)
			{
				foreach (ConditionPrototype item in list)
				{
					if (item.IsDynamicCond())
					{
						AddOneMiaoShuItem(m_TopDongTaiMiaoShuPrefab, rectTransform2, Stringlang.GetStr(item.desc));
					}
				}
				foreach (ConditionPrototype item2 in list)
				{
					if (!item2.IsDynamicCond())
					{
						AddOneMiaoShuItem(rectTransform, rectTransform2, Stringlang.GetStr(item2.desc));
					}
				}
				break;
			}
			foreach (ConditionPrototype item3 in list)
			{
				if (!item3.IsDynamicCond())
				{
					AddOneMiaoShuItem(rectTransform, rectTransform2, Stringlang.GetStr(item3.desc));
				}
			}
			foreach (ConditionPrototype item4 in list)
			{
				if (item4.IsDynamicCond())
				{
					AddOneMiaoShuItem(m_TopDongTaiMiaoShuPrefab, rectTransform2, Stringlang.GetStr(item4.desc));
				}
			}
			break;
		}
		}
		QuestViewNew questViewNew = m_View as QuestViewNew;
		if (questViewNew != null && questViewNew.m_CurrentSelectQuestLog != null)
		{
			m_IconSelect.SetActivate(questViewNew.m_CurrentSelectQuestLog._questLog == _questLog);
		}
		else
		{
			m_IconSelect.SetActivate(active: false);
		}
		if (m_ItemIndex == m_Grid.m_ItemCount - 1)
		{
			m_TimeLineImage.SetActivate(active: false);
		}
		else
		{
			m_TimeLineImage.SetActivate(active: true);
		}
	}

	public void SetData(XuanShangQuest xuanShangQuest)
	{
		ClearData();
		_XuanShangQuest = xuanShangQuest;
		m_Icon.SetActivate(active: true);
		m_TopScrollView.SetActivate(active: true);
		m_DownScrollView.SetActivate(active: true);
		m_StartIcon.SetActivate(active: false);
		m_StartTimeText.SetActivate(active: false);
		m_ButtonScrollViewUP.SetActivate(active: false);
		m_ButtonScrollViewDOWN.SetActivate(active: false);
		m_Icon.sprite = m_XuanShangQuestIconSprite;
		if (_XuanShangQuest.m_FinishTime > 0.0)
		{
			m_IconFinised.SetActivate(active: true);
			m_IconFinisedMask.SetActivate(active: true);
			m_IconRuning.SetActivate(active: false);
		}
		else
		{
			m_IconFinised.SetActivate(active: false);
			m_IconFinisedMask.SetActivate(active: false);
			m_IconRuning.SetActivate(active: true);
		}
		foreach (RectTransform createdMiaoShuItem in m_CreatedMiaoShuItems)
		{
			if (createdMiaoShuItem != null)
			{
				UnityEngine.Object.Destroy(createdMiaoShuItem.gameObject);
			}
		}
		m_CreatedMiaoShuItems.Clear();
		if (m_ItemIndex % 2 == 0)
		{
			m_TopScrollView.SetActivate(active: true);
			m_DownScrollView.SetActivate(active: false);
			_ = m_TopPrefab;
			_ = m_TopContent;
		}
		else
		{
			m_TopScrollView.SetActivate(active: false);
			m_DownScrollView.SetActivate(active: true);
			_ = m_DownPrefab;
			_ = m_DownContent;
		}
		QuestViewNew questViewNew = m_View as QuestViewNew;
		if (questViewNew != null && questViewNew.m_CurrentSelectQuestLog != null)
		{
			m_IconSelect.SetActivate(questViewNew.m_CurrentSelectQuestLog._XuanShangQuest == _XuanShangQuest);
		}
		else
		{
			m_IconSelect.SetActivate(active: false);
		}
		if (m_ItemIndex == m_Grid.m_ItemCount - 1)
		{
			m_TimeLineImage.SetActivate(active: false);
		}
		else
		{
			m_TimeLineImage.SetActivate(active: true);
		}
	}

	private void AddMiaoSuBcutton(string btnText, Action action)
	{
		RectTransform rectTransform = null;
		RectTransform rectTransform2 = null;
		if (m_ItemIndex % 2 == 0)
		{
			m_ButtonScrollViewUP.SetActivate(active: true);
			m_ButtonScrollViewDOWN.SetActivate(active: false);
			rectTransform = m_ButtonPrefabUP;
			rectTransform2 = m_ButtonsContentUP;
		}
		else
		{
			m_ButtonScrollViewUP.SetActivate(active: false);
			m_ButtonScrollViewDOWN.SetActivate(active: true);
			rectTransform = m_ButtonPrefabDOWN;
			rectTransform2 = m_ButtonsContentDOWN;
		}
		RectTransform rectTransform3 = UnityEngine.Object.Instantiate(rectTransform, rectTransform2);
		rectTransform3.SetActivate(active: true);
		rectTransform3.FindChildCustom<TextMeshProUGUI>("Text").SetLocalText(btnText);
		rectTransform3.GetComponentInChildren<Button>().onClick.RemoveAllListeners();
		rectTransform3.GetComponentInChildren<Button>().onClick.AddListener(delegate
		{
			action?.Invoke();
		});
		m_CreatedMiaoShuItems.Add(rectTransform3);
	}

	private void AddMiaoSuName(string nameText)
	{
		RectTransform rectTransform = null;
		RectTransform rectTransform2 = null;
		if (m_ItemIndex % 2 == 0)
		{
			m_ButtonScrollViewUP.SetActivate(active: true);
			m_ButtonScrollViewDOWN.SetActivate(active: false);
			rectTransform = m_NamePrefabUP;
			rectTransform2 = m_ButtonsContentUP;
		}
		else
		{
			m_ButtonScrollViewUP.SetActivate(active: false);
			m_ButtonScrollViewDOWN.SetActivate(active: true);
			rectTransform = m_NamePrefabDOWN;
			rectTransform2 = m_ButtonsContentDOWN;
		}
		RectTransform rectTransform3 = UnityEngine.Object.Instantiate(rectTransform, rectTransform2);
		rectTransform3.SetActivate(active: true);
		rectTransform3.FindChildCustom<TextMeshProUGUI>("NameText").SetLocalText(nameText);
		m_CreatedMiaoShuItems.Add(rectTransform3);
	}

	private void AddOneMiaoShuItem(RectTransform miaoshuPrefab, RectTransform parent, string desc)
	{
		RectTransform rectTransform = UnityEngine.Object.Instantiate(miaoshuPrefab, parent);
		rectTransform.SetActivate(active: true);
		TextMeshProUGUI textMeshProUGUI = rectTransform.FindChildCustom<TextMeshProUGUI>("Text");
		textMeshProUGUI.SetLocalText(DataManager.GetOrigStringLangByStr(desc));
		Vector3 vector = rectTransform.sizeDelta;
		vector.y = Mathf.Ceil(textMeshProUGUI.GetPreferredValues(textMeshProUGUI.text).x / textMeshProUGUI.rectTransform.rect.width) * textMeshProUGUI.GetPreferredValues().y + 22f;
		rectTransform.sizeDelta = vector;
		m_CreatedMiaoShuItems.Add(rectTransform);
	}

	public void SetStartData(string timeStr)
	{
		_questLog = null;
		m_Icon.SetActivate(active: false);
		m_TopScrollView.SetActivate(active: false);
		m_DownScrollView.SetActivate(active: false);
		m_StartIcon.SetActivate(active: true);
		m_StartTimeText.SetActivate(active: true);
		if (!m_StartTimeText.text.Equals(timeStr))
		{
			m_StartTimeText.SetLocalText(timeStr);
		}
		foreach (RectTransform createdMiaoShuItem in m_CreatedMiaoShuItems)
		{
			if (createdMiaoShuItem != null)
			{
				UnityEngine.Object.Destroy(createdMiaoShuItem.gameObject);
			}
		}
		m_CreatedMiaoShuItems.Clear();
		if (m_ItemIndex == m_Grid.m_ItemCount - 1)
		{
			m_TimeLineImage.SetActivate(active: false);
		}
		else
		{
			m_TimeLineImage.SetActivate(active: true);
		}
	}

	private void OnDiaoChaClick()
	{
		if (_questLog != null)
		{
			Singleton<XiaoxiManager>.Instance.OnXianshuoBtnClick();
			AudioController.PlayBtn("system_renwudian");
		}
	}

	public void OnSelect(BaseEventData eventData)
	{
		if (WorldManager.Instance.IsShouBingKeyboard)
		{
			OnClick();
		}
	}
}
