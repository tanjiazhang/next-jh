using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class XiaoxiManager : Singleton<XiaoxiManager>
{
	public void RefreshXiaoxiBtnUI(Transform xiaoxiandxianshuo)
	{
		AppGame.Instance.StartCoroutine(WaitRefreshXiaoxiBtnUI(xiaoxiandxianshuo));
	}

	private IEnumerator WaitRefreshXiaoxiBtnUI(Transform xiaoxiandxianshuo)
	{
		while (Tools.HasOtherViewOpen())
		{
			if (xiaoxiandxianshuo == null)
			{
				yield break;
			}
			yield return new WaitForEndOfFrame();
		}
		int xiaoxiNewCount = GetXiaoxiNewCount();
		int xianshuoNewCount = GetXianshuoNewCount();
		if (!(xiaoxiandxianshuo == null))
		{
			Transform child = xiaoxiandxianshuo.GetChild(0);
			Transform child2 = xiaoxiandxianshuo.GetChild(1);
			Transform child3 = xiaoxiandxianshuo.GetChild(2);
			Transform child4 = xiaoxiandxianshuo.GetChild(3);
			child3.gameObject.SetActive(xiaoxiNewCount > 0);
			if (xiaoxiNewCount > 0)
			{
				child3.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(xiaoxiNewCount.ToString());
			}
			child4.gameObject.SetActive(xianshuoNewCount > 0);
			if (xianshuoNewCount > 0)
			{
				child4.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(xianshuoNewCount.ToString());
			}
			Button component = child.GetComponent<Button>();
			Button component2 = child2.GetComponent<Button>();
			component.onClick.RemoveAllListeners();
			component2.onClick.RemoveAllListeners();
			component.onClick.AddListener(delegate
			{
				AudioController.PlayBtn("system_tongyongdj");
				OnXiaoxiBtnClick();
			});
			component2.onClick.AddListener(delegate
			{
				AudioController.PlayBtn("system_tongyongdj");
				OnXianshuoBtnClick();
			});
		}
	}

	public int GetXiaoxiNewCount()
	{
		PlayerQuest quest = WorldManager.Instance.m_PlayerEntity.m_Quest;
		List<QuestLog> qiyuShowQuestLog = quest.GetQiyuShowQuestLog();
		int num = 0;
		foreach (QuestLog item in qiyuShowQuestLog)
		{
			if (item.m_QiyuXiaoxiReaded)
			{
				continue;
			}
			foreach (long item2 in (from e in item.GetFinishGroupConditions()
				select e.id).ToList())
			{
				if (quest.IsQiYuConditionFinished(item2) && !quest.m_QiyuConditionReadedXiaoxi.Contains(item2))
				{
					num++;
				}
			}
		}
		return num;
	}

	public int GetXianshuoNewCount()
	{
		List<QuestLog> xuanshangJiemiQuestLogs = WorldManager.Instance.m_PlayerEntity.m_Quest.GetXuanshangJiemiQuestLogs();
		int num = 0;
		foreach (QuestLog item in xuanshangJiemiQuestLogs)
		{
			num += item.m_ShowedXuanshangJieMi.Count;
			num -= item.m_ShowedReadXuanshangJieMi.Count;
		}
		return num;
	}

	public void OnXianshuoBtnClick()
	{
		if (AppGame.Instance.m_UseNewJieMiQuestViewNew)
		{
			MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MAP_JIEMIQUESTVIEW_New, "JieMiQuestViewNew");
		}
		else
		{
			MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MAP_JIEMIQUESTVIEW, "JieMiQuestView");
		}
	}

	public void OnXiaoxiBtnClick()
	{
		MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MAP_XIAOXI, "XiaoxiView");
	}

	public void OnQuestLogQiyuXiaoxiRead()
	{
		PlayerQuest quest = WorldManager.Instance.m_PlayerEntity.m_Quest;
		List<QuestLog> qiyuShowQuestLog = WorldManager.Instance.m_PlayerEntity.m_Quest.GetQiyuShowQuestLog();
		bool flag = false;
		foreach (QuestLog item in qiyuShowQuestLog)
		{
			foreach (ConditionPrototype finishGroupCondition in item.GetFinishGroupConditions())
			{
				if (quest.IsQiYuConditionFinished(finishGroupCondition.id) && !quest.m_QiyuConditionReadedXiaoxi.Contains(finishGroupCondition.id))
				{
					quest.m_QiyuConditionReadedXiaoxi.Add(finishGroupCondition.id);
					flag = true;
				}
			}
			item.m_QiyuXiaoxiReaded = true;
		}
		if (flag)
		{
			MPEventManager.Instance.AddNewEvent(MPETypes.QUEST_XIAOXI);
		}
	}

	public void ShowLingguangyixian()
	{
		if (!MySceneManager.Instance.IsLoading())
		{
			CommonTipView commonTipView = HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView;
			if (commonTipView != null)
			{
				commonTipView.ShowLingguangyishan();
			}
		}
	}
}
