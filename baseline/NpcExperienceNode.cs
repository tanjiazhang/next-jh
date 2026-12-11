using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class NpcExperienceNode : NpcBaseNode
{
	[Header("UI Component")]
	public Transform startPos;

	public ExpRegulator regulator;

	public UIItemGrid yearGrid;

	public UIItemGrid monthGrid;

	public Button yearDropBtn;

	public Button monthDropBtn;

	public Text yearText;

	public Text monthText;

	public GameObject objNoexp;

	public GameObject objView;

	private List<Experience> exps = new List<Experience>();

	private List<ExpTimeSlotUI> timeSlots = new List<ExpTimeSlotUI>();

	private List<ExperienceElementData> tempExps = new List<ExperienceElementData>();

	private List<UIItemData> yearProvider = new List<UIItemData>();

	private List<UIItemData> monthProvider = new List<UIItemData>();

	private int year;

	private int month;

	private int tempDay = -1;

	private void Awake()
	{
		yearDropBtn.onClick.AddListener(OnYearDropBtnClick);
		monthDropBtn.onClick.AddListener(OnMonthDropBtnClick);
	}

	protected override void Show()
	{
		base.Show();
		yearGrid.gameObject.SetActive(value: false);
		monthGrid.gameObject.SetActive(value: false);
		Singleton<EventManager>.Instance.AddUIListener(EventName.OnSelectYear, RefreshYearText);
		Singleton<EventManager>.Instance.AddUIListener(EventName.OnSelectMonth, RefreshMonthText);
		exps = RelationShipManager.Instance.GetExperience(base._NpcEntity.guid);
		SortExpByTime();
		bool flag = exps.Count <= 0;
		yearDropBtn.transform.parent.gameObject.SetActive(!flag);
		monthDropBtn.transform.parent.gameObject.SetActive(!flag);
		objNoexp.SetActive(flag);
		objView.SetActive(!flag);
		if (flag)
		{
			return;
		}
		yearProvider?.Clear();
		List<ExpSelectedBtnData> list = new List<ExpSelectedBtnData>();
		for (int i = 0; i < exps.Count; i++)
		{
			Experience experience = exps[i];
			int year = Tools.GetGameTimeYear(experience.time);
			ExpSelectedBtnData expSelectedBtnData = list.Find((ExpSelectedBtnData value) => value.time == year);
			if (expSelectedBtnData == null)
			{
				expSelectedBtnData = new ExpSelectedBtnData(year, 0);
				list.Add(expSelectedBtnData);
				yearProvider.Add(expSelectedBtnData);
			}
		}
		yearGrid.DataProvider = yearProvider;
		if (yearProvider.Count > 0)
		{
			ExpSelectedBtnData expSelectedBtnData2 = yearProvider[yearProvider.Count - 1] as ExpSelectedBtnData;
			RefreshYearText(expSelectedBtnData2.time, string.Format(LocalString.year2, Tools.NumberToChinese(expSelectedBtnData2.time)));
		}
	}

	private void RefreshYearText(params object[] datas)
	{
		year = (int)datas[0];
		yearText.text = (string)datas[1];
		yearGrid.gameObject.SetActive(value: false);
		GetMonthesByYear();
	}

	private void RefreshMonthText(params object[] datas)
	{
		month = (int)datas[0];
		monthText.text = (string)datas[1];
		monthGrid.gameObject.SetActive(value: false);
		RefreshContentByTime();
	}

	private void GetMonthesByYear()
	{
		monthProvider?.Clear();
		List<ExpSelectedBtnData> list = new List<ExpSelectedBtnData>();
		for (int i = 0; i < exps.Count; i++)
		{
			Experience experience = exps[i];
			if (Tools.GetGameTimeYear(experience.time) == year)
			{
				int month = Tools.GetGameTimeMonth(experience.time);
				ExpSelectedBtnData expSelectedBtnData = list.Find((ExpSelectedBtnData value) => value.time == month);
				if (expSelectedBtnData == null)
				{
					expSelectedBtnData = new ExpSelectedBtnData(month, 1);
					list.Add(expSelectedBtnData);
					monthProvider.Add(expSelectedBtnData);
				}
			}
		}
		if (monthProvider.Count > 0)
		{
			ExpSelectedBtnData expSelectedBtnData2 = monthProvider[monthProvider.Count - 1] as ExpSelectedBtnData;
			RefreshMonthText(expSelectedBtnData2.time, Tools.NumberToChinese(expSelectedBtnData2.time, first: true, isMonth: true));
		}
		monthGrid.DataProvider = monthProvider;
	}

	private void OnYearDropBtnClick()
	{
		yearGrid.gameObject.SetActive(!yearGrid.gameObject.activeSelf);
		monthGrid.gameObject.SetActive(value: false);
	}

	private void OnMonthDropBtnClick()
	{
		monthGrid.gameObject.SetActive(!monthGrid.gameObject.activeSelf);
		yearGrid.gameObject.SetActive(value: false);
	}

	public override void OnViewClosed()
	{
		base.OnViewClosed();
		Singleton<EventManager>.Instance.RemoveUIListener(EventName.OnSelectYear, RefreshYearText);
		Singleton<EventManager>.Instance.RemoveUIListener(EventName.OnSelectMonth, RefreshMonthText);
		exps?.Clear();
		timeSlots?.Clear();
		tempExps?.Clear();
		yearProvider?.Clear();
		monthProvider?.Clear();
		regulator.ClearAll();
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
				tempExps.Add(new ExperienceElementData(experience.time, experience.experienceType, experience.param0, experience.param1, gameTimeDay, experience.paramStr));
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
			ExpTimeSlotUI item = regulator.TimeDequeue();
			timeSlots.Add(item);
		}
		InitExpUI();
	}

	private void InitExpUI()
	{
		if (tempExps.Count > 0)
		{
			int index = 0;
			ExpTimeSlotUI tempSlot = timeSlots[index];
			ExperienceElementData data = new ExperienceElementData();
			regulator.SetTimeUI(tempSlot, startPos.position, data);
		}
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
