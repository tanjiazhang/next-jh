using System.Collections.Generic;
using System.Linq;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using frame8.Logic.Misc.Other.Extensions;

namespace Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class MainViewQuestListItemViewsHolder : UIItemSlotHolder
{
	public ContentSizeFitter m_RootContentSizeFitter;

	public RectTransform m_ConditionRootRect;

	public ContentSizeFitter m_ConditionRootSizeFitter;

	public MainViewQuestListAdapter m_Adapter;

	private MainViewQuestListItemModel m_Model;

	private List<MainViewConditionSlotOfOSA> m_ConditionSlot = new List<MainViewConditionSlotOfOSA>();

	private TextMeshProUGUI m_TimeText;

	private Image m_IconQuan;

	private Image m_IndexOne;

	private Image m_IndexTwo1;

	private Image m_IndexTwo2;

	private Image m_IconQuan_Icon;

	private float m_LastUpdateTime;

	private Image m_QuestIcon;

	public override void CollectViews()
	{
		base.CollectViews();
		views.GetComponentAtPath<RectTransform>("condition", out m_ConditionRootRect);
		views.GetComponentAtPath<TextMeshProUGUI>("Image/TimeText", out m_TimeText);
		views.GetComponentAtPath<Image>("Image/IconQuan", out m_IconQuan);
		views.GetComponentAtPath<Image>("Image/IconQuan/IndexOne", out m_IndexOne);
		views.GetComponentAtPath<Image>("Image/IconQuan/IndexTwo1", out m_IndexTwo1);
		views.GetComponentAtPath<Image>("Image/IconQuan/IndexTwo2", out m_IndexTwo2);
		views.GetComponentAtPath<Image>("Image/IconQuan/Icon", out m_IconQuan_Icon);
		views.GetComponentAtPath<Image>("Image/QuestIcon", out m_QuestIcon);
		m_RootContentSizeFitter = views.GetComponent<ContentSizeFitter>();
		m_ConditionRootSizeFitter = m_ConditionRootRect.GetComponent<ContentSizeFitter>();
		m_ConditionRootRect.GetComponentsInChildren(m_ConditionSlot);
		foreach (MainViewConditionSlotOfOSA item in m_ConditionSlot)
		{
			item.SetActivate(active: false);
		}
	}

	public override void MarkForRebuild()
	{
		base.MarkForRebuild();
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_ConditionRootRect);
		if (m_ConditionRootSizeFitter != null)
		{
			m_ConditionRootSizeFitter.enabled = true;
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(views);
		if (m_RootContentSizeFitter != null)
		{
			m_RootContentSizeFitter.enabled = true;
		}
		rootLayoutElement.preferredWidth = views.rect.width;
		rootLayoutElement.preferredHeight = views.rect.height;
	}

	public override void UnmarkForRebuild()
	{
		if (m_RootContentSizeFitter != null)
		{
			m_RootContentSizeFitter.enabled = false;
		}
		if (m_ConditionRootSizeFitter != null)
		{
			m_ConditionRootSizeFitter.enabled = false;
		}
		base.UnmarkForRebuild();
	}

	public bool IsHaveCondSlotDoingDeleteAnim()
	{
		foreach (MainViewConditionSlotOfOSA item in m_ConditionSlot)
		{
			if (item.gameObject.activeSelf && item.m_DoingDeleteAnim)
			{
				return true;
			}
		}
		return false;
	}

	public bool OnCondFinish(long condId)
	{
		bool result = false;
		if (m_Model.m_QuestLog != null)
		{
			foreach (ConditionPrototype finishGroupCondition in m_Model.m_QuestLog.GetFinishGroupConditions())
			{
				if (finishGroupCondition.id != condId || !finishGroupCondition.IsActiveIgnoreScript() || !finishGroupCondition.IsAchievedIngoreScript())
				{
					continue;
				}
				result = true;
				foreach (MainViewConditionSlotOfOSA item in m_ConditionSlot)
				{
					if (!item.gameObject.activeSelf)
					{
						continue;
					}
					if (item.itemData.condition != null && item.itemData.condition.id == condId)
					{
						item.DoDeleteAnim(delegate
						{
							m_Adapter.ForceUpdateViewsHolderIfVisible(ItemIndex);
						});
					}
					else if (item.itemData.qiyuCondition != null && ConditionPrototype.GetInfoById(condId).lastCondIdList.Contains(item.itemData.qiyuCondition.id))
					{
						item.DoDeleteAnim(delegate
						{
							m_Adapter.ForceUpdateViewsHolderIfVisible(ItemIndex);
						});
					}
				}
			}
		}
		return result;
	}

	public override void UpdateFromModel(UIItemData model)
	{
		m_Adapter = Adapter as MainViewQuestListAdapter;
		m_Model = model as MainViewQuestListItemModel;
		m_TimeText.SetActivate(active: false);
		foreach (MainViewConditionSlotOfOSA item in m_ConditionSlot)
		{
			item.SetActivate(active: false);
		}
		if (m_Model.m_QuestLog != null)
		{
			switch (m_Model.m_QuestLog.m_questPro.questType)
			{
			case QUEST_TYPE.QUEST_TYPE_MAIN:
				SetMainQuest(m_Model.m_QuestLog);
				break;
			case QUEST_TYPE.QUEST_TYPE_BRANCH:
				SetSubQuest(m_Model.m_QuestLog, m_Model.m_QuestLog.m_questPro.questType);
				break;
			case QUEST_TYPE.QUEST_TYPE_QIYU:
				SetQiyuQuest(m_Model.m_QuestLog);
				break;
			case QUEST_TYPE.QUEST_TYPE_XUANSHANGJIEMI:
				SetJieMiQuest(m_Model.m_QuestLog);
				break;
			case QUEST_TYPE.QUEST_TYPE_MENPAI:
			case QUEST_TYPE.QUEST_TYPE_GUSHI:
				SetJHGuShiQuest(m_Model.m_QuestLog);
				break;
			}
			SetQuestIndex(m_Model.m_QuestLog);
		}
		if (m_Model.m_EntrustInfo != null)
		{
			SetEntrustQuest(m_Model.m_EntrustInfo);
			SetQuestIndex(m_Model.m_EntrustInfo);
		}
		if (m_Model.m_XuanShangQuest != null)
		{
			SetXuanShangQuest(m_Model.m_XuanShangQuest);
			SetQuestIndex(m_Model.m_XuanShangQuest);
		}
		if (m_Model.m_MapAreaEvent != null)
		{
			SetMapAreaEvent(m_Model.m_MapAreaEvent);
			SetQuestIndex(m_Model.m_MapAreaEvent);
		}
	}

	public void JustUpdate()
	{
		if (m_Model != null && m_Model.m_MapAreaEvent != null)
		{
			UpdateMapAreaEvent();
		}
	}

	private void SetMainQuest(QuestLog questLog)
	{
		new List<UIItemData>();
		if (questLog == null || questLog.m_questPro == null)
		{
			return;
		}
		QuestPrototype questPro = questLog.m_questPro;
		TextMeshProUGUI textMeshProUGUI = root.FindChildCustom<TextMeshProUGUI>("QuestNameText");
		textMeshProUGUI.SetLocalText($"{QuestPrototype.GetNameStr(questPro)}");
		ColorUtility.TryParseHtmlString("#edcb64", out var color);
		textMeshProUGUI.color = color;
		Button button = root.FindChildCustom<Button>("XiangQingBtn");
		button.SetActivate(active: true);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			QuestViewNew obj = MainUILayer.Instance.FindOrElsePushForm("QuestViewNew") as QuestViewNew;
			obj.RefreshQuests(QUEST_VIEW_TYPE.Main);
			obj.ShowQuestLogDetail(questLog);
		});
		foreach (ConditionPrototype finishGroupCondition in questLog.GetFinishGroupConditions())
		{
			if (finishGroupCondition.IsActiveIgnoreScript() && !finishGroupCondition.IsAchievedIngoreScript())
			{
				MainViewConditionItemData mainViewConditionItemData = new MainViewConditionItemData();
				mainViewConditionItemData.condition = finishGroupCondition;
				mainViewConditionItemData.questLog = questLog;
				MainViewConditionSlotOfOSA oneConditionSlot = GetOneConditionSlot();
				oneConditionSlot.itemData = mainViewConditionItemData;
				oneConditionSlot.Reset(m_Adapter);
			}
		}
	}

	private void SetSubQuest(QuestLog questLog, QUEST_TYPE questType)
	{
		new List<UIItemData>();
		if (questLog == null || questLog.m_questPro == null)
		{
			return;
		}
		QuestPrototype questPro = questLog.m_questPro;
		TextMeshProUGUI textMeshProUGUI = root.FindChildCustom<TextMeshProUGUI>("QuestNameText");
		textMeshProUGUI.SetLocalText($"{QuestPrototype.GetNameStr(questPro)}");
		ColorUtility.TryParseHtmlString("#87fc2e", out var color);
		textMeshProUGUI.color = color;
		Button button = root.FindChildCustom<Button>("XiangQingBtn");
		button.SetActivate(active: true);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			QuestViewNew obj = MainUILayer.Instance.FindOrElsePushForm("QuestViewNew") as QuestViewNew;
			obj.RefreshQuests((questType == QUEST_TYPE.QUEST_TYPE_BRANCH) ? QUEST_VIEW_TYPE.BRANCH : QUEST_VIEW_TYPE.MenPai);
			obj.ShowQuestLogDetail(questLog);
		});
		List<ConditionPrototype> infoListByGroup = ConditionPrototype.GetInfoListByGroup(questPro.finish_condition_groupid);
		if (infoListByGroup == null)
		{
			return;
		}
		foreach (ConditionPrototype item in infoListByGroup)
		{
			if (item.IsActiveIgnoreScript() && !item.IsAchievedIngoreScript() && item.IsCanShow())
			{
				MainViewConditionItemData mainViewConditionItemData = new MainViewConditionItemData();
				mainViewConditionItemData.condition = item;
				mainViewConditionItemData.questLog = questLog;
				MainViewConditionSlotOfOSA oneConditionSlot = GetOneConditionSlot();
				oneConditionSlot.itemData = mainViewConditionItemData;
				oneConditionSlot.Reset(m_Adapter);
			}
		}
	}

	private void SetQiyuQuest(QuestLog questLog)
	{
		new List<UIItemData>();
		if (questLog == null || questLog.m_questPro == null)
		{
			return;
		}
		QuestPrototype questPro = questLog.m_questPro;
		TextMeshProUGUI textMeshProUGUI = root.FindChildCustom<TextMeshProUGUI>("QuestNameText");
		textMeshProUGUI.SetLocalText(string.Format(LocalString.strange2, QuestPrototype.GetNameStr(questPro)));
		ColorUtility.TryParseHtmlString("#f077bb", out var color);
		textMeshProUGUI.color = color;
		Button button = root.FindChildCustom<Button>("XiangQingBtn");
		button.SetActivate(active: true);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			QuestViewNew obj = MainUILayer.Instance.FindOrElsePushForm("QuestViewNew") as QuestViewNew;
			obj.RefreshQuests(QUEST_VIEW_TYPE.QiYu);
			obj.ShowQuestLogDetail(questLog);
		});
		_ = WorldManager.Instance.m_PlayerEntity.m_Quest;
		List<ConditionPrototype> finishGroupConditions = questLog.GetFinishGroupConditions();
		List<ConditionPrototype> list = finishGroupConditions.Where((ConditionPrototype e) => e.IsAchievedIngoreScript() && !string.IsNullOrEmpty(e.desc1)).ToList();
		Dictionary<long, double> ConditionArchivedTImeDic = WorldManager.Instance.m_PlayerEntity.m_Quest.ConditionArchivedTIme;
		list.Sort((ConditionPrototype a, ConditionPrototype b) => (ConditionArchivedTImeDic[a.id] > ConditionArchivedTImeDic[b.id]) ? 1 : (-1));
		foreach (ConditionPrototype desc1Cond in list)
		{
			if (!desc1Cond.IsAchievedIngoreScript())
			{
				continue;
			}
			List<long> nextConditionIDs = (from e in finishGroupConditions
				where e.lastCondIdList.Contains(desc1Cond.id)
				select e.id).ToList();
			if (nextConditionIDs.Count == 0)
			{
				if (!desc1Cond.IsAchievedIngoreScript())
				{
					MainViewConditionItemData mainViewConditionItemData = new MainViewConditionItemData();
					mainViewConditionItemData.qiyuCondition = desc1Cond;
					mainViewConditionItemData.questLog = questLog;
					MainViewConditionSlotOfOSA oneConditionSlot = GetOneConditionSlot();
					oneConditionSlot.itemData = mainViewConditionItemData;
					oneConditionSlot.Reset(m_Adapter);
				}
			}
			else if ((from e in finishGroupConditions.Where((ConditionPrototype e) => nextConditionIDs.Contains(e.id)).ToList()
				where e.IsAchievedIngoreScript()
				select e).Count() <= 0)
			{
				MainViewConditionItemData mainViewConditionItemData2 = new MainViewConditionItemData();
				mainViewConditionItemData2.qiyuCondition = desc1Cond;
				mainViewConditionItemData2.questLog = questLog;
				MainViewConditionSlotOfOSA oneConditionSlot2 = GetOneConditionSlot();
				oneConditionSlot2.itemData = mainViewConditionItemData2;
				oneConditionSlot2.Reset(m_Adapter);
			}
		}
	}

	private void SetJieMiQuest(QuestLog questLog)
	{
		new List<UIItemData>();
		if (questLog == null || questLog.m_questPro == null)
		{
			return;
		}
		QuestPrototype questPro = questLog.m_questPro;
		root.FindChildCustom<TextMeshProUGUI>("QuestNameText").SetLocalText(string.Format(LocalString.puzzle, QuestPrototype.GetNameStr(questPro)));
		Button button = root.FindChildCustom<Button>("XiangQingBtn");
		button.SetActivate(active: true);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			QuestViewNew obj = MainUILayer.Instance.FindOrElsePushForm("QuestViewNew") as QuestViewNew;
			obj.RefreshQuests(QUEST_VIEW_TYPE.JieMi);
			obj.ShowQuestLogDetail(questLog);
		});
		if (!Tools.IsStrAvailable(questLog.m_questPro.strJieMi))
		{
			return;
		}
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		string[] array = questLog.m_questPro.strJieMi.Split('&');
		if (array.Length == 2)
		{
			int.Parse(array[0]);
			string[] array2 = array[1].Split('|');
			for (int num = 0; num < array2.Length; num++)
			{
				int num2 = int.Parse(array2[num]);
				QuestJieMi infoById = QuestJieMi.GetInfoById(num2);
				if (infoById != null)
				{
					switch ((JieMiType)infoById.type)
					{
					case JieMiType.ZhengCi:
						list.Add(num2);
						break;
					case JieMiType.XianSuo:
						list2.Add(num2);
						break;
					}
				}
			}
		}
		List<int> list3 = new List<int>();
		list3.AddRange(list);
		list3.AddRange(list2);
		foreach (int item in list3)
		{
			QuestJieMi infoById2 = QuestJieMi.GetInfoById(item);
			if (infoById2 != null && QuestJieMi.CheckStrShowCondition(infoById2.Id))
			{
				MainViewConditionItemData mainViewConditionItemData = new MainViewConditionItemData();
				mainViewConditionItemData.questJieMi = infoById2;
				mainViewConditionItemData.questLog = questLog;
				MainViewConditionSlotOfOSA oneConditionSlot = GetOneConditionSlot();
				oneConditionSlot.itemData = mainViewConditionItemData;
				oneConditionSlot.Reset(m_Adapter);
			}
		}
	}

	private void SetEntrustQuest(EntrustInfo entrustInfo)
	{
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(entrustInfo.m_NpcId) as NpcEntity;
		EntrustEventPrototype infoById = EntrustEventPrototype.GetInfoById(entrustInfo.m_EntrustId);
		string text = "";
		text = ((npcEntity == null) ? entrustInfo.m_NpcName : npcEntity.GetNpcName());
		TextMeshProUGUI textMeshProUGUI = root.FindChildCustom<TextMeshProUGUI>("QuestNameText");
		textMeshProUGUI.SetLocalText(string.Format(LocalString.weituo3, text));
		if (!string.IsNullOrEmpty(infoById.GetCustomShowName()))
		{
			textMeshProUGUI.SetLocalText($"{infoById.GetCustomShowName()}");
		}
		ColorUtility.TryParseHtmlString("#50bae6", out var color);
		textMeshProUGUI.color = color;
		Button button = root.FindChildCustom<Button>("XiangQingBtn");
		button.SetActivate(active: true);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			QuestViewNew obj = MainUILayer.Instance.FindOrElsePushForm("QuestViewNew") as QuestViewNew;
			obj.RefreshQuests(QUEST_VIEW_TYPE.Entrust);
			obj.ShowQuestLogDetail(null, entrustInfo);
		});
		string muBiaoDes = EntrustManager.GetMuBiaoDes(entrustInfo);
		if (!string.IsNullOrEmpty(muBiaoDes))
		{
			MainViewConditionItemData mainViewConditionItemData = new MainViewConditionItemData();
			mainViewConditionItemData.weituoStr = muBiaoDes;
			mainViewConditionItemData.m_EntrustInfo = entrustInfo;
			MainViewConditionSlotOfOSA oneConditionSlot = GetOneConditionSlot();
			oneConditionSlot.itemData = mainViewConditionItemData;
			oneConditionSlot.Reset(m_Adapter);
			return;
		}
		List<Dialoguelist> list = new List<Dialoguelist>();
		long num = infoById.eventUnfinishDialog;
		if (!Dialoguelist.mTemplateList.ContainsKey(num))
		{
			return;
		}
		Dialoguelist infoById2 = Dialoguelist.GetInfoById(num);
		NpcEntity npcEntity2 = WorldManager.Instance.GetEntity(entrustInfo.m_NpcId) as NpcEntity;
		while (infoById2 != null && npcEntity2 != null)
		{
			infoById2.nameid = npcEntity2.m_NpcPrototype.nameId;
			string npcName = npcEntity2.GetNpcName();
			long guid = npcEntity2.guid;
			string replaceIStr = "";
			string replaceEStr = "";
			string text2 = "";
			string replaceNStr = "";
			if (entrustInfo.m_WaitEntrustTargetItemId > 0 && ItemPrototype.mTemplateList.TryGetValue(entrustInfo.m_WaitEntrustTargetItemId, out var value))
			{
				replaceIStr = DataManager.UnderLine(DataManager.Color(DataManager.LinkItem(Stringlang.GetStr(value.nameId), value.itemId.ToString()), "ba7efe"));
			}
			if (entrustInfo.m_WaitEntrustTargetNpcId > 0 && WorldManager.Instance.GetEntity(entrustInfo.m_WaitEntrustTargetNpcId) is NpcEntity npcEntity3 && !string.IsNullOrEmpty(npcEntity3.GetNpcName()))
			{
				replaceEStr = DataManager.Color(DataManager.LinkNpc(npcEntity3.GetNpcName(), npcEntity3.guid.ToString()), "ba7efe");
			}
			DataManager.m_ReplaceAStr = entrustInfo.m_NpcName;
			text2 = entrustInfo.m_NpcName;
			if (entrustInfo.m_WaitEntrustTargetItemCount > 0)
			{
				replaceNStr = entrustInfo.m_WaitEntrustTargetItemCount.ToString();
			}
			list.Add(infoById2);
			MainViewConditionItemData mainViewConditionItemData2 = new MainViewConditionItemData();
			mainViewConditionItemData2.WeituoDialoguelist = infoById2;
			mainViewConditionItemData2.m_EntrustInfo = entrustInfo;
			mainViewConditionItemData2.m_NpcName = npcName;
			mainViewConditionItemData2.nameNpcId = guid;
			mainViewConditionItemData2.m_ReplaceIStr = replaceIStr;
			mainViewConditionItemData2.m_ReplaceEStr = replaceEStr;
			mainViewConditionItemData2.m_ReplaceAStr = text2;
			mainViewConditionItemData2.m_ReplaceNStr = replaceNStr;
			MainViewConditionSlotOfOSA oneConditionSlot2 = GetOneConditionSlot();
			oneConditionSlot2.itemData = mainViewConditionItemData2;
			oneConditionSlot2.Reset(m_Adapter);
			num = infoById2.nextid;
			infoById2 = Dialoguelist.GetInfoById(num);
		}
	}

	private void SetXuanShangQuest(XuanShangQuest modelMXuanShangQuest)
	{
		TextMeshProUGUI textMeshProUGUI = root.FindChildCustom<TextMeshProUGUI>("QuestNameText");
		XuanShangQuest xuanShangQuest = modelMXuanShangQuest;
		string text = "";
		text = Singleton<SectSystem>.Instance.GetEntitySectName(xuanShangQuest.m_NpcId);
		string arg = "";
		if (xuanShangQuest.m_CurrentXuanShangLevel >= 0 && xuanShangQuest.m_CurrentXuanShangLevel < LocalStringArray.m_StarStr.Length)
		{
			arg = LocalStringArray.m_StarStr[xuanShangQuest.m_CurrentXuanShangLevel];
		}
		textMeshProUGUI.SetLocalText(string.Format(LocalString.shang, text, arg));
		if (!string.IsNullOrEmpty(xuanShangQuest.Prototype.GetCustomShowName()))
		{
			textMeshProUGUI.SetLocalText(xuanShangQuest.Prototype.GetCustomShowName());
		}
		ColorUtility.TryParseHtmlString("#F39C12", out var color);
		textMeshProUGUI.color = color;
		Button button = root.FindChildCustom<Button>("XiangQingBtn");
		button.SetActivate(active: true);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			QuestViewNew obj = MainUILayer.Instance.FindOrElsePushForm("QuestViewNew") as QuestViewNew;
			obj.RefreshQuests(QUEST_VIEW_TYPE.XuanShang);
			obj.ShowQuestLogDetail(null, null, modelMXuanShangQuest);
		});
		string muBiaoDes = xuanShangQuest.GetMuBiaoDes();
		MainViewConditionItemData mainViewConditionItemData = new MainViewConditionItemData();
		mainViewConditionItemData.xuanshangStr = muBiaoDes;
		mainViewConditionItemData.m_XuanShangQuest = xuanShangQuest;
		MainViewConditionSlotOfOSA oneConditionSlot = GetOneConditionSlot();
		oneConditionSlot.itemData = mainViewConditionItemData;
		oneConditionSlot.Reset(m_Adapter);
	}

	private void SetMapAreaEvent(MapAreaEvent mapAreaEvent)
	{
		TextMeshProUGUI textMeshProUGUI = root.FindChildCustom<TextMeshProUGUI>("QuestNameText");
		textMeshProUGUI.SetLocalText(string.Format(LocalString.limit, Stringlang.GetStr(mapAreaEvent.Prototype.name)));
		if (!string.IsNullOrEmpty(mapAreaEvent.Prototype.GetCustomShowName()))
		{
			textMeshProUGUI.SetLocalText(string.Format(LocalString.limit, mapAreaEvent.Prototype.GetCustomShowName()));
		}
		ColorUtility.TryParseHtmlString("#02F8FF", out var color);
		textMeshProUGUI.color = color;
		root.FindChildCustom<Button>("XiangQingBtn").SetActivate(active: false);
		MainViewConditionItemData mainViewConditionItemData = new MainViewConditionItemData();
		mainViewConditionItemData.m_MapAreaEvent = mapAreaEvent;
		mainViewConditionItemData.m_MapAreaEventStr = mapAreaEvent.GetQuestShowDes();
		MainViewConditionSlotOfOSA oneConditionSlot = GetOneConditionSlot();
		oneConditionSlot.itemData = mainViewConditionItemData;
		oneConditionSlot.Reset(m_Adapter);
		m_TimeText.SetActivate(active: true);
		float remainTime = mapAreaEvent.GetRemainTime();
		m_TimeText.SetLocalText(Tools.GetHMSTime(remainTime));
		ColorUtility.TryParseHtmlString("#F0F0F0", out var color2);
		m_TimeText.color = color2;
		if (remainTime < 10f)
		{
			ColorUtility.TryParseHtmlString("#FF0000", out color2);
			m_TimeText.color = color2;
		}
	}

	private void SetJHGuShiQuest(QuestLog questLog)
	{
		new List<UIItemData>();
		if (questLog == null || questLog.m_questPro == null)
		{
			return;
		}
		QuestPrototype questPro = questLog.m_questPro;
		TextMeshProUGUI textMeshProUGUI = root.FindChildCustom<TextMeshProUGUI>("QuestNameText");
		textMeshProUGUI.SetLocalText(QuestPrototype.GetNameStr(questPro));
		ColorUtility.TryParseHtmlString("#e6637f", out var color);
		textMeshProUGUI.color = color;
		Button button = root.FindChildCustom<Button>("XiangQingBtn");
		button.SetActivate(active: true);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			QuestViewNew obj = MainUILayer.Instance.FindOrElsePushForm("QuestViewNew") as QuestViewNew;
			obj.RefreshQuests(QUEST_VIEW_TYPE.Main);
			obj.ShowQuestLogDetail(questLog);
		});
		foreach (ConditionPrototype finishGroupCondition in questLog.GetFinishGroupConditions())
		{
			if (finishGroupCondition.IsActiveIgnoreScript() && !finishGroupCondition.IsAchievedIngoreScript())
			{
				MainViewConditionItemData mainViewConditionItemData = new MainViewConditionItemData();
				mainViewConditionItemData.condition = finishGroupCondition;
				mainViewConditionItemData.questLog = questLog;
				MainViewConditionSlotOfOSA oneConditionSlot = GetOneConditionSlot();
				oneConditionSlot.itemData = mainViewConditionItemData;
				oneConditionSlot.Reset(m_Adapter);
			}
		}
	}

	private void UpdateMapAreaEvent()
	{
		if (m_Model != null && m_Model.m_MapAreaEvent != null)
		{
			MapAreaEvent mapAreaEvent = m_Model.m_MapAreaEvent;
			m_TimeText.SetActivate(active: true);
			float remainTime = mapAreaEvent.GetRemainTime();
			m_TimeText.SetLocalText(Tools.GetHMSTime(remainTime));
			ColorUtility.TryParseHtmlString("#F0F0F0", out var color);
			m_TimeText.color = color;
			if (remainTime < 10f)
			{
				ColorUtility.TryParseHtmlString("#FF0000", out color);
				m_TimeText.color = color;
			}
		}
	}

	private MainViewConditionSlotOfOSA GetOneConditionSlot()
	{
		MainViewConditionSlotOfOSA mainViewConditionSlotOfOSA = m_ConditionSlot.Where((MainViewConditionSlotOfOSA e) => !e.gameObject.activeSelf).FirstOrDefault();
		if (mainViewConditionSlotOfOSA == null && m_ConditionSlot.Count > 0)
		{
			mainViewConditionSlotOfOSA = Object.Instantiate(m_ConditionSlot.First(), m_ConditionRootRect);
			m_ConditionSlot.Add(mainViewConditionSlotOfOSA);
		}
		mainViewConditionSlotOfOSA.SetActivate(active: true);
		return mainViewConditionSlotOfOSA;
	}

	private void SetQuestIndex(object questObj)
	{
		m_IconQuan.SetActivate(active: false);
	}
}
