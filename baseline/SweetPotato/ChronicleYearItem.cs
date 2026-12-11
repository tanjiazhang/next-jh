using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class ChronicleYearItem : MonoBehaviour
{
	public int year;

	public int _currentMonth;

	public int _currentYear;

	private Text yearNum;

	private ScrollRect monthGroup;

	private ContentSizeFitter _fitter;

	private List<ChronicleProtoType> _chronicleProtoTypes;

	private void Awake()
	{
		yearNum = base.transform.FindChildCustom<Text>("YearNum");
		monthGroup = base.transform.FindChildCustom<ScrollRect>("MonthGroup");
		_fitter = monthGroup.content.GetComponent<ContentSizeFitter>();
	}

	public void SetItem(int yearid, int currentYear, int currentMonth)
	{
		if (yearid != 1 && yearid == currentYear && currentMonth == 1)
		{
			yearid--;
		}
		year = yearid;
		if (yearid <= 0 || yearid > currentYear)
		{
			return;
		}
		_currentYear = currentYear;
		_currentMonth = currentMonth;
		yearNum.text = LocalString.yongli + string.Format(LocalString.year2, Tools.NumberToChinese(yearid - 1 + 40));
		for (int i = 0; i < monthGroup.content.childCount; i++)
		{
			monthGroup.content.GetChild(i).gameObject.SetActive(value: false);
		}
		_chronicleProtoTypes = ChronicleProtoType.GetAllChronicleByYear(yearid);
		if (_chronicleProtoTypes == null || _chronicleProtoTypes.Count <= 0)
		{
			DebugManager.ExDebugLogError($"当前年：{yearid} 没有数据");
			return;
		}
		if (yearid == currentYear)
		{
			ShowLastByMonth(currentMonth);
		}
		else
		{
			ShowLastByMonth();
		}
		_fitter.SetLayoutVertical();
		SetNativeSize();
	}

	public void SetNativeSize()
	{
		monthGroup.verticalNormalizedPosition = 1f;
	}

	private IEnumerator DelayCall(float timer, Action call)
	{
		if (timer <= 0f)
		{
			yield return null;
		}
		else
		{
			yield return new WaitForSeconds(timer);
		}
		call?.Invoke();
	}

	private void ShowLastByMonth(int month = 12)
	{
		for (int i = 0; i < month; i++)
		{
			int index = i;
			GameObject gameObject = monthGroup.content.gameObject.InstantiateChild(index);
			gameObject.gameObject.name = $"{index + 1}";
			ChronicleMonthItem chronicleMonthItem = gameObject.GetComponent<ChronicleMonthItem>();
			if (chronicleMonthItem == null)
			{
				chronicleMonthItem = gameObject.gameObject.AddComponent<ChronicleMonthItem>();
			}
			ChronicleProtoType chronicleProtoType = _chronicleProtoTypes.Find((ChronicleProtoType p) => p.monthId == index + 1);
			if (chronicleProtoType == null)
			{
				DebugManager.ExDebugLogError($"没有当前月：{year}:{index + 1}数据");
				continue;
			}
			chronicleMonthItem.SetItem(chronicleProtoType);
			gameObject.transform.SetAsFirstSibling();
			gameObject.SetActive(value: true);
		}
	}
}
