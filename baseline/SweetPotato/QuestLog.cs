using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using Unity.Profiling;
using UnityEngine;

namespace SweetPotato;

public class QuestLog : UIItemData
{
	[MemoryInclude(false)]
	public QuestPrototype m_questPro;

	public double m_acceptTimeSecond;

	public double m_QiyuOrJieMiAcceptTime;

	public double m_acceptMainQuestTimeSecond;

	public double m_finishTimeSecond;

	public bool m_bShowedQuestTipsHalf;

	public bool m_bShowedQuestTipsTwoThirds;

	public bool m_bShowedQuestTipsDead;

	public List<int> m_QuestProgress = new List<int>();

	public bool mbPendingJieMi;

	public List<long> zhailuDialogIdList = new List<long>();

	public bool m_QiyuXiaoxiReaded = true;

	public bool m_QuestIsFinised;

	public List<int> m_ShowedXuanshangJieMi = new List<int>();

	public List<int> m_ShowedReadXuanshangJieMi = new List<int>();

	private bool m_XianShiZhuiZong;

	public double m_XianShiZhuiZhongTime;

	public long m_ZhuiZhongCondId;

	private int m_AllQiYuCondType;

	private int m_AllJieMiCondType;

	private static readonly ProfilerMarker sParseXuanShangJieMiShowConds = new ProfilerMarker("ParseXuanShangJieMiShowConds");

	private static readonly ProfilerMarker sCheckJieMiShowCond = new ProfilerMarker("CheckJieMiShowCond");

	private static readonly ProfilerMarker sCheckJieMiCond = new ProfilerMarker("CheckJieMiCond");

	public bool XianShiZhuiZhong
	{
		get
		{
			return m_XianShiZhuiZong;
		}
		set
		{
			m_XianShiZhuiZong = value;
			if (!m_XianShiZhuiZong)
			{
				m_ZhuiZhongCondId = 0L;
			}
		}
	}

	public QuestLog()
	{
	}

	public QuestLog(QuestPrototype quest)
	{
		m_questPro = quest;
		m_bShowedQuestTipsHalf = false;
		m_bShowedQuestTipsTwoThirds = false;
		m_QuestProgress = new List<int>();
		if (m_questPro.questType == QUEST_TYPE.QUEST_TYPE_JIEMI)
		{
			mbPendingJieMi = true;
		}
		zhailuDialogIdList.Clear();
		GetAllQiYuCondType();
	}

	public ConditionPrototype GetFirstUnAchievedConditon()
	{
		ConditionPrototype result = null;
		List<ConditionPrototype> infoListByGroup = ConditionPrototype.GetInfoListByGroup(m_questPro.finish_condition_groupid);
		if (infoListByGroup != null)
		{
			foreach (ConditionPrototype item in infoListByGroup)
			{
				if (item.IsCanShow() && !item.CheckAchievedState())
				{
					result = item;
					break;
				}
			}
		}
		return result;
	}

	public void UpdateQuestTimeNew()
	{
		if (PlayerQuest.m_PlayerDeadTime != -1 && !(FormManager.Instance.GetForm(FormType.FORM_TYPE_FABRICATION) as FabricationView != null))
		{
			_ = FormManager.Instance.GetForm(FormType.FORM_TYPE_ARTISTRY) as ArtistryView != null;
		}
	}

	private IEnumerator WaitOnGroundDead()
	{
		while (PlayerController.Instance != null && PlayerController.Instance.m_PlayerStateComponent != null && !(WorldManager.Instance == null) && WorldManager.Instance.m_PlayerEntity != null && !(PlayerController.Instance == null) && PlayerController.Instance.m_Entity != null)
		{
			if (PlayerController.Instance.m_PlayerStateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_IDLE || PlayerController.Instance.m_PlayerStateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_RUN || PlayerController.Instance.m_PlayerStateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_RUN2 || PlayerController.Instance.m_PlayerStateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_SWIM || PlayerController.Instance.m_PlayerStateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_SWIMIDLE)
			{
				PlayerController.Instance.OnDead(null);
				break;
			}
			yield return new WaitForEndOfFrame();
		}
		yield return new WaitForEndOfFrame();
	}

	public void OnAccept()
	{
		m_acceptTimeSecond = WorldManager.Instance.m_PlayerEntity.m_GamePlayedSecond;
		m_acceptMainQuestTimeSecond = PlayerQuest.mainQuestTimeSecond;
		if (m_questPro.scriptAccept != 0L)
		{
			AutomatScriptManager.Instance.ExeScript(m_questPro.scriptAccept, null, AutomatScript.ScriptType.ST_QUEST);
		}
		if (m_questPro.limittime1 > 0)
		{
			PlayerQuest.m_LastPlayerDeadTime = PlayerQuest.m_PlayerDeadTime;
			if (PlayerQuest.m_PlayerDeadTime == -1)
			{
				PlayerQuest.m_PlayerDeadTime = (int)PlayerQuest.mainQuestTimeSecond + m_questPro.limittime1;
			}
			else
			{
				PlayerQuest.m_PlayerDeadTime += m_questPro.limittime1;
			}
			PlayerQuest.m_LastPlayerAddDeadTimeTime = PlayerQuest.mainQuestTimeSecond;
		}
		RefreshAttackTarget();
		if (m_questPro.acceptdialogId != 0L)
		{
			(MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView).ShowNpcTalk(m_questPro.acceptdialogId, 0L, showInteract: false, useNpcName: false, isJuQing: true);
		}
		(FormManager.Instance.GetForm(FormType.FORM_TYPE_MAINVIEW) as MainView)?.RefreshQuest();
	}

	public void RefreshAttackTarget()
	{
		List<ConditionPrototype> infoListByGroup = ConditionPrototype.GetInfoListByGroup(QuestPrototype.mTemplateList[m_questPro.Id].finish_condition_groupid);
		if (infoListByGroup == null)
		{
			return;
		}
		foreach (ConditionPrototype item in infoListByGroup)
		{
			if (!item.IsActiveIgnoreScript() || item.IsAchievedIngoreScript() || !item.IsCanShow())
			{
				continue;
			}
			if (item.type == conditiontype.kill)
			{
				List<long> npcIds = item.conditionData.npcIdsData.npcIds;
				for (int i = 0; i < npcIds.Count; i++)
				{
					if (WorldManager.Instance.GetEntity(npcIds[i]) is NpcEntity npcEntity)
					{
						npcEntity.SetCanBeKill();
					}
				}
			}
			else
			{
				if (item.type != conditiontype.win)
				{
					continue;
				}
				List<long> npcIds2 = item.conditionData.npcIdsData.npcIds;
				for (int j = 0; j < npcIds2.Count; j++)
				{
					if (WorldManager.Instance.GetEntity(npcIds2[j]) is NpcEntity npcEntity2)
					{
						npcEntity2.SetCanBeWin();
					}
				}
			}
		}
	}

	public void OnFinish()
	{
		if (m_questPro == null)
		{
			return;
		}
		mbPendingJieMi = false;
		m_QuestIsFinised = true;
		m_finishTimeSecond = PlayerQuest.mainQuestTimeSecond;
		List<Loot_items> infoByGroupID = Loot_items.GetInfoByGroupID(m_questPro.rewardid);
		if (infoByGroupID.Count > 0 && m_questPro.rewardid != 0L)
		{
			if (m_questPro.questRewardType != 0)
			{
				ShowRewardSelect(infoByGroupID, m_questPro.questRewardType);
			}
			else
			{
				ReceiveRewards(infoByGroupID);
			}
		}
		if (m_questPro.questType != QUEST_TYPE.QUEST_TYPE_QIYU)
		{
			foreach (ConditionPrototype finishGroupCondition in GetFinishGroupConditions())
			{
				finishGroupCondition.OnAchieved();
			}
		}
		(FormManager.Instance.GetForm(FormType.FORM_TYPE_MAINVIEW) as MainView)?.RefreshQuest();
		if ((int)m_questPro.completeDialogId != 0)
		{
			(MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView).ShowNpcTalk(m_questPro.completeDialogId, 0L, showInteract: false, useNpcName: false, isJuQing: true);
		}
		if (m_questPro.scriptComplete != 0L)
		{
			AutomatScriptManager.Instance.ExeScript(m_questPro.scriptComplete, null, AutomatScript.ScriptType.ST_QUEST);
		}
		MPEventArgs e = new MPEventArgs(MPETypes.QUEST_FINISH);
		e.Params.Add(this);
		MPEventManager.Instance.AddNewEvent(e);
		try
		{
			string nameStr = QuestPrototype.GetNameStr(m_questPro);
			if (!string.IsNullOrEmpty(nameStr))
			{
				switch (m_questPro.questType)
				{
				case QUEST_TYPE.QUEST_TYPE_MAIN:
					CommonTipView.Instance.ShowQuestTip(0, string.Format(LocalString.questType_1, nameStr));
					break;
				case QUEST_TYPE.QUEST_TYPE_BRANCH:
					CommonTipView.Instance.ShowQuestTip(0, string.Format(LocalString.questType_2, nameStr));
					break;
				case QUEST_TYPE.QUEST_TYPE_MENPAI:
					CommonTipView.Instance.ShowQuestTip(0, string.Format(LocalString.questType_3, nameStr));
					break;
				case QUEST_TYPE.QUEST_TYPE_QIYU:
					CommonTipView.Instance.ShowQuestTip(0, string.Format(LocalString.questType_4, nameStr));
					break;
				case QUEST_TYPE.QUEST_TYPE_JIEMI:
				case QUEST_TYPE.QUEST_TYPE_XUANSHANGJIEMI:
					CommonTipView.Instance.ShowQuestTip(0, string.Format(LocalString.questType_5, nameStr));
					break;
				}
			}
		}
		catch (Exception message)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError(message);
			}
		}
	}

	public void OnFail()
	{
		(FormManager.Instance.GetForm(FormType.FORM_TYPE_MAINVIEW) as MainView)?.RefreshQuest();
		_ = m_questPro.questType;
	}

	private void ShowRewardSelect(List<Loot_items> mlist, int rewardCount)
	{
		QuestRewardSelectView questRewardSelectView = MainUILayer.Instance.PushForm("QuestRewardSelectView") as QuestRewardSelectView;
		if (questRewardSelectView == null)
		{
			return;
		}
		List<RewardItemData> list = new List<RewardItemData>();
		for (int i = 0; i < mlist.Count; i++)
		{
			RewardItemData rewardItemData = new RewardItemData();
			if (mlist[i].loottype == 0)
			{
				rewardItemData.itemId = mlist[i].lootItemid;
			}
			else
			{
				rewardItemData.specialItem = mlist[i].loottype;
			}
			rewardItemData.itemCount = UnityEngine.Random.Range(mlist[i].countMin, mlist[i].countMax + 1);
			list.Add(rewardItemData);
		}
		questRewardSelectView.Init(list, rewardCount);
	}

	private void ReceiveRewards(List<Loot_items> mlist)
	{
		for (int i = 0; i < mlist.Count; i++)
		{
			RewardItemData rewardItemData = new RewardItemData();
			rewardItemData.specialItem = mlist[i].loottype;
			rewardItemData.itemId = mlist[i].lootItemid;
			rewardItemData.itemCount = UnityEngine.Random.Range(mlist[i].countMin, mlist[i].countMax + 1);
			if (rewardItemData.specialItem == 0)
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(rewardItemData.itemId, rewardItemData.itemCount, mbPopMsgBox: false);
			}
			else
			{
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField((AttriType)rewardItemData.specialItem, rewardItemData.itemCount);
			}
		}
	}

	public List<ConditionPrototype> GetFinishGroupConditions()
	{
		List<ConditionPrototype> list = new List<ConditionPrototype>();
		List<ConditionPrototype> infoListByGroup = ConditionPrototype.GetInfoListByGroup(m_questPro.finish_condition_groupid);
		if (infoListByGroup == null)
		{
			return list;
		}
		foreach (ConditionPrototype item in infoListByGroup)
		{
			if (item.IsCanShow())
			{
				list.Add(item);
			}
		}
		return list;
	}

	public void ReadXuanshangJieMi()
	{
		m_ShowedReadXuanshangJieMi.Clear();
		m_ShowedReadXuanshangJieMi.AddRange(m_ShowedXuanshangJieMi);
		MPEventManager.Instance.AddNewEvent(MPETypes.QUEST_XIAOXI);
	}

	public bool CheckHaveOneConditionDesContansKey(string key)
	{
		foreach (ConditionPrototype finishGroupCondition in GetFinishGroupConditions())
		{
			if (Stringlang.GetStr(finishGroupCondition.desc).Contains(key))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsMainQuest()
	{
		return m_questPro.questType == QUEST_TYPE.QUEST_TYPE_MAIN;
	}

	public bool IsSubQuest()
	{
		return m_questPro.questType == QUEST_TYPE.QUEST_TYPE_BRANCH;
	}

	public bool IsQiYuQuest()
	{
		return m_questPro.questType == QUEST_TYPE.QUEST_TYPE_QIYU;
	}

	public bool IsJieMiQuest()
	{
		return m_questPro.questType == QUEST_TYPE.QUEST_TYPE_XUANSHANGJIEMI;
	}

	public QUEST_TYPE GetQuestType()
	{
		return m_questPro.questType;
	}

	public bool IsQiYuCondNeedCheck(NewConditionType newConditionType)
	{
		return ((uint)m_AllQiYuCondType & (uint)newConditionType) != 0;
	}

	public void CheckQiYuCond()
	{
		List<ConditionPrototype> infoListByGroup = ConditionPrototype.GetInfoListByGroup(m_questPro.finish_condition_groupid);
		if (infoListByGroup == null)
		{
			return;
		}
		bool flag = false;
		foreach (ConditionPrototype item in infoListByGroup)
		{
			if (item.IsCanShow())
			{
				item.UpdateNewAchievedState();
			}
		}
		foreach (ConditionPrototype item2 in infoListByGroup)
		{
			if (!item2.IsCanShow())
			{
				continue;
			}
			PlayerQuest quest = WorldManager.Instance.m_PlayerEntity.m_Quest;
			if (!quest.IsQiYuConditionFinished(item2.id) || quest.m_QiyuConditionReadedXiaoxi.Contains(item2.id) || quest.m_QiyuConditionNotifyedXiaoxi.Contains(item2.id) || m_questPro.qiyuRegionId <= 0)
			{
				continue;
			}
			if (item2.lastCondIdList.Count == 0)
			{
				m_QiyuXiaoxiReaded = false;
				if (m_QiyuOrJieMiAcceptTime == 0.0)
				{
					m_QiyuOrJieMiAcceptTime = PlayerQuest.mainQuestTimeSecond;
					m_acceptTimeSecond = PlayerQuest.mainQuestTimeSecond;
					XianShiZhuiZhong = true;
					m_XianShiZhuiZhongTime = PlayerQuest.mainQuestTimeSecond;
				}
				flag = true;
				Singleton<XiaoxiManager>.Instance.ShowLingguangyixian();
				quest.m_QiyuConditionNotifyedXiaoxi.Add(item2.id);
			}
			else
			{
				quest.m_QiyuConditionReadedXiaoxi.Add(item2.id);
			}
			if (quest.m_FirstQiYuXiaoXi)
			{
				quest.AddDispatchQiYuNewCondition(NewConditionType.FirstQiYuXiaoXiGet);
				quest.m_FirstQiYuXiaoXi = false;
			}
		}
		if (flag)
		{
			MPEventManager.Instance.AddNewEvent(MPETypes.QUEST_XIAOXI);
		}
	}

	public void GetAllQiYuCondType()
	{
		foreach (int item in from e in GetFinishGroupConditions()
			select e.m_NewCondCheckType)
		{
			m_AllQiYuCondType |= item;
		}
	}

	public bool IsJieMiShowCondNeedCheck(NewConditionType newConditionType)
	{
		return ((uint)m_questPro.m_AllJieMiShowCondType & (uint)newConditionType) != 0;
	}

	public bool CheckJieMiShowCond(bool showHuoQuXianShuo = true)
	{
		using (sCheckJieMiShowCond.Auto())
		{
			foreach (KeyValuePair<int, List<NewCondDef>> item in m_questPro.m_JieMiShowConditionDic)
			{
				int key = item.Key;
				if (m_ShowedXuanshangJieMi.Contains(key))
				{
					continue;
				}
				List<NewCondDef> value = item.Value;
				bool flag = true;
				foreach (NewCondDef item2 in value)
				{
					flag = ConditionPrototype.CheckOneNewCondDef(item2);
					if (!flag)
					{
						break;
					}
				}
				if (flag)
				{
					m_ShowedXuanshangJieMi.Add(key);
					if (m_QiyuOrJieMiAcceptTime == 0.0)
					{
						m_QiyuOrJieMiAcceptTime = PlayerQuest.mainQuestTimeSecond;
						m_acceptTimeSecond = PlayerQuest.mainQuestTimeSecond;
					}
					if (showHuoQuXianShuo)
					{
						(HintUILayer.Instance.PushForm("CommonTipView") as CommonTipView).ShowHuoquxianshuo();
					}
					MPEventManager.Instance.AddNewEvent(MPETypes.QUEST_XIAOXI);
					if (WorldManager.Instance.m_PlayerEntity.m_Quest.m_FirstJieMiXiaoXi)
					{
						WorldManager.Instance.m_PlayerEntity.m_Quest.DispatchJieMiConditionCheck(NewConditionType.FirstXianShuoXiaoXiGet);
						WorldManager.Instance.m_PlayerEntity.m_Quest.m_FirstJieMiXiaoXi = false;
					}
				}
			}
		}
		return false;
	}

	public bool IsJieMiCondNeedCheck(NewConditionType newConditionType)
	{
		if (m_AllJieMiCondType > 0)
		{
			return ((uint)m_AllJieMiCondType & (uint)newConditionType) != 0;
		}
		List<ConditionPrototype> infoListByGroup = ConditionPrototype.GetInfoListByGroup(m_questPro.finish_condition_groupid);
		if (infoListByGroup == null || infoListByGroup.Count == 0)
		{
			return false;
		}
		int num = 0;
		foreach (ConditionPrototype item in infoListByGroup)
		{
			if (item.IsCanShow())
			{
				num |= item.m_NewCondCheckType;
			}
		}
		m_AllJieMiCondType = num;
		return ((uint)m_AllJieMiCondType & (uint)newConditionType) != 0;
	}

	public void CheckJieMiCond()
	{
		using (sCheckJieMiCond.Auto())
		{
			List<ConditionPrototype> infoListByGroup = ConditionPrototype.GetInfoListByGroup(m_questPro.finish_condition_groupid);
			if (infoListByGroup == null || infoListByGroup.Count == 0)
			{
				return;
			}
			foreach (ConditionPrototype item in infoListByGroup)
			{
				if (item.IsCanShow())
				{
					item.UpdateNewAchievedState();
				}
			}
		}
	}

	private NewConditionType GetJieMiConditionType(int originType)
	{
		switch ((ConditionCheck.ExtraConditonType)originType)
		{
		case ConditionCheck.ExtraConditonType.ETC_Item:
			return NewConditionType.Item;
		case ConditionCheck.ExtraConditonType.ECT_Social:
			return NewConditionType.AutoChat2;
		case ConditionCheck.ExtraConditonType.ETC_Item_Geted:
			return NewConditionType.Item;
		case ConditionCheck.ExtraConditonType.ECT_Bubble:
			return NewConditionType.IsBubbleChatHappened;
		default:
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("不支持的jiemi condition type {0} 请联系程序", originType);
			}
			return NewConditionType.None;
		}
	}

	public bool CheckHaveOneJiemiItemCanShow(bool showHuoQuXianShuo = true)
	{
		_ = WorldManager.Instance.m_PlayerEntity.m_Quest;
		if (Tools.IsStrAvailable(m_questPro.strJieMi))
		{
			string[] array = m_questPro.strJieMi.Split('&');
			if (array.Length == 2)
			{
				string[] array2 = array[1].Split('|');
				for (int i = 0; i < array2.Length; i++)
				{
					QuestJieMi infoById = QuestJieMi.GetInfoById(int.Parse(array2[i]));
					if (infoById != null && !m_ShowedXuanshangJieMi.Contains(infoById.Id) && QuestJieMi.CheckStrShowCondition(infoById.Id))
					{
						m_ShowedXuanshangJieMi.Add(infoById.Id);
						if (m_QiyuOrJieMiAcceptTime == 0.0)
						{
							m_QiyuOrJieMiAcceptTime = PlayerQuest.mainQuestTimeSecond;
							m_acceptTimeSecond = PlayerQuest.mainQuestTimeSecond;
						}
						if (showHuoQuXianShuo)
						{
							(HintUILayer.Instance.PushForm("CommonTipView") as CommonTipView).ShowHuoquxianshuo();
						}
						MPEventManager.Instance.AddNewEvent(MPETypes.QUEST_XIAOXI);
					}
				}
			}
		}
		return m_ShowedXuanshangJieMi.Count > 0;
	}

	public void Save(JsonWriterWrap data)
	{
		if (m_questPro.Id != 0L)
		{
			data.WriteProperty("m_QuestId", m_questPro.Id);
		}
		if (m_acceptTimeSecond != 0.0)
		{
			data.WriteProperty("m_acceptTimeSecond", m_acceptTimeSecond);
		}
		if (m_acceptMainQuestTimeSecond != 0.0)
		{
			data.WriteProperty("m_acceptMainQuestTimeSecond", m_acceptMainQuestTimeSecond);
		}
		if (m_finishTimeSecond != 0.0)
		{
			data.WriteProperty("m_finishTime", m_finishTimeSecond);
		}
		if (m_bShowedQuestTipsHalf)
		{
			data.WriteProperty("m_bShowedQuestTipsHalf", m_bShowedQuestTipsHalf);
		}
		if (m_bShowedQuestTipsTwoThirds)
		{
			data.WriteProperty("m_bShowedQuestTipsTwoThirds", m_bShowedQuestTipsTwoThirds);
		}
		if (m_bShowedQuestTipsDead)
		{
			data.WriteProperty("m_bShowedQuestTipsDead", m_bShowedQuestTipsDead);
		}
		if (m_QuestProgress.Count() > 0)
		{
			data.WritePropertyJson("m_QuestProgress", m_QuestProgress);
		}
		if (m_questPro.questType == QUEST_TYPE.QUEST_TYPE_JIEMI)
		{
			data.WriteProperty("m_PendingJieMi", mbPendingJieMi);
		}
		if (zhailuDialogIdList.Count > 0)
		{
			data.WritePropertyJson("m_zhailu", zhailuDialogIdList);
		}
		if (m_QiyuXiaoxiReaded)
		{
			data.WriteProperty("m_QiyuXiaoxiReaded", m_QiyuXiaoxiReaded);
		}
		if (m_QuestIsFinised)
		{
			data.WriteProperty("m_QuestIsFinised", m_QuestIsFinised);
		}
		if (m_ShowedXuanshangJieMi.Count() > 0)
		{
			data.WritePropertyJson("m_ShowedXuanshangJieMi", m_ShowedXuanshangJieMi);
		}
		if (m_ShowedReadXuanshangJieMi.Count() > 0)
		{
			data.WritePropertyJson("m_ShowedReadXuanshangJieMi", m_ShowedReadXuanshangJieMi);
		}
		if (m_QiyuOrJieMiAcceptTime != 0.0)
		{
			data.WriteProperty("m_QiyuOrJieMiAcceptTime", m_QiyuOrJieMiAcceptTime);
		}
		if (XianShiZhuiZhong)
		{
			data.WriteProperty("m_XianShiZhuiZhong", XianShiZhuiZhong);
		}
		if (m_XianShiZhuiZhongTime != 0.0)
		{
			data.WriteProperty("m_XianShiZhuiZhongTime", m_XianShiZhuiZhongTime);
		}
		if (m_ZhuiZhongCondId != 0L)
		{
			data.WriteProperty("m_ZhuiZhongCondId", m_ZhuiZhongCondId);
		}
	}

	public void Load(JsonData data)
	{
		if (data.ContainsKey("m_QuestId"))
		{
			long questId = (long)data["m_QuestId"];
			m_questPro = QuestPrototype.GetInfoById(questId);
		}
		if (data.ContainsKey("m_acceptTimeSecond"))
		{
			m_acceptTimeSecond = double.Parse(data["m_acceptTimeSecond"].ToString());
		}
		if (data.ContainsKey("m_acceptMainQuestTimeSecond"))
		{
			m_acceptMainQuestTimeSecond = double.Parse(data["m_acceptMainQuestTimeSecond"].ToString());
		}
		if (data.ContainsKey("m_finishTime"))
		{
			m_finishTimeSecond = double.Parse(data["m_finishTime"].ToString());
		}
		if (data.ContainsKey("m_bShowedQuestTipsHalf"))
		{
			m_bShowedQuestTipsHalf = (bool)data["m_bShowedQuestTipsHalf"];
		}
		if (data.ContainsKey("m_bShowedQuestTipsTwoThirds"))
		{
			m_bShowedQuestTipsTwoThirds = (bool)data["m_bShowedQuestTipsTwoThirds"];
		}
		if (data.ContainsKey("m_bShowedQuestTipsDead"))
		{
			m_bShowedQuestTipsDead = (bool)data["m_bShowedQuestTipsDead"];
		}
		if (data.ContainsKey("m_QuestProgress"))
		{
			m_QuestProgress = JsonMapper.ToObject<List<int>>(data["m_QuestProgress"].ToString());
		}
		if (data.ContainsKey("m_PendingJieMi"))
		{
			mbPendingJieMi = (bool)data["m_PendingJieMi"];
		}
		if (data.ContainsKey("m_zhailu"))
		{
			zhailuDialogIdList = JsonMapper.ToObject<List<long>>(data["m_zhailu"].ToString());
		}
		if (data.ContainsKey("m_QiyuXiaoxiReaded"))
		{
			m_QiyuXiaoxiReaded = (bool)data["m_QiyuXiaoxiReaded"];
		}
		if (data.ContainsKey("m_QuestIsFinised"))
		{
			m_QuestIsFinised = (bool)data["m_QuestIsFinised"];
		}
		if (data.ContainsKey("m_ShowedXuanshangJieMi"))
		{
			m_ShowedXuanshangJieMi = JsonMapper.ToObject<List<int>>(data["m_ShowedXuanshangJieMi"].ToString());
		}
		if (data.ContainsKey("m_ShowedReadXuanshangJieMi"))
		{
			m_ShowedReadXuanshangJieMi = JsonMapper.ToObject<List<int>>(data["m_ShowedReadXuanshangJieMi"].ToString());
		}
		if (data.ContainsKey("m_QiyuOrJieMiAcceptTime"))
		{
			m_QiyuOrJieMiAcceptTime = double.Parse(data["m_QiyuOrJieMiAcceptTime"].ToString());
		}
		if (data.ContainsKey("m_XianShiZhuiZhong"))
		{
			XianShiZhuiZhong = (bool)data["m_XianShiZhuiZhong"];
		}
		if (data.ContainsKey("m_XianShiZhuiZhongTime"))
		{
			m_XianShiZhuiZhongTime = double.Parse(data["m_XianShiZhuiZhongTime"].ToString());
		}
		if (data.ContainsKey("m_ZhuiZhongCondId"))
		{
			m_ZhuiZhongCondId = (long)data["m_ZhuiZhongCondId"];
		}
		if (m_questPro != null)
		{
			GetAllQiYuCondType();
		}
	}
}
