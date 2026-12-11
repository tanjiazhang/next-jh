using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class JieMiQuestViewNew : Form
{
	[Serializable]
	public struct ToggleState
	{
		public GameObject select;

		public GameObject unselect;
	}

	public static JieMiQuestViewNew Instance;

	public RectTransform m_BgMask;

	public Button m_CloseBtn;

	public RectTransform m_QuestListPanel;

	public RectTransform m_TuiLiPanel;

	public Toggle m_Toggleyipojie;

	public Toggle m_Togglejinxingzhong;

	public RectTransform m_QuestListContent;

	public RectTransform m_QuestListContentItemPrefab;

	public TextMeshProUGUI m_QuestNameText;

	public TextMeshProUGUI m_QuestDesText;

	public ScrollRect m_ZhengCiScrollRect;

	public RectTransform m_JianTouZhengCiZuo;

	public RectTransform m_JianTouZhengCiYou;

	public RectTransform m_ZhengCiListContent;

	public RectTransform m_ZhengCiListContentItemPrefab;

	private List<JieMiQuestViewNew_ZhengCiItem> m_CreatedZhengCiItems = new List<JieMiQuestViewNew_ZhengCiItem>();

	public ScrollRect m_XianShuoScrollRect;

	public RectTransform m_JianTouXianShuoZuo;

	public RectTransform m_JianTouXianShuoYou;

	public RectTransform m_XianShuoListContent;

	public RectTransform m_XianShuoListContentItemPrefab;

	private List<JieMiQuestViewNew_XianShuoItem> m_CreatedXianShuoItems = new List<JieMiQuestViewNew_XianShuoItem>();

	public Button m_JingXingZhongJinRuTuiLiBtn;

	public Button m_YiPoJieJinRuTuiLiBtn;

	public RectTransform m_Tips;

	public JieMiQuestViewNew_TuiLiPanel m_JieMiQuestViewNew_TuiLiPanel;

	public RectTransform m_YiPoJiePart;

	public RectTransform m_JingXingZhongPart;

	public XYindao _XYindao;

	public ToggleState[] toggleStates;

	private PlayerQuest mPlayerQuest;

	private List<RectTransform> m_CreatedListItem = new List<RectTransform>();

	private QuestLog m_SelectQuestLog;

	private JieMiQuestViewNew_XianShuoItem m_SelectedXianShuoItem;

	private PlayerEntity mPlayerEntity => WorldManager.Instance.m_PlayerEntity;

	protected override void Awake()
	{
		base.Awake();
		Instance = this;
		mPlayerQuest = mPlayerEntity.m_Quest;
		m_CloseBtn.onClick.AddListener(OnCloseClick);
		m_JingXingZhongJinRuTuiLiBtn.onClick.AddListener(OnJinRuTuiLiBtnClick);
		m_YiPoJieJinRuTuiLiBtn.onClick.AddListener(OnJinRuTuiLiBtnClick);
		JieMiQuestViewNew_TuiLiPanel jieMiQuestViewNew_TuiLiPanel = m_JieMiQuestViewNew_TuiLiPanel;
		jieMiQuestViewNew_TuiLiPanel.m_OnTuiLiFinish = (Action)Delegate.Combine(jieMiQuestViewNew_TuiLiPanel.m_OnTuiLiFinish, new Action(OnTuiLiFinish));
		m_QuestListContentItemPrefab.SetActivate(active: false);
		m_ZhengCiListContentItemPrefab.SetActivate(active: false);
		m_XianShuoListContentItemPrefab.SetActivate(active: false);
		m_Toggleyipojie.onValueChanged.AddListener(delegate(bool ison)
		{
			if (ison)
			{
				RefreshQuestList(isFinished: true);
			}
		});
		m_Togglejinxingzhong.onValueChanged.AddListener(delegate(bool ison)
		{
			if (ison)
			{
				RefreshQuestList(isFinished: false);
			}
		});
		m_QuestListPanel.SetActivate(active: true);
		m_TuiLiPanel.SetActivate(active: false);
		if (_XYindao.CheckUseYinDao())
		{
			_XYindao.SetActivate(active: true);
			_XYindao.StartYingDao();
		}
		ToggleState[] array = toggleStates;
		for (int num = 0; num < array.Length; num++)
		{
			ToggleState toggleState = array[num];
			toggleState.select.SetActivate(active: false);
			toggleState.unselect.SetActivate(active: true);
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		m_Toggleyipojie.isOn = false;
		m_Togglejinxingzhong.isOn = true;
		CameraControllerNew.Instance.SceneHide(isHide: true);
	}

	protected override void OnClose()
	{
		base.OnClose();
		CameraControllerNew.Instance.SceneHide(isHide: false);
	}

	protected override void Update()
	{
		base.Update();
		RectTransform content = m_ZhengCiScrollRect.content;
		RectTransform viewport = m_ZhengCiScrollRect.viewport;
		_ = content.sizeDelta;
		_ = viewport.rect.size;
		if (content.rect.size.x > viewport.rect.size.x)
		{
			if (m_ZhengCiScrollRect.normalizedPosition.x <= 0f)
			{
				m_JianTouZhengCiZuo.SetActivate(active: false);
				m_JianTouZhengCiYou.SetActivate(active: true);
			}
			else if (m_ZhengCiScrollRect.normalizedPosition.x >= 0f)
			{
				m_JianTouZhengCiZuo.SetActivate(active: true);
				m_JianTouZhengCiYou.SetActivate(active: false);
			}
			else if (m_CreatedZhengCiItems.Count <= 0)
			{
				m_JianTouZhengCiZuo.SetActivate(active: false);
				m_JianTouZhengCiYou.SetActivate(active: false);
			}
			else
			{
				m_JianTouZhengCiZuo.SetActivate(active: true);
				m_JianTouZhengCiYou.SetActivate(active: true);
			}
		}
		RectTransform content2 = m_XianShuoScrollRect.content;
		RectTransform viewport2 = m_XianShuoScrollRect.viewport;
		if (content2.sizeDelta.x > viewport2.rect.size.x)
		{
			if (m_XianShuoScrollRect.normalizedPosition.x <= 0f)
			{
				m_JianTouXianShuoZuo.SetActivate(active: false);
				m_JianTouXianShuoYou.SetActivate(active: true);
			}
			else if (m_XianShuoScrollRect.normalizedPosition.x >= 0f)
			{
				m_JianTouXianShuoZuo.SetActivate(active: true);
				m_JianTouXianShuoYou.SetActivate(active: false);
			}
			else if (m_CreatedXianShuoItems.Count <= 0)
			{
				m_JianTouXianShuoZuo.SetActivate(active: false);
				m_JianTouXianShuoYou.SetActivate(active: false);
			}
			else
			{
				m_JianTouXianShuoZuo.SetActivate(active: true);
				m_JianTouXianShuoYou.SetActivate(active: true);
			}
		}
		if (m_CreatedZhengCiItems.Count <= 0)
		{
			m_JianTouZhengCiZuo.SetActivate(active: false);
			m_JianTouZhengCiYou.SetActivate(active: false);
		}
		if (m_CreatedXianShuoItems.Count <= 0)
		{
			m_JianTouXianShuoZuo.SetActivate(active: false);
			m_JianTouXianShuoYou.SetActivate(active: false);
		}
		m_DisableEscClose = false;
	}

	public void ShowFinishedQuestList()
	{
		m_Toggleyipojie.SetIsOnWithoutNotify(value: true);
		m_Togglejinxingzhong.SetIsOnWithoutNotify(value: false);
		RefreshQuestList(isFinished: true);
	}

	public void RefreshCurrentQuestList()
	{
		if (m_Toggleyipojie.isOn)
		{
			RefreshQuestList(isFinished: true);
		}
		else if (m_Togglejinxingzhong.isOn)
		{
			RefreshQuestList(isFinished: false);
		}
	}

	public void RefreshQuestList(bool isFinished)
	{
		List<QuestLog> list = new List<QuestLog>();
		list = ((!isFinished) ? (from e in mPlayerQuest.GetXuanshangJiemiQuestLogs()
			where !e.m_QuestIsFinised
			select e).ToList() : (from e in mPlayerQuest.GetFinishQuestLogByType(QUEST_TYPE.QUEST_TYPE_XUANSHANGJIEMI)
			select (e)).ToList());
		while (list.Count > m_CreatedListItem.Count)
		{
			RectTransform rectTransform = UnityEngine.Object.Instantiate(m_QuestListContentItemPrefab, m_QuestListContent);
			rectTransform.SetActivate(active: false);
			m_CreatedListItem.Add(rectTransform);
		}
		list.Sort((QuestLog a, QuestLog b) => (!(a.m_acceptTimeSecond > b.m_acceptTimeSecond)) ? 1 : (-1));
		for (int num = 0; num < list.Count; num++)
		{
			QuestLog questLog = list[num];
			RectTransform rectTransform2 = m_CreatedListItem[num];
			rectTransform2.SetActivate(active: true);
			Button orAddComponent = rectTransform2.GetOrAddComponent<Button>();
			rectTransform2.FindChildCustom<TextMeshProUGUI>("Title").SetLocalText(QuestPrototype.GetNameStr(questLog.m_questPro));
			orAddComponent.onClick.RemoveAllListeners();
			orAddComponent.onClick.AddListener(delegate
			{
				OnQuestLogSelect(rectTransform2, questLog);
			});
		}
		for (int num2 = list.Count; num2 < m_CreatedListItem.Count; num2++)
		{
			m_CreatedListItem[num2].SetActivate(active: false);
		}
		if (list.Count > 0)
		{
			m_CreatedListItem.First().GetOrAddComponent<Button>().onClick.Invoke();
			m_JingXingZhongJinRuTuiLiBtn.interactable = true;
		}
		else
		{
			m_JingXingZhongJinRuTuiLiBtn.interactable = false;
			OnQuestLogSelect(null, null);
		}
		ToggleState[] array = toggleStates;
		for (int num3 = 0; num3 < array.Length; num3++)
		{
			ToggleState toggleState = array[num3];
			toggleState.select.SetActivate(active: false);
			toggleState.unselect.SetActivate(active: true);
		}
		if (isFinished)
		{
			toggleStates[0].select.SetActivate(active: true);
			toggleStates[0].unselect.SetActivate(active: false);
		}
		else
		{
			toggleStates[1].select.SetActivate(active: true);
			toggleStates[1].unselect.SetActivate(active: false);
		}
		m_SelectedXianShuoItem = null;
		RefreshSelectedXianShuoItem();
	}

	private void OnQuestLogSelect(RectTransform rectTransform, QuestLog questLog)
	{
		m_SelectQuestLog = questLog;
		foreach (RectTransform item in m_CreatedListItem)
		{
			Image component = item.FindChildCustom<Image>("Select");
			TextMeshProUGUI textMeshProUGUI = item.FindChildCustom<TextMeshProUGUI>("Title");
			Color color = textMeshProUGUI.color;
			if (item != rectTransform)
			{
				ColorUtility.TryParseHtmlString("#f0f0f0", out color);
				textMeshProUGUI.color = color;
				component.SetActivate(active: false);
			}
			else
			{
				ColorUtility.TryParseHtmlString("#141313", out color);
				textMeshProUGUI.color = color;
				component.SetActivate(active: true);
			}
		}
		RefreshSelectQuestLog();
	}

	public void SelectSpecificQuestLog(QuestLog questLog)
	{
		if (questLog != null)
		{
			m_QuestListPanel.SetActivate(active: false);
			m_TuiLiPanel.SetActivate(active: true);
			m_JieMiQuestViewNew_TuiLiPanel.SetData(questLog);
		}
	}

	private void RefreshSelectQuestLog()
	{
		if (m_SelectQuestLog == null)
		{
			m_QuestNameText.SetLocalText(string.Empty);
			m_QuestDesText.SetLocalText(string.Empty);
			for (int i = 0; i < m_CreatedZhengCiItems.Count; i++)
			{
				m_CreatedZhengCiItems[i].SetActivate(active: false);
			}
			for (int j = 0; j < m_CreatedXianShuoItems.Count; j++)
			{
				m_CreatedXianShuoItems[j].SetActivate(active: false);
			}
			m_YiPoJiePart.SetActivate(active: false);
			m_JingXingZhongPart.SetActivate(active: false);
			return;
		}
		m_QuestNameText.SetLocalText(QuestPrototype.GetNameStr(m_SelectQuestLog.m_questPro));
		m_QuestDesText.SetLocalText(QuestPrototype.GetDescStr(m_SelectQuestLog.m_questPro));
		if (m_SelectQuestLog.m_QuestIsFinised)
		{
			m_YiPoJiePart.SetActivate(active: true);
			m_JingXingZhongPart.SetActivate(active: false);
			m_YiPoJiePart.FindChildCustom<TextMeshProUGUI>("JieJuText").SetLocalText(DataManager.GetOrigStringLangByStr(m_SelectQuestLog.m_questPro.GetJieMiDes()));
			return;
		}
		m_YiPoJiePart.SetActivate(active: false);
		m_JingXingZhongPart.SetActivate(active: true);
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		if (Tools.IsStrAvailable(m_SelectQuestLog.m_questPro.strJieMi))
		{
			string[] array = m_SelectQuestLog.m_questPro.strJieMi.Split('&');
			if (array.Length == 2)
			{
				int.Parse(array[0]);
				string[] array2 = array[1].Split('|');
				for (int k = 0; k < array2.Length; k++)
				{
					int num = int.Parse(array2[k]);
					QuestJieMi infoById = QuestJieMi.GetInfoById(num);
					if (infoById != null)
					{
						switch ((JieMiType)infoById.type)
						{
						case JieMiType.ZhengCi:
							list.Add(num);
							break;
						case JieMiType.XianSuo:
							list2.Add(num);
							break;
						}
					}
				}
			}
		}
		while (list.Count > m_CreatedZhengCiItems.Count)
		{
			RectTransform rectTransform = UnityEngine.Object.Instantiate(m_ZhengCiListContentItemPrefab, m_ZhengCiListContent);
			JieMiQuestViewNew_ZhengCiItem orAddComponent = rectTransform.GetOrAddComponent<JieMiQuestViewNew_ZhengCiItem>();
			rectTransform.SetActivate(active: false);
			m_CreatedZhengCiItems.Add(orAddComponent);
		}
		for (int l = 0; l < list.Count; l++)
		{
			QuestJieMi infoById2 = QuestJieMi.GetInfoById(list[l]);
			JieMiQuestViewNew_ZhengCiItem jieMiQuestViewNew_ZhengCiItem = m_CreatedZhengCiItems[l];
			jieMiQuestViewNew_ZhengCiItem.SetActivate(active: true);
			jieMiQuestViewNew_ZhengCiItem.SetData(infoById2, l);
			jieMiQuestViewNew_ZhengCiItem.UnSelect();
		}
		for (int m = 0; m < list.Count; m++)
		{
			JieMiQuestViewNew_ZhengCiItem jieMiQuestViewNew_ZhengCiItem2 = m_CreatedZhengCiItems[m];
			if (!jieMiQuestViewNew_ZhengCiItem2.m_CanShow)
			{
				jieMiQuestViewNew_ZhengCiItem2.gameObject.transform.SetAsLastSibling();
			}
		}
		for (int n = list.Count; n < m_CreatedZhengCiItems.Count; n++)
		{
			m_CreatedZhengCiItems[n].SetActivate(active: false);
		}
		while (list2.Count > m_CreatedXianShuoItems.Count)
		{
			RectTransform rectTransform2 = UnityEngine.Object.Instantiate(m_XianShuoListContentItemPrefab, m_XianShuoListContent);
			JieMiQuestViewNew_XianShuoItem orAddComponent2 = rectTransform2.GetOrAddComponent<JieMiQuestViewNew_XianShuoItem>();
			rectTransform2.SetActivate(active: false);
			m_CreatedXianShuoItems.Add(orAddComponent2);
		}
		for (int num2 = 0; num2 < list2.Count; num2++)
		{
			QuestJieMi infoById3 = QuestJieMi.GetInfoById(list2[num2]);
			JieMiQuestViewNew_XianShuoItem jieMiQuestViewNew_XianShuoItem = m_CreatedXianShuoItems[num2];
			jieMiQuestViewNew_XianShuoItem.SetActivate(active: true);
			jieMiQuestViewNew_XianShuoItem.SetData(infoById3, num2);
			jieMiQuestViewNew_XianShuoItem.UnSelect();
		}
		for (int num3 = 0; num3 < list2.Count; num3++)
		{
			JieMiQuestViewNew_XianShuoItem jieMiQuestViewNew_XianShuoItem2 = m_CreatedXianShuoItems[num3];
			if (!jieMiQuestViewNew_XianShuoItem2.m_CanShow)
			{
				jieMiQuestViewNew_XianShuoItem2.gameObject.transform.SetAsLastSibling();
			}
		}
		for (int num4 = list2.Count; num4 < m_CreatedXianShuoItems.Count; num4++)
		{
			m_CreatedXianShuoItems[num4].SetActivate(active: false);
		}
	}

	public void UnSelectAllZhengCi()
	{
		foreach (JieMiQuestViewNew_ZhengCiItem createdZhengCiItem in m_CreatedZhengCiItems)
		{
			createdZhengCiItem.UnSelect();
		}
	}

	public void UnSelectAllXianShuo()
	{
		foreach (JieMiQuestViewNew_XianShuoItem createdXianShuoItem in m_CreatedXianShuoItems)
		{
			createdXianShuoItem.UnSelect();
		}
	}

	public void OnXianShuoItemClick(JieMiQuestViewNew_XianShuoItem jieMiQuestViewNewXianShuoItem)
	{
		m_SelectedXianShuoItem = jieMiQuestViewNewXianShuoItem;
		RefreshSelectedXianShuoItem();
	}

	public void RefreshSelectedXianShuoItem()
	{
		if (m_SelectedXianShuoItem == null)
		{
			m_Tips.SetActivate(active: false);
			return;
		}
		m_Tips.SetActivate(active: true);
		TextMeshProUGUI text = m_Tips.FindChildCustom<TextMeshProUGUI>("Title");
		TextMeshProUGUI text2 = m_Tips.FindChildCustom<TextMeshProUGUI>("Des");
		text.SetLocalText(Stringlang.GetStr(m_SelectedXianShuoItem.m_Data.nameId));
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(m_SelectedXianShuoItem.m_Data.roleItemId);
		text2.SetLocalText(ItemPrototype.GetBaseDescStr(itemPrototype.itemId));
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_Tips);
	}

	private void OnJinRuTuiLiBtnClick()
	{
		if (m_SelectQuestLog != null)
		{
			m_QuestListPanel.SetActivate(active: false);
			m_TuiLiPanel.SetActivate(active: true);
			m_JieMiQuestViewNew_TuiLiPanel.SetData(m_SelectQuestLog);
		}
	}

	public void OnTuiLiPanelClose()
	{
		m_QuestListPanel.SetActivate(active: true);
		m_TuiLiPanel.SetActivate(active: false);
		RefreshSelectQuestLog();
	}

	private void OnTuiLiFinish()
	{
	}

	public void OnCloseClick()
	{
		if (!SafeClose())
		{
			Close();
		}
	}

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Game);
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Game);
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_MAP_JIEMIQUESTVIEW_New;
	}
}
