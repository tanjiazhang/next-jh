using System.Collections.Generic;

namespace SweetPotato;

public class LianZhao_node
{
	public static Dictionary<int, LianZhao_node> mTemplateList = new Dictionary<int, LianZhao_node>();

	public Dictionary<int, int> needActiveItemDic = new Dictionary<int, int>();

	public static Dictionary<int, LianZhao_node> mNodeGroupLevelOneList = new Dictionary<int, LianZhao_node>();

	public int id;

	public int nextid;

	public int type;

	public int taoluType;

	public int groupId;

	public int level;

	public string icon;

	public int nameId;

	public int desId;

	public int neigongValue;

	public int waigongValue;

	public int rangeDescId;

	public int needActiveGanWu;

	private string needActiveItem;

	public AnswerConditions[] strActiveCondition;

	public int formulaAttri;

	public int wordentrygroup;

	public int wordentrycount;

	public int xiulianrate;

	public AnswerConditions[] strXiuLianCondition;

	public int needXiulianGanWu;

	public int skillId;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		LianZhao_node lianZhao_node = new LianZhao_node();
		int num = 0;
		int.TryParse(array[num++], out lianZhao_node.id);
		int.TryParse(array[num++], out lianZhao_node.nextid);
		int.TryParse(array[num++], out lianZhao_node.type);
		int.TryParse(array[num++], out lianZhao_node.taoluType);
		int.TryParse(array[num++], out lianZhao_node.groupId);
		int.TryParse(array[num++], out lianZhao_node.level);
		lianZhao_node.icon = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out lianZhao_node.nameId);
		int.TryParse(array[num++], out lianZhao_node.desId);
		int.TryParse(array[num++], out lianZhao_node.neigongValue);
		int.TryParse(array[num++], out lianZhao_node.waigongValue);
		int.TryParse(array[num++], out lianZhao_node.rangeDescId);
		int.TryParse(array[num++], out lianZhao_node.needActiveGanWu);
		lianZhao_node.needActiveItem = StringPool.InternZero(array[num++]);
		if (Tools.IsStrAvailable(lianZhao_node.needActiveItem))
		{
			string[] array2 = lianZhao_node.needActiveItem.Split('&');
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split('|');
				if (array3.Length == 2)
				{
					int key = int.Parse(array3[0]);
					int value = int.Parse(array3[1]);
					if (!lianZhao_node.needActiveItemDic.ContainsKey(key))
					{
						lianZhao_node.needActiveItemDic.Add(key, value);
					}
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("激活需要的物品字符串配置格式错误,MiJi_node.Id:{0}", lianZhao_node.id);
				}
			}
		}
		lianZhao_node.strActiveCondition = GameManualData.ParseCondition(array[num++]);
		int.TryParse(array[num++], out lianZhao_node.formulaAttri);
		int.TryParse(array[num++], out lianZhao_node.wordentrygroup);
		int.TryParse(array[num++], out lianZhao_node.wordentrycount);
		int.TryParse(array[num++], out lianZhao_node.xiulianrate);
		lianZhao_node.strXiuLianCondition = GameManualData.ParseCondition(array[num++]);
		int.TryParse(array[num++], out lianZhao_node.needXiulianGanWu);
		int.TryParse(array[num++], out lianZhao_node.skillId);
		mTemplateList[lianZhao_node.id] = lianZhao_node;
		if (lianZhao_node.level == 1 && !mNodeGroupLevelOneList.ContainsKey(lianZhao_node.groupId))
		{
			mNodeGroupLevelOneList.Add(lianZhao_node.groupId, lianZhao_node);
		}
	}

	public static bool IsOrignalForceActiveNode(int id)
	{
		LianZhao_node infoById = GetInfoById(id);
		if (infoById == null)
		{
			return false;
		}
		return infoById.strActiveCondition == null;
	}

	private static LianZhao_node GetNodeByGroupAndLevel(int group, int level)
	{
		LianZhao_node result = null;
		foreach (LianZhao_node value in mTemplateList.Values)
		{
			if (value.groupId == group && value.level == level)
			{
				result = value;
				break;
			}
		}
		return result;
	}

	public static LianZhao_node GetInfoById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		if (id != 0 && id != -1)
		{
			DebugManager.ExDebugLogErrorFormat("LianZhao_node 中 null,id:{0}", id);
		}
		return null;
	}

	public static LianZhao_node GetInfoLevelOne(int group)
	{
		if (mNodeGroupLevelOneList.TryGetValue(group, out var value))
		{
			return value;
		}
		return null;
	}

	public static Dictionary<AttriType, int> GetAttriDicByGroupId(int id, bool mbXiLian, bool mbOrder = true)
	{
		LianZhao_node infoById = GetInfoById(id);
		if (infoById == null)
		{
			return null;
		}
		return FormulaBaseAttri.GetAttriDicByGroupId(infoById.formulaAttri, byChance: true, null, mbRandomMaxVaule: false, mbOrder);
	}

	public static string GetNameStr(int id)
	{
		string result = "";
		LianZhao_node infoById = GetInfoById(id);
		if (infoById != null)
		{
			result = Stringlang.GetStr(infoById.nameId);
		}
		return result;
	}

	public static string GetDescStr(int id)
	{
		string result = "";
		LianZhao_node infoById = GetInfoById(id);
		if (infoById != null)
		{
			result = Stringlang.GetStr(infoById.desId);
		}
		return result;
	}

	public static string GetRangeStr(int id)
	{
		string result = "";
		LianZhao_node infoById = GetInfoById(id);
		if (infoById != null)
		{
			result = Stringlang.GetStr(infoById.rangeDescId);
		}
		return result;
	}

	public static string GetTableName()
	{
		return "lianzhao_node";
	}
}
