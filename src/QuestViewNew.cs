using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DG.Tweening;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestViewNew : Form
{
	public static QuestViewNew Instance;

	public RectTransform bgMask;

	public Button closeBtn;

	public TMP_Dropdown m_Dropdown;

	public TextMeshProUGUI m_Type;

	public Color[] color_Type;

	public TextMeshProUGUI m_Title;

	public TextMeshProUGUI m_DeadLineTime;

	public TextMeshProUGUI m_Who;

	public Image m_ZhuXianRenWuImage;

	public Sprite m_BiaoTiXiao_ZhuXian;

	public Sprite m_BiaoTiXiao_Qiyu;

	public Sprite m_BiaoTiXiao_WeiTuo;

	public Sprite m_BiaoTiXiao_ZiXian;

	public Sprite m_BiaoTiXiao_XuanShang;

	public Sprite m_BiaoTiXiao_JieMi;

	public Sprite m_BiaoTiXiao_JinDu;

	public Sprite m_BiaoTiXiao_NeiRong;

	public Sprite m_BiaoTiXiao_JiangLi;

	public Sprite m_WeiTuoDi;

	public Sprite m_WeiTuoDi_Select;

	public Sprite m_XuanShangDi;

	public Sprite m_XuanShang_Select;

	public RectTransform m_JingDu;

	public RectTransform m_JingDuContent;

	public RectTransform m_JingDuItemPrefab;

	public RectTransform m_NeiRong;

	public Toggle m_NeiRongXiaLaKuang;

	public RectTransform m_NeiRongScrollView;

	public QuestViewNeiRongListAdapter m_QuestViewNeiRongListAdapter;

	public QuestViewWTXSListAdapter m_QuestViewWTXSListAdapter;

	public GameObject m_RightScrollView;

	public RectTransform m_RightContent;

	public ScrollViewGrid m_RightContentGrid;

	public RectTransform m_TimePointPrefab;

	public Toggle m_XianShiZhuiZhong;

	public TextMeshProUGUI txt_ZhuiZong;

	public QuestViewRewardItemListAdapter m_QuestViewRewardItemListAdapter;

	public Button m_FangQiBtn;

	public Button m_zhankaibtn;

	public Sprite m_zhankaiSp_kai;

	public Sprite m_zhankaiSp_guan;

	public Sprite m_zhankaiSp_weixuanzhong;

	public List<Toggle> m_buttongroupToggles;

	public Toggle m_zysjToggle;

	public Toggle m_xsToggle;

	public Toggle m_wtToggle;

	public Toggle m_zhuxianToggle;

	public Toggle m_zhixianToggle;

	public Toggle m_qiyuToggle;

	public Toggle m_jiemiToggle;

	public Toggle m_quanbuToggle;

	public Toggle m_guShiToggle;

	public RectTransform m_buttonsubgroup;

	public TMP_Dropdown questDropdown;

	public Button leftPanel;

	public RectTransform leftPanelBG;

	private int curToggleIndex;

	private RectTransform m_DropdownList;

	private bool doCloseAnim;

	private Sequence openAnimSequece;

	private List<QuestViewTimePointItem> m_createdTimePointItems = new List<QuestViewTimePointItem>();

	private List<RectTransform> m_createdJingDuItems = new List<RectTransform>();

	private List<RectTransform> m_createdNeiRongItems = new List<RectTransform>();

	private Vector2 m_NeiRongOriginPos;

	private Vector2 m_JingDuOriginPos;

	private Vector2 m_NeiRongOSAOriginSize;

	private Sequence m_NeiRongSizeChangeSeq;

	[HideInInspector]
	public QuestViewTimePointItem m_CurrentSelectQuestLog;

	[HideInInspector]
	public QuestViewWTXSListAdapterModle m_CurrentSelectQuestViewWTXSListAdapterModle;

	private static int m_selectedLink = -1;

	private static Dictionary<TextMeshProUGUI, int> m_selectedLinkDic = new Dictionary<TextMeshProUGUI, int>();

	protected override void Awake()
	{
		base.Awake();
		AudioController.PlayBtn("system_renwukaiqi");
		Instance = this;
		m_JingDuItemPrefab.SetActivate(active: false);
		m_TimePointPrefab.SetActivate(active: false);
		m_DeadLineTime.SetLocalText("");
		m_Title.SetLocalText("");
		closeBtn.onClick.AddListener(OnClickClose);
		m_XianShiZhuiZhong.isOn = false;
		m_Dropdown.onValueChanged.RemoveAllListeners();
		m_Dropdown.onValueChanged.AddListener(delegate(int value)
		{
			RefreshQuests(value);
		});
		if (AppGame.Instance.m_MobileTest)
		{
			questDropdown.onValueChanged.AddListener(delegate(int value)
			{
				QUEST_VIEW_TYPE qUEST_VIEW_TYPE = QUEST_VIEW_TYPE.Main;
				RefreshQuestsByType(value switch
				{
					1 => QUEST_VIEW_TYPE.Main1, 
					2 => QUEST_VIEW_TYPE.BRANCH, 
					3 => QUEST_VIEW_TYPE.JiangHu, 
					_ => QUEST_VIEW_TYPE.Main, 
				});
			});
		}
		m_NeiRongOriginPos = m_NeiRong.anchoredPosition;
		m_JingDuOriginPos = m_JingDu.anchoredPosition;
		m_NeiRongOSAOriginSize = m_NeiRong.FindChildCustom<RectTransform>("OSA").sizeDelta;
		m_QuestViewRewardItemListAdapter.transform.parent.SetActivate(active: false);
		m_NeiRongXiaLaKuang.onValueChanged.AddListener(OnNeiRongXiaLaChange);
		m_NeiRongXiaLaKuang.SetIsOnWithoutNotify(value: false);
		m_buttonsubgroup.SetActivate(active: false);
		questDropdown.SetActivate(active: false);
		m_zhankaibtn.onClick.AddListener(OnzhankaibtnClick);
		foreach (Toggle buttongroupToggle in m_buttongroupToggles)
		{
			buttongroupToggle.SetIsOnWithoutNotify(value: false);
			if (buttongroupToggle == m_zysjToggle)
			{
				buttongroupToggle.isOn = true;
			}
			if (buttongroupToggle == m_quanbuToggle)
			{
				buttongroupToggle.isOn = true;
			}
		}
		m_zysjToggle.onValueChanged.AddListener(delegate(bool isOn)
		{
			OnzysjToggle(isOn, isFromOpen: true);
		});
		m_zhuxianToggle.onValueChanged.AddListener(delegate(bool isOn)
		{
			OnzysjToggle(isOn);
		});
		m_zhixianToggle.onValueChanged.AddListener(delegate(bool isOn)
		{
			OnzysjToggle(isOn);
		});
		m_qiyuToggle.onValueChanged.AddListener(delegate(bool isOn)
		{
			OnzysjToggle(isOn);
		});
		m_jiemiToggle.onValueChanged.AddListener(delegate(bool isOn)
		{
			OnzysjToggle(isOn);
		});
		m_quanbuToggle.onValueChanged.AddListener(delegate(bool isOn)
		{
			OnzysjToggle(isOn);
		});
		m_guShiToggle.onValueChanged.AddListener(delegate(bool isOn)
		{
			OnzysjToggle(isOn);
		});
		m_xsToggle.onValueChanged.AddListener(OnwtxsToggle);
		m_wtToggle.onValueChanged.AddListener(OnwtxsToggle);
		m_RightScrollView.GetComponent<ScrollRect>().onValueChanged.AddListener(delegate
		{
			AudioController.PlayBtn("system_renwula");
		});
		if (leftPanel != null)
		{
			leftPanel.onClick.AddListener(delegate
			{
				leftPanel.SetActivate(active: false);
			});
		}
	}

	public override bool ProcessEscKey()
	{
		OnClickClose();
		return true;
	}

	public new void Update()
	{
		if (m_Dropdown.IsExpanded)
		{
			if (m_DropdownList == null)
			{
				m_DropdownList = m_Dropdown.transform.FindChildCustom<RectTransform>("Dropdown List");
			}
			if (m_DropdownList != null)
			{
				m_DropdownList.sizeDelta = m_Dropdown.template.sizeDelta;
			}
		}
	}

	private new void OnEnable()
	{
		WorldManager.Instance.FreezeTime();
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Task);
	}

	private new void OnDisable()
	{
		WorldManager.Instance.UnFreezeTime();
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Task);
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		DoOpenAnim();
		if (m_zysjToggle.isOn)
		{
			OnzysjToggle(isOn: true, isFromOpen: true);
		}
		else
		{
			OnwtxsToggle(isOn: true);
		}
		PlayerController.Instance.FinishMove();
	}

	public void RefreshQuests(QUEST_VIEW_TYPE type)
	{
		curToggleIndex = -1;
		switch (type)
		{
		case QUEST_VIEW_TYPE.Entrust:
			if (!m_wtToggle.isOn)
			{
				m_wtToggle.isOn = true;
			}
			break;
		case QUEST_VIEW_TYPE.XuanShang:
			if (!m_xsToggle.isOn)
			{
				m_xsToggle.isOn = true;
			}
			break;
		default:
			if (AppGame.Instance.m_MobileTest)
			{
				switch (type)
				{
				case QUEST_VIEW_TYPE.Main:
					questDropdown.SetValueWithoutNotify(0);
					break;
				case QUEST_VIEW_TYPE.Main1:
					questDropdown.SetValueWithoutNotify(1);
					break;
				case QUEST_VIEW_TYPE.BRANCH:
					questDropdown.SetValueWithoutNotify(2);
					break;
				case QUEST_VIEW_TYPE.JiangHu:
					questDropdown.SetValueWithoutNotify(3);
					break;
				}
			}
			else
			{
				switch (type)
				{
				case QUEST_VIEW_TYPE.Main:
					m_quanbuToggle.SetIsOnWithoutNotify(value: true);
					break;
				case QUEST_VIEW_TYPE.Main1:
					m_zhuxianToggle.SetIsOnWithoutNotify(value: true);
					break;
				case QUEST_VIEW_TYPE.BRANCH:
					m_zhixianToggle.SetIsOnWithoutNotify(value: true);
					break;
				case QUEST_VIEW_TYPE.JiangHu:
					m_guShiToggle.SetIsOnWithoutNotify(value: true);
					break;
				}
			}
			break;
		}
		if (curToggleIndex != (int)type)
		{
			RefreshQuests((int)type);
		}
	}

	public void RefreshQuests(int value)
	{
		curToggleIndex = value;
		RefreshQuestsByType((QUEST_VIEW_TYPE)value);
	}

	private void RefreshQuestsByType(QUEST_VIEW_TYPE type)
	{
		List<QuestLog> list = new List<QuestLog>();
		List<EntrustInfo> collection = new List<EntrustInfo>();
		List<XuanShangQuest> collection2 = new List<XuanShangQuest>();
		switch (type)
		{
		case QUEST_VIEW_TYPE.Main:
			list = WorldManager.Instance.m_PlayerEntity.m_Quest.GetQuestLogByType(all: true, QUEST_TYPE.QUEST_TYPE_MAIN);
			break;
		case QUEST_VIEW_TYPE.Main1:
			list = WorldManager.Instance.m_PlayerEntity.m_Quest.GetQuestLogByType(all: false, QUEST_TYPE.QUEST_TYPE_MAIN);
			break;
		case QUEST_VIEW_TYPE.BRANCH:
			list = WorldManager.Instance.m_PlayerEntity.m_Quest.GetQuestLogByType(all: false, QUEST_TYPE.QUEST_TYPE_BRANCH);
			break;
		case QUEST_VIEW_TYPE.MenPai:
			list = WorldManager.Instance.m_PlayerEntity.m_Quest.GetQuestLogByType(all: false, QUEST_TYPE.QUEST_TYPE_MENPAI);
			break;
		case QUEST_VIEW_TYPE.QiYu:
			list = WorldManager.Instance.m_PlayerEntity.m_Quest.GetQuestLogByType(all: false, QUEST_TYPE.QUEST_TYPE_QIYU);
			break;
		case QUEST_VIEW_TYPE.JieMi:
			list = WorldManager.Instance.m_PlayerEntity.m_Quest.GetQuestLogByType(all: false, QUEST_TYPE.QUEST_TYPE_XUANSHANGJIEMI);
			break;
		case QUEST_VIEW_TYPE.Entrust:
			collection = Singleton<EntrustGlobalManager>.Instance.GetAllEntrustInfos();
			break;
		case QUEST_VIEW_TYPE.XuanShang:
			collection2 = Singleton<XuanShangManager>.Instance.GetAllXuanShangQuests();
			break;
		case QUEST_VIEW_TYPE.JiangHu:
			list = WorldManager.Instance.m_PlayerEntity.m_Quest.GetQuestLogByType(all: false, QUEST_TYPE.QUEST_TYPE_MENPAI);
			list.AddRange(WorldManager.Instance.m_PlayerEntity.m_Quest.GetQuestLogByType(all: false, QUEST_TYPE.QUEST_TYPE_GUSHI));
			break;
		}
		List<object> list2 = new List<object>();
		list2.AddRange(list);
		list2.AddRange(collection);
		list2.AddRange(collection2);
		list2.Sort(delegate(object a, object b)
		{
			double num = 0.0;
			if (a is QuestLog)
			{
				num = (a as QuestLog).m_acceptTimeSecond;
			}
			else if (a is EntrustInfo)
			{
				num = (a as EntrustInfo).m_AcceptTime;
			}
			else if (a is XuanShangQuest)
			{
				num = (a as XuanShangQuest).m_AcceptTime;
			}
			double num2 = 0.0;
			if (b is QuestLog)
			{
				num2 = (b as QuestLog).m_acceptTimeSecond;
			}
			else if (b is EntrustInfo)
			{
				num2 = (b as EntrustInfo).m_AcceptTime;
			}
			else if (b is XuanShangQuest)
			{
				num2 = (b as XuanShangQuest).m_AcceptTime;
			}
			if (num > num2)
			{
				return 1;
			}
			return (num < num2) ? (-1) : 0;
		});
		bool flag = false;
		bool flag2 = false;
		Dictionary<string, List<object>> dictionary = new Dictionary<string, List<object>>();
		foreach (object item in list2)
		{
			if (item is QuestLog)
			{
				QuestLog questLog = item as QuestLog;
				string taskGameTimeDate = Tools.GetTaskGameTimeDate(questLog.m_acceptTimeSecond, contanHour: false);
				if (!dictionary.ContainsKey(taskGameTimeDate))
				{
					dictionary[taskGameTimeDate] = new List<object>();
				}
				dictionary[taskGameTimeDate].Add(questLog);
			}
			else if (item is EntrustInfo)
			{
				EntrustInfo entrustInfo = item as EntrustInfo;
				string taskGameTimeDate2 = Tools.GetTaskGameTimeDate(entrustInfo.m_AcceptTime, contanHour: false);
				if (!dictionary.ContainsKey(taskGameTimeDate2))
				{
					dictionary[taskGameTimeDate2] = new List<object>();
				}
				dictionary[taskGameTimeDate2].Add(entrustInfo);
				flag = true;
			}
			else if (item is XuanShangQuest)
			{
				XuanShangQuest xuanShangQuest = item as XuanShangQuest;
				string taskGameTimeDate3 = Tools.GetTaskGameTimeDate(xuanShangQuest.m_AcceptTime, contanHour: false);
				if (!dictionary.ContainsKey(taskGameTimeDate3))
				{
					dictionary[taskGameTimeDate3] = new List<object>();
				}
				dictionary[taskGameTimeDate3].Add(xuanShangQuest);
				flag2 = true;
			}
		}
		if (flag2 || flag)
		{
			m_RightScrollView.SetActivate(active: false);
			m_QuestViewWTXSListAdapter.SetActivate(active: true);
			if (flag)
			{
				List<EntrustInfo> list3 = new List<EntrustInfo>();
				foreach (KeyValuePair<string, List<object>> item2 in dictionary)
				{
					_ = item2.Key;
					List<object> value = item2.Value;
					list3.AddRange(from e in value
						select e as EntrustInfo into e
						where e != null
						select e);
				}
				List<EntrustInfo> list4 = new List<EntrustInfo>();
				list4.AddRange(list3.Where((EntrustInfo e) => e.m_FinishTime == 0.0));
				list4.AddRange(list3.Where((EntrustInfo e) => e.m_FinishTime > 0.0));
				m_QuestViewWTXSListAdapter.SetItems(list4.Select((EntrustInfo e) => new QuestViewWTXSListAdapterModle
				{
					m_EntrustInfo = e
				}).ToList());
			}
			else if (flag2)
			{
				List<XuanShangQuest> list5 = new List<XuanShangQuest>();
				foreach (KeyValuePair<string, List<object>> item3 in dictionary)
				{
					_ = item3.Key;
					List<object> value2 = item3.Value;
					list5.AddRange(from e in value2
						select e as XuanShangQuest into e
						where e != null
						select e);
				}
				List<XuanShangQuest> list6 = new List<XuanShangQuest>();
				list6.AddRange(list5.Where((XuanShangQuest e) => e.m_FinishTime == 0.0));
				list6.AddRange(list5.Where((XuanShangQuest e) => e.m_FinishTime > 0.0));
				m_QuestViewWTXSListAdapter.SetItems(list6.Select((XuanShangQuest e) => new QuestViewWTXSListAdapterModle
				{
					m_XuanShangQuest = e
				}).ToList());
			}
			if (m_QuestViewNeiRongListAdapter.Data.Count > 0 && m_QuestViewWTXSListAdapter.Data.First() != null)
			{
				m_QuestViewWTXSListAdapter.GetCellViewsHolderIfVisible(0)?.OnClickItem();
				SelectablePanel componentInParent = m_QuestViewWTXSListAdapter.gameObject.GetComponentInParent<SelectablePanel>();
				if (componentInParent != null)
				{
					componentInParent.ReCalcSelectables();
					componentInParent.CurrentSelection(null);
					componentInParent.FirstSelectable = m_QuestViewWTXSListAdapter.GetCellViewsHolder(0).views.GetComponent<Selectable>();
					componentInParent.OnFocus();
				}
			}
			return;
		}
		m_RightScrollView.SetActivate(active: true);
		m_QuestViewWTXSListAdapter.SetActivate(active: false);
		List<QuestViewTimePointItemData> list7 = new List<QuestViewTimePointItemData>();
		foreach (KeyValuePair<string, List<object>> item4 in dictionary)
		{
			string key = item4.Key;
			List<object> value3 = item4.Value;
			list7.Add(new QuestViewTimePointItemData
			{
				m_TimeStr = key
			});
			foreach (object item5 in value3)
			{
				QuestViewTimePointItemData questViewTimePointItemData = new QuestViewTimePointItemData();
				if (item5 is QuestLog)
				{
					questViewTimePointItemData.m_QuestLog = item5 as QuestLog;
				}
				else if (item5 is EntrustInfo)
				{
					questViewTimePointItemData.m_EntrustInfo = item5 as EntrustInfo;
				}
				else if (item5 is XuanShangQuest)
				{
					questViewTimePointItemData.m_XuanShangQuest = item5 as XuanShangQuest;
				}
				list7.Add(questViewTimePointItemData);
			}
		}
		m_RightContentGrid.SetDatas(list7.Select((QuestViewTimePointItemData e) => new ScrollViewItemData(e)).ToList());
		if (AppGame.Instance.m_MobileTest)
		{
			leftPanel.SetActivate(active: false);
		}
		else if (m_RightContentGrid.m_ShowedScrollViewItems.Count() > 1)
		{
			OnQuestLogSelect(m_RightContentGrid.m_ShowedScrollViewItems[1] as QuestViewTimePointItem);
			SelectablePanel componentInParent2 = m_RightContentGrid.gameObject.GetComponentInParent<SelectablePanel>();
			if (componentInParent2 != null)
			{
				componentInParent2.ReCalcSelectables();
				componentInParent2.CurrentSelection(null);
				componentInParent2.FirstSelectable = m_RightContentGrid.m_ShowedScrollViewItems[1].gameObject.GetComponent<Selectable>();
				componentInParent2.OnFocus();
			}
		}
	}

	private IEnumerator ShowQuestLogDetailIE(QuestLog questLog, EntrustInfo entrustInfo = null, XuanShangQuest xuanShangQuest = null)
	{
		ScrollRect scrollRect = m_RightScrollView.GetComponent<ScrollRect>();
		RectTransform contentRect = m_RightContentGrid.GetComponent<RectTransform>();
		if (questLog != null)
		{
			yield return null;
			yield return null;
			QuestViewTimePointItem questViewTimePointItem = (from e in m_RightContentGrid.m_ShowedScrollViewItems
				select e as QuestViewTimePointItem into e
				where e._questLog == questLog
				select e).FirstOrDefault();
			if (questViewTimePointItem == null)
			{
				m_RightContentGrid.m_ShowItemCount = 2 * Mathf.Max(m_RightContentGrid.m_ShowItemCount, m_RightContentGrid.m_ScrollViewItemDatas.Count);
				m_RightContentGrid.SetDatas(m_RightContentGrid.m_ScrollViewItemDatas.ToList());
			}
			yield return null;
			yield return null;
			questViewTimePointItem = (from e in m_RightContentGrid.m_ShowedScrollViewItems
				select e as QuestViewTimePointItem into e
				where e._questLog == questLog
				select e).FirstOrDefault();
			if (questViewTimePointItem != null)
			{
				OnQuestLogSelect(questViewTimePointItem);
				float endValue = questViewTimePointItem.transform.localPosition.x / contentRect.sizeDelta.x;
				scrollRect.DOHorizontalNormalizedPos(endValue, 0.1f);
			}
		}
		if (entrustInfo != null)
		{
			for (int num = 0; num < m_QuestViewWTXSListAdapter.Data.Count; num++)
			{
				QuestViewWTXSListAdapterModle questViewWTXSListAdapterModle = m_QuestViewWTXSListAdapter.Data[num];
				if (questViewWTXSListAdapterModle.m_EntrustInfo.Equals(entrustInfo))
				{
					Instance.OnQuestLogSelect(null, questViewWTXSListAdapterModle);
					m_QuestViewWTXSListAdapter.SelectHolder(num);
					m_QuestViewWTXSListAdapter.SmoothScrollTo(num, 0.1f);
					break;
				}
			}
		}
		if (xuanShangQuest == null)
		{
			yield break;
		}
		for (int num2 = 0; num2 < m_QuestViewWTXSListAdapter.Data.Count; num2++)
		{
			QuestViewWTXSListAdapterModle questViewWTXSListAdapterModle2 = m_QuestViewWTXSListAdapter.Data[num2];
			if (questViewWTXSListAdapterModle2.m_XuanShangQuest == xuanShangQuest)
			{
				Instance.OnQuestLogSelect(null, questViewWTXSListAdapterModle2);
				m_QuestViewWTXSListAdapter.SelectHolder(num2);
				m_QuestViewWTXSListAdapter.SmoothScrollTo(num2, 0.1f);
				break;
			}
		}
	}

	public void ShowQuestLogDetail(QuestLog questLog, EntrustInfo entrustInfo = null, XuanShangQuest xuanShangQuest = null)
	{
		StartCoroutine(ShowQuestLogDetailIE(questLog, entrustInfo, xuanShangQuest));
	}

	public void OnQuestLogSelect(QuestViewTimePointItem pointItem, QuestViewWTXSListAdapterModle model = null)
	{
		AudioController.PlayBtn("system_renwuqie");
		if (m_CurrentSelectQuestLog != null && pointItem != null)
		{
			m_CurrentSelectQuestLog.OnSelect(select: false);
			foreach (ScrollViewItem showedScrollViewItem in m_RightContentGrid.m_ShowedScrollViewItems)
			{
				QuestViewTimePointItem questViewTimePointItem = showedScrollViewItem as QuestViewTimePointItem;
				if (questViewTimePointItem != null)
				{
					if (questViewTimePointItem._questLog != null && questViewTimePointItem._questLog == m_CurrentSelectQuestLog._questLog)
					{
						questViewTimePointItem.OnSelect(select: false);
					}
					else if (questViewTimePointItem._EntrustInfo != null && questViewTimePointItem._EntrustInfo == m_CurrentSelectQuestLog._EntrustInfo)
					{
						questViewTimePointItem.OnSelect(select: false);
					}
					else if (questViewTimePointItem._XuanShangQuest != null && questViewTimePointItem._XuanShangQuest == m_CurrentSelectQuestLog._XuanShangQuest)
					{
						questViewTimePointItem.OnSelect(select: false);
					}
				}
			}
		}
		m_CurrentSelectQuestViewWTXSListAdapterModle = model;
		if (AppGame.Instance.m_MobileTest)
		{
			if (pointItem != null || model == null)
			{
				leftPanel.image.enabled = true;
				leftPanelBG.SetActivate(active: true);
			}
			else
			{
				leftPanel.image.enabled = false;
				leftPanelBG.SetActivate(active: false);
			}
		}
		leftPanel.SetActivate(active: true);
		m_FangQiBtn.SetActivate(active: false);
		pointItem?.OnSelect(select: true);
		m_CurrentSelectQuestLog = pointItem;
		m_QuestViewRewardItemListAdapter.transform.parent.SetActivate(active: false);
		if (pointItem != null && pointItem._questLog != null)
		{
			QuestLog questLog = pointItem._questLog;
			m_Title.SetLocalText(QuestPrototype.GetNameStr(questLog.m_questPro));
			m_JingDu.SetActivate(active: true);
			m_JingDu.anchoredPosition = m_JingDuOriginPos;
			m_NeiRong.SetActivate(active: true);
			if (!AppGame.Instance.m_MobileTest)
			{
				m_NeiRong.anchoredPosition = m_NeiRongOriginPos;
				Vector2 sizeDelta = m_NeiRongScrollView.sizeDelta;
				sizeDelta.y = 400f;
				m_NeiRongScrollView.sizeDelta = sizeDelta;
			}
			if (questLog.m_QuestIsFinised)
			{
				m_XianShiZhuiZhong.SetActivate(active: false);
			}
			else
			{
				m_XianShiZhuiZhong.SetActivate(active: true);
				m_XianShiZhuiZhong.onValueChanged.RemoveAllListeners();
				m_XianShiZhuiZhong.SetIsOnWithoutNotify(questLog.XianShiZhuiZhong);
				if ((bool)txt_ZhuiZong)
				{
					txt_ZhuiZong.SetLocalText(questLog.XianShiZhuiZhong ? LocalString.cancelshow : LocalString.showzhuizong);
				}
				m_XianShiZhuiZhong.onValueChanged.AddListener(delegate(bool isOn)
				{
					questLog.XianShiZhuiZhong = isOn;
					if ((bool)txt_ZhuiZong)
					{
						txt_ZhuiZong.SetLocalText(isOn ? LocalString.cancelshow : LocalString.showzhuizong);
					}
					questLog.m_XianShiZhuiZhongTime = PlayerQuest.mainQuestTimeSecond;
					(FormManager.Instance.GetForm(FormType.FORM_TYPE_MAINVIEW) as MainView)?.RefreshQuest();
					AudioController.PlayBtn("system_tongyongdj");
				});
			}
			foreach (RectTransform createdJingDuItem in m_createdJingDuItems)
			{
				UnityEngine.Object.Destroy(createdJingDuItem.gameObject);
			}
			m_createdJingDuItems.Clear();
			switch (questLog.m_questPro.questType)
			{
			case QUEST_TYPE.QUEST_TYPE_QIYU:
			{
				m_ZhuXianRenWuImage.sprite = m_BiaoTiXiao_Qiyu;
				if (m_Type != null)
				{
					if (AppGame.Instance.m_MobileTest)
					{
						m_Type.SetLocalText(LocalString.qi2);
						m_Type.color = color_Type[3];
					}
					else
					{
						m_Type.SetLocalText(LocalString.task_2);
					}
				}
				m_DeadLineTime.SetLocalText(LocalString.deadline3);
				Dictionary<long, double> ConditionArchivedTImeDic = WorldManager.Instance.m_PlayerEntity.m_Quest.ConditionArchivedTIme;
				List<ConditionPrototype> finishGroupConditions = questLog.GetFinishGroupConditions();
				List<ConditionPrototype> list6 = finishGroupConditions.Where((ConditionPrototype e) => e.IsAchieved()).ToList();
				List<ConditionPrototype> list7 = finishGroupConditions.Where((ConditionPrototype e) => e.IsAchieved() && !string.IsNullOrEmpty(e.desc1)).ToList();
				list6.Sort(delegate(ConditionPrototype v1, ConditionPrototype v2)
				{
					if (ConditionArchivedTImeDic[v1.id] == ConditionArchivedTImeDic[v2.id])
					{
						return 0;
					}
					return (ConditionArchivedTImeDic[v1.id] > ConditionArchivedTImeDic[v2.id]) ? 1 : (-1);
				});
				list7.Sort(delegate(ConditionPrototype v1, ConditionPrototype v2)
				{
					if (ConditionArchivedTImeDic[v1.id] == ConditionArchivedTImeDic[v2.id])
					{
						return 0;
					}
					return (ConditionArchivedTImeDic[v1.id] > ConditionArchivedTImeDic[v2.id]) ? 1 : (-1);
				});
				foreach (ConditionPrototype desc1Cond in list7)
				{
					if (desc1Cond.IsAchieved())
					{
						List<long> nextConditionIDs = (from e in finishGroupConditions
							where e.lastCondIdList.Contains(desc1Cond.id)
							select e.id).ToList();
						if (nextConditionIDs.Count == 0)
						{
							AddJinDuItem(desc1Cond.IsAchieved(), desc1Cond.desc1);
						}
						else if ((from e in finishGroupConditions.Where((ConditionPrototype e) => nextConditionIDs.Contains(e.id)).ToList()
							where e.IsAchieved()
							select e).Count() > 0)
						{
							AddJinDuItem(achieved: true, desc1Cond.desc1);
						}
						else
						{
							AddJinDuItem(achieved: false, desc1Cond.desc1);
						}
					}
				}
				StringBuilder stringBuilder = new StringBuilder();
				PlayerQuest quest = WorldManager.Instance.m_PlayerEntity.m_Quest;
				foreach (ConditionPrototype item in list6)
				{
					if (string.IsNullOrEmpty(Stringlang.GetStr(item.desc)))
					{
						continue;
					}
					int num4 = list6.IndexOf(item);
					if (item.IsAchieved() || quest.IsQiYuConditionFinished(item.id))
					{
						XiaoxiItem.RemoveLastconditionDesc(item, stringBuilder);
						stringBuilder.Append(Stringlang.GetStr(item.desc));
						if (num4 != list6.Count - 1)
						{
							stringBuilder.Append("\n");
						}
					}
				}
				string[] source = stringBuilder.Replace("&&", "#").ToString().Split("\\n");
				m_QuestViewNeiRongListAdapter.SetItems(source.Select((string e) => new QuestViewNeiRongListAdapterModel
				{
					_str = e
				}).ToList());
				break;
			}
			case QUEST_TYPE.QUEST_TYPE_XUANSHANGJIEMI:
			{
				m_ZhuXianRenWuImage.sprite = m_BiaoTiXiao_JieMi;
				if (m_Type != null)
				{
					if (AppGame.Instance.m_MobileTest)
					{
						m_Type.SetLocalText(LocalString.mi);
					}
					else
					{
						m_Type.SetLocalText(LocalString.task_3);
					}
				}
				m_DeadLineTime.SetLocalText(LocalString.deadline3);
				if (Tools.IsStrAvailable(questLog.m_questPro.strJieMi))
				{
					List<int> list2 = new List<int>();
					List<int> list3 = new List<int>();
					string[] array = questLog.m_questPro.strJieMi.Split('&');
					if (array.Length == 2)
					{
						int.Parse(array[0]);
						string[] array2 = array[1].Split('|');
						for (int num2 = 0; num2 < array2.Length; num2++)
						{
							int num3 = int.Parse(array2[num2]);
							QuestJieMi infoById2 = QuestJieMi.GetInfoById(num3);
							if (infoById2 != null)
							{
								switch ((JieMiType)infoById2.type)
								{
								case JieMiType.ZhengCi:
									list2.Add(num3);
									break;
								case JieMiType.XianSuo:
									list3.Add(num3);
									break;
								}
							}
						}
					}
					List<int> list4 = new List<int>();
					list4.AddRange(list2);
					list4.AddRange(list3);
					foreach (int item2 in list4)
					{
						QuestJieMi infoById3 = QuestJieMi.GetInfoById(item2);
						if (infoById3 != null && QuestJieMi.CheckStrShowCondition(infoById3.Id))
						{
							AddJinDuItem(achieved: true, Stringlang.GetStr(infoById3.nameId));
						}
					}
				}
				List<Dialoguelist> list5 = new List<Dialoguelist>();
				long dialogid = questLog.m_questPro.questDes;
				if (Dialoguelist.mTemplateList.ContainsKey(dialogid))
				{
					for (Dialoguelist infoById4 = Dialoguelist.GetInfoById(dialogid); infoById4 != null; infoById4 = Dialoguelist.GetInfoById(dialogid))
					{
						list5.Add(Dialoguelist.mTemplateList[dialogid]);
						dialogid = Dialoguelist.mTemplateList[dialogid].nextid;
					}
					m_QuestViewNeiRongListAdapter.SetItems(list5.Select((Dialoguelist e) => new QuestViewNeiRongListAdapterModel
					{
						_dialoguelist = e
					}).ToList());
				}
				else if (!string.IsNullOrEmpty(Stringlang.GetStr(dialogid)))
				{
					m_QuestViewNeiRongListAdapter.SetItems(list5.Select((Dialoguelist e) => new QuestViewNeiRongListAdapterModel
					{
						_str = Stringlang.GetStr(dialogid)
					}).ToList());
				}
				break;
			}
			default:
			{
				if (questLog.m_questPro.questType == QUEST_TYPE.QUEST_TYPE_MAIN)
				{
					if (m_Type != null)
					{
						if (AppGame.Instance.m_MobileTest)
						{
							m_Type.SetLocalText(LocalString.main2);
							m_Type.color = color_Type[0];
						}
						else
						{
							m_Type.SetLocalText(LocalString.task_1);
						}
					}
					m_ZhuXianRenWuImage.sprite = m_BiaoTiXiao_ZhuXian;
				}
				else if (questLog.m_questPro.questType == QUEST_TYPE.QUEST_TYPE_BRANCH)
				{
					m_ZhuXianRenWuImage.sprite = m_BiaoTiXiao_ZiXian;
					if (m_Type != null)
					{
						if (AppGame.Instance.m_MobileTest)
						{
							m_Type.SetLocalText(LocalString.branch2);
							m_Type.color = color_Type[1];
						}
						else
						{
							m_Type.SetLocalText(LocalString.task_6);
						}
					}
				}
				if (questLog.m_finishTimeSecond == 0.0 && questLog.m_questPro.limittime > 0)
				{
					m_DeadLineTime.SetLocalText(LocalString.deadline, Tools.GetTaskGameTimeDate(questLog.m_questPro.limittime));
				}
				else
				{
					m_DeadLineTime.SetLocalText(LocalString.deadline3);
				}
				foreach (ConditionPrototype finishGroupCondition in questLog.GetFinishGroupConditions())
				{
					if (finishGroupCondition.IsActive())
					{
						AddJinDuItem(finishGroupCondition.IsAchieved(), Stringlang.GetStr(finishGroupCondition.desc));
					}
				}
				List<Dialoguelist> list = new List<Dialoguelist>();
				long num = questLog.m_questPro.questDes;
				if (Dialoguelist.mTemplateList.ContainsKey(num))
				{
					for (Dialoguelist infoById = Dialoguelist.GetInfoById(num); infoById != null; infoById = Dialoguelist.GetInfoById(num))
					{
						list.Add(Dialoguelist.mTemplateList[num]);
						num = Dialoguelist.mTemplateList[num].nextid;
					}
				}
				m_QuestViewNeiRongListAdapter.SetItems(list.Select((Dialoguelist e) => new QuestViewNeiRongListAdapterModel
				{
					_dialoguelist = e
				}).ToList());
				break;
			}
			}
		}
		else if ((pointItem != null && pointItem._EntrustInfo != null) || (model != null && model.m_EntrustInfo != null))
		{
			EntrustInfo entrustInfo = null;
			if (pointItem != null && pointItem._EntrustInfo != null)
			{
				entrustInfo = pointItem._EntrustInfo;
			}
			else if (model != null && model.m_EntrustInfo != null)
			{
				entrustInfo = model.m_EntrustInfo;
			}
			EntrustEventPrototype infoById5 = EntrustEventPrototype.GetInfoById(entrustInfo.m_EntrustId);
			NpcEntity entrustNpc = WorldManager.Instance.GetEntity(entrustInfo.m_NpcId) as NpcEntity;
			EntrustManager entrustManager = null;
			if (entrustNpc != null)
			{
				entrustManager = entrustNpc.m_EntrustManager;
			}
			string text = "";
			text = ((entrustNpc == null) ? entrustInfo.m_NpcName : entrustNpc.GetNpcName());
			m_Title.SetLocalText(LocalString.weituo3, text);
			if (!string.IsNullOrEmpty(infoById5.GetCustomShowName()))
			{
				m_Title.SetLocalText(infoById5.GetCustomShowName());
			}
			m_ZhuXianRenWuImage.sprite = m_BiaoTiXiao_WeiTuo;
			if (m_Type != null)
			{
				if (AppGame.Instance.m_MobileTest)
				{
					m_Type.SetLocalText(LocalString.wei);
					m_Type.color = color_Type[2];
				}
				else
				{
					m_Type.SetLocalText(LocalString.task_4);
				}
			}
			string text2 = "";
			text2 = ((infoById5.timeLimit > 0) ? string.Format(LocalString.deadline, Tools.GetTaskGameTimeDate(entrustInfo.m_AcceptTime + (double)infoById5.timeLimit)) : ((entrustManager == null || entrustManager.m_FromMenPaiId <= 0) ? LocalString.deadline2 : string.Format(LocalString.deadline, Tools.GetTaskGameTimeDate(entrustInfo.m_AcceptTime + (double)(Tools.mDay * 30f)))));
			if (WorldManager.Instance.GetEntity(entrustInfo.m_NpcId) is NpcEntity npcEntity)
			{
				string str = DataManager.LinkNpc(npcEntity.GetNpcName(), entrustInfo.m_NpcId.ToString());
				str = DataManager.UnderLine(str);
				if (AppGame.Instance.m_MobileTest)
				{
					m_Who.SetLocalText(LocalString.jiaojie, str);
				}
				else
				{
					text2 += string.Format(LocalString.jiaojie2, str);
				}
			}
			else if (AppGame.Instance.m_MobileTest)
			{
				m_Who.SetLocalText(LocalString.jiaojie3);
			}
			else
			{
				text2 += LocalString.jiaojie4;
			}
			m_DeadLineTime.SetLocalText(text2);
			m_JingDu.SetActivate(active: false);
			m_JingDu.anchoredPosition = m_JingDuOriginPos;
			m_NeiRong.SetActivate(active: true);
			if (!AppGame.Instance.m_MobileTest)
			{
				m_NeiRong.anchoredPosition = m_JingDuOriginPos + Vector2.down * 30f;
				Vector2 sizeDelta2 = m_NeiRongScrollView.sizeDelta;
				sizeDelta2.y = 400f;
				m_NeiRongScrollView.sizeDelta = sizeDelta2;
			}
			if (entrustManager != null && entrustManager.m_FromMenPaiId > 0)
			{
				m_FangQiBtn.SetActivate(active: false);
			}
			else if (entrustInfo.m_FinishTime == 0.0)
			{
				m_FangQiBtn.SetActivate(active: true);
				m_FangQiBtn.onClick.RemoveAllListeners();
				m_FangQiBtn.onClick.AddListener(delegate
				{
					NpcEntity npcEntity6 = WorldManager.Instance.GetEntity(entrustInfo.m_NpcId) as NpcEntity;
					if (npcEntity6 != null)
					{
						_ = CommonTipView.Instance;
						MessageBox.Instance.Show(LocalString.surequit2, delegate
						{
							npcEntity6.m_EntrustManager.FailEntrust();
							AsyncRefreshCurQuests();
						});
					}
				});
			}
			else
			{
				m_FangQiBtn.SetActivate(active: false);
			}
			m_XianShiZhuiZhong.SetActivate(active: false);
			if (entrustNpc != null && entrustInfo.m_FinishTime <= 0.0 && entrustInfo.m_FailedTime <= 0.0)
			{
				m_XianShiZhuiZhong.SetActivate(active: true);
				m_XianShiZhuiZhong.onValueChanged.RemoveAllListeners();
				m_XianShiZhuiZhong.SetIsOnWithoutNotify(entrustInfo.m_ZuiZhong);
				if ((bool)txt_ZhuiZong)
				{
					txt_ZhuiZong.SetLocalText(entrustInfo.m_ZuiZhong ? LocalString.cancelshow : LocalString.showzhuizong);
				}
				m_XianShiZhuiZhong.onValueChanged.AddListener(delegate(bool isOn)
				{
					entrustNpc.m_EntrustManager.ZhuiZong = isOn;
					if ((bool)txt_ZhuiZong)
					{
						txt_ZhuiZong.SetLocalText(isOn ? LocalString.cancelshow : LocalString.showzhuizong);
					}
					(FormManager.Instance.GetForm(FormType.FORM_TYPE_MAINVIEW) as MainView)?.RefreshQuest();
				});
			}
			List<QuestViewNeiRongListAdapterModel> list8 = new List<QuestViewNeiRongListAdapterModel>();
			List<Dialoguelist> list9 = new List<Dialoguelist>();
			foreach (int item3 in new List<int> { infoById5.eventAcceptDialog })
			{
				long num5 = item3;
				if (!Dialoguelist.mTemplateList.ContainsKey(num5))
				{
					continue;
				}
				Dialoguelist infoById6 = Dialoguelist.GetInfoById(num5);
				NpcEntity npcEntity2 = WorldManager.Instance.GetEntity(entrustInfo.m_NpcId) as NpcEntity;
				while (infoById6 != null && npcEntity2 != null)
				{
					infoById6.nameid = npcEntity2.m_NpcPrototype.nameId;
					string npcName = npcEntity2.GetNpcName();
					long guid = npcEntity2.guid;
					string replaceIStr = "";
					string replaceEStr = "";
					string text3 = "";
					string replaceNStr = "";
					if (entrustInfo.m_WaitEntrustTargetItemId > 0 && ItemPrototype.mTemplateList.TryGetValue(entrustInfo.m_WaitEntrustTargetItemId, out var value))
					{
						replaceIStr = DataManager.UnderLine(DataManager.Color(DataManager.LinkItem(Stringlang.GetStr(value.nameId), value.itemId.ToString()), "f46e34"));
					}
					if (entrustInfo.m_WaitEntrustTargetNpcId > 0)
					{
						if (WorldManager.Instance.GetEntity(entrustInfo.m_WaitEntrustTargetNpcId) is NpcEntity npcEntity3 && !string.IsNullOrEmpty(npcEntity3.GetNpcName()))
						{
							replaceEStr = DataManager.UnderLine(DataManager.Color(DataManager.LinkNpc(npcEntity3.GetNpcName(), npcEntity3.guid.ToString()), "f46e34"));
						}
					}
					else if (WorldManager.Instance.GetEntity(entrustInfo.m_NpcId) is NpcEntity npcEntity4 && !string.IsNullOrEmpty(npcEntity4.GetNpcName()))
					{
						replaceEStr = DataManager.UnderLine(DataManager.Color(DataManager.LinkNpc(npcEntity4.GetNpcName(), npcEntity4.guid.ToString()), "f46e34"));
					}
					if (entrustInfo.m_WaitEntrustTargetItemCount > 0)
					{
						replaceNStr = entrustInfo.m_WaitEntrustTargetItemCount.ToString();
					}
					text3 = entrustInfo.m_NpcName;
					list9.Add(infoById6);
					QuestViewNeiRongListAdapterModel questViewNeiRongListAdapterModel = new QuestViewNeiRongListAdapterModel();
					questViewNeiRongListAdapterModel._dialoguelist = infoById6;
					questViewNeiRongListAdapterModel.m_NpcName = npcName;
					questViewNeiRongListAdapterModel.nameNpcId = guid;
					questViewNeiRongListAdapterModel.m_ReplaceIStr = replaceIStr;
					questViewNeiRongListAdapterModel.m_ReplaceEStr = replaceEStr;
					questViewNeiRongListAdapterModel.m_ReplaceAStr = text3;
					questViewNeiRongListAdapterModel.m_ReplaceNStr = replaceNStr;
					list8.Add(questViewNeiRongListAdapterModel);
					num5 = infoById6.nextid;
					infoById6 = Dialoguelist.GetInfoById(num5);
				}
			}
			m_QuestViewNeiRongListAdapter.SetItems(list8);
			m_QuestViewRewardItemListAdapter.transform.parent.SetActivate(active: true);
			IList<QuestViewRewardItemListModle> list10 = new List<QuestViewRewardItemListModle>();
			foreach (Item rewardItem in entrustInfo.m_RewardItems)
			{
				QuestViewRewardItemListModle questViewRewardItemListModle = new QuestViewRewardItemListModle();
				questViewRewardItemListModle.item = rewardItem;
				list10.Add(questViewRewardItemListModle);
			}
			m_QuestViewRewardItemListAdapter.SetItems(list10);
		}
		else if ((pointItem != null && pointItem._XuanShangQuest != null) || (model != null && model.m_XuanShangQuest != null))
		{
			XuanShangQuest _XuanShangQuest = null;
			if (pointItem != null && pointItem._XuanShangQuest != null)
			{
				_XuanShangQuest = pointItem._XuanShangQuest;
			}
			else if (model != null && model.m_XuanShangQuest != null)
			{
				_XuanShangQuest = model.m_XuanShangQuest;
			}
			string text4 = "";
			text4 = Singleton<SectSystem>.Instance.GetEntitySectName(_XuanShangQuest.m_NpcId);
			string arg = "";
			if (_XuanShangQuest.m_CurrentXuanShangLevel >= 0 && _XuanShangQuest.m_CurrentXuanShangLevel < LocalStringArray.m_StarStr.Length)
			{
				arg = LocalStringArray.m_StarStr[_XuanShangQuest.m_CurrentXuanShangLevel];
			}
			m_Title.SetLocalText(string.Format(LocalString.level3, text4, arg, LocalString.xuanshang));
			if (!string.IsNullOrEmpty(_XuanShangQuest.Prototype.GetCustomShowName()))
			{
				m_Title.SetLocalText(_XuanShangQuest.Prototype.GetCustomShowName());
			}
			m_ZhuXianRenWuImage.sprite = m_BiaoTiXiao_XuanShang;
			if (m_Type != null)
			{
				if (AppGame.Instance.m_MobileTest)
				{
					m_Type.SetLocalText(LocalString.xuanshang2);
					m_Type.color = color_Type[4];
				}
				else
				{
					m_Type.SetLocalText(LocalString.task_5);
				}
			}
			string text5 = "";
			text5 = ((_XuanShangQuest.Prototype.timeLimit <= 0) ? LocalString.deadline2 : string.Format(LocalString.deadline, Tools.GetTaskGameTimeDate(_XuanShangQuest.m_AcceptTime + (double)_XuanShangQuest.Prototype.timeLimit)));
			if (WorldManager.Instance.GetEntity(_XuanShangQuest.m_NpcId) is NpcEntity npcEntity5)
			{
				string str2 = DataManager.LinkNpc(npcEntity5.GetNpcName(), _XuanShangQuest.m_NpcId.ToString());
				str2 = DataManager.UnderLine(str2);
				if (AppGame.Instance.m_MobileTest)
				{
					m_Who.SetLocalText(LocalString.jiaojie, str2);
				}
				else
				{
					text5 += string.Format(LocalString.jiaojie2, str2);
				}
			}
			else if (AppGame.Instance.m_MobileTest)
			{
				m_Who.SetLocalText(LocalString.jiaojie3);
			}
			else
			{
				text5 += LocalString.jiaojie3;
			}
			m_DeadLineTime.SetLocalText(text5);
			m_JingDu.SetActivate(active: false);
			m_JingDu.anchoredPosition = m_JingDuOriginPos;
			m_NeiRong.SetActivate(active: true);
			if (!AppGame.Instance.m_MobileTest)
			{
				m_NeiRong.anchoredPosition = m_JingDuOriginPos + Vector2.down * 30f;
				Vector2 sizeDelta3 = m_NeiRongScrollView.sizeDelta;
				sizeDelta3.y = 400f;
				m_NeiRongScrollView.sizeDelta = sizeDelta3;
			}
			if (_XuanShangQuest.m_FinishTime == 0.0)
			{
				m_FangQiBtn.SetActivate(active: true);
				m_FangQiBtn.onClick.RemoveAllListeners();
				m_FangQiBtn.onClick.AddListener(delegate
				{
					MessageBox.Instance.Show(LocalString.surequit2, delegate
					{
						_XuanShangQuest.DoFail();
						AsyncRefreshCurQuests();
					});
				});
			}
			else
			{
				m_FangQiBtn.SetActivate(active: false);
			}
			m_XianShiZhuiZhong.SetActivate(active: false);
			if (_XuanShangQuest.m_FinishTime <= 0.0 && _XuanShangQuest.m_FailedTime <= 0.0)
			{
				m_XianShiZhuiZhong.SetActivate(active: true);
				m_XianShiZhuiZhong.onValueChanged.RemoveAllListeners();
				m_XianShiZhuiZhong.SetIsOnWithoutNotify(_XuanShangQuest.ZhuiZong);
				if ((bool)txt_ZhuiZong)
				{
					txt_ZhuiZong.SetLocalText(_XuanShangQuest.ZhuiZong ? LocalString.cancelshow : LocalString.showzhuizong);
				}
				m_XianShiZhuiZhong.onValueChanged.AddListener(delegate(bool isOn)
				{
					_XuanShangQuest.ZhuiZong = isOn;
					if ((bool)txt_ZhuiZong)
					{
						txt_ZhuiZong.SetLocalText(isOn ? LocalString.cancelshow : LocalString.showzhuizong);
					}
					(FormManager.Instance.GetForm(FormType.FORM_TYPE_MAINVIEW) as MainView)?.RefreshQuest();
				});
			}
			string des = _XuanShangQuest.GetDes();
			m_QuestViewNeiRongListAdapter.SetItems(new List<QuestViewNeiRongListAdapterModel>
			{
				new QuestViewNeiRongListAdapterModel
				{
					_str = des
				}
			});
			m_QuestViewRewardItemListAdapter.transform.parent.SetActivate(active: true);
			IList<QuestViewRewardItemListModle> list11 = new List<QuestViewRewardItemListModle>();
			foreach (Item rewardItem2 in _XuanShangQuest.m_RewardItems)
			{
				QuestViewRewardItemListModle questViewRewardItemListModle2 = new QuestViewRewardItemListModle();
				questViewRewardItemListModle2.item = rewardItem2;
				list11.Add(questViewRewardItemListModle2);
			}
			m_QuestViewRewardItemListAdapter.SetItems(list11);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_JingDuContent);
	}

	private void AddJinDuItem(bool achieved, string text)
	{
		RectTransform rectTransform = UnityEngine.Object.Instantiate(m_JingDuItemPrefab, m_JingDuContent);
		rectTransform.SetActivate(active: true);
		Image component = rectTransform.FindChildCustom<Image>("HuaXian");
		Toggle toggle = rectTransform.FindChildCustom<Toggle>("Toggle");
		TextMeshProUGUI textMeshProUGUI = rectTransform.FindChildCustom<TextMeshProUGUI>("TargetText");
		component.SetActivate(achieved);
		toggle.isOn = achieved;
		textMeshProUGUI.SetLocalText(DataManager.GetOrigStringLangByStr(text));
		if (achieved)
		{
			ColorUtility.TryParseHtmlString("#c2c2c2", out var color);
			textMeshProUGUI.color = color;
		}
		else
		{
			ColorUtility.TryParseHtmlString("#a5f762", out var color2);
			textMeshProUGUI.color = color2;
		}
		m_createdJingDuItems.Add(rectTransform);
	}

	public void OnNeiRongXiaLaChange(bool isOn)
	{
		if (m_NeiRongSizeChangeSeq != null)
		{
			m_NeiRongSizeChangeSeq.Kill();
			m_NeiRongSizeChangeSeq = null;
		}
		RectTransform osaRect = m_NeiRong.FindChildCustom<RectTransform>("OSA");
		Image image = m_NeiRongXiaLaKuang.transform.FindChildCustom<Image>("Background");
		if (isOn)
		{
			image.color = new Color(1f, 1f, 1f, 0f);
			m_NeiRongSizeChangeSeq = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
			m_NeiRongSizeChangeSeq.Append(osaRect.DOSizeDelta(new Vector2(m_NeiRongOSAOriginSize.x, 0f), 0.5f)).AppendCallback(delegate
			{
				m_NeiRongSizeChangeSeq = null;
				osaRect.gameObject.SetActivate(active: false);
			});
		}
		else
		{
			osaRect.gameObject.SetActivate(active: true);
			image.color = new Color(1f, 1f, 1f, 1f);
			m_NeiRongSizeChangeSeq = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
			m_NeiRongSizeChangeSeq.Append(osaRect.DOSizeDelta(m_NeiRongOSAOriginSize, 0.5f)).AppendCallback(delegate
			{
				m_NeiRongSizeChangeSeq = null;
			});
		}
		AudioController.PlayBtn("system_tongyongdj");
	}

	private void OnzhankaibtnClick()
	{
		if (m_buttonsubgroup.gameObject.activeSelf)
		{
			m_zhankaibtn.image.sprite = m_zhankaiSp_guan;
			m_buttonsubgroup.SetActivate(active: false);
		}
		else
		{
			m_zhankaibtn.image.sprite = m_zhankaiSp_kai;
			m_buttonsubgroup.SetActivate(active: true);
		}
		if (!m_zysjToggle.isOn)
		{
			m_zysjToggle.isOn = true;
		}
		else
		{
			m_zysjToggle.onValueChanged.Invoke(arg0: true);
		}
		AudioController.PlayBtn("system_tongyongdj");
	}

	public void OnClickClose()
	{
		DoCloseAnim(delegate
		{
			if (!SafeClose())
			{
				Close();
			}
		});
	}

	private void OnzysjToggle(bool isOn, bool isFromOpen = false)
	{
		if (!m_zysjToggle.isOn)
		{
			m_zhankaibtn.image.sprite = m_zhankaiSp_weixuanzhong;
			m_buttonsubgroup.SetActivate(active: false);
			questDropdown.SetActivate(active: false);
		}
		else if (m_zysjToggle.isOn)
		{
			m_buttonsubgroup.SetActivate(!AppGame.Instance.m_MobileTest);
			questDropdown.SetActivate(active: true);
			m_zhankaibtn.image.sprite = (m_buttonsubgroup.gameObject.activeSelf ? m_zhankaiSp_kai : m_zhankaiSp_guan);
			if (!m_buttonsubgroup.gameObject.activeSelf || m_quanbuToggle.isOn)
			{
				RefreshQuests(QUEST_VIEW_TYPE.Main);
				return;
			}
		}
		if (isOn)
		{
			if (m_quanbuToggle.isOn)
			{
				RefreshQuests(QUEST_VIEW_TYPE.Main);
			}
			else if (m_zhuxianToggle.isOn)
			{
				RefreshQuests(QUEST_VIEW_TYPE.Main1);
			}
			else if (m_zhixianToggle.isOn)
			{
				RefreshQuests(QUEST_VIEW_TYPE.BRANCH);
			}
			else if (m_qiyuToggle.isOn)
			{
				RefreshQuests(QUEST_VIEW_TYPE.QiYu);
			}
			else if (m_jiemiToggle.isOn)
			{
				RefreshQuests(QUEST_VIEW_TYPE.JieMi);
			}
			else if (m_guShiToggle.isOn)
			{
				RefreshQuests(QUEST_VIEW_TYPE.JiangHu);
			}
			AudioController.PlayBtn("system_tongyongdj");
		}
	}

	private void OnwtxsToggle(bool isOn)
	{
		if (isOn)
		{
			if (m_xsToggle.isOn)
			{
				RefreshQuests(QUEST_VIEW_TYPE.XuanShang);
			}
			else if (m_wtToggle.isOn)
			{
				RefreshQuests(QUEST_VIEW_TYPE.Entrust);
			}
			AudioController.PlayBtn("system_tongyongdj");
		}
	}

	public override void Close()
	{
		base.Close();
		CommonTipView.Instance?.m_TextMeshLinkTip?.HideTip();
		CommonTipView.Instance?.m_QuestRewardItemTip?.HideItemTip();
	}

	private void DoOpenAnim()
	{
		doCloseAnim = false;
		CanvasGroup bgMaskCanvasGroup = bgMask.GetOrAddComponent<CanvasGroup>();
		bgMaskCanvasGroup.alpha = 0f;
		openAnimSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
		{
			bgMaskCanvasGroup.alpha = v;
		}, 1f, 0.25f));
	}

	private void DoCloseAnim(Action act)
	{
		if (!doCloseAnim && (openAnimSequece == null || !openAnimSequece.IsPlaying()))
		{
			doCloseAnim = true;
			CanvasGroup bgMaskCanvasGroup = bgMask.GetOrAddComponent<CanvasGroup>();
			bgMaskCanvasGroup.alpha = 1f;
			DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
			{
				bgMaskCanvasGroup.alpha = v;
			}, 0f, 0.25f))
				.AppendCallback(delegate
				{
					act?.Invoke();
				});
		}
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_QUESTVIEWNEW;
	}

	private void LateUpdate()
	{
		if (AppGame.Instance.m_MobileTest)
		{
			if (leftPanel.gameObject.activeSelf)
			{
				CheckTextLink(m_Who);
			}
		}
		else
		{
			CheckTextLink(m_DeadLineTime);
		}
	}

	public static void CheckTextLink(TextMeshProUGUI textMeshProUGUI)
	{
		if (textMeshProUGUI == null)
		{
			return;
		}
		int num = TMP_TextUtilities.FindIntersectingLink(textMeshProUGUI, Input.mousePosition, AppGame.Instance.m_UIGammaCorrect ? AppGame.Instance.uiCamera : null);
		if (!m_selectedLinkDic.TryGetValue(textMeshProUGUI, out m_selectedLink))
		{
			m_selectedLink = -1;
			m_selectedLinkDic[textMeshProUGUI] = -1;
		}
		if ((num == -1 && m_selectedLink != -1) || num != m_selectedLink)
		{
			m_selectedLink = -1;
			m_selectedLinkDic[textMeshProUGUI] = -1;
			CommonTipView commonTipView = FormManager.Instance.GetForm(FormType.FORM_TYPE_COMMON_TIP_VIEW) as CommonTipView;
			if (commonTipView != null)
			{
				commonTipView.m_TextMeshLinkTip.HideTip();
				commonTipView.HideQuestRewardItem();
			}
		}
		if (num == -1 || num == m_selectedLink)
		{
			return;
		}
		m_selectedLink = num;
		m_selectedLinkDic[textMeshProUGUI] = num;
		TMP_LinkInfo tMP_LinkInfo = textMeshProUGUI.textInfo.linkInfo[num];
		string linkID = tMP_LinkInfo.GetLinkID();
		if (!string.IsNullOrEmpty(linkID))
		{
			string[] array = linkID.Split("|");
			bool flag = false;
			if (array.Length == 1 && (array[0].Contains("NPCID") || array[0].Contains("ITEMID")))
			{
				array = linkID.Split("\r\n");
				flag = true;
			}
			if (array.Length >= 2 || flag)
			{
				string text = array[0];
				if (text.Equals("NPCID"))
				{
					int num2 = int.Parse(array[1]);
					NpcEntity npcEntity = WorldManager.Instance.GetEntity(num2) as NpcEntity;
					CommonTipView commonTipView2 = HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView;
					if (npcEntity != null)
					{
						Vector3 pos = npcEntity.savePos;
						if (npcEntity.m_UnitController != null)
						{
							pos = npcEntity.m_UnitController.Position;
						}
						string posAreaName = MapManager.Instance.GetPosAreaName(pos);
						string text2 = "";
						text2 = (npcEntity.IsDead() ? LocalString.dead : (string.IsNullOrEmpty(posAreaName) ? string.Format(LocalString.location2, (int)pos.x, (int)pos.z) : string.Format(LocalString.location, posAreaName, (int)pos.x, (int)pos.z)));
						commonTipView2.m_TextMeshLinkTip.ShowTip(text2);
					}
					else
					{
						string location = LocalString.location3;
						commonTipView2.m_TextMeshLinkTip.ShowTip(location);
					}
					commonTipView2.m_TextMeshLinkTip.DisableMask();
				}
				else if (text.Equals("ITEMID"))
				{
					ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(int.Parse(array[1]));
					if (itemPrototype != null)
					{
						Item item = new Item();
						item.Create(itemPrototype);
						(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ShowQuestRewardItem(item);
					}
				}
			}
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log(tMP_LinkInfo.GetLinkID());
		}
	}

	public void AsyncRefreshCurQuests()
	{
		StartCoroutine(WaitForDo(delegate
		{
			RefreshQuests(curToggleIndex);
		}));
	}

	private IEnumerator WaitForDo(Action action)
	{
		yield return new WaitForEndOfFrame();
		action?.Invoke();
	}
}
