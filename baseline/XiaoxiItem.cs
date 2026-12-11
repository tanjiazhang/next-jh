using System.Collections.Generic;
using System.Linq;
using System.Text;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class XiaoxiItem : MonoBehaviour
{
	public XiaoxiView xiaoxiView;

	public TextMeshProUGUI title;

	public TextMeshProUGUI contentText;

	public QuestLog questLog;

	public void SetData(QuestLog questLog)
	{
		this.questLog = questLog;
		RefreshUI();
	}

	public void RefreshUI()
	{
		if (questLog == null || xiaoxiView == null)
		{
			return;
		}
		PlayerQuest playerQuest = WorldManager.Instance.m_PlayerEntity.m_Quest;
		List<ConditionPrototype> finishGroupConditions = questLog.GetFinishGroupConditions();
		string xiaoxiGameTimeDate = Tools.GetXiaoxiGameTimeDate(xiaoxiView.GetFirstFinishConditionTime(finishGroupConditions));
		title.SetLocalText(xiaoxiGameTimeDate);
		StringBuilder stringBuilder = new StringBuilder();
		Dictionary<long, double> ConditionArchivedTImeDic = WorldManager.Instance.m_PlayerEntity.m_Quest.ConditionArchivedTIme;
		finishGroupConditions = finishGroupConditions.Where(delegate(ConditionPrototype e)
		{
			if (!Tools.IsStrAvailable(Stringlang.GetStr(e.desc)))
			{
				return false;
			}
			return (e.IsAchieved() || playerQuest.IsQiYuConditionFinished(e.id)) ? true : false;
		}).ToList();
		finishGroupConditions.Sort(delegate(ConditionPrototype a, ConditionPrototype b)
		{
			if (ConditionArchivedTImeDic[a.id] == ConditionArchivedTImeDic[b.id])
			{
				return 0;
			}
			return (ConditionArchivedTImeDic[a.id] > ConditionArchivedTImeDic[b.id]) ? 1 : (-1);
		});
		foreach (ConditionPrototype item in finishGroupConditions)
		{
			int num = finishGroupConditions.IndexOf(item);
			RemoveLastconditionDesc(item, stringBuilder);
			stringBuilder.Append(Stringlang.GetStr(item.desc));
			if (num != finishGroupConditions.Count - 1)
			{
				stringBuilder.Append("\n");
			}
		}
		contentText.SetLocalText(stringBuilder.Replace("&&", "#").ToString());
		RectTransform component = contentText.transform.parent.GetComponent<RectTransform>();
		RectTransform component2 = base.transform.GetComponent<RectTransform>();
		RebuildLayout(component);
		Vector2 sizeDelta = component2.sizeDelta;
		sizeDelta.y = Mathf.Abs(component.anchoredPosition.y) + component.rect.height + 40f;
		if (sizeDelta.y < 140f)
		{
			sizeDelta.y = 140f;
		}
		component2.sizeDelta = sizeDelta;
	}

	private void RebuildLayout(RectTransform rectTransform)
	{
		foreach (RectTransform item in rectTransform)
		{
			RebuildLayout(item);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
	}

	public static bool RemoveLastconditionDesc(ConditionPrototype conditionPrototype, StringBuilder sb)
	{
		if (conditionPrototype.lastCondIdList.Count <= 0)
		{
			return false;
		}
		foreach (long lastCondId in conditionPrototype.lastCondIdList)
		{
			if (!ConditionPrototype.mTemplateList.TryGetValue(lastCondId, out var value))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError("ConditionPrototype " + lastCondId + " not found");
				}
				continue;
			}
			if (!string.IsNullOrEmpty(Stringlang.GetStr(value.desc)))
			{
				sb.Replace(Stringlang.GetStr(value.desc) + "\n", "");
				sb.Replace(Stringlang.GetStr(value.desc), "");
			}
			RemoveLastconditionDesc(value, sb);
		}
		return true;
	}
}
