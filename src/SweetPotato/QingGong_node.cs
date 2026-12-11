using System.Collections.Generic;
using System.Linq;

namespace SweetPotato;

public class QingGong_node
{
	public static Dictionary<int, QingGong_node> mTemplateList = new Dictionary<int, QingGong_node>();

	public Dictionary<int, int> needItemDic = new Dictionary<int, int>();

	public Dictionary<int, int> needItemDicXiLian = new Dictionary<int, int>();

	public static Dictionary<int, QingGong_node> mNodeGroupLevelOneList = new Dictionary<int, QingGong_node>();

	public static Dictionary<int, List<QingGong_node>> mNodeGroupList = new Dictionary<int, List<QingGong_node>>();

	public int id;

	public int nextid;

	public int type;

	public int groupId;

	public int level;

	public string icon;

	public int nameId;

	public int desId;

	public int needGanWu;

	private string needItem;

	public AnswerConditions[] strActiveCondition;

	public int speed;

	public int height;

	public int distance;

	public int useCostPerSecond;

	public int useCostPerCount;

	public int wordentrygroup;

	public int wordentrycount;

	public int customName;

	public long chaozuoDes;

	public int refreshGanWu;

	public string type2;

	public List<int> type2List = new List<int>();

	public int cd;

	public string sound;

	public int weijihuo;

	public long chaozuoDesShoubing;

	public int mobileDesId;

	public static bool IsOrignalForceActiveNode(int id)
	{
		QingGong_node infoById = GetInfoById(id);
		if (infoById == null)
		{
			return false;
		}
		GetInfoLevelOne(infoById.groupId);
		return false;
	}

	private static QingGong_node GetNodeByGroupAndLevel(int group, int level)
	{
		QingGong_node result = null;
		foreach (QingGong_node value in mTemplateList.Values)
		{
			if (value.id < 10000 && value.groupId == group && value.level == level)
			{
				result = value;
				break;
			}
		}
		return result;
	}

	public static QingGong_node GetInfoById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		if (id != 0 && id != -1)
		{
			DebugManager.ExDebugLogErrorFormat("Talent_node 中 null,id:{0}", id);
		}
		return null;
	}

	public static int GetGroupIdByType(int type)
	{
		int result = -1;
		foreach (KeyValuePair<int, QingGong_node> mTemplate in mTemplateList)
		{
			if (mTemplate.Value != null)
			{
				if (mTemplate.Value.type == type)
				{
					return mTemplate.Value.groupId;
				}
				if (mTemplate.Value.type2List.Count > 0 && mTemplate.Value.type2List.Where((int e) => e == type).Count() > 0)
				{
					return mTemplate.Value.groupId;
				}
			}
		}
		return result;
	}

	public static QingGong_node GetInfoLevelOne(int group)
	{
		if (mNodeGroupLevelOneList.TryGetValue(group, out var value))
		{
			return value;
		}
		return null;
	}

	public static string GetNameStr(int id)
	{
		string result = "";
		QingGong_node infoById = GetInfoById(id);
		if (infoById != null)
		{
			result = Stringlang.GetStr(infoById.nameId);
		}
		return result;
	}

	public static string GetDescStr(int id)
	{
		string result = "";
		QingGong_node infoById = GetInfoById(id);
		if (infoById != null)
		{
			result = Stringlang.GetStr(AppGame.Instance.m_MobileTest ? infoById.mobileDesId : infoById.desId);
		}
		return result;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		QingGong_node qingGong_node = new QingGong_node();
		int num = 0;
		int.TryParse(array[num++], out qingGong_node.id);
		int.TryParse(array[num++], out qingGong_node.nextid);
		int.TryParse(array[num++], out qingGong_node.type);
		int.TryParse(array[num++], out qingGong_node.groupId);
		int.TryParse(array[num++], out qingGong_node.level);
		qingGong_node.icon = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out qingGong_node.nameId);
		int.TryParse(array[num++], out qingGong_node.desId);
		int.TryParse(array[num++], out qingGong_node.needGanWu);
		qingGong_node.needItem = StringPool.InternZero(array[num++]);
		if (Tools.IsStrAvailable(qingGong_node.needItem))
		{
			string[] array2 = qingGong_node.needItem.Split('&');
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split('|');
				if (array3.Length == 2)
				{
					int key = int.Parse(array3[0]);
					int value = int.Parse(array3[1]);
					if (!qingGong_node.needItemDic.ContainsKey(key))
					{
						qingGong_node.needItemDic.Add(key, value);
					}
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("激活需要的物品字符串配置格式错误,MiJi_node.Id:{0}", qingGong_node.id);
				}
			}
		}
		qingGong_node.strActiveCondition = GameManualData.ParseCondition(array[num++]);
		int.TryParse(array[num++], out qingGong_node.speed);
		int.TryParse(array[num++], out qingGong_node.height);
		int.TryParse(array[num++], out qingGong_node.distance);
		int.TryParse(array[num++], out qingGong_node.useCostPerSecond);
		int.TryParse(array[num++], out qingGong_node.useCostPerCount);
		int.TryParse(array[num++], out qingGong_node.wordentrygroup);
		int.TryParse(array[num++], out qingGong_node.wordentrycount);
		int.TryParse(array[num++], out qingGong_node.customName);
		long.TryParse(array[num++], out qingGong_node.chaozuoDes);
		int.TryParse(array[num++], out qingGong_node.refreshGanWu);
		qingGong_node.type2 = StringPool.InternZero(array[num++]);
		if (Tools.IsStrAvailable(qingGong_node.type2))
		{
			qingGong_node.type2List = (from e in qingGong_node.type2.Split("|")
				select int.Parse(e)).ToList();
		}
		int.TryParse(array[num++], out qingGong_node.cd);
		qingGong_node.sound = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out qingGong_node.weijihuo);
		long.TryParse(array[num++], out qingGong_node.chaozuoDesShoubing);
		int.TryParse(array[num++], out qingGong_node.mobileDesId);
		mTemplateList[qingGong_node.id] = qingGong_node;
		if (qingGong_node.id < 10000)
		{
			if (qingGong_node.level == 1 && !mNodeGroupLevelOneList.ContainsKey(qingGong_node.groupId))
			{
				mNodeGroupLevelOneList.Add(qingGong_node.groupId, qingGong_node);
			}
			if (!mNodeGroupList.ContainsKey(qingGong_node.groupId))
			{
				mNodeGroupList.Add(qingGong_node.groupId, new List<QingGong_node>());
			}
			mNodeGroupList[qingGong_node.groupId].Add(qingGong_node);
		}
	}

	public static string GetTableName()
	{
		return "qinggong_node";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.chaozuoDes);
				long.TryParse(array[num++], out value.chaozuoDesShoubing);
			}
		}
	}
}
