using System.Collections.Generic;

namespace SweetPotato;

public class JingJie_node
{
	public static Dictionary<int, JingJie_node> mTemplateList = new Dictionary<int, JingJie_node>();

	public Dictionary<int, int> needItemDic = new Dictionary<int, int>();

	public Dictionary<int, int> needYLItemDic = new Dictionary<int, int>();

	public static Dictionary<int, JingJie_node> mNodeGroupLevelOneList = new Dictionary<int, JingJie_node>();

	public List<int> xiLianXinFaQuality = new List<int>();

	public int id;

	public int type;

	public int subType;

	public int nextid;

	public int formulaAttriGuling;

	public int[] strGulingCount;

	public int[] strYongling;

	public int group;

	public int ganglevel;

	public int level;

	public int needXiuWei;

	public int needGanWu;

	public int condJingmai;

	public int condWuZang;

	public string condNeedItem;

	public string condNeedAttri;

	public int condMiji;

	public int nameId;

	public int descId;

	public int successRateMin;

	public int successRateMax;

	public int wordentrygroup;

	public int wordentrycount;

	public int cond1Jingmai;

	public int cond1WuZang;

	public string cond1NeedItem;

	public string cond1NeedAttri;

	public int cond1Miji;

	public string xiLianXinFa;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		JingJie_node jingJie_node = new JingJie_node();
		int num = 0;
		int.TryParse(array[num++], out jingJie_node.id);
		int.TryParse(array[num++], out jingJie_node.type);
		int.TryParse(array[num++], out jingJie_node.subType);
		int.TryParse(array[num++], out jingJie_node.nextid);
		int.TryParse(array[num++], out jingJie_node.formulaAttriGuling);
		jingJie_node.strGulingCount = Tools.SplitToIntArray(array[num++], '|');
		jingJie_node.strYongling = Tools.SplitToIntArray(array[num++], '|');
		int.TryParse(array[num++], out jingJie_node.group);
		int.TryParse(array[num++], out jingJie_node.ganglevel);
		int.TryParse(array[num++], out jingJie_node.level);
		int.TryParse(array[num++], out jingJie_node.needXiuWei);
		int.TryParse(array[num++], out jingJie_node.needGanWu);
		int.TryParse(array[num++], out jingJie_node.condJingmai);
		int.TryParse(array[num++], out jingJie_node.condWuZang);
		jingJie_node.condNeedItem = StringPool.InternZero(array[num++]);
		jingJie_node.condNeedAttri = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out jingJie_node.condMiji);
		if (Tools.IsStrAvailable(jingJie_node.condNeedItem))
		{
			string[] array2 = jingJie_node.condNeedItem.Split('&');
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split('|');
				if (array3.Length == 2)
				{
					int key = int.Parse(array3[0]);
					int value = int.Parse(array3[1]);
					if (!jingJie_node.needItemDic.ContainsKey(key))
					{
						jingJie_node.needItemDic.Add(key, value);
					}
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("激活需要的物品字符串配置格式错误,JingMai_node.Id:{0}", jingJie_node.id);
				}
			}
		}
		int.TryParse(array[num++], out jingJie_node.nameId);
		int.TryParse(array[num++], out jingJie_node.descId);
		int.TryParse(array[num++], out jingJie_node.successRateMin);
		int.TryParse(array[num++], out jingJie_node.successRateMax);
		int.TryParse(array[num++], out jingJie_node.wordentrygroup);
		int.TryParse(array[num++], out jingJie_node.wordentrycount);
		int.TryParse(array[num++], out jingJie_node.cond1Jingmai);
		int.TryParse(array[num++], out jingJie_node.cond1WuZang);
		jingJie_node.cond1NeedItem = StringPool.InternZero(array[num++]);
		jingJie_node.cond1NeedAttri = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out jingJie_node.cond1Miji);
		jingJie_node.xiLianXinFa = StringPool.InternZero(array[num++]);
		if (Tools.IsStrAvailable(jingJie_node.cond1NeedItem))
		{
			string[] array2 = jingJie_node.cond1NeedItem.Split('&');
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array4 = array2[i].Split('|');
				if (array4.Length == 2)
				{
					int key2 = int.Parse(array4[0]);
					int value2 = int.Parse(array4[1]);
					if (!jingJie_node.needYLItemDic.ContainsKey(key2))
					{
						jingJie_node.needYLItemDic.Add(key2, value2);
					}
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("激活需要的物品字符串配置格式错误,JingMai_node.Id:{0}", jingJie_node.id);
				}
			}
		}
		if (Tools.IsStrAvailable(jingJie_node.xiLianXinFa))
		{
			jingJie_node.xiLianXinFaQuality.Clear();
			string[] array2 = jingJie_node.xiLianXinFa.Split("|");
			for (int i = 0; i < array2.Length; i++)
			{
				if (int.TryParse(array2[i], out var result))
				{
					jingJie_node.xiLianXinFaQuality.Add(result);
				}
			}
		}
		mTemplateList[jingJie_node.id] = jingJie_node;
		if (jingJie_node.level == 1 && !mNodeGroupLevelOneList.ContainsKey(jingJie_node.group))
		{
			mNodeGroupLevelOneList.Add(jingJie_node.group, jingJie_node);
		}
	}

	public static JingJie_node GetInfoById(int id, bool mbshowlog = true)
	{
		if (mTemplateList.TryGetValue((short)id, out var value))
		{
			return value;
		}
		if (mbshowlog)
		{
			DebugManager.ExDebugLogErrorFormat("JingJie_node 中 null,id:{0}", id);
		}
		return null;
	}

	public static JingJie_node GetInfoByGangLevel(int jingjieGangLevel)
	{
		JingJie_node result = null;
		foreach (KeyValuePair<int, JingJie_node> mTemplate in mTemplateList)
		{
			if (mTemplate.Value.ganglevel == jingjieGangLevel)
			{
				result = mTemplate.Value;
				break;
			}
		}
		return result;
	}

	public static JingJie_node GetInfoLevelOne(int group)
	{
		if (mNodeGroupLevelOneList.TryGetValue(group, out var value))
		{
			return value;
		}
		return null;
	}

	public static JingJie_node GetInfoByGroup(int group)
	{
		JingJie_node result = null;
		foreach (KeyValuePair<int, JingJie_node> mTemplate in mTemplateList)
		{
			if (mTemplate.Value != null && mTemplate.Value.group == group)
			{
				result = mTemplate.Value;
				break;
			}
		}
		return result;
	}

	public static List<JingJie_node> GetInfoBySubType(int type, int subType)
	{
		List<JingJie_node> list = new List<JingJie_node>();
		foreach (KeyValuePair<int, JingJie_node> mTemplate in mTemplateList)
		{
			if (mTemplate.Value != null && mTemplate.Value.type == type && mTemplate.Value.subType == subType)
			{
				list.Add(mTemplate.Value);
			}
		}
		return list;
	}

	public static Dictionary<AttriType, int> GetAttriDicByGroupId(int id, bool mbRandomMaxVaule = false, bool mbOrder = true)
	{
		JingJie_node infoById = GetInfoById(id);
		if (infoById == null)
		{
			return null;
		}
		return FormulaBaseAttri.GetAttriDicByGroupId(infoById.formulaAttriGuling, byChance: true, infoById.strGulingCount, mbRandomMaxVaule, mbOrder);
	}

	public static string GetNameStr(int id)
	{
		JingJie_node infoById = GetInfoById(id);
		if (infoById == null)
		{
			return null;
		}
		return Stringlang.GetStr(infoById.nameId);
	}

	public static string GetDescStr(int id)
	{
		JingJie_node infoById = GetInfoById(id);
		if (infoById == null)
		{
			return null;
		}
		return Stringlang.GetStr(infoById.descId);
	}

	public static string GetTableName()
	{
		return "jingjie_node";
	}
}
