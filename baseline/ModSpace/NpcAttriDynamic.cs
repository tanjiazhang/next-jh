using System;
using System.Collections.Generic;
using System.Linq;

namespace ModSpace;

public class NpcAttriDynamic : UIItemData
{
	public class JingMailData
	{
		public JingMaiDataType jingmaiType = JingMaiDataType.RandomJingMaiTiao;

		public List<int> jingmaiValue = new List<int>();

		public string ToStringDB()
		{
			if (jingmaiValue.Count == 0)
			{
				return "";
			}
			string arg = string.Join("&", jingmaiValue);
			return $"{(int)jingmaiType}|{arg}";
		}

		public void FromStringDB(string target)
		{
			if (Tools.IsStrAvailable(target))
			{
				string[] array = target.Split('|');
				if (array.Length == 2)
				{
					new JingMailData();
					int result = 0;
					int.TryParse(array[0], out result);
					jingmaiType = (JingMaiDataType)result;
					jingmaiValue = Tools.SplitToIntArray(array[1], '&').ToList();
				}
			}
		}
	}

	public enum JingMaiDataType
	{
		RandomJingMaiTiao = 1,
		JingMaiTiao,
		JingMaiNode
	}

	public static Dictionary<long, NpcAttriDynamic> mTemplateList = new Dictionary<long, NpcAttriDynamic>();

	[MyCustom(LocalStringType.modreflect_npcad_id_name, LocalStringType.None, InputGroupType.None, "", false)]
	public long id;

	public long npcProtoId;

	public short menpaiId;

	public sbyte liupai;

	public sbyte jingjielevel;

	[MyCustom(LocalStringType.modreflect_npcad_d_name, LocalStringType.None, InputGroupType.None, "", false)]
	public int dynamicInt = 10000;

	[MyIntRange(1, 13)]
	[MyCustom(LocalStringType.modreflect_npcad_att_name, LocalStringType.None, InputGroupType.None, "", false)]
	public int attrrijingjie = 1;

	public JingMailData jingmaiNormal = new JingMailData();

	public JingMailData jingmaiWuZang = new JingMailData();

	[MyCustom(LocalStringType.modreflect_npcad_ex_name, LocalStringType.None, InputGroupType.None, "", false)]
	public List<KeyValuePair> extral = new List<KeyValuePair>();

	public sbyte characterlineFlag;

	public static int ModReserveId = 2000000;

	public static string GetTableName()
	{
		return "npc_attri_dynamic";
	}

	public static bool IsModReserve(long id)
	{
		return id >= 2000000;
	}

	public static NpcAttriDynamic GetInfo(long id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("NpcAttriDynamic中id是null:{0}", id);
		}
		return null;
	}

	public static List<NpcAttriDynamic> GetNpcAttris(long npcId)
	{
		List<NpcAttriDynamic> list = new List<NpcAttriDynamic>();
		foreach (KeyValuePair<long, NpcAttriDynamic> mTemplate in mTemplateList)
		{
			if (mTemplate.Value.npcProtoId == npcId)
			{
				list.Add(mTemplate.Value);
			}
		}
		return list;
	}

	public static void CreateByNpcPrototytpe(NpcPrototype npc)
	{
		foreach (NpcAttriDynamic npcattri in npc.npcattris)
		{
			npcattri.id = ++ModReserveId;
			npcattri.npcProtoId = npc.id;
			mTemplateList.Add(npcattri.id, npcattri);
		}
	}

	public static void ClearData()
	{
		ModReserveId = 2000000;
		mTemplateList.Clear();
	}

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		NpcAttriDynamic npcAttriDynamic = new NpcAttriDynamic();
		int num = 0;
		long.TryParse(array[num++], out npcAttriDynamic.id);
		long.TryParse(array[num++], out npcAttriDynamic.npcProtoId);
		short.TryParse(array[num++], out npcAttriDynamic.menpaiId);
		sbyte.TryParse(array[num++], out npcAttriDynamic.liupai);
		sbyte.TryParse(array[num++], out npcAttriDynamic.jingjielevel);
		int.TryParse(array[num++], out npcAttriDynamic.dynamicInt);
		int.TryParse(array[num++], out npcAttriDynamic.attrrijingjie);
		npcAttriDynamic.jingmaiNormal = ParseJingmai(array[num++]);
		npcAttriDynamic.jingmaiWuZang = ParseJingmai(array[num++]);
		npcAttriDynamic.extral = ParseExtral(array[num++]);
		string obj = array[num++];
		npcAttriDynamic.characterlineFlag = 0;
		string[] array2 = obj.Split("|");
		foreach (string s in array2)
		{
			sbyte result = 0;
			if (sbyte.TryParse(s, out result))
			{
				npcAttriDynamic.characterlineFlag |= result;
			}
		}
		mTemplateList[npcAttriDynamic.id] = npcAttriDynamic;
		_ = npcAttriDynamic.npcProtoId;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	private static JingMailData ParseJingmai(string target)
	{
		if (Tools.IsStrAvailable(target))
		{
			string[] array = target.Split('|');
			if (array != null && array.Length == 2)
			{
				JingMailData jingMailData = new JingMailData();
				int result = 0;
				int.TryParse(array[0], out result);
				jingMailData.jingmaiType = (JingMaiDataType)result;
				jingMailData.jingmaiValue = Tools.SplitToIntArray(array[1], '&').ToList();
				return jingMailData;
			}
		}
		return new JingMailData();
	}

	public static List<KeyValuePair> ParseExtral(string target)
	{
		if (Tools.IsStrAvailable(target))
		{
			string[] array = target.Split('&');
			if (array.Length != 0)
			{
				KeyValuePair[] array2 = new KeyValuePair[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					string[] array3 = array[i].Split("|");
					KeyValuePair keyValuePair = new KeyValuePair();
					Enum.TryParse<AttriType>(array3[0], out keyValuePair.key);
					int.TryParse(array3[1], out keyValuePair.value);
					array2[i] = keyValuePair;
				}
				return array2.ToList();
			}
		}
		return new List<KeyValuePair>();
	}

	public string ToStringDB()
	{
		jingmaiNormal.jingmaiValue.Clear();
		jingmaiNormal.jingmaiValue.Add(Math.Min(attrrijingjie, 8));
		jingmaiWuZang.jingmaiValue.Clear();
		if (attrrijingjie > 8)
		{
			jingmaiWuZang.jingmaiValue.Add(attrrijingjie - 8);
		}
		List<string> list = new List<string>();
		foreach (KeyValuePair item in extral)
		{
			list.Add(item.ToStringDB());
		}
		string text = string.Join("&", list.ToArray());
		return string.Join("#", id, npcProtoId, menpaiId, liupai, jingjielevel, dynamicInt, attrrijingjie, jingmaiNormal.ToStringDB(), jingmaiWuZang.ToStringDB(), text, "");
	}

	public override long GetId()
	{
		return id;
	}

	public override string GetName()
	{
		return "角色属性";
	}
}
