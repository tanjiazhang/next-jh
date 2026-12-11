using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class JingMai_node
{
	public static Dictionary<int, JingMai_node> mTemplateList = new Dictionary<int, JingMai_node>();

	public Dictionary<int, int> needItemDic = new Dictionary<int, int>();

	public static Dictionary<int, JingMai_node> mNodeGroupLevelOneList = new Dictionary<int, JingMai_node>();

	public static Dictionary<int, List<JingMai_node>> mWuZangNodeDir = new Dictionary<int, List<JingMai_node>>();

	public int id;

	public int type;

	public int subType;

	public int nextid;

	public int formulaAttriGuling;

	public int[] strGulingCount;

	public int group;

	public int level;

	public int needXiuWeiActive;

	private string needItem;

	private int needXiuWeiXiLian;

	public string strShowCondition;

	public string strActiveCondition;

	public string strActiveConditionWuZang;

	public int nameId;

	public int descId;

	public int successRateMin;

	public int successRateMax;

	public int wordentrygroup;

	public int wordentrycountMin;

	public int wordentrycountMax;

	public int costzhenli;

	public int costzhenlifactor;

	public int prevId;

	public int attriPoint;

	public List<int> activeConditionNodeIdList = new List<int>();

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		JingMai_node jingMai_node = new JingMai_node();
		int num = 0;
		int.TryParse(array[num++], out jingMai_node.id);
		int.TryParse(array[num++], out jingMai_node.type);
		int.TryParse(array[num++], out jingMai_node.subType);
		int.TryParse(array[num++], out jingMai_node.nextid);
		int.TryParse(array[num++], out jingMai_node.formulaAttriGuling);
		jingMai_node.strGulingCount = Tools.SplitToIntArray(array[num++], '|');
		int.TryParse(array[num++], out jingMai_node.group);
		int.TryParse(array[num++], out jingMai_node.level);
		int.TryParse(array[num++], out jingMai_node.needXiuWeiActive);
		jingMai_node.needItem = StringPool.InternZero(array[num++]);
		if (Tools.IsStrAvailable(jingMai_node.needItem))
		{
			string[] array2 = jingMai_node.needItem.Split('&');
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split('|');
				if (array3.Length == 2)
				{
					int key = int.Parse(array3[0]);
					int value = int.Parse(array3[1]);
					if (!jingMai_node.needItemDic.ContainsKey(key))
					{
						jingMai_node.needItemDic.Add(key, value);
					}
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("激活需要的物品字符串配置格式错误,JingMai_node.Id:{0}", jingMai_node.id);
				}
			}
		}
		int.TryParse(array[num++], out jingMai_node.needXiuWeiXiLian);
		jingMai_node.strShowCondition = StringPool.InternZero(array[num++]);
		jingMai_node.strActiveCondition = StringPool.InternZero(array[num++]);
		if (Tools.IsStrAvailable(jingMai_node.strActiveCondition))
		{
			string[] array4 = jingMai_node.strActiveCondition.Split('&');
			if (array4.Length >= 2)
			{
				string[] array5 = array4[1].Split(';');
				for (int j = 0; j < array5.Length; j++)
				{
					string[] array6 = array5[j].Split('|');
					if (array6.Length >= 2)
					{
						jingMai_node.activeConditionNodeIdList.Add(int.Parse(array6[1]));
					}
				}
			}
		}
		jingMai_node.strActiveConditionWuZang = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out jingMai_node.nameId);
		int.TryParse(array[num++], out jingMai_node.descId);
		int.TryParse(array[num++], out jingMai_node.successRateMin);
		int.TryParse(array[num++], out jingMai_node.successRateMax);
		int.TryParse(array[num++], out jingMai_node.wordentrygroup);
		int.TryParse(array[num++], out jingMai_node.wordentrycountMin);
		int.TryParse(array[num++], out jingMai_node.wordentrycountMax);
		int.TryParse(array[num++], out jingMai_node.costzhenli);
		int.TryParse(array[num++], out jingMai_node.costzhenlifactor);
		int.TryParse(array[num++], out jingMai_node.prevId);
		int.TryParse(array[num++], out jingMai_node.attriPoint);
		mTemplateList[jingMai_node.id] = jingMai_node;
		if (jingMai_node.level == 1 && !mNodeGroupLevelOneList.ContainsKey(jingMai_node.group))
		{
			mNodeGroupLevelOneList.Add(jingMai_node.group, jingMai_node);
		}
		if (jingMai_node.type == 2)
		{
			if (!mWuZangNodeDir.ContainsKey(jingMai_node.subType))
			{
				mWuZangNodeDir.Add(jingMai_node.subType, new List<JingMai_node>());
			}
			mWuZangNodeDir[jingMai_node.subType].Add(jingMai_node);
		}
	}

	public static JingMai_node GetInfoById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static int GetXiLianNeedXiuWei(int id, long xinfaId, bool mbCalConsumeReduce = true)
	{
		int num = 0;
		JingMai_node infoById = GetInfoById(id);
		if (infoById != null)
		{
			int value = -infoById.needXiuWeiXiLian;
			if (mbCalConsumeReduce)
			{
				WorldManager.Instance.m_PlayerEntity.m_UnitController.GetAttriConsumeReduceRand(69, ref value);
			}
			int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.HuaDao, reCal: false);
			int num2 = Mathf.RoundToInt(10000f * WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.JingMaiXiLianXiaoHaoReduce, attriResult));
			num = (int)((float)value * (1f - (float)num2 / 10000f));
		}
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(xinfaId);
		if (spellProtype != null)
		{
			switch (spellProtype.m_Quality)
			{
			case 0:
				num = num;
				break;
			case 1:
				num = (int)((float)num * 1.2f);
				break;
			case 2:
				num = (int)((float)num * 1.4f);
				break;
			case 3:
				num = (int)((float)num * 1.6f);
				break;
			case 4:
				num *= 2;
				break;
			}
		}
		return -num;
	}

	public static JingMai_node GetInfoLevelOne(int group)
	{
		if (mNodeGroupLevelOneList.TryGetValue(group, out var value))
		{
			return value;
		}
		return null;
	}

	public static JingMai_node GetInfoByGroup(int group)
	{
		JingMai_node result = null;
		foreach (KeyValuePair<int, JingMai_node> mTemplate in mTemplateList)
		{
			if (mTemplate.Value != null && mTemplate.Value.group == group)
			{
				result = mTemplate.Value;
				break;
			}
		}
		return result;
	}

	public static List<JingMai_node> GetInfoBySubType(int type, int subType)
	{
		List<JingMai_node> list = new List<JingMai_node>();
		foreach (KeyValuePair<int, JingMai_node> mTemplate in mTemplateList)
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
		JingMai_node infoById = GetInfoById(id);
		if (infoById == null)
		{
			return null;
		}
		return FormulaBaseAttri.GetAttriDicByGroupId(infoById.formulaAttriGuling, byChance: true, infoById.strGulingCount, mbRandomMaxVaule, mbOrder);
	}

	public static string GetNameStr(int id)
	{
		JingMai_node infoById = GetInfoById(id);
		if (infoById == null)
		{
			return null;
		}
		return Stringlang.GetStr(infoById.nameId);
	}

	public static string GetDescStr(int id)
	{
		JingMai_node infoById = GetInfoById(id);
		if (infoById == null)
		{
			return null;
		}
		return Stringlang.GetStr(infoById.descId);
	}

	public static string GetJingMaiTypeName(int id)
	{
		string result = null;
		JingMai_node infoById = GetInfoById(id);
		if (infoById != null)
		{
			switch (infoById.group / 100)
			{
			case 1:
				result = "任脉";
				break;
			case 2:
				result = "督脉";
				break;
			case 3:
				result = "带脉";
				break;
			case 4:
				result = "冲脉";
				break;
			case 5:
				result = "阳维";
				break;
			case 6:
				result = "阴维";
				break;
			case 7:
				result = "阴跷";
				break;
			case 8:
				result = "阳跷";
				break;
			}
		}
		return result;
	}

	public static string GetTableName()
	{
		return string.Format("{0}{1}", "jingmai_node", AppGame.Instance.IsZhenShiJiangHu ? "_zhenshijianghu" : "");
	}
}
