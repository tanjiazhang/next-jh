using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SweetPotato;

public class RandomTalk
{
	public enum RANDOMTALKTYPE
	{
		RT_BAISHI_FAIL = 1,
		RT_BAISHI_SUC = 2,
		RT_JIEYI_FAIL = 3,
		RT_JIEYI_SUC = 4,
		RT_JIEYUAN_FAIL = 5,
		RT_JIEYUAN_SUC = 6,
		RT_XIULIAN_FAIL = 7,
		RT_XIULIAN_SUC = 8,
		RT_ZENGLI_XIHUAN = 9,
		RT_ZENGLI_YIBAN = 10,
		RT_ZENGLI_JUJUE = 11,
		RT_YOUXI_FAIL = 12,
		RT_YOUXI_SUC = 13,
		RoleBaiShiSpeak = 14,
		RoleJieYiSpeak = 15,
		RoleJieYuanSpeak = 16,
		RoleZengLiSpeak = 17,
		RoleYouXiSpeank = 18,
		RT_QINGFEN_SUOYAO = 19,
		RT_ROLE_SUOYAO = 20,
		RT_ROB_SUC = 27,
		RT_TATAKAIYI_SUC = 28,
		RT_ROB_FAIL = 29,
		RT_TATAKAIYI_FAIL = 30,
		RT_TATAKAIYI_ROLE = 31,
		RT_ROB_ROLE = 32,
		RT_WAITTHINK = 33,
		RT_ASKTHINKRESULT = 34,
		RT_TATAKAIYI_FAIL_1 = 35,
		RT_XiaYunLuSuccess = 36,
		RT_XiaYunLuFail = 37,
		RT_JoinMenPai = 38,
		RT_LeaveMenPai = 39,
		RT_MenPaiUpLevel = 40,
		RT_MenPaiGongZiGeted = 41,
		RT_MenPaiGongZiNotFinished = 42,
		RT_MenPaiGongZiFailed = 43,
		RT_MenPaiZhongMenDaBiCanJoin = 44,
		RT_MenPaiZhongMenDaBiJoined = 45,
		EXPDES_SHITU01 = 50,
		EXPDES_SHITU02 = 51,
		EXPDES_JIEYUAN01 = 55,
		EXPDES_JIEYUAN02 = 56,
		EXPDES_JIEYI01 = 60,
		EXPDES_JIEYI02 = 61,
		EXPDES_ZENGLI = 62,
		EXPDES_HUODEWUPIN = 63,
		EXPDES_JUEDOU = 64,
		EXPDES_QIECUO = 65,
		EXPDES_JIECHOU = 66,
		EXPDES_CANCELCHOUREN = 67,
		EXPDES_FRIEND = 68,
		EXPDES_CANCELSHIFU = 69,
		EXPDES_CANCELJIEYUAN = 70,
		EXPDES_CAIJI = 71,
		EXPDES_KILLREDNPC = 72,
		EXPDES_JINGLIMAX = 73,
		EXPDES_SHENGHUOJINENG = 74,
		EXPDES_YUEDUSHUJI = 75,
		EXPDES_HELPNPCFINDITEM = 76,
		EXPDES_PINGJINGTUPO = 77,
		EXPDES_GROWJUEDOU = 78,
		EXPDES_GROWQIECUO = 79,
		EXPDES_JINGJIEPINGJINGTUPO = 80,
		EXPDES_UPSPELL = 81,
		EXPDES_GetSPELL = 82,
		EXPDES_GrowFish = 83,
		EXPDES_GrowBianLun = 84,
		EXPDES_GrowItemHuoDE = 85,
		EXPDES_GrowItemShiQu = 86,
		EXPDES_GrowBuyItem = 87,
		RT_RANDOM_BUBBLEACTION = 100,
		RT_RANDOMNPC_REVENGE = 101,
		RT_RANDOMNPC_QIURAO = 102,
		RT_RANDOMNPC_WAYPOINTEVENT_FixedAction = 103,
		RT_RANDOMNPC_WAYPOINTEVENT_TalkWithNpc = 104,
		RT_RANDOMNPC_WAYPOINTEVENT_AcceptWeiTuo = 105,
		RT_RANDOMNPC_WAYPOINTEVENT_PlayerWith = 106,
		RT_RANDOMNPC_WAYPOINTEVENT_PlayerWithHuaYuan = 107,
		RT_RANDOMNPC_WAYPOINTEVENT_PlayerWithMusic = 108,
		RT_MAIL_START = 200,
		RT_MAIL_INCOME_WEITUO = 200,
		RT_MAIL_INCOME_SONGLI = 201,
		RT_MAIL_INCOME_CHAT = 202,
		RT_MAIL_INCOME_QINGBAO = 203,
		RT_MAIL_INCOME_SUOYAOLIWU = 204,
		RT_MAIL_INCOME_VISIT = 205,
		RT_MAIL_INCOME_CHAT_REPLY = 206,
		RT_MAIL_INCOME_SUOYAOLIWU_THANKS = 207,
		RT_MAIL_INCOME_INVATE_XIAYUNLU = 208,
		RT_MAIL_SEND_CHAT = 300,
		RT_MAIL_SEND_ASKPOS = 301,
		RT_MAIL_SEND_SONGLI = 302,
		RT_MAIL_SEND_SPECIALEVENT = 303,
		RT_MAIL_SEND_CHAT_REPLY = 304,
		RT_MAIL_SEND_SUOYAOLIWU_REPLY_SUCCESS = 305,
		RT_MAIL_SEND_SUOYAOLIWU_REPLY_FAIL = 306,
		RT_MAIL_SEND_Teleport = 308,
		RT_MAIL_END = 309,
		RT_XIUXIANANIM = 400,
		RT_PaiMaiHangXianLiao = 500,
		RT_Quest = 600,
		RT_EVENT_Chat = 700,
		RT_MenPaiZhongMenDaBi_DuiHua = 800,
		RT_MenPaiCantQieCuo = 801,
		RT_MenPaiCanQieCuo = 802,
		RT_MenPaiQieCuoSuccess = 803,
		RT_MenPaiQieCuoFail = 804,
		RT_MenPaiCanTiaoZhan = 805,
		RT_MenPaiTiaoZhanSuccess = 806,
		RT_MenPaiTiaoZhanFail = 807,
		RT_MenPaiInvite_Suc = 900,
		RT_MenPaiInvite_Fail = 901,
		RT_MenPaiQieCuo = 902,
		RT_MenPaiQieCuo_Suc = 903,
		RT_MenPaiQieCuo_Fail = 904,
		RT_JailKongHe = 911,
		RT_JailXiuRu = 912,
		RT_JailShuiFu_Suc = 913,
		RT_JailShuoFu_Fail = 914,
		RT_JailKillSelf = 915,
		RT_JailPrisonBreak = 916,
		RT_KaoWenKongHe = 921,
		RT_KaoWenShangXing = 922,
		RT_KaoWenRenZuiChengGong = 923,
		RT_KaoWenRenZuiShiBai = 924,
		RT_KaoWenJiaoDaiChengGong = 925,
		RT_KaoWenJiaoDaiShiBai = 926,
		RT_XuanHongAccept = 927,
		RT_XuanHongTimeOver = 928,
		RT_XuanHongFinish = 929,
		RT_TanLunNpc_Suc = 930,
		RT_TanLunNpc_Fail = 931,
		RT_DiHuiNpc_Suc = 932,
		RT_DiHuiNpc_Fail = 933,
		RT_TanTing = 934,
		RT_MenPaiZhongMenDaBi_End = 935
	}

	public static Dictionary<int, RandomTalk> mTemplateList = new Dictionary<int, RandomTalk>();

	public static Dictionary<int, List<RandomTalk>> mTemplateListByType = new Dictionary<int, List<RandomTalk>>();

	public static Dictionary<int, Dictionary<int, List<RandomTalk>>> mTemplateListByTypePopId = new Dictionary<int, Dictionary<int, List<RandomTalk>>>();

	public static Dictionary<int, List<RandomTalk>> mTemplateMailDic = new Dictionary<int, List<RandomTalk>>();

	public int id;

	public int randomType;

	public int popid;

	public int stringId;

	public AnswerConditions[] condition;

	public int[] nextStr;

	public int[] andNextStr;

	public int eventBubbleTime;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		RandomTalk randomTalk = new RandomTalk();
		int num = 0;
		int.TryParse(array[num++], out randomTalk.id);
		int.TryParse(array[num++], out randomTalk.randomType);
		int.TryParse(array[num++], out randomTalk.popid);
		int.TryParse(array[num++], out randomTalk.stringId);
		num++;
		randomTalk.condition = GameManualData.ParseCondition(array[num++]);
		randomTalk.nextStr = Tools.SplitToIntArray(array[num++], '|');
		randomTalk.andNextStr = Tools.SplitToIntArray(array[num++], '&');
		int.TryParse(array[num++], out randomTalk.eventBubbleTime);
		mTemplateList.Add(randomTalk.id, randomTalk);
		if (randomTalk.randomType >= 200 && randomTalk.randomType < 309)
		{
			if (!mTemplateMailDic.ContainsKey(randomTalk.randomType))
			{
				mTemplateMailDic.Add(randomTalk.randomType, new List<RandomTalk>());
			}
			mTemplateMailDic[randomTalk.randomType].Add(randomTalk);
		}
		if (!mTemplateListByType.ContainsKey(randomTalk.randomType))
		{
			mTemplateListByType[randomTalk.randomType] = new List<RandomTalk>();
		}
		mTemplateListByType[randomTalk.randomType].Add(randomTalk);
		if (!mTemplateListByTypePopId.ContainsKey(randomTalk.randomType))
		{
			mTemplateListByTypePopId[randomTalk.randomType] = new Dictionary<int, List<RandomTalk>>();
		}
		if (!mTemplateListByTypePopId[randomTalk.randomType].ContainsKey(randomTalk.popid))
		{
			mTemplateListByTypePopId[randomTalk.randomType][randomTalk.popid] = new List<RandomTalk>();
		}
		mTemplateListByTypePopId[randomTalk.randomType][randomTalk.popid].Add(randomTalk);
	}

	public static RandomTalk GetInfoById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static string GetTableName()
	{
		return "random_talk";
	}

	public static List<RandomTalk> GetRandomTalkIDSByType(RANDOMTALKTYPE type)
	{
		if (mTemplateListByType.ContainsKey((int)type))
		{
			return mTemplateListByType[(int)type];
		}
		return new List<RandomTalk>();
	}

	public static List<int> GetRandomTalkIDByType(RANDOMTALKTYPE type, int popId = -1)
	{
		RANDOMTALKTYPE rANDOMTALKTYPE = RANDOMTALKTYPE.RoleBaiShiSpeak;
		if (type == RANDOMTALKTYPE.RT_BAISHI_SUC || type == RANDOMTALKTYPE.RT_BAISHI_FAIL)
		{
			rANDOMTALKTYPE = RANDOMTALKTYPE.RoleBaiShiSpeak;
		}
		else if (type == RANDOMTALKTYPE.RT_JIEYI_SUC || type == RANDOMTALKTYPE.RT_JIEYI_FAIL)
		{
			rANDOMTALKTYPE = RANDOMTALKTYPE.RoleJieYiSpeak;
		}
		else if (type == RANDOMTALKTYPE.RT_JIEYUAN_SUC || type == RANDOMTALKTYPE.RT_JIEYUAN_FAIL)
		{
			rANDOMTALKTYPE = RANDOMTALKTYPE.RoleJieYuanSpeak;
		}
		else if (type == RANDOMTALKTYPE.RT_ZENGLI_XIHUAN || type == RANDOMTALKTYPE.RT_ZENGLI_YIBAN || type == RANDOMTALKTYPE.RT_ZENGLI_JUJUE)
		{
			rANDOMTALKTYPE = RANDOMTALKTYPE.RoleZengLiSpeak;
		}
		else if (type == RANDOMTALKTYPE.RT_TATAKAIYI_SUC || type == RANDOMTALKTYPE.RT_TATAKAIYI_FAIL)
		{
			rANDOMTALKTYPE = RANDOMTALKTYPE.RT_ASKTHINKRESULT;
		}
		else if (type == RANDOMTALKTYPE.RT_ROB_SUC || type == RANDOMTALKTYPE.RT_ROB_FAIL)
		{
			rANDOMTALKTYPE = RANDOMTALKTYPE.RT_ROB_ROLE;
		}
		else if (type == RANDOMTALKTYPE.RT_QINGFEN_SUOYAO)
		{
			rANDOMTALKTYPE = RANDOMTALKTYPE.RT_ROLE_SUOYAO;
		}
		else if (type == RANDOMTALKTYPE.RT_WAITTHINK)
		{
			rANDOMTALKTYPE = RANDOMTALKTYPE.RT_TATAKAIYI_ROLE;
		}
		else if (type == RANDOMTALKTYPE.RT_TATAKAIYI_FAIL_1)
		{
			rANDOMTALKTYPE = RANDOMTALKTYPE.RT_TATAKAIYI_FAIL_1;
		}
		List<RandomTalk> list = new List<RandomTalk>();
		List<RandomTalk> list2 = new List<RandomTalk>();
		Dictionary<int, RandomTalk>.Enumerator enumerator = mTemplateList.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value.randomType == (int)type)
			{
				list.Add(enumerator.Current.Value);
			}
			if (enumerator.Current.Value.randomType == (int)rANDOMTALKTYPE)
			{
				list2.Add(enumerator.Current.Value);
			}
		}
		List<int> list3 = new List<int>();
		int index = Random.Range(0, list.Count);
		int index2 = Random.Range(0, list2.Count);
		if (list.Count > 0 && list2.Count > 0)
		{
			list3.Add(list2[index2].stringId);
			list3.Add(list[index].stringId);
		}
		else if (list.Count > 0 && list2.Count <= 0)
		{
			list3.Add(list[index].stringId);
		}
		else if (list.Count <= 0 && list2.Count > 0)
		{
			list3.Add(list2[index2].stringId);
		}
		if (type == RANDOMTALKTYPE.RT_XiaYunLuSuccess || type == RANDOMTALKTYPE.RT_XiaYunLuFail || type == RANDOMTALKTYPE.RT_JoinMenPai || type == RANDOMTALKTYPE.RT_LeaveMenPai || type == RANDOMTALKTYPE.RT_MenPaiUpLevel || type == RANDOMTALKTYPE.RT_MenPaiGongZiGeted || type == RANDOMTALKTYPE.RT_MenPaiGongZiNotFinished || type == RANDOMTALKTYPE.RT_MenPaiGongZiFailed || type == RANDOMTALKTYPE.RT_MenPaiZhongMenDaBiCanJoin || type == RANDOMTALKTYPE.RT_MenPaiZhongMenDaBiJoined || (type >= RANDOMTALKTYPE.RT_MenPaiZhongMenDaBi_DuiHua && type < RANDOMTALKTYPE.RT_MenPaiZhongMenDaBi_End))
		{
			list3.Clear();
			List<RandomTalk> list4 = (from e in mTemplateList.Where(delegate(KeyValuePair<int, RandomTalk> e)
				{
					if (popId != -1 && e.Value.popid != popId)
					{
						return false;
					}
					return (e.Value.randomType == (int)type) ? true : false;
				})
				select e.Value).ToList();
			if (list4.Count > 0)
			{
				RandomTalk randomTalk = list4[Random.Range(0, list4.Count)];
				if (randomTalk.stringId != 0)
				{
					list3.Add(randomTalk.stringId);
				}
				if (randomTalk.nextStr != null)
				{
					int[] array = randomTalk.nextStr;
					foreach (int item in array)
					{
						list3.Add(item);
					}
					if (randomTalk.andNextStr != null)
					{
						array = randomTalk.andNextStr;
						foreach (int item2 in array)
						{
							list3.Add(item2);
						}
					}
				}
			}
		}
		return list3;
	}

	public static int GetRandomStrByPopId(int _pop)
	{
		int[] randomTalkByNpcPopid = GetRandomTalkByNpcPopid(_pop);
		if (randomTalkByNpcPopid == null || randomTalkByNpcPopid.Length == 0)
		{
			return 0;
		}
		return GetInfoById(randomTalkByNpcPopid[Random.Range(0, randomTalkByNpcPopid.Length)])?.stringId ?? 0;
	}

	public static int[] GetRandomTalkByNpcPopid(int pop)
	{
		List<int> list = new List<int>();
		if (pop <= 0)
		{
			return null;
		}
		foreach (KeyValuePair<int, RandomTalk> mTemplate in mTemplateList)
		{
			if (mTemplate.Value.popid == pop && mTemplate.Value.randomType == 0)
			{
				list.Add(mTemplate.Key);
			}
		}
		if (list.Count <= 0)
		{
			return null;
		}
		int index = Random.Range(0, list.Count);
		RandomTalk randomTalk = mTemplateList[list[index]];
		int num = 1;
		int[] array = null;
		int num2 = 0;
		while (randomTalk.condition != null && !AnswerViewNew.IsMatchMultCondition(randomTalk.condition, null) && num2 < 10)
		{
			index = Random.Range(0, list.Count);
			randomTalk = mTemplateList[list[index]];
			num2++;
		}
		if (randomTalk.andNextStr != null)
		{
			num += randomTalk.andNextStr.Length;
			array = new int[num];
			array[0] = randomTalk.stringId;
			for (int i = 0; i < randomTalk.andNextStr.Length; i++)
			{
				array[i + 1] = randomTalk.andNextStr[i];
			}
		}
		else
		{
			array = new int[num];
			array[0] = randomTalk.stringId;
		}
		return array;
	}

	public static int DrawExpDesID(EXPERIENCE_TYPE expType)
	{
		RANDOMTALKTYPE key = RANDOMTALKTYPE.EXPDES_SHITU01;
		switch (expType)
		{
		case EXPERIENCE_TYPE.ET_BAISHI:
		case EXPERIENCE_TYPE.ET_SHOUTU:
			key = RANDOMTALKTYPE.EXPDES_SHITU01;
			break;
		case EXPERIENCE_TYPE.RT_JIEYUAN:
			key = RANDOMTALKTYPE.EXPDES_JIEYUAN01;
			break;
		case EXPERIENCE_TYPE.RT_JIEYI:
			key = RANDOMTALKTYPE.EXPDES_JIEYI01;
			break;
		case EXPERIENCE_TYPE.ET_ZHANDOU:
			key = RANDOMTALKTYPE.EXPDES_JUEDOU;
			break;
		case EXPERIENCE_TYPE.ET_HUODEWUPIN:
			key = RANDOMTALKTYPE.EXPDES_HUODEWUPIN;
			break;
		case EXPERIENCE_TYPE.ET_ZENGLI:
			key = RANDOMTALKTYPE.EXPDES_ZENGLI;
			break;
		case EXPERIENCE_TYPE.ET_QIECUO:
			key = RANDOMTALKTYPE.EXPDES_QIECUO;
			break;
		case EXPERIENCE_TYPE.ET_JIECHOU:
			key = RANDOMTALKTYPE.EXPDES_JIECHOU;
			break;
		case EXPERIENCE_TYPE.ET_CANCELCHOUREN:
			key = RANDOMTALKTYPE.EXPDES_CANCELCHOUREN;
			break;
		case EXPERIENCE_TYPE.ET_FRIEND:
			key = RANDOMTALKTYPE.EXPDES_FRIEND;
			break;
		case EXPERIENCE_TYPE.ET_CANCELSHIFU:
			key = RANDOMTALKTYPE.EXPDES_CANCELSHIFU;
			break;
		case EXPERIENCE_TYPE.ET_CANCELJIEYUAN:
			key = RANDOMTALKTYPE.EXPDES_CANCELJIEYUAN;
			break;
		case EXPERIENCE_TYPE.ET_CAIJI:
			key = RANDOMTALKTYPE.EXPDES_CAIJI;
			break;
		case EXPERIENCE_TYPE.ET_KILLREDNPC:
			key = RANDOMTALKTYPE.EXPDES_KILLREDNPC;
			break;
		case EXPERIENCE_TYPE.ET_JINGLIMAX:
			key = RANDOMTALKTYPE.EXPDES_JINGLIMAX;
			break;
		case EXPERIENCE_TYPE.ET_SHENGHUOJINENG:
			key = RANDOMTALKTYPE.EXPDES_SHENGHUOJINENG;
			break;
		case EXPERIENCE_TYPE.ET_YUEDUSHUJI:
			key = RANDOMTALKTYPE.EXPDES_YUEDUSHUJI;
			break;
		case EXPERIENCE_TYPE.ET_HELPNPCFINDITEM:
			key = RANDOMTALKTYPE.EXPDES_HELPNPCFINDITEM;
			break;
		case EXPERIENCE_TYPE.ET_PINGJINGTUPO:
			key = RANDOMTALKTYPE.EXPDES_PINGJINGTUPO;
			break;
		case EXPERIENCE_TYPE.ET_GROWJUEDOU:
			key = RANDOMTALKTYPE.EXPDES_GROWJUEDOU;
			break;
		case EXPERIENCE_TYPE.ET_GROWQIECUO:
			key = RANDOMTALKTYPE.EXPDES_GROWQIECUO;
			break;
		case EXPERIENCE_TYPE.ET_JINGJIEPINGJINGTUPO:
			key = RANDOMTALKTYPE.EXPDES_JINGJIEPINGJINGTUPO;
			break;
		case EXPERIENCE_TYPE.ET_UPSPELL:
			key = RANDOMTALKTYPE.EXPDES_UPSPELL;
			break;
		case EXPERIENCE_TYPE.ET_GETSPELL:
			key = RANDOMTALKTYPE.EXPDES_GetSPELL;
			break;
		case EXPERIENCE_TYPE.ET_GrowFish:
			key = RANDOMTALKTYPE.EXPDES_GrowFish;
			break;
		case EXPERIENCE_TYPE.ET_GrowBianLun:
			key = RANDOMTALKTYPE.EXPDES_GrowBianLun;
			break;
		case EXPERIENCE_TYPE.ET_GrowItemHuoDE:
			key = RANDOMTALKTYPE.EXPDES_GrowItemHuoDE;
			break;
		case EXPERIENCE_TYPE.ET_GrowItemShiQu:
			key = RANDOMTALKTYPE.EXPDES_GrowItemShiQu;
			break;
		case EXPERIENCE_TYPE.ET_GrowBuyItem:
			key = RANDOMTALKTYPE.EXPDES_GrowBuyItem;
			break;
		}
		int[] array = null;
		int result = -1;
		if (mTemplateListByType.TryGetValue((int)key, out var value) && value.Count > 0)
		{
			array = value.FirstOrDefault().nextStr;
		}
		if (array == null)
		{
			DebugManager.ExDebugLogErrorFormat("random_talk表中没有{0}的经历描述数据", key.ToString());
		}
		else
		{
			result = array[Random.Range(0, array.Length)];
		}
		return result;
	}

	public static RandomTalk GetRandomBubbleTalk(int popid, RANDOMTALKTYPE type)
	{
		if (popid <= 0)
		{
			if (mTemplateListByType.TryGetValue((int)type, out var value) && value.Count > 0)
			{
				return value[Random.Range(0, value.Count)];
			}
			return null;
		}
		List<RandomTalk> list = new List<RandomTalk>();
		if (mTemplateListByTypePopId.TryGetValue((int)type, out var value2) && value2.TryGetValue(popid, out var value3))
		{
			list.AddRange(value3);
		}
		if (list.Count == 0)
		{
			popid = 0;
			if (value2.TryGetValue(popid, out var value4))
			{
				list.AddRange(value4);
			}
		}
		if (list.Count > 0)
		{
			return list[Random.Range(0, list.Count)];
		}
		return null;
	}
}
