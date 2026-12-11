using System;
using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AchievementItem : MonoBehaviour
{
	public AchievementView mainView;

	public List<AchievementTrigger> m_achievementTrigger;

	public GameObject m_DesRoot;

	public RectTransform content;

	public TextMeshProUGUI title;

	public Image img_bg;

	public Image img_red;

	public Image img_select;

	public Sprite[] sp_bg;

	private bool hasFinish;

	private bool allFinish;

	public ScrollRect scrollRect;

	public AchievementPrefab[] itemList;

	public Button btn_Left;

	public Button btn_Right;

	public TextMeshProUGUI txt_Title;

	public TextMeshProUGUI txt_Count;

	public Image bg;

	public List<Sprite> sprites;

	private int finishCount;

	public int curIndex;

	public int maxIndex;

	private void OnDisable()
	{
	}

	private void Awake()
	{
		PointerInOutClickComponnet orAddComponent = img_bg.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = OnShowTip;
		orAddComponent.On_MouseOut = OnHideTip;
		orAddComponent.On_MouseClick = OnClickTip;
		img_select.SetActivate(active: false);
		m_DesRoot.SetActive(value: false);
		img_red.SetActivate(active: false);
		btn_Left.onClick.AddListener(OnClickLeft);
		btn_Right.onClick.AddListener(OnClickRight);
	}

	private void OnClickTip(PointerEventData obj)
	{
		OnClick();
	}

	private void OnShowTip(PointerEventData obj)
	{
		img_select.SetActivate(active: true);
	}

	private void OnHideTip(PointerEventData obj)
	{
		img_select.SetActivate(active: false);
	}

	public void RefreshCount()
	{
		txt_Count.SetLocalText($"{finishCount}/{m_achievementTrigger.Count}");
	}

	public void OnInit(List<AchievementTrigger> list)
	{
		curIndex = 0;
		m_achievementTrigger = list;
		m_DesRoot.SetActive(value: false);
		title.SetLocalText(Stringlang.GetStr(m_achievementTrigger[m_achievementTrigger.Count - 1].name));
		txt_Title.SetLocalText(Stringlang.GetStr(m_achievementTrigger[m_achievementTrigger.Count - 1].name));
		hasFinish = CheckFinish();
		RefreshCount();
		if (bg != null)
		{
			bg.sprite = sprites[(!hasFinish && !allFinish) ? 1 : 0];
		}
		img_bg.sprite = sp_bg[(!hasFinish && !allFinish) ? 1 : 0];
		if (mainView.clickGroup == m_achievementTrigger[0].group)
		{
			OnClick();
		}
		if (scrollRect != null)
		{
			scrollRect.horizontalNormalizedPosition = 0f;
		}
	}

	public bool CheckFinish()
	{
		allFinish = false;
		img_red.SetActivate(active: false);
		finishCount = 0;
		bool result = false;
		for (int i = 0; i < m_achievementTrigger.Count; i++)
		{
			if (AchievementView.Instance.CheckFinish(m_achievementTrigger[i]) == 1)
			{
				img_red.SetActivate(active: true);
				result = true;
			}
			else if (AchievementView.Instance.CheckFinish(m_achievementTrigger[i]) == 2)
			{
				finishCount++;
			}
		}
		if (finishCount >= m_achievementTrigger.Count)
		{
			allFinish = true;
		}
		return result;
	}

	public void OnPool()
	{
		for (int num = content.childCount - 1; num >= 0; num--)
		{
			AchievementPrefab component = content.GetChild(num).GetComponent<AchievementPrefab>();
			AchievementView.Instance.OnEnQueueJieduan(component);
		}
	}

	public void OnClick()
	{
		if (mainView.lastItem != null && mainView.lastItem != this && mainView.lastItem.m_DesRoot.activeInHierarchy)
		{
			mainView.lastItem.m_DesRoot.SetActive(value: false);
		}
		if (m_DesRoot.activeInHierarchy)
		{
			AchievementView.Instance.OnRefreshTitle(isInit: false);
		}
		else
		{
			mainView.lastItem = this;
			m_DesRoot.SetActive(value: true);
			OnRefreshContent();
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(content);
		LayoutRebuilder.ForceRebuildLayoutImmediate(mainView.content);
	}

	private void OnClickLeft()
	{
		if (curIndex > 0)
		{
			curIndex--;
			OnRefreshContent();
		}
	}

	private void OnClickRight()
	{
		if (curIndex < maxIndex - 1)
		{
			curIndex++;
			OnRefreshContent();
		}
	}

	private void OnRefreshContent()
	{
		maxIndex = (int)Math.Ceiling((float)m_achievementTrigger.Count / ((float)itemList.Length * 1f));
		for (int i = 0; i < itemList.Length; i++)
		{
			if (m_achievementTrigger.Count - curIndex * itemList.Length <= i)
			{
				itemList[i].SetActivate(active: false);
			}
			else
			{
				itemList[i].OnInit(m_achievementTrigger[i + curIndex * itemList.Length], this);
			}
		}
	}
}
