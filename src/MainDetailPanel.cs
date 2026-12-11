using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;

public class MainDetailPanel : MonoBehaviour
{
	public TextMeshProUGUI titleTextPro;

	public UIItemGrid desgrid;

	public UIItemGrid conditiongrid;

	private bool closeView;

	public void Open(QuestLog questLog, bool closeView = false)
	{
		if (questLog.m_questPro.questType == QUEST_TYPE.QUEST_TYPE_BRANCH)
		{
			titleTextPro.SetLocalText(LocalString.zhixian);
		}
		else if (questLog.m_questPro.questType == QUEST_TYPE.QUEST_TYPE_MAIN)
		{
			titleTextPro.SetLocalText(LocalString.zhuxian);
		}
		base.gameObject.SetActive(value: true);
		this.closeView = closeView;
		List<UIItemData> list = new List<UIItemData>();
		List<UIItemData> list2 = new List<UIItemData>();
		long num = questLog.m_questPro.questDes;
		int num2 = 0;
		while (num != 0L && num2 < 30)
		{
			list.Add(Dialoguelist.mTemplateList[num]);
			num = Dialoguelist.mTemplateList[num].nextid;
		}
		foreach (ConditionPrototype item in ConditionPrototype.QuestConditionProtoGroups[questLog.m_questPro.finish_condition_groupid])
		{
			if ((item.necessary || ConditionPrototype.achievedconditions.Contains(item.id)) && item.IsActive())
			{
				LifeCondition lifeCondition = new LifeCondition();
				lifeCondition.isachieve = ConditionPrototype.achievedconditions.Contains(item.id);
				lifeCondition.conditionid = item.id;
				list2.Add(lifeCondition);
			}
		}
		desgrid.DataProvider = list;
		conditiongrid.DataProvider = list2;
	}

	public void Close()
	{
		base.gameObject.SetActive(value: false);
		if (closeView)
		{
			Form componentInParent = base.transform.GetComponentInParent<Form>();
			if (componentInParent != null)
			{
				componentInParent.SafeClose();
			}
		}
	}
}
