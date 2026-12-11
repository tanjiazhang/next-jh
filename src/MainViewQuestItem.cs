using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class MainViewQuestItem : MonoBehaviour
{
	public TextMeshProUGUI questName;

	public TextMeshProUGUI timeText;

	public Image questIcon;

	public Button infoBtn;

	public RectTransform conditionRoot;

	private MainViewQuestListItemModel m_Model;

	private void OnEnable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
	}

	private void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
	}

	private void OnDestroy()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
	}

	public void SetData(MainViewQuestListItemModel data)
	{
		m_Model = data;
		timeText.SetActivate(active: false);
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
		}
		if (m_Model.m_EntrustInfo != null)
		{
			SetEntrustQuest(m_Model.m_EntrustInfo);
		}
		if (m_Model.m_XuanShangQuest != null)
		{
			SetXuanShangQuest(m_Model.m_XuanShangQuest);
		}
		if (m_Model.m_MapAreaEvent != null)
		{
			SetMapAreaEvent(m_Model.m_MapAreaEvent);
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
		questName.SetLocalText($"{QuestPrototype.GetNameStr(questPro)}");
		ColorUtility.TryParseHtmlString("#edcb64", out var color);
		questName.color = color;
		infoBtn.SetActivate(active: true);
		infoBtn.onClick.RemoveAllListeners();
		infoBtn.onClick.AddListener(delegate
		{
			QuestViewNew obj = MainUILayer.Instance.FindOrElsePushForm("QuestViewNew") as QuestViewNew;
			obj.RefreshQuests(QUEST_VIEW_TYPE.Main);
			obj.ShowQuestLogDetail(questLog);
		});
		List<ConditionPrototype> finishGroupConditions = questLog.GetFinishGroupConditions();
		GameObject gameObject = null;
		int num = 0;
		foreach (ConditionPrototype item in finishGroupConditions)
		{
			if (item.IsActiveIgnoreScript() && !item.IsAchievedIngoreScript())
			{
				MainViewConditionItemData mainViewConditionItemData = new MainViewConditionItemData();
				mainViewConditionItemData.condition = item;
				mainViewConditionItemData.questLog = questLog;
				gameObject = ((num >= conditionRoot.childCount) ? SingletonMonoBehaviour<MainViewQuestView>.Instance.CreateConditionSlot() : conditionRoot.GetChild(num).gameObject);
				gameObject.transform.SetParent(conditionRoot);
				gameObject.SetActive(value: false);
				gameObject.SetActive(value: true);
				MainViewConditionSlotOfOSA component = gameObject.GetComponent<MainViewConditionSlotOfOSA>();
				component.itemData = mainViewConditionItemData;
				component.Reset(null);
				num++;
			}
		}
		for (int num2 = conditionRoot.childCount - 1; num2 >= num; num2--)
		{
			SingletonMonoBehaviour<MainViewQuestView>.Instance.FreeConditionSlot(conditionRoot.GetChild(num2).gameObject);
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
		questName.SetLocalText($"{QuestPrototype.GetNameStr(questPro)}");
		ColorUtility.TryParseHtmlString("#73e688", out var color);
		questName.color = color;
		infoBtn.SetActivate(active: true);
		infoBtn.onClick.RemoveAllListeners();
		infoBtn.onClick.AddListener(delegate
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
		GameObject gameObject = null;
		int num = 0;
		foreach (ConditionPrototype item in infoListByGroup)
		{
			if (item.IsActiveIgnoreScript() && !item.IsAchievedIngoreScript() && item.IsCanShow())
			{
				MainViewConditionItemData mainViewConditionItemData = new MainViewConditionItemData();
				mainViewConditionItemData.condition = item;
				mainViewConditionItemData.questLog = questLog;
				gameObject = ((num >= conditionRoot.childCount) ? SingletonMonoBehaviour<MainViewQuestView>.Instance.CreateConditionSlot() : conditionRoot.GetChild(num).gameObject);
				gameObject.transform.SetParent(conditionRoot);
				gameObject.SetActive(value: true);
				MainViewConditionSlotOfOSA component = gameObject.GetComponent<MainViewConditionSlotOfOSA>();
				component.itemData = mainViewConditionItemData;
				component.Reset(null);
				num++;
			}
		}
		for (int num2 = conditionRoot.childCount - 1; num2 >= num; num2--)
		{
			SingletonMonoBehaviour<MainViewQuestView>.Instance.FreeConditionSlot(conditionRoot.GetChild(num2).gameObject);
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
		questName.SetLocalText($"{QuestPrototype.GetNameStr(questPro)}");
		ColorUtility.TryParseHtmlString("#f077bb", out var color);
		questName.color = color;
		infoBtn.SetActivate(active: true);
		infoBtn.onClick.RemoveAllListeners();
		infoBtn.onClick.AddListener(delegate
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
		GameObject gameObject = null;
		int num = 0;
		foreach (ConditionPrototype desc1Cond in list)
		{
			if (desc1Cond.IsAchievedIngoreScript())
			{
				List<long> nextConditionIDs = (from e in finishGroupConditions
					where e.lastCondIdList.Contains(desc1Cond.id)
					select e.id).ToList();
				MainViewConditionItemData mainViewConditionItemData = new MainViewConditionItemData();
				if (nextConditionIDs.Count != 0 && (from e in finishGroupConditions.Where((ConditionPrototype e) => nextConditionIDs.Contains(e.id)).ToList()
					where e.IsAchievedIngoreScript()
					select e).Count() <= 0)
				{
					mainViewConditionItemData.qiyuCondition = desc1Cond;
					mainViewConditionItemData.questLog = questLog;
				}
				gameObject = ((num >= conditionRoot.childCount) ? SingletonMonoBehaviour<MainViewQuestView>.Instance.CreateConditionSlot() : conditionRoot.GetChild(num).gameObject);
				gameObject.transform.SetParent(conditionRoot);
				gameObject.SetActive(value: true);
				MainViewConditionSlotOfOSA component = gameObject.GetComponent<MainViewConditionSlotOfOSA>();
				component.itemData = mainViewConditionItemData;
				component.Reset(null);
				num++;
			}
		}
		for (int num2 = conditionRoot.childCount - 1; num2 >= num; num2--)
		{
			SingletonMonoBehaviour<MainViewQuestView>.Instance.FreeConditionSlot(conditionRoot.GetChild(num2).gameObject);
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
		questName.SetLocalText($"{QuestPrototype.GetNameStr(questPro)}");
		infoBtn.SetActivate(active: true);
		infoBtn.onClick.RemoveAllListeners();
		infoBtn.onClick.AddListener(delegate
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
		GameObject gameObject = null;
		int num3 = 0;
		foreach (int item in list3)
		{
			QuestJieMi infoById2 = QuestJieMi.GetInfoById(item);
			if (infoById2 != null && QuestJieMi.CheckStrShowCondition(infoById2.Id))
			{
				MainViewConditionItemData mainViewConditionItemData = new MainViewConditionItemData();
				mainViewConditionItemData.questJieMi = infoById2;
				mainViewConditionItemData.questLog = questLog;
				gameObject = ((num3 >= conditionRoot.childCount) ? SingletonMonoBehaviour<MainViewQuestView>.Instance.CreateConditionSlot() : conditionRoot.GetChild(num3).gameObject);
				gameObject.transform.SetParent(conditionRoot);
				gameObject.SetActive(value: true);
				MainViewConditionSlotOfOSA component = gameObject.GetComponent<MainViewConditionSlotOfOSA>();
				component.itemData = mainViewConditionItemData;
				component.Reset(null);
				num3++;
			}
		}
		for (int num4 = conditionRoot.childCount - 1; num4 >= num3; num4--)
		{
			SingletonMonoBehaviour<MainViewQuestView>.Instance.FreeConditionSlot(conditionRoot.GetChild(num4).gameObject);
		}
	}

	private void SetEntrustQuest(EntrustInfo entrustInfo)
	{
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(entrustInfo.m_NpcId) as NpcEntity;
		EntrustEventPrototype infoById = EntrustEventPrototype.GetInfoById(entrustInfo.m_EntrustId);
		string text = "";
		text = ((npcEntity == null) ? entrustInfo.m_NpcName : npcEntity.GetNpcName());
		questName.SetLocalText(string.Format(LocalString.weituo3, text));
		if (!string.IsNullOrEmpty(infoById.GetCustomShowName()))
		{
			questName.SetLocalText($"{infoById.GetCustomShowName()}");
		}
		ColorUtility.TryParseHtmlString("#53bff7", out var color);
		questName.color = color;
		infoBtn.SetActivate(active: true);
		infoBtn.onClick.RemoveAllListeners();
		infoBtn.onClick.AddListener(delegate
		{
			QuestViewNew obj = MainUILayer.Instance.FindOrElsePushForm("QuestViewNew") as QuestViewNew;
			obj.RefreshQuests(QUEST_VIEW_TYPE.Entrust);
			obj.ShowQuestLogDetail(null, entrustInfo);
		});
		string muBiaoDes = EntrustManager.GetMuBiaoDes(entrustInfo);
		GameObject gameObject = null;
		int num = 0;
		if (!string.IsNullOrEmpty(muBiaoDes))
		{
			MainViewConditionItemData mainViewConditionItemData = new MainViewConditionItemData();
			mainViewConditionItemData.weituoStr = muBiaoDes;
			mainViewConditionItemData.m_EntrustInfo = entrustInfo;
			gameObject = ((num >= conditionRoot.childCount) ? SingletonMonoBehaviour<MainViewQuestView>.Instance.CreateConditionSlot() : conditionRoot.GetChild(num).gameObject);
			gameObject.transform.SetParent(conditionRoot);
			gameObject.SetActive(value: true);
			MainViewConditionSlotOfOSA component = gameObject.GetComponent<MainViewConditionSlotOfOSA>();
			component.itemData = mainViewConditionItemData;
			component.Reset(null);
			num++;
		}
		else
		{
			List<Dialoguelist> list = new List<Dialoguelist>();
			long num2 = infoById.eventUnfinishDialog;
			if (Dialoguelist.mTemplateList.ContainsKey(num2))
			{
				Dialoguelist infoById2 = Dialoguelist.GetInfoById(num2);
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
					gameObject = ((num >= conditionRoot.childCount) ? SingletonMonoBehaviour<MainViewQuestView>.Instance.CreateConditionSlot() : conditionRoot.GetChild(num).gameObject);
					gameObject.transform.SetParent(conditionRoot);
					gameObject.SetActive(value: true);
					MainViewConditionSlotOfOSA component2 = gameObject.GetComponent<MainViewConditionSlotOfOSA>();
					component2.itemData = mainViewConditionItemData2;
					component2.Reset(null);
					num++;
					num2 = infoById2.nextid;
					infoById2 = Dialoguelist.GetInfoById(num2);
				}
			}
		}
		for (int num3 = conditionRoot.childCount - 1; num3 >= num; num3--)
		{
			SingletonMonoBehaviour<MainViewQuestView>.Instance.FreeConditionSlot(conditionRoot.GetChild(num3).gameObject);
		}
	}

	private void SetXuanShangQuest(XuanShangQuest modelMXuanShangQuest)
	{
		XuanShangQuest xuanShangQuest = modelMXuanShangQuest;
		string text = "";
		text = Singleton<SectSystem>.Instance.GetEntitySectName(xuanShangQuest.m_NpcId);
		string arg = "";
		if (xuanShangQuest.m_CurrentXuanShangLevel >= 0 && xuanShangQuest.m_CurrentXuanShangLevel < LocalStringArray.m_StarStr.Length)
		{
			arg = LocalStringArray.m_StarStr[xuanShangQuest.m_CurrentXuanShangLevel];
		}
		questName.SetLocalText(string.Format(LocalString.level3, text, arg, LocalString.xuanshang));
		if (xuanShangQuest.Prototype != null && !string.IsNullOrEmpty(xuanShangQuest.Prototype.GetCustomShowName()))
		{
			questName.SetLocalText(xuanShangQuest.Prototype.GetCustomShowName());
		}
		ColorUtility.TryParseHtmlString("#df76ff", out var color);
		questName.color = color;
		infoBtn.SetActivate(active: true);
		infoBtn.onClick.RemoveAllListeners();
		infoBtn.onClick.AddListener(delegate
		{
			QuestViewNew obj = MainUILayer.Instance.FindOrElsePushForm("QuestViewNew") as QuestViewNew;
			obj.RefreshQuests(QUEST_VIEW_TYPE.XuanShang);
			obj.ShowQuestLogDetail(null, null, modelMXuanShangQuest);
		});
		string muBiaoDes = xuanShangQuest.GetMuBiaoDes();
		MainViewConditionItemData mainViewConditionItemData = new MainViewConditionItemData();
		mainViewConditionItemData.xuanshangStr = muBiaoDes;
		mainViewConditionItemData.m_XuanShangQuest = xuanShangQuest;
		GameObject gameObject = null;
		gameObject = ((conditionRoot.childCount <= 0) ? SingletonMonoBehaviour<MainViewQuestView>.Instance.CreateConditionSlot() : conditionRoot.GetChild(0).gameObject);
		gameObject.transform.SetParent(conditionRoot);
		gameObject.SetActive(value: true);
		MainViewConditionSlotOfOSA component = gameObject.GetComponent<MainViewConditionSlotOfOSA>();
		component.itemData = mainViewConditionItemData;
		component.Reset(null);
		for (int num = conditionRoot.childCount - 1; num > 0; num--)
		{
			SingletonMonoBehaviour<MainViewQuestView>.Instance.FreeConditionSlot(conditionRoot.GetChild(num).gameObject);
		}
	}

	private void SetMapAreaEvent(MapAreaEvent mapAreaEvent)
	{
		questName.SetLocalText(string.Format(LocalString.limit, Stringlang.GetStr(mapAreaEvent.Prototype.name)));
		if (!string.IsNullOrEmpty(mapAreaEvent.Prototype.GetCustomShowName()))
		{
			questName.SetLocalText(string.Format(LocalString.limit, mapAreaEvent.Prototype.GetCustomShowName()));
		}
		ColorUtility.TryParseHtmlString("#02F8FF", out var color);
		questName.color = color;
		infoBtn.SetActivate(active: false);
		MainViewConditionItemData mainViewConditionItemData = new MainViewConditionItemData();
		mainViewConditionItemData.m_MapAreaEvent = mapAreaEvent;
		mainViewConditionItemData.m_MapAreaEventStr = mapAreaEvent.GetQuestShowDes();
		GameObject gameObject = null;
		gameObject = ((conditionRoot.childCount <= 0) ? SingletonMonoBehaviour<MainViewQuestView>.Instance.CreateConditionSlot() : conditionRoot.GetChild(0).gameObject);
		gameObject.transform.SetParent(conditionRoot);
		gameObject.SetActive(value: true);
		MainViewConditionSlotOfOSA component = gameObject.GetComponent<MainViewConditionSlotOfOSA>();
		component.itemData = mainViewConditionItemData;
		component.Reset(null);
		for (int num = conditionRoot.childCount - 1; num > 0; num--)
		{
			SingletonMonoBehaviour<MainViewQuestView>.Instance.FreeConditionSlot(conditionRoot.GetChild(num).gameObject);
		}
		timeText.SetActivate(active: true);
		float remainTime = mapAreaEvent.GetRemainTime();
		timeText.SetLocalText(Tools.GetHMSTime(remainTime));
		ColorUtility.TryParseHtmlString("#F0F0F0", out var color2);
		timeText.color = color2;
		if (remainTime < 10f)
		{
			ColorUtility.TryParseHtmlString("#FF0000", out color2);
			timeText.color = color2;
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
		questName.SetLocalText(QuestPrototype.GetNameStr(questPro));
		ColorUtility.TryParseHtmlString("#e6637f", out var color);
		questName.color = color;
		infoBtn.SetActivate(active: true);
		infoBtn.onClick.RemoveAllListeners();
		infoBtn.onClick.AddListener(delegate
		{
			QuestViewNew obj = MainUILayer.Instance.FindOrElsePushForm("QuestViewNew") as QuestViewNew;
			obj.RefreshQuests(QUEST_VIEW_TYPE.Main);
			obj.ShowQuestLogDetail(questLog);
		});
		List<ConditionPrototype> finishGroupConditions = questLog.GetFinishGroupConditions();
		GameObject gameObject = null;
		int num = 0;
		foreach (ConditionPrototype item in finishGroupConditions)
		{
			if (item.IsActiveIgnoreScript() && !item.IsAchievedIngoreScript())
			{
				MainViewConditionItemData mainViewConditionItemData = new MainViewConditionItemData();
				mainViewConditionItemData.condition = item;
				mainViewConditionItemData.questLog = questLog;
				gameObject = ((num >= conditionRoot.childCount) ? SingletonMonoBehaviour<MainViewQuestView>.Instance.CreateConditionSlot() : conditionRoot.GetChild(num).gameObject);
				gameObject.transform.SetParent(conditionRoot);
				gameObject.SetActive(value: true);
				MainViewConditionSlotOfOSA component = gameObject.GetComponent<MainViewConditionSlotOfOSA>();
				component.itemData = mainViewConditionItemData;
				component.Reset(null);
				num++;
			}
		}
		for (int num2 = conditionRoot.childCount - 1; num2 >= num; num2--)
		{
			SingletonMonoBehaviour<MainViewQuestView>.Instance.FreeConditionSlot(conditionRoot.GetChild(num2).gameObject);
		}
	}

	private void UpdateMapAreaEvent()
	{
		if (m_Model != null && m_Model.m_MapAreaEvent != null)
		{
			MapAreaEvent mapAreaEvent = m_Model.m_MapAreaEvent;
			timeText.SetActivate(active: true);
			float remainTime = mapAreaEvent.GetRemainTime();
			timeText.SetLocalText(Tools.GetHMSTime(remainTime));
			ColorUtility.TryParseHtmlString("#F0F0F0", out var color);
			timeText.color = color;
			if (remainTime < 10f)
			{
				ColorUtility.TryParseHtmlString("#FF0000", out color);
				timeText.color = color;
			}
		}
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
				if (conditionRoot.childCount > 1)
				{
					bool flag = false;
					for (int i = 0; i < conditionRoot.childCount; i++)
					{
						flag = false;
						MainViewConditionSlotOfOSA component = conditionRoot.GetChild(i).GetComponent<MainViewConditionSlotOfOSA>();
						if (!component.gameObject.activeSelf)
						{
							continue;
						}
						if (component.itemData.condition != null && component.itemData.condition.id == condId)
						{
							flag = true;
						}
						else if (component.itemData.qiyuCondition != null && ConditionPrototype.GetInfoById(condId).lastCondIdList.Contains(component.itemData.qiyuCondition.id))
						{
							flag = true;
						}
						if (flag)
						{
							component.DoDeleteAnim(delegate
							{
								SetData(m_Model);
							});
						}
					}
				}
				else if (conditionRoot.childCount > 0)
				{
					MainViewConditionSlotOfOSA component2 = conditionRoot.GetChild(0).GetComponent<MainViewConditionSlotOfOSA>();
					if (component2.itemData.condition != null && component2.itemData.condition.id == condId)
					{
						SetData(m_Model);
					}
					else if (component2.itemData.qiyuCondition != null && ConditionPrototype.GetInfoById(condId).lastCondIdList.Contains(component2.itemData.qiyuCondition.id))
					{
						SetData(m_Model);
					}
				}
			}
		}
		return result;
	}

	private bool OnEvent(MPEventArgs args)
	{
		if (args.Type == MPETypes.AchiveCondition)
		{
			OnCondFinish((long)args.Params[0]);
		}
		return true;
	}
}
