using System.Collections.Generic;
using Excalibur;

namespace SweetPotato;

public static class ConditionCheck
{
	public enum ExtraConditonType
	{
		ECT_Attri = 1,
		ETC_Item = 2,
		ETC_JingMaiNode = 3,
		ECT_Social = 4,
		ECT_Team = 5,
		ECT_Battle = 6,
		ECT_Mengpai = 7,
		ECT_NodeParent = 8,
		ECT_Bubble = 30,
		ETC_Item_Geted = 96
	}

	public enum HappenType
	{
		HT_Pending,
		HT_Happened,
		HT_Doing,
		HT_NotFinish,
		HT_HasAccepted,
		HT_CanFinish,
		HT_Failed,
		HT_HasAcceptAndDoing,
		HT_NeverAcceppt
	}

	public enum SocialType
	{
		ST_TalkDialog,
		ST_HaoGan,
		ST_QingFen
	}

	public static bool IsMatchConditions(string strConditions)
	{
		if (!Tools.IsStrAvailable(strConditions))
		{
			return true;
		}
		string[] array = strConditions.Split('&');
		if (array.Length >= 2)
		{
			if (int.Parse(array[0]) == 0)
			{
				return IsMatchConditionsAll(array[1]);
			}
			return IsMatchConditionsOne(array[1]);
		}
		return false;
	}

	public static List<CondResult> GetCondDescList(string strConditions)
	{
		List<CondResult> condResultList = new List<CondResult>();
		if (Tools.IsStrAvailable(strConditions))
		{
			string[] array = strConditions.Split('&');
			if (array.Length >= 2)
			{
				MatchCount(array[1], ref condResultList, mbDealDesc: true);
			}
		}
		return condResultList;
	}

	private static bool IsMatchConditionsAll(string strConditions)
	{
		string[] array = strConditions.Split(';');
		List<CondResult> condResultList = new List<CondResult>();
		if (array.Length == MatchCount(strConditions, ref condResultList))
		{
			return true;
		}
		return false;
	}

	private static bool IsMatchConditionsOne(string strConditions)
	{
		List<CondResult> condResultList = new List<CondResult>();
		return MatchCount(strConditions, ref condResultList) > 0;
	}

	private static int MatchCount(string strConditions, ref List<CondResult> condResultList, bool mbDealDesc = false)
	{
		int num = 0;
		string[] array = strConditions.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			bool flag = false;
			string[] array2 = array[i].Split('|');
			ExtraConditonType extraConditonType = (ExtraConditonType)int.Parse(array2[0]);
			CondResult condResult = new CondResult();
			switch (extraConditonType)
			{
			case ExtraConditonType.ECT_Attri:
				flag = CheckConditionAttri(array2, ref condResult, mbDealDesc);
				break;
			case ExtraConditonType.ETC_Item:
				flag = CheckConditionItem(array2, ref condResult, mbDealDesc);
				break;
			case ExtraConditonType.ETC_JingMaiNode:
				flag = CheckConditionJingMaiNode(array2, ref condResult, mbDealDesc);
				break;
			case ExtraConditonType.ECT_Social:
				flag = CheckConditionSocial(array2, ref condResult, mbDealDesc);
				break;
			case ExtraConditonType.ETC_Item_Geted:
				flag = CheckETC_Item_Geted(array2, ref condResult, mbDealDesc);
				break;
			case ExtraConditonType.ECT_Bubble:
				flag = CheckETC_Bubble(array2, ref condResult, mbDealDesc);
				break;
			}
			if (flag)
			{
				num++;
			}
			if (mbDealDesc)
			{
				condResult.mbAchived = flag;
				condResultList.Add(condResult);
			}
		}
		return num;
	}

	private static bool CheckConditionAttri(string[] condtionDetail, ref CondResult condResult, bool mbDealDesc = false)
	{
		AttriType attriType = (AttriType)int.Parse(condtionDetail[1]);
		if (condtionDetail.Length == 4)
		{
			int num = int.Parse(condtionDetail[2]);
			int num2 = int.Parse(condtionDetail[3]);
			if (mbDealDesc)
			{
				condResult.id = (int)attriType;
				condResult.desc = LocalStringArray.m_AttrName[(int)attriType];
				condResult.num = num;
			}
			switch (num2)
			{
			case 0:
				if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(attriType) < num)
				{
					return true;
				}
				break;
			case 1:
				if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(attriType) >= num)
				{
					return true;
				}
				break;
			}
		}
		return false;
	}

	private static bool CheckConditionItem(string[] condtionDetail, ref CondResult condResult, bool mbDealDesc = false)
	{
		int num = int.Parse(condtionDetail[1]);
		int num2 = int.Parse(condtionDetail[2]);
		if (mbDealDesc)
		{
			condResult.id = num;
			condResult.desc = ItemPrototype.GetNameStr(num, mbUseQuaColor: false);
			condResult.num = num2;
		}
		if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(num) >= num2)
		{
			return true;
		}
		return false;
	}

	private static bool CheckConditionJingMaiNode(string[] condtionDetail, ref CondResult condResult, bool mbDealDesc = false)
	{
		int num = int.Parse(condtionDetail[1]);
		if (mbDealDesc)
		{
			condResult.desc = JingMai_node.GetNameStr(num);
		}
		if (WorldManager.Instance.m_PlayerEntity.m_JingMaiGraphMgr.IsNodeActive(num))
		{
			return true;
		}
		return false;
	}

	private static bool CheckETC_Item_Geted(string[] condtionDetail, ref CondResult condResult, bool mbDealDesc = false)
	{
		bool flag = false;
		int num = int.Parse(condtionDetail[1]);
		int num2 = int.Parse(condtionDetail[2]);
		if (!WorldManager.Instance.m_PlayerEntity.m_CreateItemDic.ContainsKey(num))
		{
			return false;
		}
		return WorldManager.Instance.m_PlayerEntity.m_CreateItemDic[num] >= num2;
	}

	private static bool CheckETC_Bubble(string[] condtionDetail, ref CondResult condResult, bool mbDealDesc = false)
	{
		int.TryParse(condtionDetail[1], out var result);
		bool flag = condtionDetail[2] == "1";
		if (!Dialoguelist.mTemplateList.ContainsKey(result))
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("id " + result + " Dialoguelist 不存在");
			}
			return false;
		}
		long groupId = Dialoguelist.mTemplateList[result].groupId;
		if (flag == Singleton<NpcBubbleChatRegulator>.Instance.ChatHasHappened(groupId))
		{
			return true;
		}
		return false;
	}

	private static bool CheckConditionSocial(string[] condtionDetail, ref CondResult condResult, bool mbDealDesc = false)
	{
		switch ((SocialType)int.Parse(condtionDetail[1]))
		{
		case SocialType.ST_TalkDialog:
			if (WorldManager.Instance.m_PlayerEntity.m_SocialManager.m_talkedUnitId.Contains(int.Parse(condtionDetail[2])) || WorldManager.Instance.m_PlayerEntity.m_SocialManager.IsPlayerAutoTalked(int.Parse(condtionDetail[2])))
			{
				return true;
			}
			break;
		case SocialType.ST_HaoGan:
		{
			int num3 = int.Parse(condtionDetail[2]);
			int num4 = int.Parse(condtionDetail[3]);
			if (RelationShipManager.Instance.GetHaoganValue(WorldManager.Instance.m_PlayerEntity.guid, num3) >= num4)
			{
				return true;
			}
			break;
		}
		case SocialType.ST_QingFen:
		{
			int num = int.Parse(condtionDetail[2]);
			int num2 = int.Parse(condtionDetail[3]);
			if (RelationShipManager.Instance.GetQingFenValue(num) >= num2)
			{
				return true;
			}
			break;
		}
		}
		return false;
	}

	private static bool CheckConditionTask(string[] condtionDetail)
	{
		int num = int.Parse(condtionDetail[1]);
		switch ((HappenType)int.Parse(condtionDetail[2]))
		{
		case HappenType.HT_Pending:
			if (!WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestDoing(num) && !WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFailed(num) && !WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFinished(num))
			{
				return true;
			}
			break;
		case HappenType.HT_Doing:
			if (WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestDoing(num) || WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFailed(num))
			{
				return true;
			}
			break;
		case HappenType.HT_Happened:
			if (WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFinished(num))
			{
				return true;
			}
			break;
		case HappenType.HT_NotFinish:
			if (!WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFinished(num))
			{
				return true;
			}
			break;
		case HappenType.HT_HasAccepted:
			if (WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestDoing(num) || WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFailed(num) || WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFinished(num))
			{
				return true;
			}
			break;
		case HappenType.HT_CanFinish:
			if (WorldManager.Instance.m_PlayerEntity.m_Quest.CanFinishQuest(num))
			{
				return true;
			}
			break;
		case HappenType.HT_NeverAcceppt:
			if (!WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestDoing(num) & !WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFailed(num) & !WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFinished(num))
			{
				return true;
			}
			break;
		case HappenType.HT_Failed:
			if (WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFailed(num))
			{
				return true;
			}
			break;
		case HappenType.HT_HasAcceptAndDoing:
			if (WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestDoing(num))
			{
				return true;
			}
			break;
		}
		return false;
	}

	private static bool CheckConditionChuanWen(string[] condtionDetail)
	{
		int.Parse(condtionDetail[1]);
		switch ((HappenType)int.Parse(condtionDetail[2]))
		{
		case HappenType.HT_Doing:
			DebugManager.ExDebugLogError("config is wrong");
			break;
		}
		return false;
	}

	private static bool CheckConditionTalent(string[] condtionDetail)
	{
		return false;
	}

	private static bool CheckConditionXinfa(string[] condtionDetail)
	{
		return false;
	}

	private static bool CheckConditionTalentGraph(string[] condtionDetail)
	{
		return false;
	}

	private static bool CheckConditionGoodWill(string[] condtionDetail)
	{
		return false;
	}

	private static bool CheckConditionShengWang(string[] condtionDetail)
	{
		int num = int.Parse(condtionDetail[1]);
		if (condtionDetail.Length == 2)
		{
			if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.WeiWang) >= num)
			{
				return true;
			}
		}
		else if (condtionDetail.Length == 3)
		{
			switch (int.Parse(condtionDetail[2]))
			{
			case 0:
				if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.WeiWang) < num)
				{
					return true;
				}
				break;
			case 1:
				if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.WeiWang) >= num)
				{
					return true;
				}
				break;
			}
		}
		return false;
	}

	private static bool CheckConditionTeamFightPower(string[] condtionDetail)
	{
		int num = int.Parse(condtionDetail[1]);
		if (WorldManager.Instance.m_PlayerEntity.m_Team == null)
		{
			return false;
		}
		int teamFightPower = WorldManager.Instance.m_PlayerEntity.m_Team.GetTeamFightPower();
		if (condtionDetail.Length == 2)
		{
			if (teamFightPower >= num)
			{
				return true;
			}
		}
		else if (condtionDetail.Length == 3)
		{
			switch (int.Parse(condtionDetail[2]))
			{
			case 0:
				if (teamFightPower < num)
				{
					return true;
				}
				break;
			case 1:
				if (teamFightPower >= num)
				{
					return true;
				}
				break;
			}
		}
		return false;
	}

	private static bool CheckConditionMoney(string[] condtionDetail)
	{
		int num = int.Parse(condtionDetail[1]);
		if (condtionDetail.Length == 2)
		{
			if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money) >= num)
			{
				return true;
			}
		}
		else if (condtionDetail.Length == 3)
		{
			switch (int.Parse(condtionDetail[2]))
			{
			case 0:
				if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money) < num)
				{
					return true;
				}
				break;
			case 1:
				if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money) >= num)
				{
					return true;
				}
				break;
			}
		}
		return false;
	}

	private static bool CheckConditionPkSuccessCount(string[] condtionDetail)
	{
		return false;
	}

	private static bool CheckConditionNpcLevel(string[] condtionDetail)
	{
		int num = int.Parse(condtionDetail[1]);
		int.Parse(condtionDetail[2]);
		if (!WorldManager.Instance.m_PlayerEntity.m_Team.GetPlayers().Contains(num))
		{
			return false;
		}
		_ = WorldManager.Instance.GetEntity(num) is NpcEntity;
		return false;
	}

	private static bool CheckConditionGangMember(string[] condtionDetail)
	{
		int guid = int.Parse(condtionDetail[1]);
		int num = int.Parse(condtionDetail[2]);
		int num2 = int.Parse(condtionDetail[3]);
		if (num < 0 || num >= 75)
		{
			return false;
		}
		switch (num2)
		{
		case 0:
			if (!GangMgr.Instance.IsGangMember(guid, (GangType)num))
			{
				return true;
			}
			break;
		case 1:
			if (GangMgr.Instance.IsGangMember(guid, (GangType)num))
			{
				return true;
			}
			break;
		}
		return false;
	}

	private static bool CheckConditionBattleWinorNot(string[] condtionDetail)
	{
		int key = int.Parse(condtionDetail[1]);
		int num = int.Parse(condtionDetail[2]);
		if (WorldManager.Instance.m_PlayerEntity.m_battleResult.ContainsKey(key))
		{
			switch (num)
			{
			case 0:
				if (!WorldManager.Instance.m_PlayerEntity.m_battleResult[key])
				{
					return true;
				}
				break;
			case 1:
				if (WorldManager.Instance.m_PlayerEntity.m_battleResult[key])
				{
					return true;
				}
				break;
			}
		}
		else
		{
			switch (num)
			{
			case 0:
				return true;
			case 1:
				return false;
			}
		}
		return false;
	}

	private static bool CheckConditionNodeParentActive(string[] condtionDetail)
	{
		int id = int.Parse(condtionDetail[1]);
		int num = int.Parse(condtionDetail[1]);
		JingMai_node infoById = JingMai_node.GetInfoById(id);
		if (infoById == null)
		{
			return false;
		}
		JingMai_node infoById2 = JingMai_node.GetInfoById(WorldManager.Instance.m_PlayerEntity.m_JingMaiGraphMgr.GetNodeId(infoById.group));
		if (infoById2 == null)
		{
			return false;
		}
		if (infoById2.level < num)
		{
			return false;
		}
		return true;
	}
}
