using System.Collections.Generic;
using SweetPotato;

public class NewCondDef
{
	public NewConditionType m_NewConditionType;

	public bool m_Negation;

	public int ModId;

	public int param0;

	public int param1;

	public int param2;

	public int param3;

	public int param4;

	public string op;

	public bool ParseParam(List<string> param)
	{
		switch (m_NewConditionType)
		{
		case NewConditionType.Item:
			param0 = int.Parse(param[1]);
			param1 = int.Parse(param[2]);
			return true;
		case NewConditionType.AutoChat:
			if (param.Count >= 3)
			{
				param0 = int.Parse(param[1]);
				param1 = int.Parse(param[2]);
			}
			return false;
		case NewConditionType.IsBeatSomeNPC:
			param0 = int.Parse(param[1]);
			param1 = int.Parse(param[2]);
			break;
		case NewConditionType.IsBubbleChatHappened:
			param0 = int.Parse(param[1]);
			param1 = int.Parse(param[2]);
			return true;
		case NewConditionType.PlayerToTargetHorizontalDistance:
			param0 = int.Parse(param[1]);
			param1 = (int)(float.Parse(param[2]) * 100f);
			return true;
		case NewConditionType.HasXianLiaoGuoStringLangId:
			param0 = int.Parse(param[1]);
			return true;
		case NewConditionType.FirstQiYuXiaoXiGet:
			return true;
		case NewConditionType.FirstXianShuoXiaoXiGet:
			return true;
		case NewConditionType.IsNpcAutoChatFinished:
			param0 = int.Parse(param[1]);
			return true;
		case NewConditionType.NpcJiaoHuGuo:
			param0 = int.Parse(param[1]);
			param1 = 0;
			if (param.Count >= 3)
			{
				param1 = int.Parse(param[2]);
			}
			return true;
		case NewConditionType.MailFinish:
			param0 = int.Parse(param[1]);
			param1 = int.Parse(param[2]);
			param2 = int.Parse(param[3]);
			return true;
		case NewConditionType.AutoChat2:
			param0 = int.Parse(param[1]);
			switch ((ConditionCheck.SocialType)param0)
			{
			case ConditionCheck.SocialType.ST_TalkDialog:
				param1 = int.Parse(param[2]);
				break;
			case ConditionCheck.SocialType.ST_HaoGan:
				param1 = int.Parse(param[2]);
				param2 = int.Parse(param[3]);
				break;
			case ConditionCheck.SocialType.ST_QingFen:
				param1 = int.Parse(param[2]);
				param2 = int.Parse(param[3]);
				break;
			}
			return true;
		case NewConditionType.DemolishObject:
			param0 = int.Parse(param[1]);
			return true;
		case NewConditionType.PlayerAttackCount:
			param0 = int.Parse(param[1]);
			return true;
		case NewConditionType.PlayerWeaponType:
			param0 = int.Parse(param[1]);
			return true;
		case NewConditionType.NPCATTRI:
			param0 = int.Parse(param[1]);
			param1 = int.Parse(param[2]);
			param2 = int.Parse(param[3]);
			op = param[4];
			return true;
		case NewConditionType.LunDaoWithNpc:
			param0 = int.Parse(param[1]);
			param1 = int.Parse(param[2]);
			return true;
		case NewConditionType.ZhengSongNpcItem:
			param0 = int.Parse(param[1]);
			param1 = int.Parse(param[2]);
			param2 = int.Parse(param[3]);
			if (param.Count >= 6)
			{
				param3 = int.Parse(param[4]);
				param4 = int.Parse(param[5]);
			}
			else
			{
				param3 = -1;
			}
			return true;
		case NewConditionType.UsedItem:
			param0 = int.Parse(param[1]);
			param1 = int.Parse(param[2]);
			return true;
		case NewConditionType.XiaQiSuccess:
			param0 = int.Parse(param[1]);
			return true;
		case NewConditionType.DiaoYuCount:
			param0 = int.Parse(param[1]);
			return true;
		case NewConditionType.FinishEntrust:
			param0 = int.Parse(param[1]);
			return true;
		case NewConditionType.HavePingJing:
			return true;
		case NewConditionType.SpawnPointCount:
			param0 = int.Parse(param[1]);
			param1 = int.Parse(param[2]);
			return true;
		case NewConditionType.KillNpcCount:
			param0 = int.Parse(param[1]);
			return true;
		case NewConditionType.UnitAddBuff:
			param0 = int.Parse(param[1]);
			param1 = int.Parse(param[2]);
			return true;
		}
		return false;
	}
}
