using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ExperienceMap : MonoBehaviour
{
	[Header("UI Component")]
	public Transform startPos;

	public ExpRegulator regulator;

	public GameObject objNoexp;

	public GameObject objBG;

	public GameObject objView;

	public GameObject objCorona;

	public TextMeshProUGUI[] txts_Year;

	public TextMeshProUGUI[] txts_Month;

	public RectTransform rtf_Content;

	public RectTransform rtf_YearDetection;

	public RectTransform rtf_MonthDetection;

	public ScrollRect sr_Rect;

	private List<Experience> exps = new List<Experience>();

	private List<ExpTimeSlotUI> timeSlots = new List<ExpTimeSlotUI>();

	private List<ExperienceElementData> tempExps = new List<ExperienceElementData>();

	private List<ExpSelectedBtnData> lst_Year = new List<ExpSelectedBtnData>();

	private List<ExpSelectedBtnData> lst_Month = new List<ExpSelectedBtnData>();

	private int[] yearOnShow;

	private int[] monthOnShow;

	private bool scrollYear;

	private bool scrollMonth;

	private bool canScrollYear;

	private bool canScrollMonth;

	private bool canscroll;

	private bool scrollFinished;

	private bool refreshed = true;

	private bool showed;

	private float timeToRefresh = 0.25f;

	private float timer;

	private TextMeshProUGUI[] showYearTexts;

	private TextMeshProUGUI[] showMonthTexts;

	private int year;

	private int month;

	private int tempDay = -1;

	private void Update()
	{
		canscroll = false;
		scrollYear = false;
		scrollMonth = false;
		rtf_YearDetection.localScale = Vector2.one;
		rtf_MonthDetection.localScale = Vector2.one;
		if (RectTransformUtility.RectangleContainsScreenPoint(rtf_YearDetection, Input.mousePosition))
		{
			canscroll = true;
			scrollYear = true;
			rtf_YearDetection.localScale = Vector2.one * 1.25f;
		}
		if (RectTransformUtility.RectangleContainsScreenPoint(rtf_MonthDetection, Input.mousePosition))
		{
			canscroll = true;
			scrollMonth = true;
			rtf_MonthDetection.localScale = Vector2.one * 1.25f;
		}
		scrollFinished = true;
		float axis = Input.GetAxis("Mouse ScrollWheel");
		if (axis >= 0.1f)
		{
			UpScroll();
		}
		if (axis <= -0.1f)
		{
			DownScroll();
		}
		if (scrollFinished)
		{
			timer += Time.deltaTime;
			if (timer >= timeToRefresh)
			{
				OnScrollFinished();
			}
		}
	}

	private void UpScroll()
	{
		if (!canscroll)
		{
			return;
		}
		scrollFinished = false;
		timer = 0f;
		if (scrollYear)
		{
			for (int i = 0; i < yearOnShow.Length; i++)
			{
				if (++yearOnShow[i] >= lst_Year.Count)
				{
					yearOnShow[i] = 0;
				}
				showYearTexts[i].SetLocalText(Tools.NumberToChinese(lst_Year[yearOnShow[i]].time));
			}
		}
		if (scrollMonth)
		{
			for (int j = 0; j < monthOnShow.Length; j++)
			{
				if (++monthOnShow[j] >= lst_Year.Count)
				{
					monthOnShow[j] = 0;
				}
				showMonthTexts[j].SetLocalText(Tools.NumberToChinese(lst_Month[monthOnShow[j]].time));
			}
		}
		refreshed = false;
	}

	private void DownScroll()
	{
		if (!canscroll)
		{
			return;
		}
		scrollFinished = false;
		timer = 0f;
		if (scrollYear)
		{
			for (int i = 0; i < yearOnShow.Length; i++)
			{
				if (--yearOnShow[i] < 0)
				{
					yearOnShow[i] = lst_Year.Count - 1;
				}
				showYearTexts[i].SetLocalText(Tools.NumberToChinese(lst_Year[yearOnShow[i]].time));
			}
		}
		if (scrollMonth)
		{
			for (int j = 0; j < monthOnShow.Length; j++)
			{
				if (--monthOnShow[j] < 0)
				{
					monthOnShow[j] = lst_Month.Count - 1;
				}
				showMonthTexts[j].SetLocalText(Tools.NumberToChinese(lst_Month[monthOnShow[j]].time));
			}
		}
		refreshed = false;
	}

	private void OnScrollFinished()
	{
		if (!refreshed)
		{
			year = lst_Year[yearOnShow[0]].time;
			GetMonthesByYear();
			timer = 0f;
			refreshed = true;
		}
	}

	public void InitExperienceMap(long npcid)
	{
		if (showed)
		{
			return;
		}
		yearOnShow = new int[txts_Year.Length];
		monthOnShow = new int[txts_Month.Length];
		showed = true;
		exps = RelationShipManager.Instance.GetExperience(npcid);
		SortExpByTime();
		bool flag = exps.Count <= 0;
		objNoexp.SetActive(flag);
		objView.SetActive(!flag);
		objBG.SetActive(!flag);
		objCorona.SetActive(!flag);
		if (flag)
		{
			return;
		}
		for (int i = 0; i < exps.Count; i++)
		{
			Experience experience = exps[i];
			int year = Tools.GetGameTimeYear(experience.time);
			ExpSelectedBtnData expSelectedBtnData = lst_Year.Find((ExpSelectedBtnData value) => value.time == year);
			if (expSelectedBtnData == null)
			{
				expSelectedBtnData = new ExpSelectedBtnData(year, 0);
				lst_Year.Add(expSelectedBtnData);
			}
		}
		for (int num = 0; num < txts_Year.Length; num++)
		{
			txts_Year[num].gameObject.SetActive(value: false);
		}
		showYearTexts = new TextMeshProUGUI[lst_Year.Count];
		switch (lst_Year.Count)
		{
		case 1:
			txts_Year[0].gameObject.SetActive(value: true);
			showYearTexts[0] = txts_Year[0];
			break;
		case 2:
			txts_Year[0].gameObject.SetActive(value: true);
			showYearTexts[0] = txts_Year[0];
			txts_Year[1].gameObject.SetActive(value: true);
			showYearTexts[1] = txts_Year[1];
			break;
		case 3:
			txts_Year[0].gameObject.SetActive(value: true);
			showYearTexts[0] = txts_Year[0];
			txts_Year[1].gameObject.SetActive(value: true);
			showYearTexts[1] = txts_Year[1];
			txts_Year[txts_Year.Length - 1].gameObject.SetActive(value: true);
			showYearTexts[2] = txts_Year[txts_Year.Length - 1];
			break;
		case 4:
			txts_Year[0].gameObject.SetActive(value: true);
			showYearTexts[0] = txts_Year[0];
			txts_Year[1].gameObject.SetActive(value: true);
			showYearTexts[1] = txts_Year[1];
			txts_Year[2].gameObject.SetActive(value: true);
			showYearTexts[2] = txts_Year[2];
			txts_Year[txts_Year.Length - 1].gameObject.SetActive(value: true);
			showYearTexts[3] = txts_Year[txts_Year.Length - 1];
			break;
		case 5:
			txts_Year[0].gameObject.SetActive(value: true);
			showYearTexts[0] = txts_Year[0];
			txts_Year[1].gameObject.SetActive(value: true);
			showYearTexts[1] = txts_Year[1];
			txts_Year[2].gameObject.SetActive(value: true);
			showYearTexts[2] = txts_Year[2];
			txts_Year[txts_Year.Length - 2].gameObject.SetActive(value: true);
			showYearTexts[3] = txts_Year[txts_Year.Length - 2];
			txts_Year[txts_Year.Length - 1].gameObject.SetActive(value: true);
			showYearTexts[4] = txts_Year[txts_Year.Length - 1];
			break;
		case 6:
			txts_Year[0].gameObject.SetActive(value: true);
			showYearTexts[0] = txts_Year[0];
			txts_Year[1].gameObject.SetActive(value: true);
			showYearTexts[1] = txts_Year[1];
			txts_Year[2].gameObject.SetActive(value: true);
			showYearTexts[2] = txts_Year[2];
			txts_Year[3].gameObject.SetActive(value: true);
			showYearTexts[3] = txts_Year[3];
			txts_Year[txts_Year.Length - 2].gameObject.SetActive(value: true);
			showYearTexts[4] = txts_Year[txts_Year.Length - 2];
			txts_Year[txts_Year.Length - 1].gameObject.SetActive(value: true);
			showYearTexts[5] = txts_Year[txts_Year.Length - 1];
			break;
		case 7:
		{
			for (int num2 = 0; num2 < txts_Year.Length; num2++)
			{
				txts_Year[num2].gameObject.SetActive(value: true);
				showYearTexts[num2] = txts_Year[num2];
			}
			break;
		}
		}
		yearOnShow = new int[lst_Year.Count];
		for (int num3 = 0; num3 < yearOnShow.Length; num3++)
		{
			yearOnShow[num3] = num3;
			showYearTexts[num3].SetLocalText(Tools.NumberToChinese(lst_Year[num3].time));
		}
		this.year = lst_Year[0].time;
		GetMonthesByYear();
	}

	private void GetMonthesByYear()
	{
		if (lst_Month == null)
		{
			lst_Month = new List<ExpSelectedBtnData>();
		}
		else
		{
			lst_Month.Clear();
		}
		for (int i = 0; i < exps.Count; i++)
		{
			Experience experience = exps[i];
			if (Tools.GetGameTimeYear(experience.time) == year)
			{
				int month = Tools.GetGameTimeMonth(experience.time);
				ExpSelectedBtnData expSelectedBtnData = lst_Month.Find((ExpSelectedBtnData value) => value.time == month);
				if (expSelectedBtnData == null)
				{
					expSelectedBtnData = new ExpSelectedBtnData(month, 1);
					lst_Month.Add(expSelectedBtnData);
				}
			}
		}
		ExpSelectedBtnData expSelectedBtnData2 = lst_Month[0];
		this.month = expSelectedBtnData2.time;
		showMonthTexts = new TextMeshProUGUI[lst_Month.Count];
		for (int num = 0; num < txts_Month.Length; num++)
		{
			txts_Month[num].gameObject.SetActive(value: false);
		}
		switch (lst_Month.Count)
		{
		case 1:
			txts_Month[0].gameObject.SetActive(value: true);
			showMonthTexts[0] = txts_Month[0];
			break;
		case 2:
			txts_Month[0].gameObject.SetActive(value: true);
			showMonthTexts[0] = txts_Month[0];
			txts_Month[1].gameObject.SetActive(value: true);
			showMonthTexts[1] = txts_Month[1];
			break;
		case 3:
			txts_Month[0].gameObject.SetActive(value: true);
			showMonthTexts[0] = txts_Month[0];
			txts_Month[1].gameObject.SetActive(value: true);
			showMonthTexts[1] = txts_Month[1];
			txts_Month[txts_Month.Length - 1].gameObject.SetActive(value: true);
			showMonthTexts[2] = txts_Month[txts_Month.Length - 1];
			break;
		case 4:
			txts_Month[0].gameObject.SetActive(value: true);
			showMonthTexts[0] = txts_Month[0];
			txts_Month[1].gameObject.SetActive(value: true);
			showMonthTexts[1] = txts_Month[1];
			txts_Month[2].gameObject.SetActive(value: true);
			showMonthTexts[2] = txts_Month[2];
			txts_Month[txts_Month.Length - 1].gameObject.SetActive(value: true);
			showMonthTexts[3] = txts_Month[txts_Month.Length - 1];
			break;
		case 5:
			txts_Month[0].gameObject.SetActive(value: true);
			showMonthTexts[0] = txts_Month[0];
			txts_Month[1].gameObject.SetActive(value: true);
			showMonthTexts[1] = txts_Month[1];
			txts_Month[2].gameObject.SetActive(value: true);
			showMonthTexts[2] = txts_Month[2];
			txts_Month[txts_Month.Length - 2].gameObject.SetActive(value: true);
			showMonthTexts[3] = txts_Month[txts_Month.Length - 2];
			txts_Month[txts_Month.Length - 1].gameObject.SetActive(value: true);
			showMonthTexts[4] = txts_Month[txts_Month.Length - 1];
			break;
		case 6:
			txts_Month[0].gameObject.SetActive(value: true);
			showMonthTexts[0] = txts_Month[0];
			txts_Month[1].gameObject.SetActive(value: true);
			showMonthTexts[1] = txts_Month[1];
			txts_Month[2].gameObject.SetActive(value: true);
			showMonthTexts[2] = txts_Month[2];
			txts_Month[3].gameObject.SetActive(value: true);
			showMonthTexts[3] = txts_Month[3];
			txts_Month[txts_Month.Length - 2].gameObject.SetActive(value: true);
			showMonthTexts[4] = txts_Month[txts_Month.Length - 2];
			txts_Month[txts_Month.Length - 1].gameObject.SetActive(value: true);
			showMonthTexts[5] = txts_Month[txts_Month.Length - 1];
			break;
		case 7:
			txts_Month[0].gameObject.SetActive(value: true);
			showMonthTexts[0] = txts_Month[0];
			txts_Month[1].gameObject.SetActive(value: true);
			showMonthTexts[1] = txts_Month[1];
			txts_Month[2].gameObject.SetActive(value: true);
			showMonthTexts[2] = txts_Month[2];
			txts_Month[3].gameObject.SetActive(value: true);
			showMonthTexts[3] = txts_Month[3];
			txts_Month[txts_Month.Length - 3].gameObject.SetActive(value: true);
			showMonthTexts[4] = txts_Month[txts_Month.Length - 3];
			txts_Month[txts_Month.Length - 2].gameObject.SetActive(value: true);
			showMonthTexts[5] = txts_Month[txts_Month.Length - 2];
			txts_Month[txts_Month.Length - 1].gameObject.SetActive(value: true);
			showMonthTexts[6] = txts_Month[txts_Month.Length - 1];
			break;
		case 8:
			txts_Month[0].gameObject.SetActive(value: true);
			showMonthTexts[0] = txts_Month[0];
			txts_Month[1].gameObject.SetActive(value: true);
			showMonthTexts[1] = txts_Month[1];
			txts_Month[2].gameObject.SetActive(value: true);
			showMonthTexts[2] = txts_Month[2];
			txts_Month[3].gameObject.SetActive(value: true);
			showMonthTexts[3] = txts_Month[3];
			txts_Month[4].gameObject.SetActive(value: true);
			showMonthTexts[4] = txts_Month[4];
			txts_Month[txts_Month.Length - 3].gameObject.SetActive(value: true);
			showMonthTexts[5] = txts_Month[txts_Month.Length - 3];
			txts_Month[txts_Month.Length - 2].gameObject.SetActive(value: true);
			showMonthTexts[6] = txts_Month[txts_Month.Length - 2];
			txts_Month[txts_Month.Length - 1].gameObject.SetActive(value: true);
			showMonthTexts[7] = txts_Month[txts_Month.Length - 1];
			break;
		case 9:
			txts_Month[0].gameObject.SetActive(value: true);
			showMonthTexts[0] = txts_Month[0];
			txts_Month[1].gameObject.SetActive(value: true);
			showMonthTexts[1] = txts_Month[1];
			txts_Month[2].gameObject.SetActive(value: true);
			showMonthTexts[2] = txts_Month[2];
			txts_Month[3].gameObject.SetActive(value: true);
			showMonthTexts[3] = txts_Month[3];
			txts_Month[4].gameObject.SetActive(value: true);
			showMonthTexts[4] = txts_Month[4];
			txts_Month[txts_Month.Length - 4].gameObject.SetActive(value: true);
			showMonthTexts[5] = txts_Month[txts_Month.Length - 4];
			txts_Month[txts_Month.Length - 3].gameObject.SetActive(value: true);
			showMonthTexts[6] = txts_Month[txts_Month.Length - 3];
			txts_Month[txts_Month.Length - 2].gameObject.SetActive(value: true);
			showMonthTexts[7] = txts_Month[txts_Month.Length - 2];
			txts_Month[txts_Month.Length - 1].gameObject.SetActive(value: true);
			showMonthTexts[8] = txts_Month[txts_Month.Length - 1];
			break;
		case 10:
			txts_Month[0].gameObject.SetActive(value: true);
			showMonthTexts[0] = txts_Month[0];
			txts_Month[1].gameObject.SetActive(value: true);
			showMonthTexts[1] = txts_Month[1];
			txts_Month[2].gameObject.SetActive(value: true);
			showMonthTexts[2] = txts_Month[2];
			txts_Month[3].gameObject.SetActive(value: true);
			showMonthTexts[3] = txts_Month[3];
			txts_Month[4].gameObject.SetActive(value: true);
			showMonthTexts[4] = txts_Month[4];
			txts_Month[5].gameObject.SetActive(value: true);
			showMonthTexts[5] = txts_Month[5];
			txts_Month[txts_Month.Length - 4].gameObject.SetActive(value: true);
			showMonthTexts[6] = txts_Month[txts_Month.Length - 4];
			txts_Month[txts_Month.Length - 3].gameObject.SetActive(value: true);
			showMonthTexts[7] = txts_Month[txts_Month.Length - 3];
			txts_Month[txts_Month.Length - 2].gameObject.SetActive(value: true);
			showMonthTexts[8] = txts_Month[txts_Month.Length - 2];
			txts_Month[txts_Month.Length - 1].gameObject.SetActive(value: true);
			showMonthTexts[9] = txts_Month[txts_Month.Length - 1];
			break;
		case 11:
			txts_Month[0].gameObject.SetActive(value: true);
			showMonthTexts[0] = txts_Month[0];
			txts_Month[1].gameObject.SetActive(value: true);
			showMonthTexts[1] = txts_Month[1];
			txts_Month[2].gameObject.SetActive(value: true);
			showMonthTexts[2] = txts_Month[2];
			txts_Month[3].gameObject.SetActive(value: true);
			showMonthTexts[3] = txts_Month[3];
			txts_Month[4].gameObject.SetActive(value: true);
			showMonthTexts[4] = txts_Month[4];
			txts_Month[5].gameObject.SetActive(value: true);
			showMonthTexts[5] = txts_Month[5];
			txts_Month[txts_Month.Length - 5].gameObject.SetActive(value: true);
			showMonthTexts[6] = txts_Month[txts_Month.Length - 5];
			txts_Month[txts_Month.Length - 4].gameObject.SetActive(value: true);
			showMonthTexts[7] = txts_Month[txts_Month.Length - 4];
			txts_Month[txts_Month.Length - 3].gameObject.SetActive(value: true);
			showMonthTexts[8] = txts_Month[txts_Month.Length - 3];
			txts_Month[txts_Month.Length - 2].gameObject.SetActive(value: true);
			showMonthTexts[9] = txts_Month[txts_Month.Length - 2];
			txts_Month[txts_Month.Length - 1].gameObject.SetActive(value: true);
			showMonthTexts[10] = txts_Month[txts_Month.Length - 1];
			break;
		case 12:
		{
			for (int num2 = 0; num2 < txts_Month.Length; num2++)
			{
				txts_Month[num2].gameObject.SetActive(value: true);
				showMonthTexts[num2] = txts_Month[num2];
			}
			break;
		}
		}
		monthOnShow = new int[lst_Month.Count];
		for (int num3 = 0; num3 < monthOnShow.Length; num3++)
		{
			monthOnShow[num3] = num3;
			showMonthTexts[num3].SetLocalText(Tools.NumberToChinese(lst_Month[num3].time));
		}
		RefreshContentByTime();
	}

	public void OnClose()
	{
		showed = false;
	}

	private void RefreshContentByTime()
	{
		tempExps?.Clear();
		List<int> list = new List<int>();
		for (int i = 0; i < exps.Count; i++)
		{
			Experience experience = exps[i];
			if (Tools.GetGameTimeYear(experience.time) == year && Tools.GetGameTimeMonth(experience.time) == month)
			{
				int gameTimeDay = Tools.GetGameTimeDay(experience.time);
				ExperienceElementData item = new ExperienceElementData(experience.time, experience.experienceType, experience.param0, experience.param1, gameTimeDay, experience.paramStr);
				tempExps.Add(item);
				if (!list.Contains(gameTimeDay))
				{
					list.Add(gameTimeDay);
				}
			}
		}
		if (tempExps != null && tempExps.Count > 0)
		{
			tempDay = tempExps[0].day;
		}
		regulator.AllEnqueue();
		timeSlots?.Clear();
		for (int j = 0; j < list.Count; j++)
		{
			ExpTimeSlotUI item2 = regulator.TimeDequeue();
			timeSlots.Add(item2);
		}
		InitExpUI();
	}

	private void InitExpUI()
	{
		if (tempExps.Count <= 0)
		{
			return;
		}
		int num = 0;
		ExpTimeSlotUI expTimeSlotUI = timeSlots[num];
		ExperienceElementData experienceElementData = new ExperienceElementData();
		experienceElementData.day = tempDay;
		regulator.SetTimeUI(expTimeSlotUI, startPos.position, experienceElementData);
		for (int i = 0; i < tempExps.Count; i++)
		{
			ExperienceElementData experienceElementData2 = tempExps[i];
			if (experienceElementData2.day == tempDay)
			{
				ExperienceElementSlotUI experienceElementSlotUI = regulator.EleDequeue();
				experienceElementSlotUI.transform.SetParent(expTimeSlotUI.m_root);
				experienceElementSlotUI.Data = experienceElementData2;
			}
			else
			{
				expTimeSlotUI.m_rect.sizeDelta = new Vector2((float)expTimeSlotUI.m_root.transform.childCount * 300f, expTimeSlotUI.m_rect.rect.height);
				expTimeSlotUI = timeSlots[++num];
				tempDay = experienceElementData2.day;
				experienceElementData = new ExperienceElementData();
				experienceElementData.day = tempDay;
				regulator.EleDequeue();
			}
			expTimeSlotUI.transform.SetAsFirstSibling();
		}
		ExpTimeSlotUI[] componentsInChildren = rtf_Content.GetComponentsInChildren<ExpTimeSlotUI>();
		ExperienceElementSlotUI[] componentsInChildren2 = rtf_Content.GetComponentsInChildren<ExperienceElementSlotUI>();
		float size = 450f * (float)componentsInChildren2.Length + 350f * (float)componentsInChildren.Length;
		rtf_Content.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size);
		sr_Rect.horizontalNormalizedPosition = 1f;
		sr_Rect.horizontalNormalizedPosition = 1f;
	}

	private void SortExpByTime()
	{
		bool flag = true;
		while (flag)
		{
			flag = false;
			for (int i = 0; i < exps.Count - 1; i++)
			{
				if (exps[i].time > exps[i + 1].time)
				{
					Experience value = exps[i];
					exps[i] = exps[i + 1];
					exps[i + 1] = value;
					flag = true;
				}
			}
		}
	}
}
