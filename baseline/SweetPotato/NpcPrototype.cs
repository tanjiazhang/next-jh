using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Profiling;
using UnityEngine;

namespace SweetPotato;

public class NpcPrototype : IEquatable<NpcPrototype>
{
	public enum NPC_TYPE
	{
		NT_LOCAL,
		NT_GLOBAL,
		NT_TEMPLATE,
		NT_RANDOM,
		NT_RANDOM_ORDER,
		NT_RANDOM_NOJUEDOU
	}

	public enum NPC_SUB_TYPE
	{
		NST_NPC = 0,
		NST_NPCQUEST = 1,
		NST_FUCTION = 2,
		NST_FISH_POINT = 3,
		NST_MINE = 5,
		NST_TREASURE_BOX = 6,
		NST_ARCHITECTURE = 7,
		NST_XUANSHANGBANG = 8,
		NST_XIULIANDIAN = 9,
		NST_TUFEIWODIAN = 10,
		NST_XIULIANDIAN_N = 11,
		NST_DEMOLISH = 12,
		NST_JustDoChat = 13,
		NST_FuBen = 14,
		NST_SCENE = 15,
		NST_DaZuo = 16,
		NST_Jail = 17,
		NST_ChuShi_Group = 18,
		NST_Build = 19,
		NST_RANDOM_START = 100,
		NST_RANDOM_JIAOHU = 100,
		NST_RANDOM_MENPAI = 101,
		NST_RANDOM_WANJIA = 102,
		NST_RANDOM_GUDING = 103,
		NST_RANDOM_ORDER_FIGHT = 104,
		NST_RANDOM_GUDING_NOGROW = 105,
		NST_RANDOM_END = 110,
		NST_MENPAI = 200,
		NST_MENPAI_GONGNENG = 201,
		NST_SPECIALSHOP = 250,
		NST_TELEPORT = 300
	}

	public enum NPC_ATTRI
	{
		NA_SHANGREN = 1,
		NA_CANBE_ATTACK = 2,
		NA_NO_INTERACT_SHOW_NAME_CANFIGHT = 4,
		NA_NOTRANDOMNPC_RANDOM_SPELL = 8,
		NA_BOSS = 0x10,
		NA_NO_INTERACT = 0x20,
		NA_JINGYING = 0x40,
		NA_SYSTEM = 0x80,
		NA_ENVIRONMENT = 0x100,
		NA_NOT_SHOW_EFFECT = 0x200,
		NA_CaoYao = 0x400,
		NA_KuangShi = 0x800,
		NA_Patrol = 0x1000
	}

	public enum NPC_RELATION_FILTER
	{
		NRF_FATHER = 1,
		NRF_MOTHER = 2,
		NRF_SON = 4,
		NRF_DAUGHTER = 8,
		NRF_SHIFU = 0x10,
		NRF_TUDI = 0x20,
		NRF_BROTHER = 0x40,
		NRF_SISTER = 0x80,
		NRF_ENEMY = 0x100,
		NRF_FRIEND = 0x200
	}

	public static Dictionary<long, NpcPrototype> mTemplateList = new Dictionary<long, NpcPrototype>();

	public static HashSet<NpcPrototype> m_ChuShiGroup = new HashSet<NpcPrototype>();

	public static Dictionary<long, int[]> m_MenPaiNpcDict = new Dictionary<long, int[]>();

	public long id;

	public long nameId;

	public long titleId;

	public long shopID;

	public long lootGroupValue;

	public long bagValue;

	public float x;

	public float y;

	public float z;

	public float o;

	public float scale;

	public int chatScript;

	public int miscValue;

	public int aiScript;

	public int introduceId;

	public int baseId;

	public int npcAttribute;

	public int miscValue2;

	public int shopInitMoney;

	public NPC_TYPE NpcType;

	public NPC_SUB_TYPE NpcSubType;

	public int[] popoId;

	public int[] equipValue;

	public int[] sectGenreValue;

	public int[] talentValue;

	public int[] stuntValue;

	public int[] menpaitalentValue;

	public int[] menpaiinfo;

	public bool checkPos;

	public string defaultAnim;

	public string bubblegroupid;

	public sbyte mapId;

	public sbyte isactive;

	public sbyte miscValue3;

	public sbyte characterlineFlag;

	public static DataMgr.ConditionCheck IsModReserve = (long id) => id >= 1000000;

	public static DataStructLoadFunc loadFunc = new DataStructLoadFunc(CreateFromCsvRow, preLoad);

	private static readonly ProfilerMarker sGetlootGroupIds = new ProfilerMarker("NpcPrototype.GetlootGroupIds");

	public int ModId => DataMgr.GetModId(id);

	public static void ClearData()
	{
		List<NpcPrototype> list = new List<NpcPrototype>();
		foreach (KeyValuePair<long, NpcPrototype> mTemplate in mTemplateList)
		{
			if (IsModReserve(mTemplate.Key))
			{
				list.Add(mTemplate.Value);
			}
		}
		DataMgr.Clear(typeof(NpcPrototype));
		foreach (NpcPrototype item in list)
		{
			AddPrototype(item);
		}
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as NpcPrototype);
	}

	public bool Equals(NpcPrototype other)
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

	public static NpcPrototype GetInfoById(long id, bool mbShowLog = true)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		if (mbShowLog && Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("NpcPrototype==null,id:{0}", id);
		}
		return null;
	}

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		NpcPrototype npcPrototype = new NpcPrototype();
		int num = 0;
		long.TryParse(array[num++], out npcPrototype.id);
		num++;
		long.TryParse(array[num++], out npcPrototype.nameId);
		long.TryParse(array[num++], out npcPrototype.titleId);
		DataMgr.ConditionMakeInt64(modId, ref npcPrototype.nameId, Stringlang.IsModReserve);
		DataMgr.ConditionMakeInt64(modId, ref npcPrototype.titleId, Stringlang.IsModReserve);
		Enum.TryParse<NPC_TYPE>(array[num++], out npcPrototype.NpcType);
		Enum.TryParse<NPC_SUB_TYPE>(array[num++], out npcPrototype.NpcSubType);
		long.TryParse(array[num++], out npcPrototype.shopID);
		DataMgr.ConditionMakeInt64(modId, ref npcPrototype.shopID, ShopProto.IsModGroupReserve);
		npcPrototype.popoId = Tools.SplitToIntArray(array[num++], '&');
		int.TryParse(array[num++], out npcPrototype.chatScript);
		int.TryParse(array[num++], out npcPrototype.miscValue);
		long.TryParse(array[num++], out npcPrototype.lootGroupValue);
		DataMgr.ConditionMakeInt64(modId, ref npcPrototype.lootGroupValue, Loot_items.IsModGroupReserve);
		sbyte.TryParse(array[num++], out npcPrototype.mapId);
		float.TryParse(array[num++], out npcPrototype.x);
		float.TryParse(array[num++], out npcPrototype.y);
		float.TryParse(array[num++], out npcPrototype.z);
		float.TryParse(array[num++], out npcPrototype.o);
		sbyte.TryParse(array[num++], out npcPrototype.isactive);
		int.TryParse(array[num++], out npcPrototype.aiScript);
		int.TryParse(array[num++], out npcPrototype.introduceId);
		string text = StringPool.InternZero(array[num++]);
		npcPrototype.defaultAnim = ((text == "0") ? "" : text);
		long.TryParse(array[num++], out npcPrototype.bagValue);
		DataMgr.ConditionMakeInt64(modId, ref npcPrototype.bagValue, Loot_items.IsModGroupReserve);
		string equip = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out var result);
		if (result != 0)
		{
			npcPrototype.scale = (float)result / 100f;
		}
		else
		{
			npcPrototype.scale = 1f;
		}
		num++;
		npcPrototype.sectGenreValue = Tools.SplitToIntArray(array[num++], '|');
		int.TryParse(array[num++], out npcPrototype.baseId);
		int.TryParse(array[num++], out npcPrototype.npcAttribute);
		int.TryParse(array[num++], out npcPrototype.miscValue2);
		sbyte.TryParse(array[num++], out npcPrototype.miscValue3);
		npcPrototype.bubblegroupid = StringPool.InternZero(array[num++]);
		npcPrototype.talentValue = Tools.SplitToIntArray(array[num++], '|');
		npcPrototype.stuntValue = Tools.SplitToIntArray(array[num++], '|');
		int.TryParse(array[num++], out npcPrototype.shopInitMoney);
		npcPrototype.menpaitalentValue = Tools.SplitToIntArray(array[num++], '|');
		string text2 = StringPool.InternZero(array[num++]);
		npcPrototype.characterlineFlag = 0;
		string[] array2 = text2.Split("|");
		foreach (string s in array2)
		{
			sbyte result2 = 0;
			if (sbyte.TryParse(s, out result2))
			{
				npcPrototype.characterlineFlag |= result2;
			}
		}
		if (AppGame.Instance.stripCharacterLineData && npcPrototype.characterlineFlag != 0 && (npcPrototype.characterlineFlag & WorldManager.Instance.GetCharacterLine()) == 0)
		{
			return;
		}
		npcPrototype.menpaiinfo = Tools.SplitToIntArray(array[num++], '|');
		if (npcPrototype.menpaiinfo != null && !m_MenPaiNpcDict.ContainsKey(npcPrototype.id))
		{
			m_MenPaiNpcDict[npcPrototype.id] = npcPrototype.menpaiinfo;
		}
		npcPrototype.ParseEquip(equip);
		if (npcPrototype.sectGenreValue != null)
		{
			_ = npcPrototype.sectGenreValue[0];
			if (npcPrototype.sectGenreValue.Length == 2)
			{
				int num2 = npcPrototype.sectGenreValue[1];
				if (num2 != 0 && MenPaiRdm.GetInfoById(num2) == null && Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("NpcPrototype.id:{0}中sectGenreId中配置的流派错误", npcPrototype.id);
				}
			}
		}
		if (npcPrototype.npcAttribute != 0 && npcPrototype.NpcSubType == NPC_SUB_TYPE.NST_RANDOM_ORDER_FIGHT && !Tools.HasAttribute(npcPrototype.npcAttribute, 32) && Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("NpcPrototype.id:{0}中强行配置的随机战斗Npc需要配制成不能交互NA_NO_INTERACT", npcPrototype.id);
		}
		num++;
		if (num < array.Length && int.TryParse(array[num++], out var result3))
		{
			npcPrototype.checkPos = result3 == 1;
		}
		DataMgr.ConditionMakeInt64(modId, ref npcPrototype.id, IsModReserve);
		AddPrototype(npcPrototype);
	}

	public int GetSectId()
	{
		if (sectGenreValue != null && sectGenreValue.Length != 0)
		{
			return sectGenreValue[0];
		}
		return 0;
	}

	public static void AddPrototype(NpcPrototype item)
	{
		mTemplateList[item.id] = item;
		int num = 0;
		if (item.sectGenreValue != null)
		{
			num = item.sectGenreValue[0];
		}
		if (item.NpcSubType == NPC_SUB_TYPE.NST_MENPAI && num != 0 && !SectSystem.m_SectNpc.ContainsKey(num))
		{
			SectSystem.m_SectNpc.Add(num, item.id);
		}
		if (item.NpcSubType == NPC_SUB_TYPE.NST_ChuShi_Group)
		{
			m_ChuShiGroup.Add(item);
		}
	}

	public static void preLoad(int allCnt)
	{
		DataMgr.EnsureCapacityictionary(ref mTemplateList, allCnt);
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	private void ParseEquip(string equip)
	{
		if (!Tools.IsStrAvailable(equip))
		{
			return;
		}
		string src = null;
		string[] array = equip.Split('$');
		if (array.Length > 1)
		{
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('^');
				if (array2.Length == 2 && int.TryParse(array2[0], out var result) && result == WorldManager.Instance.m_CharacterLine)
				{
					src = array2[1];
					break;
				}
			}
		}
		else
		{
			src = equip;
		}
		equipValue = Tools.SplitToIntArray(src, '|');
	}

	public static int GetGuid()
	{
		return 0;
	}

	public static List<long> GetlootGroupIds(long npcProId)
	{
		using (sGetlootGroupIds.Auto())
		{
			List<long> list = new List<long>();
			NpcPrototype infoById = GetInfoById(npcProId);
			if (infoById != null && infoById.lootGroupValue != 0L)
			{
				list.Add(infoById.lootGroupValue);
				list.Add(20001L);
			}
			return list;
		}
	}

	public static Vector3 GetTeleportPos(int guid)
	{
		NpcPrototype infoById = GetInfoById(guid);
		if (infoById != null)
		{
			return new Vector3(infoById.x, infoById.y, infoById.z);
		}
		return PlayerController.Instance.Position;
	}

	public static NpcPrototype GetInfoByModelId(int modelid)
	{
		foreach (KeyValuePair<long, NpcPrototype> mTemplate in mTemplateList)
		{
			if (!NpcPrototypeBase.mTemplateList.ContainsKey(mTemplate.Value.baseId))
			{
				if (Debuger.EnableLog)
				{
					Debuger.Log(mTemplate.Key + "npc找不到model");
				}
			}
			else if (NpcPrototypeBase.mTemplateList[mTemplate.Value.baseId].modelid == modelid)
			{
				return mTemplate.Value;
			}
		}
		return null;
	}

	public static void ClearModData()
	{
		DataMgr.ForeachClearDictionary(mTemplateList);
	}

	public static string GetTableName()
	{
		return string.Format("{0}{1}", "npc_prototype", AppGame.Instance.IsDangMoJiangHu ? "_dangmojianghu" : "");
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var _);
			num++;
		}
	}

	public static string GetHireCost(int npcId)
	{
		return "";
	}

	public static string GetNameStr(long npcId)
	{
		NpcPrototype infoById = GetInfoById(npcId);
		if (infoById != null)
		{
			return Stringlang.GetStr(infoById.nameId);
		}
		return "";
	}

	public static string GetTitleStr(NpcPrototype npcProto)
	{
		if (npcProto != null)
		{
			return Stringlang.GetStr(npcProto.titleId);
		}
		return null;
	}

	public static string GetNameAndPos(long npcId)
	{
		if (npcId <= 0)
		{
			return "";
		}
		NpcPrototype infoById = GetInfoById(npcId);
		if (infoById != null)
		{
			string str = Stringlang.GetStr(infoById.nameId);
			return str + "(" + (int)infoById.x + ", " + (int)infoById.z + ")";
		}
		return "";
	}

	public bool IsBoss()
	{
		if ((npcAttribute & 0x10) != 0)
		{
			return true;
		}
		return false;
	}

	public bool IsJingYing()
	{
		if ((npcAttribute & 0x40) != 0)
		{
			return true;
		}
		return false;
	}

	public static long RandomChuShiNpc()
	{
		if (m_ChuShiGroup.Count > 0)
		{
			return m_ChuShiGroup.ElementAt(UnityEngine.Random.Range(0, m_ChuShiGroup.Count)).id;
		}
		return 0L;
	}
}
