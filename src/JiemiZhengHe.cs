using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JiemiZhengHe : MonoBehaviour
{
	public GameObject bgjiemizhenghe;

	public JiemiSearch jiemiSearch;

	public UIItemGrid gridZhengCi;

	public UIItemGrid gridXianSuo;

	public GameObject gbSiKao;

	public TextMeshProUGUI descSiKao;

	public UIItemGrid gridSiKaoAnswer;

	public UIItemGrid gridProgress;

	public Slider slider;

	public Button btnTuiLun;

	public TextMeshProUGUI questName;

	public TextMeshProUGUI questDesc;

	public GameObject dragTarget;

	public DOTweenAnimation m_tweenGbFalse;

	public DOTweenAnimation m_tweenGbTrue;

	public TextMeshProUGUI selectedDescName;

	public TextMeshProUGUI selectedDesc;

	private List<int> choosedIdList = new List<int>();

	private QuestJieMi curQuestJieMi;

	private bool mbSuccess;

	private int jiemiTotalCount;

	private int curLeftCount;

	private static float totalLength = 693f;

	private LifeItemSlot lifeItemSlot;

	private QuestLog m_QuestLog;

	private bool mbfirstLog;

	private List<int> zhengciIdList = new List<int>();

	private List<int> xiansuoIdList = new List<int>();

	private List<int> zhengciRemovedIdList = new List<int>();

	private List<int> xiansuoRemovedIdList = new List<int>();

	public void Open(LifeItemSlot _liftItemSlot, QuestLog _questLog, int _jiemiCount, List<int> _zhengciIdList, List<int> _xiansuoIdList, bool _mbfirstLog)
	{
		base.gameObject.SetActive(value: true);
		bgjiemizhenghe.SetActive(value: true);
		zhengciIdList.Clear();
		xiansuoIdList.Clear();
		foreach (int _zhengciId in _zhengciIdList)
		{
			zhengciIdList.Add(_zhengciId);
		}
		foreach (int _xiansuoId in _xiansuoIdList)
		{
			xiansuoIdList.Add(_xiansuoId);
		}
		lifeItemSlot = _liftItemSlot;
		m_QuestLog = _questLog;
		mbfirstLog = _mbfirstLog;
		choosedIdList.Clear();
		curQuestJieMi = null;
		mbSuccess = true;
		gbSiKao.SetActive(value: false);
		slider.value = 0f;
		btnTuiLun.gameObject.SetActive(value: true);
		btnTuiLun.interactable = false;
		questName.SetLocalText(QuestPrototype.GetNameStr(_questLog.m_questPro));
		questDesc.SetLocalText("");
		jiemiTotalCount = _jiemiCount;
		curLeftCount = jiemiTotalCount;
		float num = (totalLength - (float)((jiemiTotalCount - 1) * 12)) / (float)jiemiTotalCount;
		gridProgress.GetComponent<HorizontalLayoutGroup>().padding.left = (int)num;
		gridProgress.GetComponent<HorizontalLayoutGroup>().spacing = num;
		List<UIItemData> list = new List<UIItemData>();
		for (int i = 0; i < jiemiTotalCount - 1; i++)
		{
			JiemiSearchProgressItemData item = new JiemiSearchProgressItemData();
			list.Add(item);
		}
		gridProgress.DataProvider = list;
		List<UIItemData> list2 = new List<UIItemData>();
		foreach (int zhengciId in zhengciIdList)
		{
			QuestJieMi infoById = QuestJieMi.GetInfoById(zhengciId);
			if (infoById != null && QuestJieMi.CheckStrShowCondition(infoById.Id))
			{
				JiemiSearchItemData jiemiSearchItemData = new JiemiSearchItemData();
				jiemiSearchItemData.jieMiType = JieMiType.ZhengCi;
				jiemiSearchItemData.id = zhengciId;
				list2.Add(jiemiSearchItemData);
			}
		}
		gridZhengCi.AutoSelect = false;
		gridZhengCi.DataProvider = list2;
		List<UIItemData> list3 = new List<UIItemData>();
		foreach (int xiansuoId in xiansuoIdList)
		{
			QuestJieMi infoById2 = QuestJieMi.GetInfoById(xiansuoId);
			if (infoById2 != null && QuestJieMi.CheckStrShowCondition(infoById2.Id))
			{
				JiemiSearchItemData jiemiSearchItemData2 = new JiemiSearchItemData();
				jiemiSearchItemData2.jieMiType = JieMiType.XianSuo;
				jiemiSearchItemData2.id = xiansuoId;
				list3.Add(jiemiSearchItemData2);
			}
		}
		gridXianSuo.AutoSelect = false;
		gridXianSuo.DataProvider = list3;
		selectedDescName.SetLocalText("");
		selectedDesc.SetLocalText("");
	}

	public void Close()
	{
		bgjiemizhenghe.SetActive(value: false);
		base.gameObject.SetActive(value: false);
		gbSiKao.SetActive(value: false);
		choosedIdList.Clear();
		curQuestJieMi = null;
		zhengciIdList.Clear();
		xiansuoIdList.Clear();
		zhengciRemovedIdList.Clear();
		xiansuoRemovedIdList.Clear();
		while (dragTarget.transform.childCount > 0)
		{
			Object.DestroyImmediate(dragTarget.transform.GetChild(0).gameObject);
		}
	}

	public void OnDragFinish(JiemiSearchItemSlot jiemiSearchItemSlot, bool mbPosMatch)
	{
		if (jiemiSearchItemSlot == null || jiemiSearchItemSlot.itemData == null)
		{
			return;
		}
		JiemiSearchItemData itemData = jiemiSearchItemSlot.itemData;
		int id = itemData.id;
		AudioController.PlayBtn("system_jiemifang");
		bool flag = false;
		if (mbPosMatch && !choosedIdList.Contains(id))
		{
			choosedIdList.Add(id);
			flag = true;
		}
		if (flag)
		{
			jiemiSearchItemSlot.transform.SetParent(dragTarget.transform, worldPositionStays: true);
			jiemiSearchItemSlot.CanDrag = false;
			RectTransform component = jiemiSearchItemSlot.transform.GetComponent<RectTransform>();
			component.anchorMin = new Vector2(0.5f, 0.5f);
			component.anchorMax = new Vector2(0.5f, 0.5f);
			component.pivot = new Vector2(0.5f, 0.5f);
			component.anchoredPosition = Vector2.zero;
			switch (itemData.jieMiType)
			{
			case JieMiType.ZhengCi:
				zhengciIdList.Remove(id);
				zhengciRemovedIdList.Add(id);
				break;
			case JieMiType.XianSuo:
				xiansuoIdList.Remove(id);
				xiansuoRemovedIdList.Add(id);
				break;
			}
			RefreshJieMiLists();
		}
		else
		{
			RefreshJiemiItems(itemData);
		}
		if (choosedIdList.Count <= 0)
		{
			return;
		}
		bool flag2 = true;
		if (choosedIdList.Count >= 2)
		{
			foreach (int choosedId in choosedIdList)
			{
				if (QuestJieMi.mMatchDic.ContainsKey(choosedId))
				{
					continue;
				}
				while (dragTarget.transform.childCount > 0)
				{
					Object.DestroyImmediate(dragTarget.transform.GetChild(0).gameObject);
				}
				foreach (int zhengciRemovedId in zhengciRemovedIdList)
				{
					if (!zhengciIdList.Contains(zhengciRemovedId))
					{
						zhengciIdList.Add(zhengciRemovedId);
					}
				}
				foreach (int xiansuoRemovedId in xiansuoRemovedIdList)
				{
					if (!xiansuoIdList.Contains(xiansuoRemovedId))
					{
						xiansuoIdList.Add(xiansuoRemovedId);
					}
				}
				RefreshJieMiLists();
				choosedIdList.Clear();
				xiansuoRemovedIdList.Clear();
				zhengciRemovedIdList.Clear();
				Tools.ShowItemUsedPop(LocalString.norelationwithxiansuo);
				AudioController.PlayBtn("system_jiemiwu");
				flag2 = false;
				break;
			}
		}
		if (!flag2 || !QuestJieMi.mMatchDic.ContainsKey(choosedIdList[0]) || QuestJieMi.mMatchDic[choosedIdList[0]].Count != choosedIdList.Count - 1)
		{
			return;
		}
		while (dragTarget.transform.childCount > 0)
		{
			Object.DestroyImmediate(dragTarget.transform.GetChild(0).gameObject);
		}
		gbSiKao.SetActive(value: true);
		foreach (int choosedId2 in choosedIdList)
		{
			QuestJieMi infoById = QuestJieMi.GetInfoById(choosedId2);
			if (infoById.questionDescId != 0 && Tools.IsStrAvailable(infoById.strAnswer))
			{
				curQuestJieMi = infoById;
				break;
			}
		}
		if (curQuestJieMi != null)
		{
			descSiKao.SetLocalText(QuestJieMi.GetQuestionDescStr(curQuestJieMi.Id));
			List<UIItemData> list = new List<UIItemData>();
			foreach (int answerId in QuestJieMi.GetAnswerIdList(curQuestJieMi.Id))
			{
				JiemiSearchSiKaoItemData jiemiSearchSiKaoItemData = new JiemiSearchSiKaoItemData();
				jiemiSearchSiKaoItemData.id = answerId;
				list.Add(jiemiSearchSiKaoItemData);
			}
			gridSiKaoAnswer.DataProvider = list;
		}
		choosedIdList.Clear();
		xiansuoRemovedIdList.Clear();
		zhengciRemovedIdList.Clear();
	}

	private void RefreshJieMiLists()
	{
		List<UIItemData> list = new List<UIItemData>();
		foreach (int zhengciId in zhengciIdList)
		{
			QuestJieMi infoById = QuestJieMi.GetInfoById(zhengciId);
			if (infoById != null && QuestJieMi.CheckStrShowCondition(infoById.Id))
			{
				JiemiSearchItemData jiemiSearchItemData = new JiemiSearchItemData();
				jiemiSearchItemData.jieMiType = JieMiType.ZhengCi;
				jiemiSearchItemData.id = zhengciId;
				jiemiSearchItemData.index = zhengciIdList.IndexOf(zhengciId);
				list.Add(jiemiSearchItemData);
			}
		}
		gridZhengCi.AutoSelect = false;
		gridZhengCi.DataProvider = list;
		List<UIItemData> list2 = new List<UIItemData>();
		foreach (int xiansuoId in xiansuoIdList)
		{
			QuestJieMi infoById2 = QuestJieMi.GetInfoById(xiansuoId);
			if (infoById2 != null && QuestJieMi.CheckStrShowCondition(infoById2.Id))
			{
				JiemiSearchItemData jiemiSearchItemData2 = new JiemiSearchItemData();
				jiemiSearchItemData2.jieMiType = JieMiType.XianSuo;
				jiemiSearchItemData2.id = xiansuoId;
				jiemiSearchItemData2.index = xiansuoIdList.IndexOf(xiansuoId);
				list2.Add(jiemiSearchItemData2);
			}
		}
		gridXianSuo.AutoSelect = false;
		gridXianSuo.DataProvider = list2;
	}

	private void RefreshJiemiItems(JiemiSearchItemData jiemiSearchItemData)
	{
		switch (jiemiSearchItemData.jieMiType)
		{
		case JieMiType.ZhengCi:
			gridZhengCi.gameObject.SetActive(value: false);
			gridZhengCi.gameObject.SetActive(value: true);
			break;
		case JieMiType.XianSuo:
			gridXianSuo.gameObject.SetActive(value: false);
			gridXianSuo.gameObject.SetActive(value: true);
			break;
		}
	}

	public void CheckSiKaoAnswer(int selectedAnswerId)
	{
		if (curQuestJieMi != null)
		{
			gbSiKao.SetActive(value: false);
			curLeftCount--;
			if (curLeftCount == 0)
			{
				btnTuiLun.interactable = true;
			}
			slider.value = (float)(jiemiTotalCount - curLeftCount) / (float)jiemiTotalCount;
			JiemiSearchProgressSlot jiemiSearchProgressSlot = gridProgress.GetSlot(jiemiTotalCount - curLeftCount - 1) as JiemiSearchProgressSlot;
			if (jiemiSearchProgressSlot != null)
			{
				jiemiSearchProgressSlot.ShowLiang();
			}
			if (curQuestJieMi.rightAnswerId != selectedAnswerId)
			{
				mbSuccess = false;
			}
		}
	}

	public void OnClickTuiLun()
	{
		btnTuiLun.interactable = false;
		AudioController.PlayBtn("system_jiemituilun");
		if (mbSuccess)
		{
			m_tweenGbTrue.DORestart();
			StartCoroutine(OnTweenTruePlayRoutine(mbTrue: true));
		}
		else
		{
			m_tweenGbFalse.DORestart();
			StartCoroutine(OnTweenTruePlayRoutine(mbTrue: false));
		}
	}

	private IEnumerator OnTweenTruePlayRoutine(bool mbTrue)
	{
		if (mbTrue)
		{
			AudioController.PlayBtn("system_jiemiwan");
			yield return new WaitForSeconds(m_tweenGbTrue.duration);
			btnTuiLun.interactable = true;
			if (lifeItemSlot != null)
			{
				lifeItemSlot.ActiveJieMiQuest(mbfirstLog);
			}
			else if (m_QuestLog != null)
			{
				WorldManager.Instance.m_PlayerEntity.m_Quest.FinishQuest(m_QuestLog.m_questPro.Id, isForceFinish: true);
				Form form = FormManager.Instance.Find("LifeView");
				if (form != null && !form.SafeClose())
				{
					form.Close();
				}
			}
		}
		else
		{
			yield return new WaitForSeconds(m_tweenGbFalse.duration);
			btnTuiLun.interactable = true;
			if (jiemiSearch != null)
			{
				jiemiSearch.OnClickZhengHe();
			}
		}
	}
}
