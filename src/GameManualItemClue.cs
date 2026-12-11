using System;
using System.Collections.Generic;
using System.Linq;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManualItemClue : MonoBehaviour
{
	public TextMeshProUGUI condition;

	public Button gotoBtn;

	private GameManualClueData m_ClueData;

	private void Awake()
	{
		gotoBtn.onClick.AddListener(OnClickGoto);
	}

	public void SetData(GameManualClueData clueData)
	{
		m_ClueData = clueData;
		condition.SetLocalText(Stringlang.GetStr(clueData.clue).Replace("&&", "#"));
		gotoBtn.gameObject.SetActive(clueData.gotoType != 0);
	}

	private void OnClickGoto()
	{
		if (!Enum.TryParse<GameManualClueGotoType>(m_ClueData.gotoType.ToString(), out var result))
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("game_manual_clue table gotoType is error.  value: " + m_ClueData.gotoType);
			}
			return;
		}
		switch (result)
		{
		case GameManualClueGotoType.Map:
			GotoMap();
			break;
		case GameManualClueGotoType.JieMiQuest:
			GotoJieMiQuest();
			break;
		}
	}

	private void GotoMap()
	{
		Vector3 zero = Vector3.zero;
		string[] array = new string[2];
		if (m_ClueData.gotoData.Contains(','))
		{
			array = m_ClueData.gotoData.Split(',');
		}
		else if (m_ClueData.gotoData.Contains('，'))
		{
			array = m_ClueData.gotoData.Split('，');
		}
		if (array.Length != 0)
		{
			if (!float.TryParse(array[0], out var result))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError("game_manual_clue table goto_data x is not float!  id: " + m_ClueData.id);
				}
			}
			else
			{
				zero.x = result;
			}
		}
		if (array.Length > 1)
		{
			if (!float.TryParse(array[1], out var result2))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError("game_manual_clue table goto_data y is not float!  id: " + m_ClueData.id);
				}
			}
			else
			{
				zero.z = result2;
			}
		}
		WorldManager.Instance.m_PlayerEntity.m_CustomMapMuBiaoPos = zero;
		MapManager.Instance.OpenMapViewAndSetMapShowPos(zero);
	}

	private void GotoJieMiQuest()
	{
		if (!int.TryParse(m_ClueData.gotoData, out var result))
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("game_manual_clue table goto_data JieMi quest id value is not int!  id: " + m_ClueData.id);
			}
			return;
		}
		List<QuestLog> list = (from e in WorldManager.Instance.m_PlayerEntity.m_Quest.GetXuanshangJiemiQuestLogs()
			where !e.m_QuestIsFinised
			select e).ToList();
		bool flag = false;
		QuestLog questLog = null;
		foreach (QuestLog item in list)
		{
			if (item.m_questPro.Id == result)
			{
				flag = true;
				questLog = item;
				break;
			}
		}
		if (!flag)
		{
			foreach (QuestLog item2 in (from e in WorldManager.Instance.m_PlayerEntity.m_Quest.GetFinishQuestLogByType(QUEST_TYPE.QUEST_TYPE_XUANSHANGJIEMI)
				select (e)).ToList())
			{
				if (item2.m_questPro.Id == result)
				{
					flag = true;
					questLog = item2;
					break;
				}
			}
		}
		if (!flag)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("Not found JieMi quest!  id: " + m_ClueData.id);
			}
		}
		else
		{
			(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MAP_JIEMIQUESTVIEW_New, "JieMiQuestViewNew") as JieMiQuestViewNew).SelectSpecificQuestLog(questLog);
		}
	}
}
