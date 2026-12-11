using System.Collections.Generic;
using System.Linq;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JieMiView : Form
{
	public static JieMiView Instance;

	public RectTransform m_BgMask;

	public RectTransform m_BgMaskZhengHe;

	public Button m_CloseBtn;

	public Button m_ZhengchiBtn;

	public Button m_XiansuoBtn;

	public Button m_ZhengHeBtn;

	public RectTransform m_Zhengci;

	public RectTransform m_XianSuo;

	public TextMeshProUGUI m_ZhengCiTitle;

	public TextMeshProUGUI m_ZhengCiDes;

	public TextMeshProUGUI m_ZhengCiTigongzheName;

	public TextMeshProUGUI m_ZhengCiContentText;

	public RectTransform m_ZhengCiContent;

	public List<RectTransform> m_ZhengCiPrefabs;

	public TextMeshProUGUI m_XianSuoTitle;

	public TextMeshProUGUI m_XianSuoDes;

	public TextMeshProUGUI m_XianSuoTigongzheName;

	public TextMeshProUGUI m_XianSuoContentText;

	public RectTransform m_XianSuoContent;

	public RectTransform m_XianSuoPrefab;

	public Image m_XianSuoItemImage;

	public List<Sprite> m_ZhengCiItemSprites;

	public List<Sprite> m_XianSuoItemSprites;

	public JieMiViewZhengHePart m_JieMiViewZhengHePart;

	public TextMeshProUGUI m_ZhengCiBtnText;

	public TextMeshProUGUI m_XianSuoBtnText;

	private List<JieMiViewZhengCiItem> m_CreatedZhengCiItem = new List<JieMiViewZhengCiItem>();

	private List<JieMiViewXianSuoItem> m_CreatedXianSuoItem = new List<JieMiViewXianSuoItem>();

	private int zhengciPrefabCount;

	private int jiemiPairCount;

	private List<int> zhengciIdList = new List<int>();

	private List<int> xiansuoIdList = new List<int>();

	private QuestLog m_QuestLog;

	private JieMiViewZhengCiItem m_CurrentSelectJieMiViewZhengCiItem;

	private JieMiViewXianSuoItem m_CurrentSelectJieMiViewXianSuoItem;

	public List<GameObject> yindaoList = new List<GameObject>();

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
		m_CloseBtn.onClick.RemoveAllListeners();
		m_CloseBtn.onClick.AddListener(OnCloseClick);
		m_ZhengchiBtn.onClick.RemoveAllListeners();
		m_ZhengchiBtn.onClick.AddListener(OnZhengCiClick);
		m_XiansuoBtn.onClick.RemoveAllListeners();
		m_XiansuoBtn.onClick.AddListener(OnXianSuoClick);
		m_ZhengHeBtn.onClick.RemoveAllListeners();
		m_ZhengHeBtn.onClick.AddListener(OnZhengHeClick);
		zhengciPrefabCount = m_ZhengCiPrefabs.Count;
		foreach (RectTransform zhengCiPrefab in m_ZhengCiPrefabs)
		{
			zhengCiPrefab.SetActivate(active: false);
		}
		m_XianSuoPrefab.SetActivate(active: false);
		m_Zhengci.SetActivate(active: false);
		m_XianSuo.SetActivate(active: false);
		m_BgMaskZhengHe.SetActivate(active: false);
		m_JieMiViewZhengHePart.Close();
	}

	private void OnZhengHeClick()
	{
		m_JieMiViewZhengHePart.Open();
		m_JieMiViewZhengHePart.SetQuestLog(m_QuestLog);
		m_BgMask.SetActivate(active: false);
		AudioController.PlayBtn("system_jiemiqie");
		JieMiQuestView.Instance.m_Yindao.OnNextYindao();
	}

	public void JRefresh()
	{
		if (m_Zhengci.gameObject.activeSelf)
		{
			RefreshZhengCi();
		}
		if (m_XianSuo.gameObject.activeSelf)
		{
			RefreshXianShuo();
		}
	}

	private void OnZhengCiClick()
	{
		m_Zhengci.SetActivate(active: true);
		m_XianSuo.SetActivate(active: false);
		m_ZhengCiBtnText.fontSize = 42f;
		m_ZhengCiBtnText.color = new Color(1f, 14f / 15f, 2f / 3f);
		m_XianSuoBtnText.fontSize = 38f;
		m_XianSuoBtnText.color = Color.white;
		RefreshZhengCi();
		AudioController.PlayBtn("system_jiemiqie");
	}

	private void OnXianSuoClick()
	{
		m_Zhengci.SetActivate(active: false);
		m_XianSuo.SetActivate(active: true);
		m_ZhengCiBtnText.fontSize = 38f;
		m_ZhengCiBtnText.color = Color.white;
		m_XianSuoBtnText.fontSize = 42f;
		m_XianSuoBtnText.color = new Color(1f, 14f / 15f, 2f / 3f);
		RefreshXianShuo();
		AudioController.PlayBtn("system_jiemiqie");
		JieMiQuestView.Instance.m_Yindao.OnNextYindao();
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_MAP_JIEMI;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
	}

	public void SetQuestLog(QuestLog questLog)
	{
		base.transform.SetActivate(active: true);
		m_QuestLog = questLog;
		zhengciIdList.Clear();
		xiansuoIdList.Clear();
		if (Tools.IsStrAvailable(questLog.m_questPro.strJieMi))
		{
			string[] array = questLog.m_questPro.strJieMi.Split('&');
			if (array.Length == 2)
			{
				jiemiPairCount = int.Parse(array[0]);
				string[] array2 = array[1].Split('|');
				for (int i = 0; i < array2.Length; i++)
				{
					int num = int.Parse(array2[i]);
					QuestJieMi infoById = QuestJieMi.GetInfoById(num);
					if (infoById != null)
					{
						switch ((JieMiType)infoById.type)
						{
						case JieMiType.ZhengCi:
							zhengciIdList.Add(num);
							break;
						case JieMiType.XianSuo:
							xiansuoIdList.Add(num);
							break;
						}
					}
				}
			}
		}
		OnZhengCiClick();
	}

	private void RefreshZhengCi()
	{
		foreach (JieMiViewZhengCiItem item in m_CreatedZhengCiItem)
		{
			Object.Destroy(item.gameObject);
		}
		m_CreatedZhengCiItem.Clear();
		List<int> list = zhengciIdList.Where(delegate(int e)
		{
			QuestJieMi infoById3 = QuestJieMi.GetInfoById(e);
			if (infoById3 == null)
			{
				return false;
			}
			return QuestJieMi.CheckStrShowCondition(infoById3.Id) ? true : false;
		}).ToList();
		if (list.Count > 0)
		{
			QuestJieMi infoById = QuestJieMi.GetInfoById(list[0]);
			if (infoById != null)
			{
				JieMiViewZhengCiItem component = Object.Instantiate(m_ZhengCiPrefabs[0], m_ZhengCiContent).GetComponent<JieMiViewZhengCiItem>();
				component.SetActivate(active: true);
				component.SetData(infoById);
				m_CreatedZhengCiItem.Add(component);
			}
			for (int num = 1; num < list.Count; num++)
			{
				QuestJieMi infoById2 = QuestJieMi.GetInfoById(list[num]);
				RectTransform rectTransform = Object.Instantiate(m_ZhengCiPrefabs[(num - 1) % 4 + 1], m_ZhengCiContent);
				JieMiViewZhengCiItem component2 = rectTransform.GetComponent<JieMiViewZhengCiItem>();
				component2.SetActivate(active: true);
				component2.SetData(infoById2);
				m_CreatedZhengCiItem.Add(component2);
				int num2 = num / 5;
				rectTransform.anchoredPosition += num2 * new Vector2(0f, -891f);
			}
			if (m_CreatedZhengCiItem.Count > 0)
			{
				RectTransform component3 = m_CreatedZhengCiItem.Last().GetComponent<RectTransform>();
				float y = Mathf.Abs(component3.anchoredPosition.y) + component3.rect.height;
				m_ZhengCiContent.sizeDelta = new Vector2(m_ZhengCiContent.sizeDelta.x, y);
			}
		}
		if (m_CreatedZhengCiItem.Count > 0)
		{
			SelectZhengCi(m_CreatedZhengCiItem.First());
		}
		else
		{
			SelectZhengCi(null);
		}
	}

	private void RefreshXianShuo()
	{
		foreach (JieMiViewXianSuoItem item in m_CreatedXianSuoItem)
		{
			Object.Destroy(item.gameObject);
		}
		m_CreatedXianSuoItem.Clear();
		List<int> list = xiansuoIdList.Where(delegate(int e)
		{
			QuestJieMi infoById2 = QuestJieMi.GetInfoById(e);
			if (infoById2 == null)
			{
				return false;
			}
			return QuestJieMi.CheckStrShowCondition(infoById2.Id) ? true : false;
		}).ToList();
		if (list.Count > 0)
		{
			for (int num = 0; num < list.Count; num++)
			{
				QuestJieMi infoById = QuestJieMi.GetInfoById(list[num]);
				JieMiViewXianSuoItem component = Object.Instantiate(m_XianSuoPrefab, m_XianSuoContent).GetComponent<JieMiViewXianSuoItem>();
				component.SetActivate(active: true);
				component.SetData(infoById);
				m_CreatedXianSuoItem.Add(component);
			}
		}
		if (m_CreatedXianSuoItem.Count > 0)
		{
			SelectXianSuo(m_CreatedXianSuoItem.First());
		}
		else
		{
			SelectXianSuo(null);
		}
	}

	public void OnCloseClick()
	{
		if (!SafeClose())
		{
			Close();
		}
	}

	public void SelectZhengCi(JieMiViewZhengCiItem jieMiViewZhengCiItem)
	{
		if (jieMiViewZhengCiItem == null)
		{
			m_ZhengCiTitle.SetLocalText(LocalString.nozhengci);
			m_ZhengCiDes.SetLocalText("");
			m_ZhengCiTigongzheName.SetLocalText("");
			m_ZhengCiContentText.SetLocalText("");
			return;
		}
		QuestJieMi questJieMi = jieMiViewZhengCiItem.m_QuestJieMi;
		m_ZhengCiTitle.SetLocalText(Stringlang.GetStr(questJieMi.nameId));
		m_ZhengCiDes.SetLocalText(Stringlang.GetStr(questJieMi.descId));
		if (WorldManager.Instance.GetEntity(questJieMi.roleItemId) is NpcEntity npcEntity)
		{
			m_ZhengCiTigongzheName.SetLocalText(LocalString.provider + npcEntity.GetNpcName());
		}
		else
		{
			m_ZhengCiTigongzheName.SetLocalText(LocalString.provider + LocalString.WU);
		}
		m_ZhengCiContentText.SetLocalText(Stringlang.GetStr(questJieMi.jiemiContentStrId));
		if (m_CurrentSelectJieMiViewZhengCiItem != null)
		{
			m_CurrentSelectJieMiViewZhengCiItem.UnSelect();
		}
		jieMiViewZhengCiItem.Select();
		m_CurrentSelectJieMiViewZhengCiItem = jieMiViewZhengCiItem;
	}

	public void SelectXianSuo(JieMiViewXianSuoItem jieMiViewXianSuoItem)
	{
		if (jieMiViewXianSuoItem == null)
		{
			m_XianSuoTitle.SetLocalText(LocalString.noxiansuo);
			m_XianSuoDes.SetLocalText("");
			m_XianSuoTigongzheName.SetLocalText("");
			m_XianSuoContentText.SetLocalText("");
			m_XianSuoItemImage.SetActivate(active: false);
			return;
		}
		QuestJieMi questJieMi = jieMiViewXianSuoItem.m_QuestJieMi;
		m_XianSuoTitle.SetLocalText(Stringlang.GetStr(questJieMi.nameId));
		m_XianSuoDes.SetLocalText(Stringlang.GetStr(questJieMi.descId));
		m_XianSuoTigongzheName.SetLocalText("");
		m_XianSuoContentText.SetLocalText(Stringlang.GetStr(questJieMi.jiemiContentStrId));
		m_XianSuoItemImage.SetActivate(active: true);
		Sprite icon = ItemPrototype.GetIcon(questJieMi.roleItemId);
		if (icon != null)
		{
			m_XianSuoItemImage.sprite = icon;
		}
		if (m_CurrentSelectJieMiViewXianSuoItem != null)
		{
			m_CurrentSelectJieMiViewXianSuoItem.UnSelect();
		}
		jieMiViewXianSuoItem.Select();
		m_CurrentSelectJieMiViewXianSuoItem = jieMiViewXianSuoItem;
	}

	public override void Close()
	{
		if (!JieMiQuestView.Instance.m_Yindao.yindao)
		{
			base.gameObject.SetActivate(active: false);
			AudioController.PlayBtn("system_tongyongguan");
		}
	}
}
