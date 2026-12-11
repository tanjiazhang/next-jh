using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class JieMiQuestViewNew_TuiLiPanel : MonoBehaviour
{
	public static JieMiQuestViewNew_TuiLiPanel Instance;

	public List<RectTransform> m_Xians = new List<RectTransform>();

	public List<RectTransform> m_TLs = new List<RectTransform>();

	public Button m_YanZhengTuiLi;

	public Button m_ZhengHeTuiLi;

	public RectTransform zhenghePanel;

	public RectTransform m_JieMiPanMask;

	public Button m_CloseBtn;

	public RectTransform m_duiimg;

	public RectTransform m_cuoimg;

	public ScrollRect m_XianShuoZhengCiScrollView;

	public RectTransform SVZuo;

	public RectTransform SVYou;

	public RectTransform XianShuoGroupItemPrefab;

	public RectTransform ZhengChiGroupItemPrefab;

	public RectTransform JieMiPan;

	public RectTransform JieMiPanYou;

	public RectTransform JieMiPanZuo;

	public RectTransform m_AnserSelectPanel;

	public Sprite[] m_AnswerSlotBg;

	public Animator m_JieMiPanAnimator;

	public QuestLog m_QuestLog;

	public Image m_sikaozhong;

	public List<Sprite> tlSprites;

	[HideInInspector]
	public Action m_OnTuiLiFinish;

	private Vector2 m_duiimgOriginPos;

	private Vector2 m_cuoimgOriginPos;

	private List<JieMiQuestViewNew_XianShuoItem> m_CreatedXianShuoItems = new List<JieMiQuestViewNew_XianShuoItem>();

	private List<JieMiQuestViewNew_ZhengCiItem> m_CreatedZhengCiItems = new List<JieMiQuestViewNew_ZhengCiItem>();

	private int m_JieMiPartCount;

	private List<QuestJieMi> m_QuestJieMis = new List<QuestJieMi>();

	private Dictionary<QuestJieMi, QuestJieMi> m_QuestJieMiParts = new Dictionary<QuestJieMi, QuestJieMi>();

	private List<int> zhengciIdList = new List<int>();

	private List<int> xiansuoIdList = new List<int>();

	[HideInInspector]
	public List<int> m_FinishQuestJieMiId = new List<int>();

	[HideInInspector]
	public object m_FirstSelectItem;

	[HideInInspector]
	public object m_SecondSelectItem;

	[HideInInspector]
	public Dictionary<int, List<int>> m_ErrorSecondQuestJieMiIds = new Dictionary<int, List<int>>();

	private Dictionary<int, int> m_QuestJieMiSelectAnswerId = new Dictionary<int, int>();

	private Vector2 m_JiemipanZuoOriginPos;

	private Vector2 m_JiemipanYouOriginPos;

	private Vector2 m_JiemipanZuoTargetPos = new Vector2(-353f, -10f);

	private Vector2 m_JiemipanYuoTargetPos = new Vector2(368f, -26f);

	private bool m_IsInCheckIsMatchIE;

	private void Awake()
	{
		Instance = this;
		XianShuoGroupItemPrefab.SetActivate(active: false);
		ZhengChiGroupItemPrefab.SetActivate(active: false);
		m_duiimgOriginPos = m_duiimg.anchoredPosition;
		m_cuoimgOriginPos = m_cuoimg.anchoredPosition;
		m_duiimg.SetActivate(active: false);
		m_cuoimg.SetActivate(active: false);
		int modelClothesId = WorldManager.Instance.m_PlayerEntity.modelClothesId;
		Sprite iconSprite = Tools.GetIconSprite(IconType.IT_JieMi, $"zq-{modelClothesId}");
		if ((bool)iconSprite)
		{
			m_duiimg.GetComponent<Image>().sprite = iconSprite;
		}
		Sprite iconSprite2 = Tools.GetIconSprite(IconType.IT_JieMi, $"sb-{modelClothesId}");
		if ((bool)iconSprite2)
		{
			m_cuoimg.GetComponent<Image>().sprite = iconSprite2;
		}
		Sprite iconSprite3 = Tools.GetIconSprite(IconType.IT_JieMi, $"tou-{modelClothesId}");
		if ((bool)iconSprite3)
		{
			m_sikaozhong.sprite = iconSprite3;
		}
		m_YanZhengTuiLi.onClick.AddListener(OnYanZhengTuiLiClick);
		if (m_ZhengHeTuiLi != null)
		{
			m_ZhengHeTuiLi.onClick.AddListener(delegate
			{
				zhenghePanel.SetActivate(active: true);
			});
		}
		m_CloseBtn.onClick.AddListener(Close);
		m_AnserSelectPanel.SetActivate(active: false);
		m_JiemipanZuoOriginPos = JieMiPanZuo.anchoredPosition;
		m_JiemipanYouOriginPos = JieMiPanYou.anchoredPosition;
	}

	private void Update()
	{
		if (AppGame.Instance.m_MobileTest)
		{
			return;
		}
		RectTransform content = m_XianShuoZhengCiScrollView.content;
		RectTransform viewport = m_XianShuoZhengCiScrollView.viewport;
		_ = content.sizeDelta;
		_ = viewport.rect.size;
		if (content.rect.size.x > viewport.rect.size.x)
		{
			if (m_XianShuoZhengCiScrollView.normalizedPosition.x <= 0f)
			{
				SVZuo.SetActivate(active: false);
				SVYou.SetActivate(active: true);
			}
			else if (m_XianShuoZhengCiScrollView.normalizedPosition.x >= 0f)
			{
				SVZuo.SetActivate(active: true);
				SVYou.SetActivate(active: false);
			}
			else if (m_CreatedZhengCiItems.Count <= 0)
			{
				SVZuo.SetActivate(active: false);
				SVYou.SetActivate(active: false);
			}
			else
			{
				SVZuo.SetActivate(active: true);
				SVYou.SetActivate(active: true);
			}
		}
	}

	private void Close()
	{
		this.SetActivate(active: false);
		JieMiQuestViewNew.Instance.OnTuiLiPanelClose();
	}

	public void SetData(QuestLog mSelectQuestLog)
	{
		m_QuestLog = mSelectQuestLog;
		m_JieMiPanMask.SetActivate(active: false);
		zhengciIdList.Clear();
		xiansuoIdList.Clear();
		m_QuestJieMis.Clear();
		if (!WorldManager.Instance.m_PlayerEntity.m_SaveFinishQuestJieMiId.ContainsKey(mSelectQuestLog.m_questPro.Id))
		{
			WorldManager.Instance.m_PlayerEntity.m_SaveFinishQuestJieMiId[mSelectQuestLog.m_questPro.Id] = new List<int>();
		}
		m_FinishQuestJieMiId = WorldManager.Instance.m_PlayerEntity.m_SaveFinishQuestJieMiId[mSelectQuestLog.m_questPro.Id];
		if (!WorldManager.Instance.m_PlayerEntity.m_SaveQuestJieMiSelectAnswerId.ContainsKey(mSelectQuestLog.m_questPro.Id))
		{
			WorldManager.Instance.m_PlayerEntity.m_SaveQuestJieMiSelectAnswerId[mSelectQuestLog.m_questPro.Id] = new Dictionary<int, int>();
		}
		m_QuestJieMiSelectAnswerId = WorldManager.Instance.m_PlayerEntity.m_SaveQuestJieMiSelectAnswerId[mSelectQuestLog.m_questPro.Id];
		m_JieMiPartCount = 0;
		if (Tools.IsStrAvailable(m_QuestLog.m_questPro.strJieMi))
		{
			string[] array = m_QuestLog.m_questPro.strJieMi.Split('&');
			if (array.Length == 2)
			{
				int jieMiPartCount = int.Parse(array[0]);
				m_JieMiPartCount = jieMiPartCount;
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
						m_QuestJieMis.Add(infoById);
					}
				}
			}
		}
		m_QuestJieMiParts.Clear();
		foreach (QuestJieMi questJieMi in m_QuestJieMis)
		{
			if (!m_QuestJieMiParts.ContainsKey(questJieMi) && int.TryParse(questJieMi.strmatch, out var result))
			{
				QuestJieMi infoById2 = QuestJieMi.GetInfoById(result);
				if (infoById2 != null && !m_QuestJieMiParts.ContainsKey(infoById2))
				{
					m_QuestJieMiParts[questJieMi] = infoById2;
				}
			}
		}
		m_duiimg.SetActivate(active: false);
		m_cuoimg.SetActivate(active: false);
		JieMiPan.SetActivate(active: false);
		zhenghePanel.SetActivate(active: false);
		RefreshUI();
	}

	public void RefreshUI()
	{
		RefreshZhengCiXianShuoList();
		RefreshJieMiPart();
		bool interactable = true;
		foreach (KeyValuePair<QuestJieMi, QuestJieMi> questJieMiPart in m_QuestJieMiParts)
		{
			if (!m_FinishQuestJieMiId.Contains(questJieMiPart.Key.Id))
			{
				interactable = false;
			}
		}
		if (m_QuestLog.m_QuestIsFinised)
		{
			interactable = false;
		}
		m_YanZhengTuiLi.interactable = interactable;
	}

	private void RefreshJieMiPart()
	{
		foreach (RectTransform xian in m_Xians)
		{
			xian.SetActivate(active: false);
		}
		int num = 0;
		foreach (KeyValuePair<QuestJieMi, QuestJieMi> questJieMiPart in m_QuestJieMiParts)
		{
			if (num >= m_TLs.Count)
			{
				break;
			}
			RectTransform rectTransform = m_TLs[num];
			RectTransform component = rectTransform.FindChildCustom<RectTransform>("WenHao");
			TextMeshProUGUI textMeshProUGUI = rectTransform.FindChildCustom<TextMeshProUGUI>("WenHaoText");
			TextMeshProUGUI textMeshProUGUI2 = rectTransform.FindChildCustom<TextMeshProUGUI>("Des");
			Button button = rectTransform.FindChildCustom<Button>("TiaoZhenBtn");
			RectTransform component2 = rectTransform.FindChildCustom<RectTransform>("zhengju");
			TextMeshProUGUI text = rectTransform.FindChildCustom<TextMeshProUGUI>("XianShuoText");
			TextMeshProUGUI text2 = rectTransform.FindChildCustom<TextMeshProUGUI>("ZhengCiText");
			Image component3 = rectTransform.GetComponent<Image>();
			QuestJieMi questJieMi = questJieMiPart.Key;
			QuestJieMi questJieMi2 = questJieMiPart.Value;
			component.SetActivate(active: true);
			textMeshProUGUI.SetLocalText(Stringlang.GetStr(questJieMi.desc3));
			textMeshProUGUI2.SetLocalText(string.Empty);
			button.onClick.RemoveAllListeners();
			button.SetActivate(active: false);
			text.SetLocalText(string.Empty);
			text2.SetLocalText(string.Empty);
			if (num > 0)
			{
				m_Xians[num - 1].SetActivate(active: true);
			}
			if (!AppGame.Instance.m_MobileTest)
			{
				textMeshProUGUI.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -37f);
				textMeshProUGUI2.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -73f);
			}
			if (m_FinishQuestJieMiId.Contains(questJieMi.Id) || m_FinishQuestJieMiId.Contains(questJieMi2.Id))
			{
				if (!AppGame.Instance.m_MobileTest)
				{
					textMeshProUGUI.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 0f);
					textMeshProUGUI2.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -36f);
				}
				else
				{
					textMeshProUGUI.SetActivate(active: false);
					component3.sprite = tlSprites[0];
				}
				component.SetActivate(active: false);
				if (m_QuestJieMiSelectAnswerId.ContainsKey(questJieMi.Id))
				{
					textMeshProUGUI2.SetLocalText(Stringlang.GetStr(m_QuestJieMiSelectAnswerId[questJieMi.Id]));
				}
				else if (m_QuestJieMiSelectAnswerId.ContainsKey(questJieMi2.Id))
				{
					textMeshProUGUI2.SetLocalText(Stringlang.GetStr(m_QuestJieMiSelectAnswerId[questJieMi2.Id]));
				}
				if (AppGame.Instance.m_MobileTest)
				{
					textMeshProUGUI2.alignment = ((textMeshProUGUI2.text.Length > 3) ? TextAlignmentOptions.Left : TextAlignmentOptions.Center);
				}
				if (m_QuestLog.m_QuestIsFinised)
				{
					button.SetActivate(active: false);
				}
				else
				{
					button.SetActivate(active: true);
				}
				button.onClick.AddListener(delegate
				{
					object obj = m_CreatedXianShuoItems.Where((JieMiQuestViewNew_XianShuoItem e) => e.m_Data == questJieMi).FirstOrDefault();
					if (obj == null)
					{
						obj = m_CreatedZhengCiItems.Where((JieMiQuestViewNew_ZhengCiItem e) => e.m_Data == questJieMi).FirstOrDefault();
					}
					OnXSZCSelect(obj);
					object obj2 = m_CreatedXianShuoItems.Where((JieMiQuestViewNew_XianShuoItem e) => e.m_Data == questJieMi2).FirstOrDefault();
					if (obj2 == null)
					{
						obj2 = m_CreatedZhengCiItems.Where((JieMiQuestViewNew_ZhengCiItem e) => e.m_Data == questJieMi2).FirstOrDefault();
					}
					OnXSZCSelect(obj2);
				});
				component2.SetActivate(active: true);
				text2.SetLocalText(Stringlang.GetStr(questJieMi.nameId));
				text.SetLocalText(Stringlang.GetStr(questJieMi2.nameId));
			}
			else
			{
				component2.SetActivate(active: false);
				textMeshProUGUI.SetActivate(active: true);
				if (AppGame.Instance.m_MobileTest)
				{
					component3.sprite = tlSprites[1];
				}
			}
			component3.SetNativeSize();
			num++;
		}
		for (int num2 = m_QuestJieMiParts.Count; num2 < m_TLs.Count; num2++)
		{
			m_TLs[num2].SetActivate(active: false);
		}
	}

	private void RefreshZhengCiXianShuoList()
	{
		while (zhengciIdList.Count > m_CreatedZhengCiItems.Count)
		{
			RectTransform rectTransform = UnityEngine.Object.Instantiate(ZhengChiGroupItemPrefab, ZhengChiGroupItemPrefab.parent);
			JieMiQuestViewNew_ZhengCiItem orAddComponent = rectTransform.GetOrAddComponent<JieMiQuestViewNew_ZhengCiItem>();
			rectTransform.SetActivate(active: false);
			m_CreatedZhengCiItems.Add(orAddComponent);
		}
		for (int i = 0; i < zhengciIdList.Count; i++)
		{
			QuestJieMi infoById = QuestJieMi.GetInfoById(zhengciIdList[i]);
			JieMiQuestViewNew_ZhengCiItem jieMiQuestViewNew_ZhengCiItem = m_CreatedZhengCiItems[i];
			jieMiQuestViewNew_ZhengCiItem.SetActivate(active: true);
			jieMiQuestViewNew_ZhengCiItem.SetData(infoById, i);
		}
		int num = 0;
		for (int j = 0; j < zhengciIdList.Count; j++)
		{
			JieMiQuestViewNew_ZhengCiItem jieMiQuestViewNew_ZhengCiItem2 = m_CreatedZhengCiItems[j];
			if (!jieMiQuestViewNew_ZhengCiItem2.m_CanShow)
			{
				jieMiQuestViewNew_ZhengCiItem2.gameObject.transform.SetAsLastSibling();
			}
			else
			{
				num++;
			}
		}
		for (int k = zhengciIdList.Count; k < m_CreatedZhengCiItems.Count; k++)
		{
			m_CreatedZhengCiItems[k].SetActivate(active: false);
		}
		ZhengChiGroupItemPrefab.parent.SetActivate(num != 0);
		while (xiansuoIdList.Count > m_CreatedXianShuoItems.Count)
		{
			RectTransform rectTransform2 = UnityEngine.Object.Instantiate(XianShuoGroupItemPrefab, XianShuoGroupItemPrefab.parent);
			JieMiQuestViewNew_XianShuoItem orAddComponent2 = rectTransform2.GetOrAddComponent<JieMiQuestViewNew_XianShuoItem>();
			rectTransform2.SetActivate(active: false);
			m_CreatedXianShuoItems.Add(orAddComponent2);
		}
		for (int l = 0; l < xiansuoIdList.Count; l++)
		{
			QuestJieMi infoById2 = QuestJieMi.GetInfoById(xiansuoIdList[l]);
			JieMiQuestViewNew_XianShuoItem jieMiQuestViewNew_XianShuoItem = m_CreatedXianShuoItems[l];
			jieMiQuestViewNew_XianShuoItem.SetActivate(active: true);
			jieMiQuestViewNew_XianShuoItem.SetData(infoById2, l);
		}
		num = 0;
		for (int m = 0; m < xiansuoIdList.Count; m++)
		{
			JieMiQuestViewNew_XianShuoItem jieMiQuestViewNew_XianShuoItem2 = m_CreatedXianShuoItems[m];
			if (!jieMiQuestViewNew_XianShuoItem2.m_CanShow)
			{
				jieMiQuestViewNew_XianShuoItem2.gameObject.transform.SetAsLastSibling();
			}
			else
			{
				num++;
			}
		}
		for (int n = xiansuoIdList.Count; n < m_CreatedXianShuoItems.Count; n++)
		{
			m_CreatedXianShuoItems[n].SetActivate(active: false);
		}
		XianShuoGroupItemPrefab.parent.SetActivate(num != 0);
		LayoutRebuilder.ForceRebuildLayoutImmediate(ZhengChiGroupItemPrefab.parent.GetComponent<RectTransform>());
		LayoutRebuilder.ForceRebuildLayoutImmediate(XianShuoGroupItemPrefab.parent.GetComponent<RectTransform>());
		LayoutRebuilder.ForceRebuildLayoutImmediate(XianShuoGroupItemPrefab.parent.parent.GetComponent<RectTransform>());
	}

	public bool OnXSZCSelect(object jieMiQuestItem)
	{
		if (m_IsInCheckIsMatchIE)
		{
			return false;
		}
		JieMiPanZuo.anchoredPosition = m_JiemipanZuoOriginPos;
		JieMiPanYou.anchoredPosition = m_JiemipanYouOriginPos;
		TextMeshProUGUI text = JieMiPanYou.FindChildCustom<TextMeshProUGUI>("Title");
		TextMeshProUGUI text2 = JieMiPanYou.FindChildCustom<TextMeshProUGUI>("ZhengCiTitle");
		TextMeshProUGUI text3 = JieMiPanYou.FindChildCustom<TextMeshProUGUI>("Des");
		TextMeshProUGUI text4 = JieMiPanZuo.FindChildCustom<TextMeshProUGUI>("Title");
		TextMeshProUGUI text5 = JieMiPanZuo.FindChildCustom<TextMeshProUGUI>("ZhengCiTitle");
		TextMeshProUGUI text6 = JieMiPanZuo.FindChildCustom<TextMeshProUGUI>("Des");
		if (m_FirstSelectItem != null && m_FirstSelectItem == jieMiQuestItem && jieMiQuestItem != null)
		{
			m_FirstSelectItem = null;
			m_SecondSelectItem = null;
			m_JieMiPanMask.SetActivate(active: false);
			JieMiPan.SetActivate(active: false);
			RefreshUI();
			return false;
		}
		m_JieMiPanMask.SetActivate(active: true);
		JieMiPan.SetActivate(active: true);
		zhenghePanel.SetActivate(active: true);
		if (m_FirstSelectItem == null)
		{
			m_FirstSelectItem = jieMiQuestItem;
		}
		else
		{
			m_SecondSelectItem = jieMiQuestItem;
		}
		if (m_FirstSelectItem != null)
		{
			QuestJieMi questJieMi = null;
			bool flag = false;
			if (m_FirstSelectItem is JieMiQuestViewNew_ZhengCiItem jieMiQuestViewNew_ZhengCiItem)
			{
				questJieMi = jieMiQuestViewNew_ZhengCiItem.m_Data;
			}
			else if (m_FirstSelectItem is JieMiQuestViewNew_XianShuoItem jieMiQuestViewNew_XianShuoItem)
			{
				questJieMi = jieMiQuestViewNew_XianShuoItem.m_Data;
				flag = true;
			}
			text4.SetLocalText(flag ? LocalString.xiansuo : LocalString.zhengci);
			text5.SetLocalText(Stringlang.GetStr(questJieMi.nameId));
			text6.SetLocalText(Stringlang.GetStr(questJieMi.descId));
		}
		else
		{
			text4.SetLocalText(string.Empty);
			text5.SetLocalText(string.Empty);
			text6.SetLocalText(string.Empty);
		}
		if (m_SecondSelectItem != null)
		{
			QuestJieMi questJieMi2 = null;
			bool flag2 = false;
			if (m_SecondSelectItem is JieMiQuestViewNew_ZhengCiItem jieMiQuestViewNew_ZhengCiItem2)
			{
				questJieMi2 = jieMiQuestViewNew_ZhengCiItem2.m_Data;
			}
			else if (m_SecondSelectItem is JieMiQuestViewNew_XianShuoItem jieMiQuestViewNew_XianShuoItem2)
			{
				questJieMi2 = jieMiQuestViewNew_XianShuoItem2.m_Data;
				flag2 = true;
			}
			text.SetLocalText(flag2 ? LocalString.xiansuo : LocalString.zhengci);
			text2.SetLocalText(Stringlang.GetStr(questJieMi2.nameId));
			text3.SetLocalText(Stringlang.GetStr(questJieMi2.descId));
		}
		else
		{
			text.SetLocalText(string.Empty);
			text2.SetLocalText(string.Empty);
			text3.SetLocalText(string.Empty);
		}
		foreach (JieMiQuestViewNew_XianShuoItem createdXianShuoItem in m_CreatedXianShuoItems)
		{
			createdXianShuoItem.RefreshDianJiQuXiao();
		}
		foreach (JieMiQuestViewNew_ZhengCiItem createdZhengCiItem in m_CreatedZhengCiItems)
		{
			createdZhengCiItem.RefreshDianJiQuXiao();
		}
		if (m_FirstSelectItem != null && m_SecondSelectItem != null)
		{
			CheckIsMatch();
		}
		else
		{
			RefreshUI();
		}
		return true;
	}

	private void CheckIsMatch()
	{
		if (m_FirstSelectItem != null && m_SecondSelectItem != null)
		{
			StartCoroutine(CheckIsMatchIE());
		}
	}

	private IEnumerator CheckIsMatchIE()
	{
		JieMiQuestViewNew.Instance.m_DisableEscClose = true;
		m_IsInCheckIsMatchIE = true;
		yield return new WaitForSecondsRealtime(1f);
		QuestJieMi questJieMi = null;
		if (m_FirstSelectItem is JieMiQuestViewNew_ZhengCiItem jieMiQuestViewNew_ZhengCiItem)
		{
			questJieMi = jieMiQuestViewNew_ZhengCiItem.m_Data;
		}
		else if (m_FirstSelectItem is JieMiQuestViewNew_XianShuoItem jieMiQuestViewNew_XianShuoItem)
		{
			questJieMi = jieMiQuestViewNew_XianShuoItem.m_Data;
		}
		QuestJieMi questJieMi2 = null;
		if (m_SecondSelectItem is JieMiQuestViewNew_ZhengCiItem jieMiQuestViewNew_ZhengCiItem2)
		{
			questJieMi2 = jieMiQuestViewNew_ZhengCiItem2.m_Data;
		}
		else if (m_SecondSelectItem is JieMiQuestViewNew_XianShuoItem jieMiQuestViewNew_XianShuoItem2)
		{
			questJieMi2 = jieMiQuestViewNew_XianShuoItem2.m_Data;
		}
		if (int.TryParse(questJieMi.strmatch, out var result) && result == questJieMi2.Id)
		{
			m_FinishQuestJieMiId.Add(questJieMi.Id);
			m_FinishQuestJieMiId.Add(questJieMi2.Id);
			SetAnserSelectPanel(questJieMi, questJieMi2);
			yield return null;
			while (m_AnserSelectPanel.gameObject.activeSelf)
			{
				yield return null;
			}
			Sequence sequence = DOTween.Sequence();
			sequence.Append(JieMiPanZuo.DOAnchorPos(m_JiemipanZuoTargetPos, 1f).SetUpdate(isIndependentUpdate: true)).Join(JieMiPanYou.DOAnchorPos(m_JiemipanYuoTargetPos, 1f).SetUpdate(isIndependentUpdate: true)).AppendInterval(1f)
				.SetUpdate(isIndependentUpdate: true);
			sequence.Play().SetUpdate(isIndependentUpdate: true);
			yield return null;
			while (sequence.IsPlaying())
			{
				yield return null;
			}
			m_FirstSelectItem = null;
			m_SecondSelectItem = null;
			m_JieMiPanMask.SetActivate(active: false);
			JieMiPan.SetActivate(active: false);
			zhenghePanel.SetActivate(active: false);
			m_IsInCheckIsMatchIE = false;
			RefreshUI();
		}
		else
		{
			m_ErrorSecondQuestJieMiIds = WorldManager.Instance.m_PlayerEntity.m_ErrorSecondQuestJieMiIds;
			if (!m_ErrorSecondQuestJieMiIds.ContainsKey(questJieMi.Id))
			{
				m_ErrorSecondQuestJieMiIds[questJieMi.Id] = new List<int>();
			}
			m_ErrorSecondQuestJieMiIds[questJieMi.Id].Add(questJieMi2.Id);
			m_JieMiPanAnimator.Play("BianHong");
			yield return null;
			while (m_JieMiPanAnimator.IsInTransition(0) || m_JieMiPanAnimator.GetCurrentAnimatorStateInfo(0).IsName("BianHong"))
			{
				yield return null;
			}
			yield return new WaitForSecondsRealtime(1f);
			JieMiPan.SetActivate(active: true);
			zhenghePanel.SetActivate(active: true);
			m_SecondSelectItem = null;
			m_IsInCheckIsMatchIE = false;
			OnXSZCSelect(null);
			RefreshUI();
		}
		yield return null;
		RefreshUI();
		m_OnTuiLiFinish?.Invoke();
		JieMiQuestViewNew.Instance.m_DisableEscClose = false;
	}

	private void SetAnserSelectPanel(QuestJieMi questJieMiFirst, QuestJieMi questJieMiSecond)
	{
		m_AnserSelectPanel.SetActivate(active: true);
		List<RectTransform> list = new List<RectTransform>();
		list.Add(m_AnserSelectPanel.FindChildCustom<RectTransform>("quest1"));
		list.Add(m_AnserSelectPanel.FindChildCustom<RectTransform>("quest2"));
		list.Add(m_AnserSelectPanel.FindChildCustom<RectTransform>("quest3"));
		list.Add(m_AnserSelectPanel.FindChildCustom<RectTransform>("quest4"));
		m_AnserSelectPanel.FindChildCustom<TextMeshProUGUI>("AnswerDes").SetLocalText(Stringlang.GetStr(questJieMiFirst.questionDescId));
		string[] array = questJieMiFirst.strAnswer.Split("|");
		int trueAnswerId = questJieMiFirst.rightAnswerId;
		int questJieMiId = questJieMiFirst.Id;
		for (int i = 0; i < 4; i++)
		{
			if (i >= array.Length)
			{
				continue;
			}
			int answerid = int.Parse(array[i]);
			RectTransform rectTransform = list[i];
			rectTransform.SetActivate(active: true);
			PointerInOutClickComponnet orAddComponent = rectTransform.GetOrAddComponent<PointerInOutClickComponnet>();
			Image bgImg = rectTransform.GetComponent<Image>();
			TextMeshProUGUI des = rectTransform.FindChildCustom<TextMeshProUGUI>("des");
			bgImg.sprite = m_AnswerSlotBg[0];
			des.SetLocalText(Stringlang.GetStr(answerid));
			orAddComponent.On_MouseIn = delegate
			{
				Color color = des.color;
				ColorUtility.TryParseHtmlString("#141313", out color);
				bgImg.sprite = m_AnswerSlotBg[1];
				des.color = color;
			};
			orAddComponent.On_MouseOut = delegate
			{
				Color color = des.color;
				ColorUtility.TryParseHtmlString("#f0f0f0", out color);
				bgImg.sprite = m_AnswerSlotBg[0];
				des.color = color;
			};
			orAddComponent.On_MouseClick = delegate
			{
				if (answerid == trueAnswerId)
				{
					if (questJieMiFirst.successDialogid > 0)
					{
						NpcChatView obj = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView;
						obj.OnDialogClose = delegate
						{
							if (questJieMiFirst.scriptId > 0)
							{
								AutomatScriptManager.Instance.ExeScript((uint)questJieMiFirst.scriptId, null, AutomatScript.ScriptType.ST_NONE);
							}
						};
						obj.ShowNpcTalk(questJieMiFirst.successDialogid, 0L);
					}
					else if (questJieMiFirst.scriptId > 0)
					{
						AutomatScriptManager.Instance.ExeScript((uint)questJieMiFirst.scriptId, null, AutomatScript.ScriptType.ST_NONE);
					}
				}
				m_QuestJieMiSelectAnswerId[questJieMiId] = answerid;
				m_QuestJieMiSelectAnswerId[questJieMiSecond.Id] = answerid;
				m_AnserSelectPanel.SetActivate(active: false);
			};
			LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
			LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform.parent.GetComponent<RectTransform>());
			LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform.parent.parent.GetComponent<RectTransform>());
		}
	}

	private void OnYanZhengTuiLiClick()
	{
		JieMiQuestViewNew.Instance.StartCoroutine(OnYanZhengTuiLiClickIE());
	}

	private IEnumerator OnYanZhengTuiLiClickIE()
	{
		m_YanZhengTuiLi.interactable = false;
		JieMiQuestViewNew.Instance.m_DisableEscClose = true;
		Dictionary<int, int> dictionary = WorldManager.Instance.m_PlayerEntity.m_SaveQuestJieMiSelectAnswerId[m_QuestLog.m_questPro.Id];
		bool success = true;
		foreach (KeyValuePair<QuestJieMi, QuestJieMi> questJieMiPart in m_QuestJieMiParts)
		{
			if (!dictionary.TryGetValue(questJieMiPart.Key.Id, out var value) || value != questJieMiPart.Key.rightAnswerId)
			{
				success = false;
				break;
			}
		}
		Sequence sequence = DOTween.Sequence();
		if (success)
		{
			m_duiimg.SetActivate(active: true);
			CanvasGroup canvasGroup = m_duiimg.GetOrAddComponent<CanvasGroup>();
			canvasGroup.alpha = 0f;
			sequence.Append(DOTween.To(() => 0f, delegate(float v)
			{
				m_duiimg.anchoredPosition = Vector2.Lerp(m_duiimgOriginPos + new Vector2(0f - m_duiimg.rect.size.x, 0f), m_duiimgOriginPos, v);
			}, 1f, 1f).SetUpdate(isIndependentUpdate: true)).Join(DOTween.To(() => 0f, delegate(float v)
			{
				canvasGroup.alpha = v;
			}, 1f, 0.5f).SetUpdate(isIndependentUpdate: true)).AppendInterval(1f)
				.SetUpdate(isIndependentUpdate: true)
				.AppendCallback(delegate
				{
					m_duiimg.SetActivate(active: false);
				})
				.SetUpdate(isIndependentUpdate: true);
		}
		else
		{
			m_cuoimg.SetActivate(active: true);
			CanvasGroup canvasGroup2 = m_cuoimg.GetOrAddComponent<CanvasGroup>();
			canvasGroup2.alpha = 0f;
			sequence.Append(DOTween.To(() => 0f, delegate(float v)
			{
				m_cuoimg.anchoredPosition = Vector2.Lerp(m_cuoimgOriginPos + new Vector2(0f - m_cuoimg.rect.size.x, 0f), m_cuoimgOriginPos, v);
			}, 1f, 1f).SetUpdate(isIndependentUpdate: true)).Join(DOTween.To(() => 0f, delegate(float v)
			{
				canvasGroup2.alpha = v;
			}, 1f, 0.5f).SetUpdate(isIndependentUpdate: true)).AppendInterval(1f)
				.SetUpdate(isIndependentUpdate: true)
				.AppendCallback(delegate
				{
					m_cuoimg.SetActivate(active: false);
				});
		}
		sequence.Play();
		yield return null;
		while (sequence.IsPlaying())
		{
			yield return null;
		}
		yield return new WaitForSecondsRealtime(0.5f);
		m_YanZhengTuiLi.interactable = true;
		yield return null;
		if (success)
		{
			WorldManager.Instance.m_PlayerEntity.m_Quest.FinishQuest(m_QuestLog.m_questPro.Id, isForceFinish: true);
			yield return null;
			while (FormManager.Instance.GetForm(FormType.FORM_TYPE_NPC_CHAT) as NpcChatView != null)
			{
				yield return null;
			}
			yield return null;
			JieMiQuestViewNew.Instance?.ShowFinishedQuestList();
			yield return null;
			Close();
		}
		JieMiQuestViewNew.Instance.m_DisableEscClose = false;
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}
}
