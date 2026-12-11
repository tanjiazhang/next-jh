using System;
using System.Collections.Generic;
using System.Linq;
using SweetPotato;

public class EntrustEventPrototype : IEquatable<EntrustEventPrototype>
{
	public class TargetPos
	{
		public float x;

		public float y;

		public float z;

		public float w;

		public int scriptId;

		public int dialogId;

		public string key;
	}

	public struct EntrustEventParam
	{
		public int[] paramIntArr;

		public string paramStr;

		public TargetPos targetPos;
	}

	public enum EntrustFlag
	{
		None = 0,
		OnlyOne = 2,
		TuPo = 4,
		MenPaiUpLevel = 8
	}

	public enum EntrustType
	{
		Entrust,
		XuanShang,
		MapAreaRandomEvent,
		VirtualEvent,
		BuYeJing
	}

	public enum EntrustEventType
	{
		None,
		EET_ChuanhuaZhiding,
		EET_ChuanhuaChoudi,
		EET_ChuanhuaJieyuan,
		EET_ChuandiWuping,
		EET_ChuandiWupingShuiji,
		EET_Diaochashijian,
		EET_Qingjiao,
		EET_Battle,
		EET_Qiecuo,
		EET_Gotopos,
		EET_UseLiveSkillTime,
		EET_HaveFixedItem,
		EET_HaveRandomItem,
		EET_ReadBook,
		EET_RandomQuestion,
		EET_XianruPingjin,
		EET_Shoushang,
		EET_Wupingzhaoqie,
		EET_ZhaodaoZuisha,
		EET_WuxueJingjieTisheng,
		EET_HaveLootItemGroupItem,
		EET_KillDiDuiShiLi,
		EET_KillDiDuiShiLi2,
		EET_ChuanHuaSuiJiNPCByLevel,
		EET_HaveRandomItemByLevel,
		EET_ChuandiWupingByLevel,
		EET_JiShaRandomNpcByLevel,
		EET_QieCuoRandomNpcByLevel,
		EET_ReadRandomBookByLevel,
		EET_QingJiaoByLevel,
		EET_BiDouByLevel,
		EET_ZhiDianByLevel,
		EET_NaQuWuPingByLevel,
		EET_ZhiZuoItemToNpc,
		EET_UseItems,
		EET_Qingjiao2,
		EET_COUNT
	}

	public enum BuYeJingEventType
	{
		BYJ_JingYuZhu
	}

	public enum MapAreaEventType
	{
		None,
		FET_PangBai,
		FET_JieMi,
		FET_CaiJi,
		FET_NpcZhanDou,
		FET_NpcWeiTuo,
		FET_XiaoYouXi,
		FET_NpcJiaoLiu,
		FET_ScriptEvent,
		FET_AutoAccept,
		FET_CaiDian
	}

	public enum RandomNpcEventType
	{
		None = 0,
		EET_RandomNpcGrowVirtualEventAddAttriNoLimit = 102,
		EET_RandomNpcGrowVirtualEventAddSkill_zhudong = 103,
		EET_RandomNpcGrowVirtualEventAddSkill_beidong = 104,
		EET_RandomNpcGrowVirtualEventAddSkill_xingfa = 105,
		EET_Attri = 106,
		EET_YueDuShuJi = 107,
		EET_CaiJiMine = 108,
		EET_NpcQieCuo = 109,
		EET_NpcJueDou = 110,
		EET_KillShuaGuaiDian = 111,
		EET_HelpNpcFindItem = 112,
		EET_RandomNpcGrowVirtualEventAddAttriNoLimit_JingJie = 113,
		EET_BuyItem = 114,
		EET_Fish = 115,
		EET_BianLun = 116,
		EET_WuPinJiaoHuan_HuoDe = 117,
		EET_WuPinJiaoHuan_ShiQu = 118
	}

	public enum XuanShangEventType
	{
		None = 0,
		XSET_JiBaiDiRen = 1,
		XSET_ShangJiaoWuPing = 2,
		XSET_HuodeDaoJu = 3,
		XSET_WanChengJieMi = 4,
		XSET_XunBao = 5,
		XSET_SectNpcBeAttack = 101,
		XSET_JiBaiDiRen2 = 102,
		XSET_JiShaMenPaiDiRen = 103,
		XSET_QieCuo = 104,
		XSET_JiaoMie = 105,
		XSET_XunZhaoQingBao = 106,
		XSET_ShangJiaoWuPing2 = 107,
		XSET_XianShiNpc = 108,
		XSET_KaoWenNpc = 109,
		XSET_AuctionRob = 110
	}

	public long id;

	public long name;

	public int isLoop;

	public int loopTime;

	public int priority;

	public int eventAcceptDialog;

	public int eventFinishDialog;

	public int eventUnfinishDialog;

	public string acceptAddItems;

	public string finishAddItems;

	public AnswerConditions[] finishCondition;

	public AnswerConditions[] refreshCondition;

	public int pingJingValue;

	public string refreshConditionNew;

	public int rewardId;

	public string rewardId2;

	public int timeLimit;

	public string npcCondition;

	public int acceptScript;

	public int finishScript;

	public int eventType;

	public EntrustEventParam eventAcceptAction;

	public int type;

	public long consignorName;

	public int star;

	public long description;

	public int mapAreaGroupId;

	public string autoAcceptCondition;

	public int diffLevel;

	public int autoFinishTime;

	public int xuanshangXuanguaTime;

	public string jingliDes;

	public int isBiaoxian;

	public int entrustOvertime;

	public int _autoFinish;

	public bool autoFinish;

	public long mubiaoDes;

	public long mubiaoDesCanfinish;

	public int flag;

	public long customShowName;

	public int createRandomNpcRange;

	public List<int> sectIds = new List<int>();

	public string finishAddAttri;

	public int group;

	public int showGroup;

	public static Dictionary<long, EntrustEventPrototype> mTemplateList = new Dictionary<long, EntrustEventPrototype>();

	public static Dictionary<int, List<EntrustEventPrototype>> mTemplateList_MapAreaEvent_MapGroupId = new Dictionary<int, List<EntrustEventPrototype>>();

	public static Dictionary<int, List<EntrustEventPrototype>> mTemplateList_GroupByType = new Dictionary<int, List<EntrustEventPrototype>>();

	public static Dictionary<int, List<EntrustEventPrototype>> mTemplateList_GroupByGroup = new Dictionary<int, List<EntrustEventPrototype>>();

	public static List<EntrustEventPrototype> mTemplateList_20WTo30W = new List<EntrustEventPrototype>();

	public static Dictionary<int, List<EntrustEventPrototype>> m_ShowGroupEntrustEvent = new Dictionary<int, List<EntrustEventPrototype>>();

	public bool m_MarkAsError;

	public int m_NewConditionTag;

	public List<NewCondDef> m_ActiveConditions = new List<NewCondDef>();

	public int m_NewCondCheckType;

	public int ModId => DataMgr.GetModId(id);

	public override bool Equals(object obj)
	{
		return Equals(obj as EntrustEventPrototype);
	}

	public bool Equals(EntrustEventPrototype other)
	{
		if (other != null)
		{
			return id == other.id;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(id);
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array == null)
		{
			return;
		}
		EntrustEventPrototype entrustEventPrototype = new EntrustEventPrototype();
		int num = 0;
		long.TryParse(array[num++], out entrustEventPrototype.id);
		long.TryParse(array[num++], out entrustEventPrototype.name);
		num++;
		int.TryParse(array[num++], out entrustEventPrototype.isLoop);
		int.TryParse(array[num++], out entrustEventPrototype.loopTime);
		int.TryParse(array[num++], out entrustEventPrototype.priority);
		int.TryParse(array[num++], out entrustEventPrototype.eventAcceptDialog);
		int.TryParse(array[num++], out entrustEventPrototype.eventFinishDialog);
		int.TryParse(array[num++], out entrustEventPrototype.eventUnfinishDialog);
		entrustEventPrototype.acceptAddItems = array[num++];
		entrustEventPrototype.finishAddItems = array[num++];
		entrustEventPrototype.finishCondition = GameManualData.ParseCondition(array[num++]);
		string text = array[num++];
		entrustEventPrototype.refreshConditionNew = array[num++];
		int.TryParse(array[num++], out entrustEventPrototype.rewardId);
		entrustEventPrototype.rewardId2 = array[num++];
		int.TryParse(array[num++], out entrustEventPrototype.timeLimit);
		entrustEventPrototype.npcCondition = array[num++];
		int.TryParse(array[num++], out entrustEventPrototype.acceptScript);
		int.TryParse(array[num++], out entrustEventPrototype.finishScript);
		int.TryParse(array[num++], out entrustEventPrototype.eventType);
		string str = array[num++];
		int.TryParse(array[num++], out entrustEventPrototype.type);
		long.TryParse(array[num++], out entrustEventPrototype.consignorName);
		int.TryParse(array[num++], out entrustEventPrototype.star);
		long.TryParse(array[num++], out entrustEventPrototype.description);
		int.TryParse(array[num++], out entrustEventPrototype.mapAreaGroupId);
		entrustEventPrototype.autoAcceptCondition = array[num++];
		int.TryParse(array[num++], out entrustEventPrototype.diffLevel);
		int.TryParse(array[num++], out entrustEventPrototype.autoFinishTime);
		int.TryParse(array[num++], out entrustEventPrototype.xuanshangXuanguaTime);
		entrustEventPrototype.jingliDes = array[num++];
		int.TryParse(array[num++], out entrustEventPrototype.isBiaoxian);
		int.TryParse(array[num++], out entrustEventPrototype.entrustOvertime);
		int.TryParse(array[num++], out entrustEventPrototype._autoFinish);
		entrustEventPrototype.autoFinish = entrustEventPrototype._autoFinish == 1;
		long.TryParse(array[num++], out entrustEventPrototype.mubiaoDes);
		long.TryParse(array[num++], out entrustEventPrototype.mubiaoDesCanfinish);
		int.TryParse(array[num++], out entrustEventPrototype.flag);
		long.TryParse(array[num++], out entrustEventPrototype.customShowName);
		int.TryParse(array[num++], out entrustEventPrototype.createRandomNpcRange);
		string text2 = array[num++];
		if (!string.IsNullOrEmpty(text2))
		{
			string[] array2 = text2.Split("|");
			for (int i = 0; i < array2.Length; i++)
			{
				if (int.TryParse(array2[i], out var result))
				{
					entrustEventPrototype.sectIds.Add(result);
				}
			}
		}
		entrustEventPrototype.finishAddAttri = array[num++];
		int.TryParse(array[num++], out entrustEventPrototype.group);
		int.TryParse(array[num++], out entrustEventPrototype.showGroup);
		mTemplateList[entrustEventPrototype.id] = entrustEventPrototype;
		entrustEventPrototype.ParseCondition();
		entrustEventPrototype.ParseParam(str);
		if (entrustEventPrototype.type == 2)
		{
			if (!mTemplateList_MapAreaEvent_MapGroupId.ContainsKey(entrustEventPrototype.mapAreaGroupId))
			{
				mTemplateList_MapAreaEvent_MapGroupId[entrustEventPrototype.mapAreaGroupId] = new List<EntrustEventPrototype>();
			}
			mTemplateList_MapAreaEvent_MapGroupId[entrustEventPrototype.mapAreaGroupId].Add(entrustEventPrototype);
		}
		if (!mTemplateList_GroupByType.ContainsKey(entrustEventPrototype.type))
		{
			mTemplateList_GroupByType[entrustEventPrototype.type] = new List<EntrustEventPrototype>();
		}
		mTemplateList_GroupByType[entrustEventPrototype.type].Add(entrustEventPrototype);
		if (entrustEventPrototype.id >= 200000 && entrustEventPrototype.id < 300000)
		{
			mTemplateList_20WTo30W.Add(entrustEventPrototype);
		}
		if (!mTemplateList_GroupByGroup.ContainsKey(entrustEventPrototype.group))
		{
			mTemplateList_GroupByGroup[entrustEventPrototype.group] = new List<EntrustEventPrototype>();
		}
		mTemplateList_GroupByGroup[entrustEventPrototype.group].Add(entrustEventPrototype);
		if (entrustEventPrototype.showGroup > 0)
		{
			if (!m_ShowGroupEntrustEvent.TryGetValue(entrustEventPrototype.showGroup, out var value))
			{
				value = new List<EntrustEventPrototype>();
				m_ShowGroupEntrustEvent[entrustEventPrototype.showGroup] = value;
			}
			if (!value.Contains(entrustEventPrototype))
			{
				value.Add(entrustEventPrototype);
			}
		}
		entrustEventPrototype.pingJingValue = -1;
		if (entrustEventPrototype.type == 3)
		{
			switch ((RandomNpcEventType)entrustEventPrototype.eventType)
			{
			case RandomNpcEventType.EET_RandomNpcGrowVirtualEventAddAttriNoLimit:
				entrustEventPrototype.pingJingValue = int.Parse(text);
				break;
			case RandomNpcEventType.EET_RandomNpcGrowVirtualEventAddAttriNoLimit_JingJie:
				entrustEventPrototype.pingJingValue = int.Parse(text);
				break;
			}
		}
		if (entrustEventPrototype.pingJingValue == -1)
		{
			entrustEventPrototype.refreshCondition = GameManualData.ParseCondition(text);
		}
	}

	public string GetCustomShowName()
	{
		return Stringlang.GetStr(customShowName);
	}

	public string GetDes()
	{
		return Stringlang.GetStr(description);
	}

	public string GetConsignorName()
	{
		return Stringlang.GetStr(consignorName);
	}

	public void ParseParam(string str)
	{
		eventAcceptAction = default(EntrustEventParam);
		if (eventType == 10)
		{
			string[] array = str.Split("|");
			if (array.Length < 4)
			{
				return;
			}
			eventAcceptAction.targetPos = new TargetPos();
			eventAcceptAction.targetPos.x = float.Parse(array[0]);
			eventAcceptAction.targetPos.y = float.Parse(array[1]);
			eventAcceptAction.targetPos.z = float.Parse(array[2]);
			eventAcceptAction.targetPos.w = float.Parse(array[3]);
			eventAcceptAction.targetPos.scriptId = 0;
			eventAcceptAction.targetPos.dialogId = 0;
			if (array.Length >= 5)
			{
				eventAcceptAction.targetPos.scriptId = int.Parse(array[4]);
			}
			if (array.Length >= 6)
			{
				eventAcceptAction.targetPos.dialogId = int.Parse(array[5]);
			}
			eventAcceptAction.targetPos.key = "";
			for (int i = 0; i < array.Length; i++)
			{
				eventAcceptAction.targetPos.key = eventAcceptAction.targetPos.key + array[i];
				if (i != array.Length - 1)
				{
					eventAcceptAction.targetPos.key += "-";
				}
			}
		}
		else
		{
			switch ((EntrustEventType)eventType)
			{
			case EntrustEventType.EET_ChuanhuaZhiding:
			case EntrustEventType.EET_ChuanhuaChoudi:
			case EntrustEventType.EET_ChuanhuaJieyuan:
			case EntrustEventType.EET_ChuandiWuping:
			case EntrustEventType.EET_ChuandiWupingShuiji:
			case EntrustEventType.EET_Qingjiao:
			case EntrustEventType.EET_Battle:
			case EntrustEventType.EET_Qiecuo:
			case EntrustEventType.EET_UseLiveSkillTime:
			case EntrustEventType.EET_HaveFixedItem:
			case EntrustEventType.EET_HaveRandomItem:
			case EntrustEventType.EET_RandomQuestion:
			case EntrustEventType.EET_Shoushang:
			case EntrustEventType.EET_HaveLootItemGroupItem:
			case EntrustEventType.EET_ChuanHuaSuiJiNPCByLevel:
			case EntrustEventType.EET_HaveRandomItemByLevel:
			case EntrustEventType.EET_ChuandiWupingByLevel:
			case EntrustEventType.EET_ReadRandomBookByLevel:
			case EntrustEventType.EET_QingJiaoByLevel:
			case EntrustEventType.EET_BiDouByLevel:
			case EntrustEventType.EET_ZhiDianByLevel:
			case EntrustEventType.EET_NaQuWuPingByLevel:
			case EntrustEventType.EET_ZhiZuoItemToNpc:
			case EntrustEventType.EET_Qingjiao2:
				eventAcceptAction.paramIntArr = Tools.SplitToIntArray(str, '|');
				break;
			}
			RandomNpcEventType randomNpcEventType = (RandomNpcEventType)eventType;
			if (randomNpcEventType == RandomNpcEventType.EET_RandomNpcGrowVirtualEventAddAttriNoLimit || randomNpcEventType == RandomNpcEventType.EET_RandomNpcGrowVirtualEventAddAttriNoLimit_JingJie)
			{
				eventAcceptAction.paramIntArr = Tools.SplitToIntArray(str, '|');
			}
			if (eventType == 5)
			{
				eventAcceptAction.paramIntArr = Tools.SplitToIntArray(str, '|');
			}
			eventAcceptAction.paramStr = str;
		}
	}

	public static EntrustEventPrototype GetInfoById(long id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static string GetTableName()
	{
		return "entrust_event_prototype";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.name);
				long.TryParse(array[num++], out value.mubiaoDes);
				long.TryParse(array[num++], out value.mubiaoDesCanfinish);
			}
		}
	}

	public void ParseCondition()
	{
		if (!Tools.IsStrAvailable(refreshConditionNew))
		{
			return;
		}
		string[] array = refreshConditionNew.Split("&");
		if (array.Length < 2)
		{
			return;
		}
		m_NewConditionTag = int.Parse(array[0]);
		string[] array2 = array[1].Split(";");
		List<int> list = new List<int>();
		string[] array3 = array2;
		for (int i = 0; i < array3.Length; i++)
		{
			string text = array3[i];
			NewCondDef newCondDef = new NewCondDef();
			newCondDef.m_Negation = text.EndsWith("!");
			if (newCondDef.m_Negation)
			{
				text = text.Substring(0, text.Length - 1);
			}
			string[] array4 = text.Split("|");
			if (array4.Length != 0)
			{
				newCondDef.m_NewConditionType = (NewConditionType)(1 << int.Parse(array4[0]));
				List<string> param = array4.ToList();
				newCondDef.ParseParam(param);
				if (!list.Contains((int)newCondDef.m_NewConditionType))
				{
					list.Add((int)newCondDef.m_NewConditionType);
				}
				m_ActiveConditions.Add(newCondDef);
			}
		}
		m_NewCondCheckType = list.Sum();
	}

	public bool IsNeedCheckActiveCondition(NewConditionType newConditionType)
	{
		if (m_NewCondCheckType > 0)
		{
			return ((uint)m_NewCondCheckType & (uint)newConditionType) != 0;
		}
		return false;
	}

	public bool IsMatchNewCondition()
	{
		bool flag = true;
		foreach (NewCondDef activeCondition in m_ActiveConditions)
		{
			bool flag2 = false;
			try
			{
				flag2 = ConditionPrototype.CheckOneNewCondDef(activeCondition);
			}
			catch (Exception message)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError("EntrustEventPrototype id=" + id + " 配置错误");
				}
				if (Debuger.EnableLog)
				{
					Debuger.LogError(message);
				}
			}
			flag = flag2;
			if (m_NewConditionTag == 1)
			{
				if (flag)
				{
					break;
				}
			}
			else if (m_NewConditionTag == 0 && !flag)
			{
				break;
			}
		}
		return flag;
	}
}
