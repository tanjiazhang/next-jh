using System;
using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ExperienceMapNew : MonoBehaviour
{
	[Header("UI Component")]
	public ExpRegulator regulator;

	public GameObject objNoexp;

	public GameObject objBG;

	public GameObject objView;

	public RectTransform rtf_Content;

	public ScrollRect sr_Rect;

	public int[] rootValue;

	public int[] lineValue;

	public int sign = 1;

	public TextMeshProUGUI titleDateText;

	private TextMeshProUGUI selectedYearText;

	private TextMeshProUGUI selectedMonthDayText;

	private Transform selectParent;

	private Button yearSelectBtn;

	private Button monthSelectBtn;

	private Button daySelectBtn;

	private TextMeshProUGUI yearSelectText;

	private TextMeshProUGUI monthSelectText;

	private TextMeshProUGUI daySelectText;

	private UIItemGrid timeGrid;

	private ScrollRect timeRect;

	private List<Experience> exps = new List<Experience>();

	private List<ExpTimeSlotUI> timeSlots = new List<ExpTimeSlotUI>();

	private List<ExperienceElementData> tempExps = new List<ExperienceElementData>();

	private List<ExpSelectedBtnData> lst_Year = new List<ExpSelectedBtnData>();

	private List<ExpSelectedBtnData> lst_Month = new List<ExpSelectedBtnData>();

	private List<int> lst_Day = new List<int>();

	private int year;

	private int month;

	private int tempDay = -1;

	private string yearStr = string.Empty;

	private string monthStr = string.Empty;

	private List<XOtherTool> xtollList = new List<XOtherTool>();

	private long guid;

	private bool isFromRole;

	public bool m_allGuanxi = true;

	public bool m_allChengzhang = true;

	public bool m_allShijian = true;

	public List<XOtherTool> m_guanxiToggleList = new List<XOtherTool>();

	public List<XOtherTool> m_chengzhangToggleList = new List<XOtherTool>();

	public List<XOtherTool> m_shijianToggleList = new List<XOtherTool>();

	private Dictionary<int, Dictionary<int, List<int>>> m_relationDir = new Dictionary<int, Dictionary<int, List<int>>>();

	public List<int> m_activeTypeList = new List<int>();

	public Sprite[] sp_Toggle;

	public Color[] co_Toggle;

	public Button btn_allGuanxi;

	public Button btn_allChengzhang;

	public Button btn_allShijian;

	public ExpTimeSlotUI tempTimeUI;

	[Header("移动端")]
	public Button btnGuanxi;

	public Button btnChengzhang;

	public Button btnShijian;

	public Button btn_OK;

	public RectTransform guanxiRect;

	public RectTransform shenfenRect;

	public RectTransform shijianRect;

	public RectTransform filterPanel;

	private void Awake()
	{
		selectedYearText = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("SelectYearText");
		selectedMonthDayText = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("SelectMonthDayText");
		selectParent = base.transform.GetChildComponentRecursively<Transform>("SelectTime");
		timeGrid = selectParent.GetChildComponentRecursively<UIItemGrid>("Content");
		timeRect = timeGrid.transform.parent.parent.GetComponent<ScrollRect>();
		yearSelectBtn = selectParent.GetChildComponentRecursively<Button>("YearButton");
		monthSelectBtn = selectParent.GetChildComponentRecursively<Button>("MonthButton");
		daySelectBtn = selectParent.GetChildComponentRecursively<Button>("DayButton");
		yearSelectText = yearSelectBtn.GetComponentInChildren<TextMeshProUGUI>();
		monthSelectText = monthSelectBtn.GetComponentInChildren<TextMeshProUGUI>();
		daySelectText = daySelectBtn.GetComponentInChildren<TextMeshProUGUI>();
		yearSelectBtn.onClick.RemoveAllListeners();
		monthSelectBtn.onClick.RemoveAllListeners();
		daySelectBtn.onClick.RemoveAllListeners();
		yearSelectBtn.onClick.AddListener(OnYearSelectBtnClick);
		monthSelectBtn.onClick.AddListener(OnMonthSelectBtnClick);
		daySelectBtn.onClick.AddListener(OnDaySelectBtnClick);
		UIItemGrid uIItemGrid = timeGrid;
		uIItemGrid._OnSelect = (UIItemGrid.OnSelect)Delegate.Remove(uIItemGrid._OnSelect, new UIItemGrid.OnSelect(OnExpTimeSlotSelected));
		UIItemGrid uIItemGrid2 = timeGrid;
		uIItemGrid2._OnSelect = (UIItemGrid.OnSelect)Delegate.Combine(uIItemGrid2._OnSelect, new UIItemGrid.OnSelect(OnExpTimeSlotSelected));
		rootValue = new int[4] { 100, 50, 50, 125 };
		lineValue = new int[4] { 15, 8, 8, 18 };
		SetRelationDir();
		xtollList.AddRange(m_guanxiToggleList);
		xtollList.AddRange(m_chengzhangToggleList);
		xtollList.AddRange(m_shijianToggleList);
		for (int i = 0; i < xtollList.Count; i++)
		{
			Button component = xtollList[i].GetComponent<Button>();
			XOtherTool tool = component.GetComponent<XOtherTool>();
			tool.isSelected = false;
			component.onClick.AddListener(delegate
			{
				AudioController.PlayBtn("system_tongyongdj");
				tool.isSelected = !tool.isSelected;
				OnSetBtnInfo(tool.gameObject, tool.isSelected);
				if (tool.index == 1)
				{
					m_allGuanxi = false;
					OnSetBtnInfo(btn_allGuanxi.gameObject, select: false);
				}
				else if (tool.index == 2)
				{
					m_allChengzhang = false;
					OnSetBtnInfo(btn_allChengzhang.gameObject, select: false);
				}
				else if (tool.index == 3)
				{
					m_allShijian = false;
					OnSetBtnInfo(btn_allShijian.gameObject, select: false);
				}
				CheckAllBtn();
				InitExperienceMap(guid);
			});
		}
		btn_allGuanxi.onClick.AddListener(OnClickAllGuanxi);
		btn_allChengzhang.onClick.AddListener(OnClickAllChengzhang);
		btn_allShijian.onClick.AddListener(OnClickAllShijian);
		SetButtonEvent();
	}

	private void OnClickAllGuanxi()
	{
		OnClickAllBtn(1);
	}

	private void OnClickAllChengzhang()
	{
		OnClickAllBtn(2);
	}

	private void OnClickAllShijian()
	{
		OnClickAllBtn(3);
	}

	private void InitToolBtn()
	{
		for (int i = 0; i < xtollList.Count; i++)
		{
			XOtherTool component = xtollList[i].GetComponent<XOtherTool>();
			component.isSelected = false;
			OnSetBtnInfo(component.gameObject, component.isSelected);
		}
		m_allGuanxi = true;
		m_allChengzhang = true;
		m_allShijian = true;
		OnSetBtnInfo(btn_allGuanxi.gameObject, select: true);
		OnSetBtnInfo(btn_allChengzhang.gameObject, select: true);
		OnSetBtnInfo(btn_allShijian.gameObject, select: true);
	}

	private void CheckAllBtn()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		for (int i = 0; i < m_guanxiToggleList.Count; i++)
		{
			num += (m_guanxiToggleList[i].isSelected ? 1 : 0);
		}
		for (int j = 0; j < m_chengzhangToggleList.Count; j++)
		{
			num2 += (m_chengzhangToggleList[j].isSelected ? 1 : 0);
		}
		for (int k = 0; k < m_shijianToggleList.Count; k++)
		{
			num3 += (m_shijianToggleList[k].isSelected ? 1 : 0);
		}
		if (num >= 4)
		{
			m_allGuanxi = false;
			OnClickAllBtn(1);
		}
		if (num2 >= 4)
		{
			m_allChengzhang = false;
			OnClickAllBtn(2);
		}
		if (num3 >= 4)
		{
			m_allShijian = false;
			OnClickAllBtn(3);
		}
	}

	private void OnSetBtnInfo(GameObject btn, bool select)
	{
		btn.GetComponent<Image>().sprite = sp_Toggle[(!select) ? 1u : 0u];
		btn.transform.Find("title").GetComponent<TextMeshProUGUI>().color = co_Toggle[(!select) ? 1u : 0u];
	}

	private void OnClickAllBtn(int index)
	{
		List<XOtherTool> list = new List<XOtherTool>();
		switch (index)
		{
		case 1:
			m_allGuanxi = !m_allGuanxi;
			_ = m_allGuanxi;
			list = m_guanxiToggleList;
			OnSetBtnInfo(btn_allGuanxi.gameObject, m_allGuanxi);
			break;
		case 2:
			m_allChengzhang = !m_allChengzhang;
			_ = m_allChengzhang;
			list = m_chengzhangToggleList;
			OnSetBtnInfo(btn_allChengzhang.gameObject, m_allChengzhang);
			break;
		case 3:
			m_allShijian = !m_allShijian;
			_ = m_allShijian;
			list = m_shijianToggleList;
			OnSetBtnInfo(btn_allShijian.gameObject, m_allShijian);
			break;
		}
		for (int i = 0; i < list.Count; i++)
		{
			list[i].isSelected = false;
			OnSetBtnInfo(list[i].gameObject, list[i].isSelected);
		}
		InitExperienceMap(guid);
	}

	private void OnExpTimeSlotSelected(UIItemSlot selected)
	{
		if (selected == null)
		{
			return;
		}
		timeRect.SetActivate(active: false);
		ExpSelectedBtnData itemData = (selected as TimeSelectSlot).GetItemData<ExpSelectedBtnData>();
		if (itemData != null)
		{
			switch (itemData.type)
			{
			case 0:
				year = itemData.time;
				yearSelectText.SetLocalText(LocalString.jingyan + string.Format(LocalString.year2, Tools.NumberToChinese(year)));
				yearStr = LocalString.jingyan + string.Format(LocalString.year2, Tools.NumberToChinese(year)) + ".";
				GetMonthesByYear();
				break;
			case 1:
				month = itemData.time;
				monthSelectText.SetLocalText(Tools.NumberToChinese(month, first: true, isMonth: true));
				monthStr = Tools.NumberToChinese(month, first: true, isMonth: true) + ".";
				RefreshContentByTime();
				break;
			case 2:
				tempDay = itemData.time;
				daySelectText.SetLocalText(Tools.NumberToChinese(tempDay) + LocalString.day2);
				LocateToDay();
				break;
			}
			titleDateText.SetLocalText(yearStr + monthStr);
		}
	}

	private void OnDestroy()
	{
		UIItemGrid uIItemGrid = timeGrid;
		uIItemGrid._OnSelect = (UIItemGrid.OnSelect)Delegate.Remove(uIItemGrid._OnSelect, new UIItemGrid.OnSelect(OnExpTimeSlotSelected));
	}

	public void DisableObjects()
	{
		timeRect.SetActivate(active: false);
	}

	private void OnYearSelectBtnClick()
	{
		if (ShowTimeSelect(yearSelectBtn.transform.localPosition))
		{
			List<UIItemData> list = new List<UIItemData>();
			for (int i = 0; i < lst_Year.Count; i++)
			{
				list.Add(new ExpSelectedBtnData(lst_Year[i].time, 0));
			}
			timeGrid.DataProvider = list;
			timeGrid.GetComponent<SelectablePanel>();
		}
	}

	private void OnMonthSelectBtnClick()
	{
		if (ShowTimeSelect(monthSelectBtn.transform.localPosition))
		{
			List<UIItemData> list = new List<UIItemData>();
			for (int i = 0; i < lst_Month.Count; i++)
			{
				list.Add(new ExpSelectedBtnData(lst_Month[i].time, 1));
			}
			timeGrid.DataProvider = list;
			timeGrid.GetComponent<SelectablePanel>();
		}
	}

	private void OnDaySelectBtnClick()
	{
		if (ShowTimeSelect(daySelectBtn.transform.localPosition))
		{
			List<UIItemData> list = new List<UIItemData>();
			for (int i = 0; i < lst_Day.Count; i++)
			{
				list.Add(new ExpSelectedBtnData(lst_Day[i], 2));
			}
			if (list.Count != 0)
			{
				timeGrid.DataProvider = list;
				timeGrid.GetComponent<SelectablePanel>();
			}
		}
	}

	private bool ShowTimeSelect(Vector3 position)
	{
		if (timeRect.transform.localPosition != position)
		{
			timeRect.transform.localPosition = position;
			if (timeRect.gameObject.activeSelf)
			{
				return true;
			}
		}
		timeRect.SetActivate(!timeRect.gameObject.activeSelf);
		return timeRect.gameObject.activeSelf;
	}

	public void InitExperienceMap(long npcid, bool isFromRole = false, bool needInit = false)
	{
		if (needInit)
		{
			InitToolBtn();
			filterPanel.SetActivate(active: false);
		}
		base.gameObject.SetActivate(active: true);
		guid = npcid;
		this.isFromRole = isFromRole;
		exps = RelationShipManager.Instance.GetExperience(npcid);
		OnClickTypeButton();
		exps = CheckActiveByType(exps);
		SortExpByTime();
		bool flag = exps.Count <= 0;
		objNoexp.SetActive(flag);
		objView.SetActive(!flag);
		objBG.SetActive(!flag);
		selectParent.SetActivate(!flag);
		if (GetComponentInParent<NpcInformationView>() != null)
		{
			selectedYearText.transform.parent.SetActivate(!flag);
		}
		if (flag)
		{
			titleDateText.SetLocalText("");
			return;
		}
		lst_Year.Clear();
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
		yearSelectBtn.onClick.Invoke();
		timeGrid._OnSelect(timeGrid.GetSlot(timeGrid.DataProvider.Count - 1));
	}

	private void GetMonthesByYear()
	{
		lst_Month.Clear();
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
		monthSelectBtn.onClick.Invoke();
		timeGrid._OnSelect(timeGrid.GetSlot(timeGrid.DataProvider.Count - 1));
	}

	private void SetRelationDir()
	{
		m_relationDir.Clear();
		m_relationDir.Add(1, new Dictionary<int, List<int>>());
		m_relationDir.Add(2, new Dictionary<int, List<int>>());
		m_relationDir.Add(3, new Dictionary<int, List<int>>());
		m_relationDir[1].Add(0, new List<int> { 1, 2, 17 });
		m_relationDir[1].Add(1, new List<int> { 3, 4, 18 });
		m_relationDir[1].Add(2, new List<int> { 12, 13 });
		m_relationDir[1].Add(3, new List<int> { 16 });
		m_relationDir[2].Add(0, new List<int> { 22, 31 });
		m_relationDir[2].Add(1, new List<int> { 23 });
		m_relationDir[2].Add(2, new List<int> { 29, 30 });
		m_relationDir[2].Add(3, new List<int> { 21, 25, 28 });
		m_relationDir[3].Add(0, new List<int>
		{
			6, 7, 8, 9, 10, 19, 24, 32, 33, 34,
			35
		});
		m_relationDir[3].Add(1, new List<int> { 5, 11, 26, 27 });
		m_relationDir[3].Add(2, new List<int> { 14, 15 });
		m_relationDir[3].Add(3, new List<int> { 20 });
	}

	private List<Experience> CheckActiveByType(List<Experience> experiences)
	{
		List<Experience> list = new List<Experience>();
		for (int i = 0; i < experiences.Count; i++)
		{
			if (m_activeTypeList.Contains((int)experiences[i].experienceType))
			{
				list.Add(experiences[i]);
			}
		}
		return list;
	}

	public void OnClickTypeButton()
	{
		m_activeTypeList.Clear();
		for (int i = 1; i < 4; i++)
		{
			if (i == 1 && !m_allGuanxi)
			{
				for (int j = 0; j < m_guanxiToggleList.Count; j++)
				{
					if (m_guanxiToggleList[j].isSelected)
					{
						m_activeTypeList.AddRange(m_relationDir[i][j]);
					}
				}
			}
			else if (i == 2 && !m_allChengzhang)
			{
				for (int k = 0; k < m_chengzhangToggleList.Count; k++)
				{
					if (m_chengzhangToggleList[k].isSelected)
					{
						m_activeTypeList.AddRange(m_relationDir[i][k]);
					}
				}
			}
			else if (i == 3 && !m_allShijian)
			{
				for (int l = 0; l < m_shijianToggleList.Count; l++)
				{
					if (m_shijianToggleList[l].isSelected)
					{
						m_activeTypeList.AddRange(m_relationDir[i][l]);
					}
				}
			}
			else
			{
				for (int m = 0; m < m_relationDir[i].Count; m++)
				{
					m_activeTypeList.AddRange(m_relationDir[i][m]);
				}
			}
		}
	}

	private void RefreshContentByTime()
	{
		tempExps?.Clear();
		lst_Day.Clear();
		for (int i = 0; i < exps.Count; i++)
		{
			Experience experience = exps[i];
			if (Tools.GetGameTimeYear(experience.time) == year && Tools.GetGameTimeMonth(experience.time) == month)
			{
				int gameTimeDay = Tools.GetGameTimeDay(experience.time);
				ExperienceElementData item = new ExperienceElementData(experience.time, experience.experienceType, experience.param0, experience.param1, gameTimeDay, experience.paramStr);
				tempExps.Add(item);
				if (!lst_Day.Contains(gameTimeDay))
				{
					lst_Day.Add(gameTimeDay);
				}
			}
		}
		if (tempExps != null && tempExps.Count > 0)
		{
			tempDay = tempExps[0].day;
		}
		regulator.AllEnqueue();
		timeSlots?.Clear();
		InitExpUI();
		daySelectBtn.onClick.Invoke();
		timeGrid._OnSelect(timeGrid.GetSlot(timeGrid.DataProvider.Count - 1));
	}

	private void LocateToDay()
	{
		ExpTimeSlotUI[] componentsInChildren = rtf_Content.GetComponentsInChildren<ExpTimeSlotUI>();
		int num = 0;
		for (int i = 0; i < componentsInChildren.Length && (Tools.GetGameTimeYear(componentsInChildren[i].Data.time) != year || Tools.GetGameTimeMonth(componentsInChildren[i].Data.time) != month || componentsInChildren[i].Data.day != tempDay); i++)
		{
			num += componentsInChildren[i].Data.count;
		}
		sr_Rect.horizontalNormalizedPosition = (float)num / (float)tempExps.Count;
	}

	private void InitExpUI()
	{
		if (tempExps.Count <= 0)
		{
			return;
		}
		for (int num = rtf_Content.childCount - 1; num >= 0; num--)
		{
			ExpTimeSlotUI component = rtf_Content.GetChild(num).GetComponent<ExpTimeSlotUI>();
			for (int num2 = component.m_root.childCount - 1; num2 >= 0; num2--)
			{
				component.m_root.GetChild(num2).SetActivate(active: false);
				component.m_root.GetChild(num2).SetParent(regulator.tf_removeItemRoot);
			}
			component.SetActivate(active: false);
			component.transform.SetParent(regulator.tf_removeNodeRoot);
		}
		for (int i = 0; i < lst_Day.Count; i++)
		{
			ExpTimeSlotUI expTimeSlotUI = regulator.TimeDequeue();
			expTimeSlotUI.transform.SetParent(rtf_Content);
			timeSlots.Add(expTimeSlotUI);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(rtf_Content);
		int num3 = 0;
		tempTimeUI = timeSlots[num3];
		tempTimeUI.m_View = this;
		ExperienceElementData experienceElementData = new ExperienceElementData();
		experienceElementData.day = tempDay;
		experienceElementData.time = tempExps[0].time;
		regulator.SetTimeUI(tempTimeUI, rtf_Content.position, experienceElementData);
		ExperienceElementSlotUI experienceElementSlotUI = null;
		int num4 = 0;
		sign = ((UnityEngine.Random.Range(0, 2) == 0) ? 1 : (-1));
		List<List<ExperienceElementSlotUI>> list = new List<List<ExperienceElementSlotUI>>();
		list.Add(new List<ExperienceElementSlotUI>());
		for (int j = 0; j < tempExps.Count; j++)
		{
			ExperienceElementData experienceElementData2 = tempExps[j];
			if (experienceElementData2.day != tempDay)
			{
				list.Add(new List<ExperienceElementSlotUI>());
				tempTimeUI = timeSlots[++num3];
				tempDay = experienceElementData2.day;
				experienceElementData = new ExperienceElementData();
				experienceElementData.day = tempDay;
				experienceElementData.time = experienceElementData2.time;
				tempTimeUI.m_View = this;
				tempTimeUI.Data = experienceElementData;
				tempTimeUI.Data.count = 0;
				if (experienceElementSlotUI != null)
				{
					experienceElementSlotUI.line.transform.localRotation = Quaternion.Euler(0f, 0f, lineValue[(num4 - 1) % 4] * sign * (((num4 - 1) % 2 == 1) ? 1 : (-1)));
					experienceElementSlotUI.line.SetActive(value: true);
				}
				sign = -sign;
				experienceElementSlotUI = null;
				num4 = 0;
			}
			ExperienceElementSlotUI experienceElementSlotUI2 = regulator.EleDequeue();
			list[list.Count - 1].Add(experienceElementSlotUI2);
			experienceElementSlotUI2.m_View = this;
			experienceElementSlotUI2.index = num4;
			experienceElementSlotUI2.Data = experienceElementData2;
			if (num4 == 0)
			{
				tempTimeUI.line.transform.localRotation = Quaternion.Euler(0f, 0f, (sign == 1) ? 20 : (-17));
				tempTimeUI.line.SetActive(value: true);
			}
			experienceElementSlotUI = experienceElementSlotUI2;
			num4++;
			tempTimeUI.Data.count++;
			tempTimeUI.m_rect.sizeDelta = new Vector2(tempTimeUI.m_root.transform.childCount * 400 - 100, tempTimeUI.m_rect.rect.height);
			LayoutRebuilder.ForceRebuildLayoutImmediate(tempTimeUI.m_root.GetComponent<RectTransform>());
		}
		ExpTimeSlotUI[] componentsInChildren = rtf_Content.GetComponentsInChildren<ExpTimeSlotUI>();
		ExperienceElementSlotUI[] componentsInChildren2 = rtf_Content.GetComponentsInChildren<ExperienceElementSlotUI>();
		float size = 400f * (float)(componentsInChildren2.Length + componentsInChildren.Length);
		rtf_Content.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size);
		LayoutRebuilder.ForceRebuildLayoutImmediate(rtf_Content);
		sr_Rect.horizontalNormalizedPosition = 0f;
		foreach (List<ExperienceElementSlotUI> item in list)
		{
			for (int num5 = item.Count - 1; num5 >= 1; num5--)
			{
				float z = MathF.Atan2(item[num5].line.transform.position.y - item[num5 - 1].line.transform.position.y, item[num5].line.transform.position.x - item[num5 - 1].line.transform.position.x) * 57.29578f;
				item[num5 - 1].line.transform.localRotation = Quaternion.Euler(0f, 0f, z);
				item[num5 - 1].line.SetActive(value: true);
			}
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

	private void SetButtonEvent()
	{
		if (btnGuanxi != null)
		{
			btnGuanxi.onClick.AddListener(delegate
			{
				guanxiRect.SetActivate(!guanxiRect.gameObject.activeSelf);
			});
		}
		if (btnChengzhang != null)
		{
			btnChengzhang.onClick.AddListener(delegate
			{
				shenfenRect.SetActivate(!shenfenRect.gameObject.activeSelf);
			});
		}
		if (btnShijian != null)
		{
			btnShijian.onClick.AddListener(delegate
			{
				shijianRect.SetActivate(!shijianRect.gameObject.activeSelf);
			});
		}
		if (btn_OK != null)
		{
			btn_OK.onClick.AddListener(delegate
			{
			});
		}
	}
}
