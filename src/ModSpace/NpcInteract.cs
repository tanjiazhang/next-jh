using System;
using System.Collections.Generic;
using System.Reflection;
using Excalibur;

namespace ModSpace;

public class NpcInteract : UIItemData
{
	public enum INTERACT_GROUP
	{
		[MyEnum(LocalStringType.modreflect_npci_ig_0, 1)]
		JIAO_TAN = 1,
		[MyEnum(LocalStringType.modreflect_npci_ig_1, 2)]
		QING_YI,
		[MyEnum(LocalStringType.modreflect_npci_ig_2, 3)]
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
		[MyEnum(LocalStringType.modreflect_npci_it_0, 7)]
		IT_SHOP,
		IT_PK,
		[MyEnum(LocalStringType.modreflect_npci_it_1, 9)]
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
		[MyEnum(LocalStringType.modreflect_npci_it_2, 27)]
		IT_ROB,
		[MyEnum(LocalStringType.modreflect_npci_it_3, 28)]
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
		IT_NpcJoinMenPai,
		IT_XiaGu,
		IT_Jail,
		IT_LetOff,
		IT_Torture,
		IT_XiuRu,
		IT_KongHe,
		IT_LeSuo,
		IT_ShuoFu,
		[MyEnum(LocalStringType.modreflect_npci_it_4, 77)]
		IT_AddTeam,
		IT_ZhuaBu,
		IT_HuiLu,
		IT_AiMei,
		IT_DaTi,
		IT_TanLunNpc,
		IT_DiHuiNpc,
		IT_TanLunMenPai,
		IT_TanTing,
		[MyEnum(LocalStringType.modreflect_npci_it_5, 86)]
		IT_TiaoZhan,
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

	public static Dictionary<long, NpcInteract> mTemplateList = new Dictionary<long, NpcInteract>();

	public static Dictionary<long, List<NpcInteract>> mTemplateListOfKeyNpcId = new Dictionary<long, List<NpcInteract>>();

	public long id;

	public long npcId;

	public int group;

	[MyCustom(LocalStringType.modreflect_npci_type_name, LocalStringType.None, InputGroupType.None, "", false)]
	public INTERACT_TYPE type = INTERACT_TYPE.IT_ROB;

	public int param0;

	public int param1;

	public int param2;

	public string paramString;

	[MyDataPanel]
	[MyCustom(LocalStringType.modreflect_npci_cond_name, LocalStringType.None, InputGroupType.None, "", false)]
	public ModConditionGroups condition = new ModConditionGroups();

	[MyDataPanel]
	[MyCustom(LocalStringType.modreflect_npci_cond2_name, LocalStringType.None, InputGroupType.None, "", false)]
	public ModConditionGroups condition2 = new ModConditionGroups();

	[MyDataPanel]
	[MyCustom(LocalStringType.modreflect_npci_cond3_name, LocalStringType.None, InputGroupType.None, "", false)]
	public ModConditionGroups condition3 = new ModConditionGroups();

	[MyCustom(LocalStringType.modreflect_npci_des_name, LocalStringType.None, InputGroupType.None, "", false)]
	public string des;

	[MyCustom(LocalStringType.modreflect_npci_sc_name, LocalStringType.None, InputGroupType.YedGroup, "", false)]
	public long script;

	public int param3;

	public string additems;

	public string removeitems;

	public int flag;

	public int param4;

	public int xunwenId;

	public int param5;

	[MyCustom(LocalStringType.modreflect_npci_lock_name, LocalStringType.None, InputGroupType.None, "", false)]
	public string lockDes;

	public static int ModReserveId = 1200000000;

	public int GetGroup()
	{
		if (type == INTERACT_TYPE.IT_ROB || type == INTERACT_TYPE.IT_TATAKAIYI || type == INTERACT_TYPE.IT_AddTeam || type == INTERACT_TYPE.IT_TiaoZhan)
		{
			return 2;
		}
		if (type == INTERACT_TYPE.IT_SHOP)
		{
			return 3;
		}
		if (type == INTERACT_TYPE.IT_SCRIPT)
		{
			return 1;
		}
		return group;
	}

	public static bool IsModReserve(long id)
	{
		return id >= 1200000000;
	}

	public static NpcInteract GetInfoById(long id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static List<NpcInteract> GetNpcInteracts(long npcId)
	{
		mTemplateListOfKeyNpcId.TryGetValue(npcId, out var value);
		return value;
	}

	public static void CreateByNpcPrototytpe(NpcPrototype npcProto)
	{
		foreach (NpcInteract interact in npcProto.interacts)
		{
			interact.id = ++ModReserveId;
			interact.npcId = npcProto.id;
			if (!mTemplateListOfKeyNpcId.TryGetValue(npcProto.id, out var value))
			{
				value = new List<NpcInteract>();
				mTemplateListOfKeyNpcId.Add(npcProto.id, value);
			}
			value.Add(interact);
			mTemplateList.Add(interact.id, interact);
		}
	}

	public string ToStringDB()
	{
		group = GetGroup();
		return string.Join("#", id, npcId, group, (int)type, param0, param1, param2, paramString, condition.ToStringDB(), condition2.ToStringDB(), des, script, param3, additems, removeitems, flag, param4, condition3.ToStringDB(), param5, lockDes) + "#";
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
		if (mod == 0)
		{
			num++;
		}
		npcInteract.paramString = array[num++];
		npcInteract.condition.ParseCondition(array[num++]);
		npcInteract.condition2.ParseCondition(array[num++]);
		if (mod == 0)
		{
			num++;
		}
		npcInteract.des = array[num++];
		long.TryParse(array[num++], out npcInteract.script);
		int.TryParse(array[num++], out npcInteract.param3);
		npcInteract.additems = array[num++];
		npcInteract.removeitems = array[num++];
		int.TryParse(array[num++], out npcInteract.flag);
		int.TryParse(array[num++], out npcInteract.param4);
		npcInteract.condition3.ParseCondition(array[num++]);
		int.TryParse(array[num++], out npcInteract.param5);
		npcInteract.lockDes = array[num++];
		mTemplateList[npcInteract.id] = npcInteract;
		if (npcInteract.npcId > 1)
		{
			if (!mTemplateListOfKeyNpcId.ContainsKey(npcInteract.npcId))
			{
				mTemplateListOfKeyNpcId[npcInteract.npcId] = new List<NpcInteract>();
			}
			mTemplateListOfKeyNpcId[npcInteract.npcId].Add(npcInteract);
		}
		ModReserveId = Math.Max((int)npcInteract.id, ModReserveId);
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static string GetTableName()
	{
		return "npc_interact";
	}

	public override long GetId()
	{
		return id;
	}

	public override string GetName()
	{
		MemberInfo[] members = type.GetType().GetMembers();
		for (int i = 0; i < members.Length; i++)
		{
			MyEnumAttribute customAttribute = members[i].GetCustomAttribute<MyEnumAttribute>();
			if (customAttribute != null && customAttribute.Value == (int)type)
			{
				return Singleton<LocalMgr>.Instance.GetStr((int)customAttribute.Name);
			}
		}
		return type.ToString();
	}

	public static void ClearData()
	{
		ModReserveId = 1200000000;
		mTemplateList.Clear();
		mTemplateListOfKeyNpcId.Clear();
	}
}
