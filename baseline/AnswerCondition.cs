using System;

public class AnswerCondition
{
	public AnswerViewNew.ExtraConditonType conditionType;

	public int conditionValue1;

	public int conditionValue2;

	public int conditionValue3;

	public int conditionValue4;

	public string str1;

	public string str2;

	public bool nor;

	public float conditionValuefloat1;

	public bool ParseParam(string[] str)
	{
		try
		{
			conditionType = (AnswerViewNew.ExtraConditonType)int.Parse(str[0]);
			switch (conditionType)
			{
			case AnswerViewNew.ExtraConditonType.ECT_NoItem:
			case AnswerViewNew.ExtraConditonType.ECT_GamePlusTime:
			case AnswerViewNew.ExtraConditonType.ECT_IsInBottleneck:
			case AnswerViewNew.ExtraConditonType.ECT_EntrustFinisedQuestJiemi:
			case AnswerViewNew.ExtraConditonType.ECT_EntrustKillNpc:
			case AnswerViewNew.ExtraConditonType.ECT_PlayerWeaponType:
			case AnswerViewNew.ExtraConditonType.ECT_EntrastPlayerHasEntrstItem:
			case AnswerViewNew.ExtraConditonType.ECT_ScriptFinised:
			case AnswerViewNew.ExtraConditonType.ECT_FieldEvent_NpcWeiTuoFinished:
			case AnswerViewNew.ExtraConditonType.ECT_GameObjectVisible:
			case AnswerViewNew.ExtraConditonType.ECT_HasXianLiaoGuoStringLangId:
			case AnswerViewNew.ExtraConditonType.ECT_NPCTeleport:
			case AnswerViewNew.ExtraConditonType.ECT_CheckPlayerEquipItem:
			case AnswerViewNew.ExtraConditonType.ECT_CheckPlayerMakeItem:
			case AnswerViewNew.ExtraConditonType.ECT_FriendshipValue:
			case AnswerViewNew.ExtraConditonType.ECT_IsNpcAutoChatFinished:
			case AnswerViewNew.ExtraConditonType.ECT_DemolishObject:
			case AnswerViewNew.ExtraConditonType.ETC_JingMaiNode:
			case AnswerViewNew.ExtraConditonType.ECT_PlayerAttackCount:
			case AnswerViewNew.ExtraConditonType.ECT_LootItemNpcType:
			case AnswerViewNew.ExtraConditonType.ECT_IsHour:
			case AnswerViewNew.ExtraConditonType.ECT_IsHaveStunt:
			case AnswerViewNew.ExtraConditonType.ECT_CurNpcTalkID:
			case AnswerViewNew.ExtraConditonType.ECT_KillNpcCount:
			case AnswerViewNew.ExtraConditonType.ECT_JingJieNode:
			case AnswerViewNew.ExtraConditonType.ECT_IsUnLockStunt:
			case AnswerViewNew.ExtraConditonType.ECT_YouLi:
			case AnswerViewNew.ExtraConditonType.ECT_PlayerCastSpellPianXiang:
			case AnswerViewNew.ExtraConditonType.ECT_PlayerHaveMiji:
			case AnswerViewNew.ExtraConditonType.ECT_IsPlayerMenPaiMenType:
			case AnswerViewNew.ExtraConditonType.ECT_IsNpcWaitEntrustId:
			case AnswerViewNew.ExtraConditonType.ECT_CheckNpcCurMenPai:
			case AnswerViewNew.ExtraConditonType.ECT_CheckDiffComplete:
			case AnswerViewNew.ExtraConditonType.ECT_CheckMenPaiSoldierLock:
			case AnswerViewNew.ExtraConditonType.ECT_CheckPlayerHaveMenPaiById:
				conditionValue1 = int.Parse(str[1]);
				break;
			case AnswerViewNew.ExtraConditonType.ECT_Chat:
			case AnswerViewNew.ExtraConditonType.ECT_Task:
			case AnswerViewNew.ExtraConditonType.ECT_ChuanWen:
			case AnswerViewNew.ExtraConditonType.ECT_Item:
			case AnswerViewNew.ExtraConditonType.ECT_Talent:
			case AnswerViewNew.ExtraConditonType.ECT_TeamMember:
			case AnswerViewNew.ExtraConditonType.ECT_BattleWinorNot:
			case AnswerViewNew.ExtraConditonType.ECT_NPCLEVEL:
			case AnswerViewNew.ExtraConditonType.ECT_NpcFunction:
			case AnswerViewNew.ExtraConditonType.ECT_NpcHasItem:
			case AnswerViewNew.ExtraConditonType.ECT_AutoChat:
			case AnswerViewNew.ExtraConditonType.ECT_ISBEATSOMENPC:
			case AnswerViewNew.ExtraConditonType.ECT_IsBubbleChatHappened:
			case AnswerViewNew.ExtraConditonType.ECT_IsBubbleChatComplete:
			case AnswerViewNew.ExtraConditonType.ECT_EntrustChuandiWuping:
			case AnswerViewNew.ExtraConditonType.ECT_EntrustChuandiWupingRandom:
			case AnswerViewNew.ExtraConditonType.ECT_EntrustPlayerHasItem:
			case AnswerViewNew.ExtraConditonType.ECT_EntrustFinishRandomQuestion:
			case AnswerViewNew.ExtraConditonType.ECT_EntrustUseLiveSkillTime:
			case AnswerViewNew.ExtraConditonType.ECT_EntrustNpcHaveItemOrLootGroup:
			case AnswerViewNew.ExtraConditonType.ECT_HasUnitInSight:
			case AnswerViewNew.ExtraConditonType.ECT_EmotionValue:
			case AnswerViewNew.ExtraConditonType.ECT_SpawnPointCount:
			case AnswerViewNew.ExtraConditonType.ECT_UnitAddBuff:
			case AnswerViewNew.ExtraConditonType.ECT_IsCaijiSpawnpointid:
			case AnswerViewNew.ExtraConditonType.ECT_PlayerShopBuyCount:
			case AnswerViewNew.ExtraConditonType.ECT_PlayerCreateItemInfo:
			case AnswerViewNew.ExtraConditonType.ECT_CheckLifeUseCount:
			case AnswerViewNew.ExtraConditonType.ECT_ChcekCurDateByDay:
			case AnswerViewNew.ExtraConditonType.ECT_ChcekCurDateByMonth:
			case AnswerViewNew.ExtraConditonType.ECT_CheckNpcISBeatByWeapon:
			case AnswerViewNew.ExtraConditonType.ECT_CheckNpcBeatCountByWeapon:
			case AnswerViewNew.ExtraConditonType.ECT_CheckMenPaiAttri:
			case AnswerViewNew.ExtraConditonType.ECT_CheckMenPaiBuildLevel:
				conditionValue1 = int.Parse(str[1]);
				conditionValue2 = int.Parse(str[2]);
				break;
			case AnswerViewNew.ExtraConditonType.ECT_MenPaiHaogan:
			case AnswerViewNew.ExtraConditonType.ECT_GangMember:
			case AnswerViewNew.ExtraConditonType.ECT_MailFinish:
			case AnswerViewNew.ExtraConditonType.ECT_Attri:
			case AnswerViewNew.ExtraConditonType.ECT_WordEntryIdCount:
				conditionValue1 = int.Parse(str[1]);
				conditionValue2 = int.Parse(str[2]);
				conditionValue3 = int.Parse(str[3]);
				break;
			case AnswerViewNew.ExtraConditonType.ECT_Social:
				conditionValue1 = int.Parse(str[1]);
				conditionValue2 = int.Parse(str[2]);
				if (conditionValue1 == 1 || conditionValue1 == 2)
				{
					conditionValue3 = int.Parse(str[3]);
				}
				break;
			case AnswerViewNew.ExtraConditonType.ECT_EntrustChuanhua:
				conditionValue1 = int.Parse(str[1]);
				conditionValue2 = int.Parse(str[2]);
				if (conditionValue1 == 0)
				{
					conditionValue3 = int.Parse(str[3]);
				}
				break;
			case AnswerViewNew.ExtraConditonType.ECT_NPCATTRI:
				conditionValue1 = int.Parse(str[1]);
				conditionValue2 = int.Parse(str[2]);
				conditionValue3 = int.Parse(str[3]);
				str1 = str[4];
				break;
			case AnswerViewNew.ExtraConditonType.ECT_TeamFightPower:
			case AnswerViewNew.ExtraConditonType.ECT_NpcJiaoHuGuo:
				conditionValue3 = str.Length;
				conditionValue1 = int.Parse(str[1]);
				if (conditionValue3 == 3)
				{
					conditionValue2 = int.Parse(str[2]);
				}
				break;
			case AnswerViewNew.ExtraConditonType.ECT_SceneInteract:
				conditionValue1 = int.Parse(str[1]);
				conditionValue2 = int.Parse(str[2]);
				conditionValue3 = int.Parse(str[3]);
				if (str.Length >= 5)
				{
					str1 = str[4];
				}
				break;
			case AnswerViewNew.ExtraConditonType.ECT_UsedItemCount:
			case AnswerViewNew.ExtraConditonType.ECT_CheckUnitJingJie:
			case AnswerViewNew.ExtraConditonType.ECT_CheckPlayerZhenLiLeft:
			case AnswerViewNew.ExtraConditonType.ECT_MenPaiWeiTuoShuLiangCheck:
			case AnswerViewNew.ExtraConditonType.ECT_CheckPlayerZhenLiTotal:
				conditionValue1 = int.Parse(str[1]);
				str1 = str[2];
				conditionValue2 = int.Parse(str[3]);
				break;
			case AnswerViewNew.ExtraConditonType.ECT_EntrustCanFiniseEntrustKeys:
			{
				str1 = "";
				for (int i = 1; i < str.Length; i++)
				{
					str1 += str[i];
					if (i != str.Length - 1)
					{
						str1 += "-";
					}
				}
				break;
			}
			case AnswerViewNew.ExtraConditonType.ECT_PlayerToTargetHorizontalDistance:
				conditionValue1 = int.Parse(str[1]);
				float.TryParse(str[2], out conditionValuefloat1);
				break;
			case AnswerViewNew.ExtraConditonType.ECT_NpcIsAnim:
			case AnswerViewNew.ExtraConditonType.ECT_CheckPlayerMenPaiHaoGan:
			case AnswerViewNew.ExtraConditonType.ECT_CheckPlayerToCurrentJiaoHuNpcMenPaiHaoGan:
				conditionValue1 = int.Parse(str[1]);
				str1 = str[2];
				break;
			case AnswerViewNew.ExtraConditonType.ECT_CheckPlayerToSpawnPointNpcDis:
				conditionValue1 = int.Parse(str[1]);
				conditionValue2 = int.Parse(str[2]);
				str1 = str[3];
				conditionValuefloat1 = float.Parse(str[4]);
				break;
			case AnswerViewNew.ExtraConditonType.ECT_CheckSpawnPointNpcAnim:
				conditionValue1 = int.Parse(str[1]);
				conditionValue2 = int.Parse(str[2]);
				str1 = str[3];
				break;
			case AnswerViewNew.ExtraConditonType.ECT_IsAcceptOrFinishEntrustXuanShang:
				conditionValue1 = int.Parse(str[1]);
				conditionValue2 = int.Parse(str[2]);
				conditionValue3 = int.Parse(str[3]);
				conditionValue4 = int.Parse(str[4]);
				break;
			case AnswerViewNew.ExtraConditonType.ECT_CheckPlayerRank:
			case AnswerViewNew.ExtraConditonType.ECT_ChekPlayerYouLiLevel:
			case AnswerViewNew.ExtraConditonType.ECT_CheckGameDiff:
				str1 = str[1];
				conditionValue1 = int.Parse(str[2]);
				break;
			case AnswerViewNew.ExtraConditonType.ECT_IsTimeLineFinished:
				str1 = str[1];
				break;
			case AnswerViewNew.ExtraConditonType.ECT_PlayerZaiShuShang:
				float.TryParse(str[1], out conditionValuefloat1);
				break;
			case AnswerViewNew.ExtraConditonType.ECT_ShenBingCount:
				conditionValue1 = int.Parse(str[1]);
				str1 = str[2];
				break;
			case AnswerViewNew.ExtraConditonType.ECT_MIJICount:
				conditionValue1 = int.Parse(str[1]);
				str1 = str[2];
				conditionValue2 = int.Parse(str[3]);
				str2 = str[4];
				break;
			case AnswerViewNew.ExtraConditonType.ECT_CoinCount:
				conditionValue1 = int.Parse(str[1]);
				str1 = str[2];
				break;
			case AnswerViewNew.ExtraConditonType.ECT_MenPaiShenfenLevel:
				conditionValue1 = int.Parse(str[1]);
				break;
			case AnswerViewNew.ExtraConditonType.ECT_IsMainMenPai:
				conditionValue1 = int.Parse(str[1]);
				break;
			case AnswerViewNew.ExtraConditonType.ECT_CheckGlobalChuanWen:
				conditionValue1 = int.Parse(str[1]);
				conditionValue2 = int.Parse(str[2]);
				conditionValue3 = int.Parse(str[3]);
				break;
			}
			if (AnswerViewNew.ExtraConditonType.ECT_EntrustFinishRandomQuestion == conditionType)
			{
				int num = conditionValue1;
				int num2 = conditionValue2;
				str1 = "randomQuestionGroupId-" + num + "-" + num2;
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}
}
