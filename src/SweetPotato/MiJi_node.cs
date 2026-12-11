using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class MiJi_node
{
	public static Dictionary<long, MiJi_node> mTemplateList = new Dictionary<long, MiJi_node>();

	public static Dictionary<long, MiJi_node> mNodeGroupLevelOneList = new Dictionary<long, MiJi_node>();

	public Dictionary<long, int> needItemDic = new Dictionary<long, int>();

	public Dictionary<long, int> needItemDicXiLian = new Dictionary<long, int>();

	public long id;

	public int nextid;

	public int type;

	public string tiaoxiValue;

	public string tejiValue;

	public long groupId;

	public int level;

	public int nameId;

	public int desId;

	public int mbActive;

	private int needGanWu;

	private string needItem;

	public string strShowCondition;

	public string activeJingJieCondition;

	public string activeJingMaiCondtion;

	public string activeWuZangCondtion;

	public string strActiveCondition;

	public int needGanWuXiLian;

	public string needItemXiLian;

	public string strActiveConditionXiLian;

	public long[] wordentryGroups;

	public string valueXinfaNode;

	public int[] controlPianXiang;

	public static DataMgr.ConditionCheck IsModReserve = (long id) => id >= 20000000;

	public int ModId => DataMgr.GetModId(id);

	public static bool IsOrignalForceActiveNode(long id)
	{
		MiJi_node infoById = GetInfoById(id);
		if (infoById == null)
		{
			return false;
		}
		GetInfoLevelOne(infoById.groupId);
		return false;
	}

	private static MiJi_node GetNodeByGroupAndLevel(int group, int level)
	{
		MiJi_node result = null;
		foreach (MiJi_node value in mTemplateList.Values)
		{
			if (value.groupId == group && value.level == level)
			{
				result = value;
				break;
			}
		}
		return result;
	}

	public static void ClearModData()
	{
		DataMgr.ForeachClearDictionary(mTemplateList);
		DataMgr.ForeachClearDictionary(mNodeGroupLevelOneList);
	}

	public static MiJi_node GetInfoById(long id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		if (id != 0L && id != -1)
		{
			DebugManager.ExDebugLogErrorFormat("Talent_node 中 null,id:{0}", id);
		}
		return null;
	}

	public static int GetUpNodeNeedGanWu(long id, bool mbCalConsumeReduce = true)
	{
		int num = 0;
		MiJi_node infoById = GetInfoById(id);
		if (infoById != null)
		{
			int value = -infoById.needGanWu;
			if (mbCalConsumeReduce)
			{
				WorldManager.Instance.m_PlayerEntity.m_UnitController.GetAttriConsumeReduceRand(70, ref value);
			}
			int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.ShuFa, reCal: false);
			int num2 = Mathf.RoundToInt(10000f * WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.ReduceWuXueXiuLianGanWu, attriResult));
			num = (int)((float)value * (1f - (float)num2 / 10000f));
		}
		return -num;
	}

	public static int GetXiLianNeedGanWu(long id, bool mbCalConsumeReduce = true)
	{
		int num = 0;
		MiJi_node infoById = GetInfoById(id);
		if (infoById != null)
		{
			int value = -infoById.needGanWuXiLian;
			if (mbCalConsumeReduce)
			{
				WorldManager.Instance.m_PlayerEntity.m_UnitController.GetAttriConsumeReduceRand(70, ref value);
			}
			num = value;
		}
		return -num;
	}

	public static MiJi_node GetInfoLevelOne(long group)
	{
		if (mNodeGroupLevelOneList.TryGetValue(group, out var value))
		{
			return value;
		}
		return null;
	}

	public static string GetNameStr(long id)
	{
		string result = "";
		MiJi_node infoById = GetInfoById(id);
		if (infoById != null)
		{
			result = Stringlang.GetStr(infoById.nameId);
		}
		return result;
	}

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		MiJi_node miJi_node = new MiJi_node();
		int num = 0;
		long.TryParse(array[num++], out miJi_node.id);
		int.TryParse(array[num++], out miJi_node.nextid);
		int.TryParse(array[num++], out miJi_node.type);
		miJi_node.tiaoxiValue = StringPool.InternZero(array[num++]);
		miJi_node.tejiValue = StringPool.InternZero(array[num++]);
		long.TryParse(array[num++], out miJi_node.groupId);
		int.TryParse(array[num++], out miJi_node.level);
		int.TryParse(array[num++], out miJi_node.nameId);
		int.TryParse(array[num++], out miJi_node.desId);
		int result = 0;
		int.TryParse(array[num++], out result);
		miJi_node.mbActive = (byte)((result != 0) ? 1 : 0);
		int.TryParse(array[num++], out miJi_node.needGanWu);
		miJi_node.needItem = StringPool.InternZero(array[num++]);
		if (Tools.IsStrAvailable(miJi_node.needItem))
		{
			string[] array2 = miJi_node.needItem.Split('&');
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split('|');
				if (array3.Length == 2)
				{
					int num2 = int.Parse(array3[0]);
					int value = int.Parse(array3[1]);
					if (!miJi_node.needItemDic.ContainsKey(num2))
					{
						miJi_node.needItemDic.Add(num2, value);
					}
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("激活需要的物品字符串配置格式错误,MiJi_node.Id:{0}", miJi_node.id);
				}
			}
		}
		miJi_node.strShowCondition = StringPool.InternZero(array[num++]);
		miJi_node.activeJingJieCondition = StringPool.InternZero(array[num++]);
		miJi_node.activeJingMaiCondtion = StringPool.InternZero(array[num++]);
		miJi_node.activeWuZangCondtion = StringPool.InternZero(array[num++]);
		miJi_node.strActiveCondition = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out miJi_node.needGanWuXiLian);
		miJi_node.needItemXiLian = StringPool.InternZero(array[num++]);
		if (Tools.IsStrAvailable(miJi_node.needItemXiLian))
		{
			string[] array2 = miJi_node.needItemXiLian.Split('&');
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array4 = array2[i].Split('|');
				if (array4.Length == 2)
				{
					int num3 = int.Parse(array4[0]);
					int value2 = int.Parse(array4[1]);
					if (!miJi_node.needItemDicXiLian.ContainsKey(num3))
					{
						miJi_node.needItemDicXiLian.Add(num3, value2);
					}
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("洗练需要的物品字符串配置格式错误,MiJi_node.Id:{0}", miJi_node.id);
				}
			}
		}
		miJi_node.strActiveConditionXiLian = StringPool.InternZero(array[num++]);
		miJi_node.wordentryGroups = Tools.SplitToInt64Array(array[num++], '&');
		if (miJi_node.wordentryGroups != null)
		{
			for (int j = 0; j < miJi_node.wordentryGroups.Length; j++)
			{
				long num4 = miJi_node.wordentryGroups[j];
				if (WordEntry.IsModReserveGroup(num4))
				{
					DataMgr.MakeInt64(modId, ref num4);
				}
				miJi_node.wordentryGroups[j] = num4;
			}
		}
		miJi_node.valueXinfaNode = StringPool.InternZero(array[num++]);
		miJi_node.controlPianXiang = Tools.SplitToIntArray(array[num++], '|');
		DataMgr.ConditionMakeInt64(modId, ref miJi_node.id, IsModReserve);
		DataMgr.ConditionMakeInt64(modId, ref miJi_node.groupId, MiJi_graph.IsModReserve);
		mTemplateList[miJi_node.id] = miJi_node;
		if (miJi_node.level == 1 && !mNodeGroupLevelOneList.ContainsKey(miJi_node.groupId))
		{
			mNodeGroupLevelOneList.Add(miJi_node.groupId, miJi_node);
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static Dictionary<int, List<int>> GetSpellEffectIdDir(long id, MiJiBuffType miJiBuffType)
	{
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		MiJi_node infoById = GetInfoById(id);
		if (infoById != null)
		{
			string text = "";
			switch (miJiBuffType)
			{
			case MiJiBuffType.TiaoXi:
				text = infoById.tiaoxiValue;
				break;
			case MiJiBuffType.TeJi:
				text = infoById.tejiValue;
				break;
			}
			if (Tools.IsStrAvailable(text))
			{
				string[] array = text.Split('|');
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split('&');
					if (array2.Length == 2)
					{
						int key = int.Parse(array2[0]);
						int item = int.Parse(array2[1]);
						if (!dictionary.ContainsKey(key))
						{
							dictionary.Add(key, new List<int>());
						}
						dictionary[key].Add(item);
					}
					else if (array2.Length == 1)
					{
						int key2 = int.Parse(array2[0]);
						int item2 = 0;
						if (!dictionary.ContainsKey(key2))
						{
							dictionary.Add(key2, new List<int>());
						}
						dictionary[key2].Add(item2);
					}
				}
			}
		}
		return dictionary;
	}

	public static List<int> GetSpellEffectIdList(long id, MiJiBuffType miJiBuffType)
	{
		List<int> list = new List<int>();
		MiJi_node infoById = GetInfoById(id);
		if (infoById != null)
		{
			string text = "";
			switch (miJiBuffType)
			{
			case MiJiBuffType.TiaoXi:
				text = infoById.tiaoxiValue;
				break;
			case MiJiBuffType.TeJi:
				text = infoById.tejiValue;
				break;
			}
			if (Tools.IsStrAvailable(text))
			{
				string[] array = text.Split('|');
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split('&');
					if (array2.Length == 2)
					{
						list.Add(int.Parse(array2[0]));
					}
					else if (array2.Length == 1)
					{
						list.Add(int.Parse(array2[0]));
					}
				}
			}
		}
		return list;
	}

	public static List<int> GetSpellXinfaEffectIdList(int id)
	{
		List<int> list = new List<int>();
		MiJi_node infoById = GetInfoById(id);
		if (infoById != null && Tools.IsStrAvailable(infoById.valueXinfaNode))
		{
			string[] array = infoById.valueXinfaNode.Split('|');
			foreach (string s in array)
			{
				list.Add(int.Parse(s));
			}
		}
		return list;
	}

	public static string GetTableName()
	{
		return string.Format("{0}{1}", "miji_node", AppGame.Instance.IsXiaNeJianHu ? "_xianejianghu" : (AppGame.Instance.IsZhenShiJiangHu ? "_zhenshijianghu" : ""));
	}
}
