using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JieMiQuestView : Form
{
	public static JieMiQuestView Instance;

	public RectTransform m_BgMask;

	public Button m_CloseBtn;

	public Button m_LeftBtn;

	public Button m_RightBtn;

	public Button m_KaiShiJieMiBtn;

	public RectTransform m_Content;

	public RectTransform m_Prefab;

	public TextMeshProUGUI m_SelectTitle;

	public TextMeshProUGUI m_SelectDes;

	public TextMeshProUGUI m_SelectContent;

	public TextMeshProUGUI m_HouXuText;

	public int pageSize = 6;

	private int m_currentPage;

	private List<RectTransform> prefabs = new List<RectTransform>();

	private QuestLog m_Selected;

	private RectTransform m_SelectedGo;

	public XYindao m_Yindao;

	public JieMiView jieMiView;

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Game);
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Game);
	}

	protected override void Awake()
	{
		Instance = this;
		AudioController.PlayBtn("system_jiemikai");
		base.Awake();
		m_Prefab.SetActivate(active: false);
		m_CloseBtn.onClick.RemoveAllListeners();
		m_CloseBtn.onClick.AddListener(OnCloseClick);
		m_LeftBtn.onClick.RemoveAllListeners();
		m_LeftBtn.onClick.AddListener(OnLeftClick);
		m_RightBtn.onClick.RemoveAllListeners();
		m_RightBtn.onClick.AddListener(OnRightClick);
		m_KaiShiJieMiBtn.onClick.RemoveAllListeners();
		m_KaiShiJieMiBtn.onClick.AddListener(OnKaiShiJieMiClick);
		m_Yindao.OnNextYindao();
	}

	private void OnRightClick()
	{
		ChangePage(1);
	}

	private void OnLeftClick()
	{
		ChangePage(-1);
	}

	public void ChangePage(int addIndex = 0)
	{
		int num = GetShowQuestLogs().Count / pageSize;
		m_currentPage += addIndex;
		if (m_currentPage < 0)
		{
			m_currentPage = 0;
		}
		if (m_currentPage > num)
		{
			m_currentPage = num;
		}
		Refresh();
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_MAP_JIEMIQUESTVIEW;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		Refresh();
	}

	public void Refresh()
	{
		List<QuestLog> showQuestLogs = GetShowQuestLogs();
		foreach (RectTransform prefab in prefabs)
		{
			Object.Destroy(prefab.gameObject);
		}
		prefabs.Clear();
		if (showQuestLogs.Count > pageSize)
		{
			m_LeftBtn.SetActivate(active: true);
			m_RightBtn.SetActivate(active: true);
		}
		else
		{
			m_LeftBtn.SetActivate(active: false);
			m_RightBtn.SetActivate(active: false);
		}
		for (int i = 0; i < showQuestLogs.Count; i++)
		{
			if (i >= m_currentPage * pageSize && i < m_currentPage * 6 + pageSize)
			{
				QuestLog questLog = showQuestLogs[i];
				RectTransform rectTransform = Object.Instantiate(m_Prefab, m_Content, worldPositionStays: false);
				rectTransform.gameObject.SetActive(value: true);
				prefabs.Add(rectTransform);
				SetQuestItem(questLog, rectTransform);
				if (i == 0)
				{
					Select(questLog, rectTransform);
				}
			}
		}
		RefreshSelect();
	}

	public void SetQuestItem(QuestLog questLog, RectTransform go)
	{
		RectTransform component = Tools.FindChildRecursive(go.transform, "Image").GetComponent<RectTransform>();
		TextMeshProUGUI component2 = Tools.FindChildRecursive(go.transform, "tipcount").GetComponent<TextMeshProUGUI>();
		CanvasGroup orAddComponent = component2.transform.parent.GetOrAddComponent<CanvasGroup>();
		_ = component.rotation * Quaternion.Euler(0f, 0f, -5f);
		Tools.FindChildRecursive(go.transform, "name").GetComponent<TextMeshProUGUI>().SetLocalText(QuestPrototype.GetNameStr(questLog.m_questPro));
		Tools.FindChildRecursive(go.transform, "content").GetComponent<TextMeshProUGUI>().SetLocalText(QuestPrototype.GetDescStr(questLog.m_questPro));
		Tools.FindChildRecursive(go.transform, "complete").gameObject.SetActive(WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFinished(questLog.m_questPro.Id));
		Tools.FindChildRecursive(go.transform, "select").gameObject.SetActive(value: false);
		go.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
		{
			Select(questLog, go);
		};
		int num = questLog.m_ShowedXuanshangJieMi.Count - questLog.m_ShowedReadXuanshangJieMi.Count;
		if (num != 0)
		{
			component2.SetLocalText(num.ToString());
			orAddComponent.alpha = 1f;
		}
		else
		{
			component2.SetLocalText("");
			orAddComponent.alpha = 0f;
		}
	}

	public void Select(QuestLog questLog, RectTransform go)
	{
		if (m_SelectedGo != null)
		{
			Tools.FindChildRecursive(m_SelectedGo.transform, "select").gameObject.SetActive(value: false);
		}
		m_Selected = questLog;
		m_SelectedGo = go;
		if (m_SelectedGo != null)
		{
			Tools.FindChildRecursive(m_SelectedGo.transform, "select").gameObject.SetActive(value: true);
		}
		RefreshSelect();
	}

	public void RefreshSelect()
	{
		if (m_Selected == null)
		{
			m_SelectTitle.SetLocalText("");
			m_SelectContent.SetLocalText("");
			m_SelectDes.SetLocalText("");
			m_HouXuText.SetActivate(active: false);
			m_KaiShiJieMiBtn.SetActivate(active: false);
			return;
		}
		m_SelectTitle.SetLocalText(QuestPrototype.GetNameStr(m_Selected.m_questPro));
		m_SelectDes.SetLocalText(QuestPrototype.GetDescStr(m_Selected.m_questPro));
		if (m_Selected.m_QuestIsFinised)
		{
			m_KaiShiJieMiBtn.SetActivate(active: false);
			m_HouXuText.SetActivate(active: true);
			m_SelectContent.SetLocalText(DataManager.GetOrigStringLangByStr(m_Selected.m_questPro.GetJieMiDes()));
		}
		else
		{
			m_KaiShiJieMiBtn.SetActivate(active: true);
			m_HouXuText.SetActivate(active: false);
			m_SelectContent.SetLocalText("");
		}
	}

	private void OnKaiShiJieMiClick()
	{
		if (m_Selected.m_QuestIsFinised)
		{
			(MainUILayer.Instance.FindOrElsePushForm("LifeView") as LifeView).OpenJiemiDetailPanel(m_Selected, closeView: false, hideBg: false, detaiPanelSetLastSlib: true);
		}
		else
		{
			m_Selected.ReadXuanshangJieMi();
			jieMiView.SetQuestLog(m_Selected);
			jieMiView.gameObject.transform.SetParent(m_BgMask);
			for (int i = 1; i < m_Yindao.yindaoItems.Count; i++)
			{
				if (i < jieMiView.yindaoList.Count + 1)
				{
					m_Yindao.yindaoItems[i] = jieMiView.yindaoList[i - 1];
				}
			}
			m_Yindao.OnNextYindao();
		}
		AudioController.PlayBtn("system_jiemiqie");
	}

	public List<QuestLog> GetShowQuestLogs()
	{
		return WorldManager.Instance.m_PlayerEntity.m_Quest.GetXuanshangJiemiQuestLogs();
	}

	public void OnCloseClick()
	{
		if (!SafeClose())
		{
			Close();
		}
	}

	public override void Close()
	{
		if (!m_Yindao.yindao)
		{
			base.Close();
			AudioController.PlayBtn("system_tongyongguan");
		}
	}
}
