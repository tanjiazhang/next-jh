using System;
using System.Collections;
using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JieMiViewZhengHePart : MonoBehaviour
{
	public static JieMiViewZhengHePart Instance;

	public Button m_CloseBtn;

	public RectTransform m_ZhengCiContent;

	public RectTransform m_ZhengCiItemPrefab;

	public RectTransform m_XianSuoContent;

	public RectTransform m_XianSuoItemPrefab;

	public Button m_KaiShiTuiLunBtn;

	public Button m_ZhengCiLeftBtn;

	public Button m_ZhengCiRightBtn;

	public Button m_XianSuoRightBtn;

	public Button m_XianSuoLeftBtn;

	public RectTransform m_ZhengCiTip;

	public RectTransform m_JinDuContent;

	public RectTransform m_JinDuPrefab;

	public Sprite[] m_JinDuSprites;

	public Sprite m_ZhengCiSprite;

	public RectTransform m_DragImagPrefab;

	public RectTransform m_MaskSiKao;

	public RectTransform m_SiKaoContent;

	public Button m_CloseSiKaoBtn;

	public TextMeshProUGUI m_SiKaoDes;

	public RectTransform m_SiKaoItemPrefab;

	private Vector2 m_tweenGbPos;

	public Image m_jindutipimg;

	public Sprite m_XianSuoBuZhu;

	public Sprite m_XianSuoZhuGou;

	public Sprite m_KaiShiTuiLun;

	private List<RectTransform> m_CreatedSiKaoItems = new List<RectTransform>();

	private List<RectTransform> m_CreatedJinDuItems = new List<RectTransform>();

	private List<JieMiViewTuiLunZhengCiItem> m_CreatedZhengCiItems = new List<JieMiViewTuiLunZhengCiItem>();

	private List<JieMiViewTuiLunXianSuoItem> m_CreatedXianSuoItems = new List<JieMiViewTuiLunXianSuoItem>();

	private Vector2 m_JinDuContentOriginPos;

	private QuestLog m_QuestLog;

	private List<int> zhengciIdList = new List<int>();

	private List<int> xiansuoIdList = new List<int>();

	private int jiemiPairCount;

	private int m_ZhengCiPage;

	private int m_XianSuoPage;

	private JieMiViewTuiLunZhengCiItem m_SelectZhengCiItem;

	private JieMiViewTuiLunXianSuoItem m_SelectXianSuoItem;

	private List<Image> m_DrageImages = new List<Image>();

	private List<int> m_ChoosedIdList = new List<int>();

	public Animator animationTrue;

	public Animator animationFalse;

	private QuestJieMi m_CurrentSikaoQuestJieMi;

	private bool m_IsReSiKao;

	private void Awake()
	{
		m_ZhengCiTip.SetActivate(active: false);
		m_ZhengCiItemPrefab.SetActivate(active: false);
		m_XianSuoItemPrefab.SetActivate(active: false);
		m_JinDuPrefab.SetActivate(active: false);
		m_DragImagPrefab.SetActivate(active: false);
		m_CloseBtn.onClick.RemoveAllListeners();
		m_CloseBtn.onClick.AddListener(Close);
		m_CloseSiKaoBtn.onClick.RemoveAllListeners();
		m_CloseSiKaoBtn.onClick.AddListener(delegate
		{
			CloseSiKao();
		});
		m_MaskSiKao.SetActivate(active: false);
		m_SiKaoItemPrefab.SetActivate(active: false);
		m_JinDuContentOriginPos = m_JinDuContent.anchoredPosition;
		m_KaiShiTuiLunBtn.onClick.RemoveAllListeners();
		m_KaiShiTuiLunBtn.onClick.AddListener(KaiShiTuiLun);
		animationTrue.SetActivate(active: false);
		animationFalse.SetActivate(active: false);
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
	}

	private bool OnEvent(MPEventArgs args)
	{
		if (args.Type == MPETypes.ON_NPCCHATVIEW_CLOSE)
		{
			Refresh();
		}
		return true;
	}

	private void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
	}

	public void SetQuestLog(QuestLog questLog)
	{
		Instance = this;
		m_QuestLog = questLog;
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
		while (m_CreatedZhengCiItems.Count < 6)
		{
			RectTransform rectTransform = UnityEngine.Object.Instantiate(m_ZhengCiItemPrefab, m_ZhengCiContent);
			m_CreatedZhengCiItems.Add(rectTransform.GetComponent<JieMiViewTuiLunZhengCiItem>());
		}
		while (m_CreatedXianSuoItems.Count < 6)
		{
			RectTransform rectTransform2 = UnityEngine.Object.Instantiate(m_XianSuoItemPrefab, m_XianSuoContent);
			m_CreatedXianSuoItems.Add(rectTransform2.GetComponent<JieMiViewTuiLunXianSuoItem>());
		}
		m_ZhengCiPage = 1;
		m_XianSuoPage = 1;
		m_SelectZhengCiItem?.UnSelect();
		m_SelectXianSuoItem?.UnSelect();
		Refresh();
	}

	public void OnZhengCiClick(JieMiViewTuiLunZhengCiItem jieMiViewTuiLunZhengCiItem)
	{
		m_SelectXianSuoItem?.UnSelect();
		if (m_SelectZhengCiItem == jieMiViewTuiLunZhengCiItem)
		{
			m_SelectZhengCiItem?.UnSelect();
			m_SelectZhengCiItem = null;
		}
		else
		{
			m_SelectZhengCiItem?.UnSelect();
			m_SelectZhengCiItem = jieMiViewTuiLunZhengCiItem;
			m_SelectZhengCiItem?.Select();
		}
	}

	public void OnClickXianSuo(JieMiViewTuiLunXianSuoItem jieMiViewTuiLunXianSuoItem)
	{
		m_SelectZhengCiItem?.UnSelect();
		if (m_SelectXianSuoItem == jieMiViewTuiLunXianSuoItem)
		{
			m_SelectXianSuoItem.UnSelect();
			m_SelectXianSuoItem = null;
		}
		else
		{
			m_SelectXianSuoItem?.UnSelect();
			m_SelectXianSuoItem = jieMiViewTuiLunXianSuoItem;
			m_SelectXianSuoItem?.Select();
		}
	}

	private void ZhengCiPaged(int addPage)
	{
		m_ZhengCiPage += addPage;
		if (m_ZhengCiPage <= 0)
		{
			m_ZhengCiPage = 1;
		}
		List<int> list = new List<int>();
		list.AddRange(zhengciIdList);
		foreach (int choosedId in m_ChoosedIdList)
		{
			list.Remove(choosedId);
		}
		if (WorldManager.Instance.m_PlayerEntity.m_JieMiQuestClosedIds.TryGetValue(m_QuestLog.m_questPro.Id, out var value))
		{
			foreach (int item in value)
			{
				list.Remove(item);
			}
		}
		if (m_ZhengCiPage > list.Count / 6 + 1)
		{
			m_ZhengCiPage = list.Count / 6 + 1;
		}
		RefreshZhengCiList();
	}

	private void XianSuoPaged(int addPage)
	{
		m_XianSuoPage += addPage;
		List<int> list = new List<int>();
		list.AddRange(xiansuoIdList);
		foreach (int choosedId in m_ChoosedIdList)
		{
			list.Remove(choosedId);
		}
		if (WorldManager.Instance.m_PlayerEntity.m_JieMiQuestClosedIds.TryGetValue(m_QuestLog.m_questPro.Id, out var value))
		{
			foreach (int item in value)
			{
				list.Remove(item);
			}
		}
		if (m_XianSuoPage > list.Count / 6 + 1)
		{
			m_XianSuoPage = list.Count / 6 + 1;
		}
		RefreshXianSuoList();
	}

	public void Refresh()
	{
		RefreshZhengCiList();
		RefreshXianSuoList();
		RefreshJinDu();
	}

	private void RefreshJinDu()
	{
		m_jindutipimg.sprite = m_XianSuoBuZhu;
		List<int> list = new List<int>();
		list.AddRange(zhengciIdList);
		list.AddRange(xiansuoIdList);
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		if (WorldManager.Instance.m_PlayerEntity.m_JieMiQuestClosedIds.TryGetValue(m_QuestLog.m_questPro.Id, out var value))
		{
			foreach (int item in value)
			{
				list.Remove(item);
			}
		}
		bool flag = false;
		foreach (int item2 in list)
		{
			QuestJieMi infoById = QuestJieMi.GetInfoById(item2);
			if (Tools.IsStrAvailable(infoById.strmatch) && int.TryParse(infoById.strmatch, out var result))
			{
				QuestJieMi infoById2 = QuestJieMi.GetInfoById(result);
				if (QuestJieMi.CheckStrShowCondition(infoById.Id) && QuestJieMi.CheckStrShowCondition(infoById2.Id))
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			m_jindutipimg.sprite = m_XianSuoZhuGou;
		}
		foreach (RectTransform createdJinDuItem in m_CreatedJinDuItems)
		{
			UnityEngine.Object.Destroy(createdJinDuItem.gameObject);
		}
		m_CreatedJinDuItems.Clear();
		for (int i = 0; i < jiemiPairCount; i++)
		{
			RectTransform rectTransform = UnityEngine.Object.Instantiate(m_JinDuPrefab, m_JinDuContent);
			rectTransform.SetActivate(active: true);
			Image component = rectTransform.GetComponent<Image>();
			component.sprite = m_JinDuSprites[0];
			Button button = rectTransform.FindChildCustom<Button>("Button");
			button.SetActivate(active: false);
			m_CreatedJinDuItems.Add(rectTransform);
			int value2 = 0;
			WorldManager.Instance.m_PlayerEntity.m_JieMiQuestJinDu.TryGetValue(m_QuestLog.m_questPro.Id, out value2);
			if (i >= value2)
			{
				continue;
			}
			component.sprite = m_JinDuSprites[1];
			int index = i;
			button.SetActivate(active: true);
			button.onClick.AddListener(delegate
			{
				AudioController.PlayBtn("system_tongyongdj");
				if (WorldManager.Instance.m_PlayerEntity.m_JieMiQuestJinDuSunXu.TryGetValue(m_QuestLog.m_questPro.Id, out var value4) && value4.Count > index)
				{
					QuestJieMi infoById3 = QuestJieMi.GetInfoById(value4[index]);
					if (playerEntity.m_JieMiQuestJinDuIsSuccess.TryGetValue(infoById3.Id, out var value5))
					{
						if (value5 == 1)
						{
							ShowQuestJieMiSiKaoSuccess(infoById3);
						}
						else
						{
							OpenSiKao();
							SetFailSiKao(infoById3);
						}
					}
				}
			});
		}
		int num = ((jiemiPairCount - 1 >= 0) ? (jiemiPairCount - 1) : 0);
		m_JinDuContent.anchoredPosition = new Vector2(m_JinDuContentOriginPos.x, m_JinDuContentOriginPos.y + (float)(66 * num));
		m_KaiShiTuiLunBtn.interactable = false;
		if (WorldManager.Instance.m_PlayerEntity.m_JieMiQuestJinDu.TryGetValue(m_QuestLog.m_questPro.Id, out var value3) && value3 >= jiemiPairCount)
		{
			m_KaiShiTuiLunBtn.interactable = true;
			m_jindutipimg.sprite = m_KaiShiTuiLun;
		}
		m_jindutipimg.SetNativeSize();
	}

	public void RefreshZhengCiList()
	{
		List<int> list = new List<int>();
		list.AddRange(zhengciIdList);
		foreach (int choosedId in m_ChoosedIdList)
		{
			list.Remove(choosedId);
		}
		if (WorldManager.Instance.m_PlayerEntity.m_JieMiQuestClosedIds.TryGetValue(m_QuestLog.m_questPro.Id, out var value))
		{
			foreach (int item in value)
			{
				list.Remove(item);
			}
		}
		int i = 0;
		for (int j = (m_ZhengCiPage - 1) * 6; j < m_ZhengCiPage * 6 && j < list.Count; j++)
		{
			QuestJieMi infoById = QuestJieMi.GetInfoById(list[j]);
			if (infoById != null && i < m_CreatedZhengCiItems.Count)
			{
				JieMiViewTuiLunZhengCiItem jieMiViewTuiLunZhengCiItem = m_CreatedZhengCiItems[i];
				jieMiViewTuiLunZhengCiItem.SetActivate(active: true);
				jieMiViewTuiLunZhengCiItem.SetData(infoById);
				i++;
			}
		}
		for (; i < m_CreatedZhengCiItems.Count; i++)
		{
			m_CreatedZhengCiItems[i].SetActivate(active: false);
		}
	}

	public void RefreshXianSuoList()
	{
		List<int> list = new List<int>();
		list.AddRange(xiansuoIdList);
		foreach (int choosedId in m_ChoosedIdList)
		{
			list.Remove(choosedId);
		}
		if (WorldManager.Instance.m_PlayerEntity.m_JieMiQuestClosedIds.TryGetValue(m_QuestLog.m_questPro.Id, out var value))
		{
			foreach (int item in value)
			{
				list.Remove(item);
			}
		}
		int i = 0;
		for (int j = (m_XianSuoPage - 1) * 6; j < m_XianSuoPage * 6 && j < list.Count; j++)
		{
			QuestJieMi infoById = QuestJieMi.GetInfoById(list[j]);
			if (infoById != null && i < m_CreatedXianSuoItems.Count)
			{
				JieMiViewTuiLunXianSuoItem jieMiViewTuiLunXianSuoItem = m_CreatedXianSuoItems[i];
				jieMiViewTuiLunXianSuoItem.SetActivate(active: true);
				jieMiViewTuiLunXianSuoItem.SetData(infoById);
				i++;
			}
		}
		for (; i < m_CreatedXianSuoItems.Count; i++)
		{
			m_CreatedXianSuoItems[i].SetActivate(active: false);
		}
	}

	public void Open()
	{
		this.SetActivate(active: true);
		m_ChoosedIdList.Clear();
	}

	public void Close()
	{
		this.SetActivate(active: false);
		JieMiView.Instance.m_BgMask.SetActivate(active: true);
		JieMiView.Instance.JRefresh();
		foreach (Image drageImage in m_DrageImages)
		{
			drageImage.SetActivate(active: false);
		}
	}

	public RectTransform GetOrCreateDragItem()
	{
		RectTransform rectTransform = null;
		foreach (Image drageImage in m_DrageImages)
		{
			if (!drageImage.gameObject.activeSelf)
			{
				rectTransform = drageImage.GetComponent<RectTransform>();
			}
		}
		if (rectTransform == null)
		{
			RectTransform rectTransform2 = UnityEngine.Object.Instantiate(m_DragImagPrefab, base.transform);
			Image component = rectTransform2.GetComponent<Image>();
			m_DrageImages.Add(component);
			rectTransform = rectTransform2;
		}
		rectTransform.SetActivate(active: true);
		return rectTransform;
	}

	public void ShowZhengCiTip(JieMiViewTuiLunZhengCiItem jieMiViewTuiLunZhengCiItem)
	{
		m_ZhengCiTip.SetActivate(active: true);
		TextMeshProUGUI text = m_ZhengCiTip.FindChildCustom<TextMeshProUGUI>("zhengcitiptext");
		text.SetLocalText(Stringlang.GetStr(jieMiViewTuiLunZhengCiItem.m_QuestJieMi.descId));
		if (!QuestJieMi.CheckStrShowCondition(jieMiViewTuiLunZhengCiItem.m_QuestJieMi.Id))
		{
			text.SetLocalText(Stringlang.GetStr(jieMiViewTuiLunZhengCiItem.m_QuestJieMi.desc2));
		}
	}

	public void ShowXianSuoTip(JieMiViewTuiLunXianSuoItem jieMiViewTuiLunXianSuoItem)
	{
		m_ZhengCiTip.SetActivate(active: true);
		TextMeshProUGUI text = m_ZhengCiTip.FindChildCustom<TextMeshProUGUI>("zhengcitiptext");
		text.SetLocalText(ItemPrototype.GetBaseDescStr(jieMiViewTuiLunXianSuoItem.m_QuestJieMi.roleItemId));
		if (!QuestJieMi.CheckStrShowCondition(jieMiViewTuiLunXianSuoItem.m_QuestJieMi.Id))
		{
			text.SetLocalText(Stringlang.GetStr(jieMiViewTuiLunXianSuoItem.m_QuestJieMi.desc2));
		}
	}

	public void HideTip()
	{
		m_ZhengCiTip.SetActivate(active: false);
	}

	public void UnSelectAll()
	{
		m_SelectZhengCiItem?.UnSelect();
		m_SelectXianSuoItem?.UnSelect();
		m_SelectZhengCiItem = null;
		m_SelectXianSuoItem = null;
	}

	public void AddChooseId(int id)
	{
		m_ChoosedIdList.Add(id);
	}

	public void RemoveChooseId(int id)
	{
		m_ChoosedIdList.Remove(id);
	}

	public void ReplaceChoosedItem(JieMiViewTuiLunDragImg jieMiViewTuiLunDragImg)
	{
		foreach (Image drageImage in m_DrageImages)
		{
			if (drageImage.gameObject.activeSelf && !(drageImage.transform == jieMiViewTuiLunDragImg.transform) && drageImage.GetComponent<RectTransform>().anchoredPosition == jieMiViewTuiLunDragImg.GetComponent<RectTransform>().anchoredPosition)
			{
				RemoveChooseId(drageImage.GetComponent<JieMiViewTuiLunDragImg>().m_QuestJieMi.Id);
				drageImage.SetActivate(active: false);
			}
		}
	}

	public void CheckTuiLun()
	{
		if (m_ChoosedIdList.Count < 2)
		{
			return;
		}
		bool flag = true;
		foreach (int choosedId in m_ChoosedIdList)
		{
			if (!QuestJieMi.mMatchDic.ContainsKey(choosedId))
			{
				Tools.ShowItemUsedPop(LocalString.norelationwithxiansuo);
				AudioController.PlayBtn("system_jiemiwu");
				flag = false;
				break;
			}
			foreach (int choosedId2 in m_ChoosedIdList)
			{
				if (choosedId2 != choosedId && !QuestJieMi.mMatchDic[choosedId].Contains(choosedId2))
				{
					Tools.ShowItemUsedPop(LocalString.norelationwithxiansuo);
					AudioController.PlayBtn("system_jiemiwu");
					flag = false;
					break;
				}
			}
		}
		if (!flag)
		{
			m_ChoosedIdList.Clear();
			foreach (Image drageImage in m_DrageImages)
			{
				drageImage.SetActivate(active: false);
			}
			Refresh();
		}
		else
		{
			if (!flag || !QuestJieMi.mMatchDic.ContainsKey(m_ChoosedIdList[0]) || QuestJieMi.mMatchDic[m_ChoosedIdList[0]].Count != m_ChoosedIdList.Count - 1)
			{
				return;
			}
			QuestJieMi questJieMi = null;
			foreach (int choosedId3 in m_ChoosedIdList)
			{
				QuestJieMi infoById = QuestJieMi.GetInfoById(choosedId3);
				if (infoById.questionDescId != 0 && Tools.IsStrAvailable(infoById.strAnswer))
				{
					questJieMi = infoById;
					break;
				}
			}
			if (questJieMi != null)
			{
				OpenSiKao();
				SetSiKao(questJieMi);
			}
		}
	}

	private void KaiShiTuiLun()
	{
		int value = 0;
		int value2 = 0;
		if (!WorldManager.Instance.m_PlayerEntity.m_JieMiQuestJinDu.TryGetValue(m_QuestLog.m_questPro.Id, out value))
		{
			return;
		}
		AudioController.PlayBtn("system_jiemituilun");
		WorldManager.Instance.m_PlayerEntity.m_JieMiQuestRightCount.TryGetValue(m_QuestLog.m_questPro.Id, out value2);
		if (value >= jiemiPairCount)
		{
			if (value2 == jiemiPairCount)
			{
				animationTrue.SetActivate(active: true);
				AudioController.PlayBtn("system_jiemiwan");
				StartCoroutine(OnTweenTruePlayRoutine(mbTrue: true));
			}
			else
			{
				animationFalse.SetActivate(active: true);
				StartCoroutine(OnTweenTruePlayRoutine(mbTrue: false));
			}
		}
		JieMiQuestView.Instance.m_Yindao.OnNextYindao();
	}

	private IEnumerator OnTweenTruePlayRoutine(bool mbTrue)
	{
		m_KaiShiTuiLunBtn.interactable = false;
		if (mbTrue)
		{
			AudioController.PlayBtn("system_jiemitlzq");
			yield return new WaitForSeconds(3f);
			animationTrue.SetActivate(active: false);
			animationFalse.SetActivate(active: false);
			m_KaiShiTuiLunBtn.interactable = true;
			WorldManager.Instance.m_PlayerEntity.m_Quest.FinishQuest(m_QuestLog.m_questPro.Id, isForceFinish: true);
			while (FormManager.Instance.GetForm(FormType.FORM_TYPE_NPC_CHAT) as NpcChatView != null)
			{
				yield return null;
			}
			JieMiView.Instance.Close();
			JieMiQuestView.Instance?.Refresh();
		}
		else
		{
			AudioController.PlayBtn("system_jiemitlcw");
			yield return new WaitForSeconds(3f);
			animationTrue.SetActivate(active: false);
			animationFalse.SetActivate(active: false);
			m_KaiShiTuiLunBtn.interactable = true;
			WorldManager.Instance.m_PlayerEntity.m_JieMiQuestJinDu.Remove(m_QuestLog.m_questPro.Id);
			WorldManager.Instance.m_PlayerEntity.m_JieMiQuestClosedIds.Remove(m_QuestLog.m_questPro.Id);
			WorldManager.Instance.m_PlayerEntity.m_JieMiQuestRightCount.Remove(m_QuestLog.m_questPro.Id);
			Refresh();
		}
	}

	public void OpenSiKao()
	{
		m_MaskSiKao.SetActivate(active: true);
		m_MaskSiKao.SetAsLastSibling();
	}

	public void SetSiKao(QuestJieMi questJieMi, bool isReSiKao = false)
	{
		m_CurrentSikaoQuestJieMi = questJieMi;
		m_IsReSiKao = isReSiKao;
		m_SiKaoDes.SetLocalText(Stringlang.GetStr(questJieMi.questionDescId));
		foreach (RectTransform createdSiKaoItem in m_CreatedSiKaoItems)
		{
			UnityEngine.Object.Destroy(createdSiKaoItem.gameObject);
		}
		m_CreatedSiKaoItems.Clear();
		string[] array = questJieMi.strAnswer.Split("|");
		for (int i = 0; i < 4; i++)
		{
			if (i < array.Length)
			{
				RectTransform rectTransform = UnityEngine.Object.Instantiate(m_SiKaoItemPrefab, m_SiKaoContent);
				rectTransform.SetActivate(active: true);
				rectTransform.GetComponent<JieMiViewSiKaoItem>().SetData(int.Parse(array[i]));
				m_CreatedSiKaoItems.Add(rectTransform);
			}
		}
	}

	public void SetFailSiKao(QuestJieMi questJieMi)
	{
		m_CurrentSikaoQuestJieMi = questJieMi;
		m_SiKaoDes.SetLocalText(LocalString.thinkingerror);
		foreach (RectTransform createdSiKaoItem in m_CreatedSiKaoItems)
		{
			UnityEngine.Object.Destroy(createdSiKaoItem.gameObject);
		}
		m_CreatedSiKaoItems.Clear();
		RectTransform rectTransform = UnityEngine.Object.Instantiate(m_SiKaoItemPrefab, m_SiKaoContent);
		rectTransform.SetActivate(active: true);
		rectTransform.GetComponent<JieMiViewSiKaoItem>().SetData(LocalString.yes, delegate
		{
			SetSiKao(questJieMi, isReSiKao: true);
		});
		m_CreatedSiKaoItems.Add(rectTransform);
		rectTransform = UnityEngine.Object.Instantiate(m_SiKaoItemPrefab, m_SiKaoContent);
		rectTransform.SetActivate(active: true);
		rectTransform.GetComponent<JieMiViewSiKaoItem>().SetData(LocalString.no, delegate
		{
			CloseSiKao(refresh: false);
		});
		m_CreatedSiKaoItems.Add(rectTransform);
	}

	public void CloseSiKao(bool refresh = true)
	{
		m_MaskSiKao.SetActivate(active: false);
		if (!refresh)
		{
			return;
		}
		m_ChoosedIdList.Clear();
		foreach (Image drageImage in m_DrageImages)
		{
			drageImage.SetActivate(active: false);
		}
		Refresh();
	}

	public void OnSelectSiKaoItem(int strId)
	{
		CloseSiKao(refresh: false);
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		if (!playerEntity.m_JieMiQuestClosedIds.ContainsKey(m_QuestLog.m_questPro.Id))
		{
			playerEntity.m_JieMiQuestClosedIds[m_QuestLog.m_questPro.Id] = new List<int>();
		}
		playerEntity.m_JieMiQuestClosedIds[m_QuestLog.m_questPro.Id].AddRange(m_ChoosedIdList);
		m_ChoosedIdList.Clear();
		foreach (Image drageImage in m_DrageImages)
		{
			drageImage.SetActivate(active: false);
		}
		if (!playerEntity.m_JieMiQuestRightCount.ContainsKey(m_QuestLog.m_questPro.Id))
		{
			playerEntity.m_JieMiQuestRightCount[m_QuestLog.m_questPro.Id] = 0;
		}
		if (!playerEntity.m_JieMiQuestJinDu.ContainsKey(m_QuestLog.m_questPro.Id))
		{
			playerEntity.m_JieMiQuestJinDu[m_QuestLog.m_questPro.Id] = 0;
		}
		if (!m_IsReSiKao)
		{
			playerEntity.m_JieMiQuestJinDu[m_QuestLog.m_questPro.Id]++;
		}
		if (!playerEntity.m_JieMiQuestJinDuSunXu.ContainsKey(m_QuestLog.m_questPro.Id))
		{
			playerEntity.m_JieMiQuestJinDuSunXu[m_QuestLog.m_questPro.Id] = new List<int>();
		}
		if (!playerEntity.m_JieMiQuestJinDuSunXu[m_QuestLog.m_questPro.Id].Contains(m_CurrentSikaoQuestJieMi.Id))
		{
			playerEntity.m_JieMiQuestJinDuSunXu[m_QuestLog.m_questPro.Id].Add(m_CurrentSikaoQuestJieMi.Id);
		}
		playerEntity.m_JieMiQuestJinDuIsSuccess[m_CurrentSikaoQuestJieMi.Id] = ((strId == m_CurrentSikaoQuestJieMi.rightAnswerId) ? 1 : 0);
		if (strId == m_CurrentSikaoQuestJieMi.rightAnswerId)
		{
			WorldManager.Instance.m_PlayerEntity.m_JieMiQuestRightCount[m_QuestLog.m_questPro.Id]++;
			ShowQuestJieMiSiKaoSuccess(m_CurrentSikaoQuestJieMi);
		}
		else
		{
			AudioController.PlayBtn("system_jiemicuowu");
		}
		Refresh();
	}

	private void ShowQuestJieMiSiKaoSuccess(QuestJieMi questJieMi)
	{
		AudioController.PlayBtn("system_jiemizhengque");
		if (questJieMi.successDialogid > 0)
		{
			NpcChatView obj = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView;
			obj.OnDialogClose = delegate
			{
				if (questJieMi.scriptId > 0)
				{
					AutomatScriptManager.Instance.ExeScript((uint)questJieMi.scriptId, null, AutomatScript.ScriptType.ST_NONE);
				}
			};
			obj.ShowNpcTalk(questJieMi.successDialogid, 0L);
		}
		else if (questJieMi.scriptId > 0)
		{
			AutomatScriptManager.Instance.ExeScript((uint)questJieMi.scriptId, null, AutomatScript.ScriptType.ST_NONE);
		}
	}
}
