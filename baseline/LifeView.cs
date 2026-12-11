using System.Collections.Generic;
using System.Linq;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LifeView : Form
{
	public class LifeItem : UIItemData
	{
		public bool isleft;

		public QuestLog fristlog;

		public QuestLog seclog;

		public float starttime;
	}

	public UIItemGrid grid;

	public TextMeshProUGUI lefttime;

	public TextMeshProUGUI progress;

	public InputField m_AddBranchInputField;

	public InputField m_FinishBranchInputField;

	public GameObject gmPart;

	public MainDetailPanel mainDetailPanel;

	public JiemiDetailPanel JiemiDetailPanel;

	public XiansuoPart xiansuoPart;

	public JiemiSearch JiemiSearch;

	protected override void OnOpen()
	{
		base.OnOpen();
		Refresh();
	}

	public void Refresh()
	{
		gmPart.SetActive(AppGame.Instance.m_isShowGM);
		List<UIItemData> list = new List<UIItemData>();
		LifeItem lifeItem = new LifeItem();
		lifeItem.starttime = 0f;
		lifeItem.isleft = true;
		foreach (QuestLog item in WorldManager.Instance.m_PlayerEntity.m_Quest.m_QuestFinish.Where((QuestLog e) => e.m_questPro.questType != QUEST_TYPE.QUEST_TYPE_QIYU && e.m_questPro.questType != QUEST_TYPE.QUEST_TYPE_XUANSHANGJIEMI).ToList())
		{
			bool isleft = lifeItem.isleft;
			if (lifeItem.fristlog == null)
			{
				lifeItem.fristlog = item;
				lifeItem.starttime = QuestPrototype.GetQuestFinishTime(item.m_questPro.Id);
			}
			else if (lifeItem.seclog == null)
			{
				if (item.m_questPro.questType == QUEST_TYPE.QUEST_TYPE_MAIN && lifeItem.fristlog.m_questPro.questType == QUEST_TYPE.QUEST_TYPE_MAIN)
				{
					list.Add(lifeItem);
					lifeItem = new LifeItem();
					lifeItem.starttime = QuestPrototype.GetQuestFinishTime(item.m_questPro.Id);
					lifeItem.isleft = !isleft;
					lifeItem.fristlog = item;
				}
				else
				{
					lifeItem.seclog = item;
					list.Add(lifeItem);
					lifeItem = new LifeItem();
					lifeItem.starttime = QuestPrototype.GetQuestFinishTime(item.m_questPro.Id);
					lifeItem.isleft = !isleft;
				}
			}
		}
		for (QUEST_TYPE qUEST_TYPE = QUEST_TYPE.QUEST_TYPE_MAIN; qUEST_TYPE < QUEST_TYPE.QUEST_TYPE_COUNT; qUEST_TYPE++)
		{
			if (qUEST_TYPE == QUEST_TYPE.QUEST_TYPE_QIYU || qUEST_TYPE == QUEST_TYPE.QUEST_TYPE_XUANSHANGJIEMI)
			{
				continue;
			}
			foreach (KeyValuePair<long, QuestLog> item2 in WorldManager.Instance.m_PlayerEntity.m_Quest.m_DicQuest[(int)qUEST_TYPE])
			{
				bool isleft2 = lifeItem.isleft;
				if (lifeItem.fristlog == null)
				{
					lifeItem.fristlog = item2.Value;
					lifeItem.starttime = QuestPrototype.GetQuestFinishTime(item2.Value.m_questPro.Id);
				}
				else if (lifeItem.seclog == null)
				{
					if (item2.Value.m_questPro.questType == QUEST_TYPE.QUEST_TYPE_MAIN && lifeItem.fristlog.m_questPro.questType == QUEST_TYPE.QUEST_TYPE_MAIN)
					{
						list.Add(lifeItem);
						lifeItem = new LifeItem();
						lifeItem.starttime = QuestPrototype.GetQuestFinishTime(item2.Value.m_questPro.Id);
						lifeItem.isleft = !isleft2;
						lifeItem.fristlog = item2.Value;
					}
					else
					{
						lifeItem.seclog = item2.Value;
						list.Add(lifeItem);
						lifeItem = new LifeItem();
						lifeItem.starttime = QuestPrototype.GetQuestFinishTime(item2.Value.m_questPro.Id);
						lifeItem.isleft = !isleft2;
					}
				}
			}
		}
		if (lifeItem.fristlog != null && lifeItem.seclog == null)
		{
			list.Add(lifeItem);
		}
		grid.DataProvider = list;
	}

	protected override void Update()
	{
		base.Update();
		int num = 0;
		int num2 = 0;
		if (WorldManager.Instance.m_PlayerEntity == null)
		{
			return;
		}
		foreach (KeyValuePair<long, QuestLog> item in WorldManager.Instance.m_PlayerEntity.m_Quest.m_DicQuest[0])
		{
			lefttime.SetLocalText(Tools.GetRealTimeDate2((double)item.Value.m_questPro.limittime + item.Value.m_acceptTimeSecond - (double)WorldManager.Instance.m_PlayerEntity.m_GamePlayedSecond));
			num2 = ConditionPrototype.QuestConditionProtoGroups[item.Value.m_questPro.finish_condition_groupid].Count;
			foreach (ConditionPrototype item2 in ConditionPrototype.QuestConditionProtoGroups[item.Value.m_questPro.finish_condition_groupid])
			{
				if (item2.IsAchieved())
				{
					num++;
				}
			}
		}
		progress.SetLocalText(num + "/" + num2);
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_LIFEVIEW;
	}

	public void OnclickClose()
	{
		base.SafeClose();
	}

	public void OnClickAddBranchQuest()
	{
		int num = int.Parse(m_AddBranchInputField.text);
		WorldManager.Instance.m_PlayerEntity.m_Quest.AcceptQuest(num);
	}

	public void OnClickFishihBranchQuest()
	{
		int.Parse(m_FinishBranchInputField.text);
	}

	public void OpenMainDetailPanel(QuestLog questLog, bool closeView = false, bool hideBg = true, bool detaiPanelSetLastSlib = false)
	{
		if (hideBg)
		{
			foreach (Transform item in base.transform)
			{
				item.gameObject.SetActive(value: false);
			}
		}
		if (detaiPanelSetLastSlib)
		{
			mainDetailPanel.transform.SetAsLastSibling();
		}
		mainDetailPanel.Open(questLog, closeView);
	}

	public void OpenJiemiDetailPanel(QuestLog questLog, bool closeView = false, bool hideBg = true, bool detaiPanelSetLastSlib = false)
	{
		if (hideBg)
		{
			foreach (Transform item in base.transform)
			{
				item.gameObject.SetActive(value: false);
			}
		}
		if (detaiPanelSetLastSlib)
		{
			JiemiDetailPanel.transform.SetAsLastSibling();
		}
		JiemiDetailPanel.Open(questLog, closeView, hideZailu: true);
		JiemiDetailPanel.SetXuanshangJieMiDes();
	}

	public void OpenXiansuoPart()
	{
		xiansuoPart.Open();
	}

	public void OpenJiemiSearch(QuestLog questLog, bool mbFirstLog = false, bool backToXiansuoPart = true)
	{
		if (!(JiemiSearch == null))
		{
			JiemiSearch.Open(null, questLog, mbFirstLog);
			JiemiSearch.m_IsBackToXiansuoPart = backToXiansuoPart;
		}
	}

	protected override bool OnMPEventHandler(MPEventArgs args)
	{
		if (base.OnMPEventHandler(args))
		{
			if (args.Type == MPETypes.QUEST_XIAOXI && xiansuoPart.gameObject.activeSelf)
			{
				xiansuoPart.Refresh();
			}
			return true;
		}
		return false;
	}
}
