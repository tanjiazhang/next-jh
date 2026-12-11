using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;

namespace SweetPotato;

public class NpcInteract : UIItemData
{
	[Obsolete]
	public enum INTERACT_GROUP
	{
		JIAO_TAN = 1,
		QING_YI,
		SHANG_DIAN,
		SHENG_HUO,
		QING_JIAO,
		WEI_TUO,
		CHUAN_SONG,
		TE_SHU,
		COUNT
	}

	public enum INTERACT_TYPE
	{
		IT_NONE = -1,
		IT_INTERACT,
		IT_TALK,
		IT_BAISHI,
		IT_JIEYUAN,
		IT_JIEYI,
		IT_PRESENT,
		IT_TALK2,
		IT_SHOP,
		IT_PK,
		IT_SCRIPT,
		IT_ELIXIR,
		IT_SMELT,
		IT_DAB,
		IT_SEW,
		IT_WINE,
		IT_COOK,
		IT_CONSULT,
		IT_COMPARE,
		IT_PREACH,
		IT_WASH,
		IT_INTENSIFY,
		IT_ENTRUST,
		IT_MENPAISHANGDIAN,
		IT_MENPAIXUANSHANG,
		IT_MENPAICHUANGONG,
		IT_MENPAIJIARU,
		IT_MENPAITUICHU,
		IT_ROB,
		IT_TATAKAIYI,
		IT_JINGYUZHU,
		IT_ZHENGDUOLEI,
		IT_KILLHIM,
		IT_GIVEUPHIM,
		IT_PAIMAIHANG,
		IT_XUANSHANG_FUZEREN,
		IT_QINGFEN_SUOYAO,
		IT_TELEPORT,
		IT_BACK,
		IT_EXIT,
		IT_GEZI,
		IT_TIAOZHANXIAYUNLU,
		IT_DATING,
		IT_XUNWEN,
		IT_BIAOQING,
		IT_HUAYUAN,
		IT_LUNDAO,
		IT_REPAIR,
		IT_AcceptMapAreaEvent,
		IT_XUNHUA,
		IT_QVZHU,
		IT_WEISHI,
		IT_YIWANG,
		IT_GENGMING,
		IT_GUANZHU,
		IT_DUIYIN,
		IT_CHESS,
		IT_QIAOQV,
		IT_CHUSHI,
		IT_JoinMenPai,
		IT_LeaveMenPai,
		IT_MenPaiUpLevel,
		IT_MenPaiGetGongZi,
		IT_MenPaiZhongMenDaBi,
		IT_MenPaiQieCuo,
		IT_MenPaiTiaoZhan,
		IT_MoJiaDaTi,
		IT_BingJiaDaTi,
		暗杀指派,
		IT_NpcJoinShiLi,
		IT_XiaGu,
		IT_Jail,
		IT_LetOff,
		IT_Torture,
		IT_XiuRu,
		IT_KongHe,
		IT_LeSuo,
		IT_ShuoFu,
		IT_AddTeam,
		IT_ZhuaBu,
		IT_HuiLu,
		IT_AiMei,
		IT_DaTi,
		IT_TanLunNpc,
		IT_DiHuiNpc,
		IT_TanLunMenPai,
		IT_TanTing,
		IT_TiaoZhan,
		IT_PlotJieYi,
		IT_ZhanShenTa,
		IT_ZhanShenTaRecord,
		IT_ZhanShenTaExit,
		IT_ZhanShenTaNextRound,
		IT_COUNT
	}

	public enum INTERACT_FLAG
	{
		None = 0,
		AcceptEntrust = 1,
		JustOne = 2,
		ChatUseNpcName = 4,
		ForceSetEntrust = 8
	}

	public enum QieCuo_Type
	{
		Nomal,
		XiaGu,
		MenPai,
		Jail,
		PrisonBreak
	}

	public class TiaoZhanParam
	{
		private List<long> npcIds = new List<long>();
	}

	public static Dictionary<long, NpcInteract> mTemplateList = new Dictionary<long, NpcInteract>();

	public static Dictionary<long, List<NpcInteract>> mTemplateListOfKeyNpcId = new Dictionary<long, List<NpcInteract>>();

	public static Dictionary<long, long> mTemplateListMerchant = new Dictionary<long, long>();

	public static readonly Dictionary<int, NpcInteract> mTemplateInteractGroup = new Dictionary<int, NpcInteract>();

	public static readonly List<NpcInteract> mTemplateGroupDefalutInteracts = new List<NpcInteract>();

	private static Dictionary<int, string> mTemplateList_condition3 = new Dictionary<int, string>();

	public long id;

	public long npcId;

	public int group;

	public INTERACT_TYPE type;

	public int param0;

	public int param1;

	public int param2;

	public string paramString;

	public AnswerConditions condition;

	public AnswerConditions condition2;

	public AnswerConditions condition3;

	public long des;

	public long script;

	public int param3;

	public string additems;

	public string removeitems;

	public int flag;

	public int param4;

	public int xunwenId;

	public int param5;

	public long lockDes;

	public static DataMgr.ConditionCheck IsModReserve = (long id) => id >= 1200000000;

	private static Dictionary<long, Dictionary<int, List<NpcInteract>>> m_CachedGetNpcInteractsByNpcIdAndType = new Dictionary<long, Dictionary<int, List<NpcInteract>>>();

	public int ModId => DataMgr.GetModId(id);

	public static void CheakConfigError()
	{
		foreach (long key in mTemplateListMerchant.Keys)
		{
			long num = NpcPrototype.GetInfoById(key)?.shopID ?? 0;
			if (key == 0L)
			{
			}
		}
	}

	public static NpcInteract GetInfoById(long id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static void LoadCSV(int mod, string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		NpcInteract npcInteract = new NpcInteract();
		int num = 0;
		long.TryParse(array[num++], out npcInteract.id);
		long.TryParse(array[num++], out npcInteract.npcId);
		int.TryParse(array[num++], out npcInteract.group);
		Enum.TryParse<INTERACT_TYPE>(array[num++], out npcInteract.type);
		int.TryParse(array[num++], out npcInteract.param0);
		int.TryParse(array[num++], out npcInteract.param1);
		int.TryParse(array[num++], out npcInteract.param2);
		npcInteract.paramString = StringPool.InternZero(array[num++]);
		if (mod == 0)
		{
			num++;
		}
		npcInteract.condition = AnswerManager.ParseAnswers(array[num++], mod);
		npcInteract.condition2 = AnswerManager.ParseAnswers(array[num++], mod);
		long.TryParse(array[num++], out npcInteract.des);
		if (mod == 0)
		{
			num++;
		}
		long.TryParse(array[num++], out npcInteract.script);
		DataMgr.ConditionMakeInt64(mod, ref npcInteract.script, ClientScriptsDef.IsModReserve);
		int.TryParse(array[num++], out npcInteract.param3);
		npcInteract.additems = StringPool.InternZero(array[num++]);
		npcInteract.removeitems = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out npcInteract.flag);
		int.TryParse(array[num++], out npcInteract.param4);
		npcInteract.condition3 = AnswerManager.ParseAnswers(array[num++], mod);
		int.TryParse(array[num++], out npcInteract.param5);
		long.TryParse(array[num++], out npcInteract.lockDes);
		DataMgr.ConditionMakeInt64(mod, ref npcInteract.id, IsModReserve);
		mTemplateList[npcInteract.id] = npcInteract;
		if (npcInteract.npcId > 1)
		{
			DataMgr.ConditionMakeInt64(mod, ref npcInteract.npcId, NpcPrototype.IsModReserve);
			if (!mTemplateListOfKeyNpcId.ContainsKey(npcInteract.npcId))
			{
				mTemplateListOfKeyNpcId[npcInteract.npcId] = new List<NpcInteract>();
			}
			mTemplateListOfKeyNpcId[npcInteract.npcId].Add(npcInteract);
		}
		if (npcInteract.type == INTERACT_TYPE.IT_SHOP)
		{
			mTemplateListMerchant[npcInteract.npcId] = npcInteract.id;
		}
		if (npcInteract.npcId == 0L && !mTemplateInteractGroup.ContainsKey(npcInteract.group))
		{
			mTemplateInteractGroup.Add(npcInteract.group, npcInteract);
		}
		if (npcInteract.npcId == 1)
		{
			mTemplateGroupDefalutInteracts.Add(npcInteract);
		}
	}

	public void ParseParams()
	{
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static string GetTableName()
	{
		if (!AppGame.Instance.IsDangMoJiangHu)
		{
			return "npc_interact";
		}
		return "npc_interact_dangmojianghu";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				value.paramString = array[num++];
				long.TryParse(array[num++], out value.des);
				long.TryParse(array[num++], out value.lockDes);
			}
		}
	}

	public static void ClearModData()
	{
		DataMgr.ForeachClearDictionary(mTemplateList);
		DataMgr.ForeachClearDictionary(mTemplateListOfKeyNpcId);
	}

	public static List<NpcInteract> GetNpcInteractsByNpcID(long npcID)
	{
		List<NpcInteract> list = new List<NpcInteract>();
		NpcInteract npcInteract = null;
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcID) as NpcEntity;
		if (npcEntity == null)
		{
			return list;
		}
		if (mTemplateListOfKeyNpcId.TryGetValue(npcID, out var value) || (npcEntity.m_NpcPrototype != null && mTemplateListOfKeyNpcId.TryGetValue(npcEntity.m_NpcPrototype.id, out value)))
		{
			for (int i = 0; i < value.Count; i++)
			{
				NpcInteract npcInteract2 = value[i];
				if (npcInteract2.group == -1)
				{
					npcInteract = npcInteract2;
				}
				else
				{
					list.Add(npcInteract2);
				}
			}
		}
		bool flag = false;
		List<long> list2 = new List<long>();
		if (npcInteract != null)
		{
			list2 = (from e in npcInteract.paramString.Split("|")
				select long.Parse(e)).ToList();
			flag = npcInteract.paramString.Equals("0");
		}
		npcEntity.IsRandomNpc();
		bool flag2 = !npcEntity.IsRandomNpc();
		bool flag3 = Singleton<XiaYunLuManager>.Instance.CanNpcBeTiaoZhanInXiaYunBang(npcEntity.guid);
		bool flag4 = npcEntity.IsRandomNpc();
		for (int num = 0; num < mTemplateGroupDefalutInteracts.Count; num++)
		{
			NpcInteract npcInteract3 = mTemplateGroupDefalutInteracts[num];
			if ((npcInteract3.type != INTERACT_TYPE.IT_ZhuaBu || Singleton<XuanShangManager>.Instance.CheckNpcIsGuanMenQuestTarget(npcEntity)) && !flag && !list2.Contains(npcInteract3.id) && (!flag2 || npcInteract3.type != INTERACT_TYPE.IT_COMPARE) && (flag3 || npcInteract3.type != INTERACT_TYPE.IT_TIAOZHANXIAYUNLU) && (flag4 || npcInteract3.param0 != 1) && (!(mTemplateGroupDefalutInteracts[num].type == INTERACT_TYPE.IT_ROB && flag4) || npcEntity.m_NpcPrototype.NpcType != NpcPrototype.NPC_TYPE.NT_RANDOM_NOJUEDOU) && ((npcInteract3.type != INTERACT_TYPE.IT_JIEYUAN && npcInteract3.type != INTERACT_TYPE.IT_JIEYI && npcInteract3.type != INTERACT_TYPE.IT_DUIYIN) || !npcEntity.IsChild()))
			{
				list.Add(npcInteract3);
			}
		}
		EntrustInteractFilter(list, npcEntity);
		if (list.Where((NpcInteract npcInteract4) => npcInteract4.type == INTERACT_TYPE.IT_XUNWEN).ToList().Count > 0)
		{
			list = list.Where((NpcInteract npcInteract4) => npcInteract4.type != INTERACT_TYPE.IT_XUNWEN).ToList();
		}
		list = list.Where((NpcInteract e) => ((e.flag & 2) <= 0 || npcEntity.GetInreactedIds() == null || !npcEntity.GetInreactedIds().Contains(e.id)) ? true : false).ToList();
		EntrustGlobalManager instance = Singleton<EntrustGlobalManager>.Instance;
		if (instance != null && instance.CheckNpsIsNeedQieCuo(npcEntity) && list.Where((NpcInteract e) => e.group == 2 && e.type == INTERACT_TYPE.IT_TATAKAIYI).FirstOrDefault() == null)
		{
			list.Add(new NpcInteract
			{
				group = 2,
				type = INTERACT_TYPE.IT_TATAKAIYI
			});
		}
		EntrustGlobalManager instance2 = Singleton<EntrustGlobalManager>.Instance;
		if (instance2 != null && instance2.CheckNpsIsNeedJueDou(npcEntity) && list.Where((NpcInteract e) => e.group == 2 && e.type == INTERACT_TYPE.IT_ROB).FirstOrDefault() == null)
		{
			list.Add(new NpcInteract
			{
				group = 2,
				type = INTERACT_TYPE.IT_ROB
			});
		}
		return list;
	}

	private static void EntrustInteractFilter(List<NpcInteract> npcInteract, NpcEntity npcEntity)
	{
		List<NpcInteract> list = npcInteract.Where((NpcInteract npcInteract2) => npcInteract2.type == INTERACT_TYPE.IT_ENTRUST).ToList();
		if (!Singleton<EntrustGlobalManager>.Instance.IsNpcHaveEntrust(npcEntity))
		{
			foreach (NpcInteract item in list)
			{
				npcInteract.Remove(item);
			}
			return;
		}
		if (list.Count > 1)
		{
			foreach (NpcInteract item2 in list.Where((NpcInteract e) => e.npcId == 0L || e.npcId == 1).ToList())
			{
				npcInteract.Remove(item2);
			}
		}
		if (list.Count <= 1)
		{
			return;
		}
		List<NpcInteract> list2 = new List<NpcInteract>();
		foreach (NpcInteract item3 in list)
		{
			if (item3.param0 > 0 && npcEntity.m_EntrustManager != null && npcEntity.m_EntrustManager.m_WaitingAcceptEntrustEventId > 0)
			{
				int num = item3.param0;
				if (EntrustPrototype.mTemplateListByGroupId.TryGetValue(num, out var value) && !value.Select((EntrustPrototype e) => e.eventId).ToList().Contains(npcEntity.m_EntrustManager.m_WaitingAcceptEntrustEventId))
				{
					list2.Add(item3);
				}
			}
		}
		foreach (NpcInteract item4 in list2)
		{
			npcInteract.Remove(item4);
		}
	}

	public static List<NpcInteract> GetNPcInteractsByGroup(INTERACT_GROUP group, List<NpcInteract> list)
	{
		List<NpcInteract> list2 = new List<NpcInteract>();
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].group == (int)group)
			{
				list2.Add(list[i]);
			}
		}
		return list2;
	}

	public static INTERACT_GROUP GetGroupByType(INTERACT_TYPE type)
	{
		INTERACT_GROUP result = INTERACT_GROUP.COUNT;
		switch (type)
		{
		case INTERACT_TYPE.IT_INTERACT:
		case INTERACT_TYPE.IT_BAISHI:
		case INTERACT_TYPE.IT_JIEYUAN:
		case INTERACT_TYPE.IT_JIEYI:
		case INTERACT_TYPE.IT_PRESENT:
			result = INTERACT_GROUP.QING_YI;
			break;
		case INTERACT_TYPE.IT_TALK:
		case INTERACT_TYPE.IT_TALK2:
			result = INTERACT_GROUP.JIAO_TAN;
			break;
		case INTERACT_TYPE.IT_SHOP:
		case INTERACT_TYPE.IT_MENPAISHANGDIAN:
			result = INTERACT_GROUP.SHANG_DIAN;
			break;
		case INTERACT_TYPE.IT_ELIXIR:
		case INTERACT_TYPE.IT_SMELT:
		case INTERACT_TYPE.IT_DAB:
		case INTERACT_TYPE.IT_SEW:
		case INTERACT_TYPE.IT_WINE:
		case INTERACT_TYPE.IT_COOK:
		case INTERACT_TYPE.IT_WASH:
		case INTERACT_TYPE.IT_INTENSIFY:
			result = INTERACT_GROUP.SHENG_HUO;
			break;
		case INTERACT_TYPE.IT_CONSULT:
		case INTERACT_TYPE.IT_COMPARE:
		case INTERACT_TYPE.IT_PREACH:
		case INTERACT_TYPE.IT_MENPAICHUANGONG:
			result = INTERACT_GROUP.QING_JIAO;
			break;
		case INTERACT_TYPE.IT_ENTRUST:
		case INTERACT_TYPE.IT_MENPAIXUANSHANG:
			result = INTERACT_GROUP.WEI_TUO;
			break;
		case INTERACT_TYPE.IT_PK:
		case INTERACT_TYPE.IT_SCRIPT:
		case INTERACT_TYPE.IT_MENPAIJIARU:
		case INTERACT_TYPE.IT_MENPAITUICHU:
		case INTERACT_TYPE.IT_ROB:
		case INTERACT_TYPE.IT_TATAKAIYI:
		case INTERACT_TYPE.IT_JINGYUZHU:
		case INTERACT_TYPE.IT_ZHENGDUOLEI:
		case INTERACT_TYPE.IT_KILLHIM:
		case INTERACT_TYPE.IT_GIVEUPHIM:
		case INTERACT_TYPE.IT_PAIMAIHANG:
		case INTERACT_TYPE.IT_XUANSHANG_FUZEREN:
		case INTERACT_TYPE.IT_QINGFEN_SUOYAO:
			result = INTERACT_GROUP.TE_SHU;
			break;
		case INTERACT_TYPE.IT_TELEPORT:
			result = INTERACT_GROUP.CHUAN_SONG;
			break;
		}
		return result;
	}

	public static int GetGroupIntByType(INTERACT_TYPE type)
	{
		return (int)GetGroupByType(type);
	}

	public static List<NpcInteract> GetNpcInteractsByNpcIdAndType(long npcID, INTERACT_TYPE type, bool fromCache = false)
	{
		if (!m_CachedGetNpcInteractsByNpcIdAndType.ContainsKey(npcID))
		{
			m_CachedGetNpcInteractsByNpcIdAndType[npcID] = new Dictionary<int, List<NpcInteract>>();
		}
		if (!m_CachedGetNpcInteractsByNpcIdAndType[npcID].ContainsKey((int)type))
		{
			m_CachedGetNpcInteractsByNpcIdAndType[npcID][(int)type] = new List<NpcInteract>();
		}
		if (fromCache && m_CachedGetNpcInteractsByNpcIdAndType.TryGetValue(npcID, out var value) && value.TryGetValue((int)type, out var value2))
		{
			return value2;
		}
		List<NpcInteract> list = new List<NpcInteract>();
		if (mTemplateListOfKeyNpcId.TryGetValue(npcID, out var value3))
		{
			foreach (NpcInteract item in value3)
			{
				if (item.type == type)
				{
					list.Add(item);
				}
			}
		}
		m_CachedGetNpcInteractsByNpcIdAndType[npcID][(int)type] = list;
		return list;
	}
}
