using System.Collections.Generic;
using System.Linq;
using SweetPotato;
using UnityEngine;

public class SpawnPointPrototype
{
	public enum SPAWN_TYPE
	{
		ST_MINE = 1,
		ST_TREASUREBOX,
		ST_REDNPC
	}

	public enum REFRESH_TYPE
	{
		RRT_NEWGAME = 1,
		RRT_INTERVAL = 2,
		RRT_SHICHENG = 3,
		RRT_BY_NPC = 4,
		RRT_NOTREFRESH = 5,
		RRT_RANDOM_UNREFRESH = 10,
		RRT_RANDOM_INTERVAL = 11,
		RRT_RANDOM_ORDER = 12,
		RRT_RANDOM_FIXED = 13
	}

	public enum RATE_TYPE
	{
		RT_RANDOM_BY_COUNT = 1,
		RT_RANDOM_BY_SELF
	}

	public static Dictionary<long, SpawnPointPrototype> mTemplateList = new Dictionary<long, SpawnPointPrototype>();

	public static Dictionary<int, List<SpawnPointPrototype>> mTemplateListByEntityBlock = new Dictionary<int, List<SpawnPointPrototype>>();

	public static List<SpawnPointPrototype> mRefreshIdList = new List<SpawnPointPrototype>();

	public static List<SpawnPointPrototype> mRandomIdList = new List<SpawnPointPrototype>();

	public static List<SpawnPointPrototype> mRandomFixedIdList = new List<SpawnPointPrototype>();

	public static List<long> mRandomMineIdList = new List<long>();

	public static List<long> mRandomRednpcIdList = new List<long>();

	public long id;

	public int spawntype;

	public float x;

	public float y;

	public float z;

	public float o;

	public byte rateType;

	public byte refreshCount;

	public int refreshInterval;

	public byte isActive;

	public AnswerConditions[] condition2;

	public int param1;

	public byte refreshType;

	public int shenBingId;

	public int radiusMin;

	public int radiusMax;

	public List<int[]> parseTemplete;

	public NewCondEx newCondEx;

	public static DataMgr.ConditionCheck IsModReserve = (long id) => true;

	public static DataStructLoadFunc loadFunc = new DataStructLoadFunc(CreateFromCsvRow, preLoad);

	public Vector3 pos => new Vector3(x, y, z);

	public int ModId => DataMgr.GetModId(id);

	public static void LoadCSV(int modid, string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		SpawnPointPrototype spawnPointPrototype = new SpawnPointPrototype();
		int num = 0;
		long.TryParse(array[num++], out spawnPointPrototype.id);
		num++;
		int.TryParse(array[num++], out spawnPointPrototype.spawntype);
		switch ((SPAWN_TYPE)spawnPointPrototype.spawntype)
		{
		case SPAWN_TYPE.ST_MINE:
			if (!mRandomMineIdList.Contains(spawnPointPrototype.id))
			{
				mRandomMineIdList.Add(spawnPointPrototype.id);
			}
			break;
		case SPAWN_TYPE.ST_REDNPC:
			if (!mRandomRednpcIdList.Contains(spawnPointPrototype.id))
			{
				mRandomRednpcIdList.Add(spawnPointPrototype.id);
			}
			break;
		}
		float.TryParse(array[num++], out spawnPointPrototype.x);
		float.TryParse(array[num++], out spawnPointPrototype.y);
		float.TryParse(array[num++], out spawnPointPrototype.z);
		float.TryParse(array[num++], out spawnPointPrototype.o);
		byte.TryParse(array[num++], out spawnPointPrototype.rateType);
		string template = StringPool.InternZero(array[num++]);
		byte.TryParse(array[num++], out spawnPointPrototype.refreshCount);
		int.TryParse(array[num++], out spawnPointPrototype.refreshInterval);
		byte.TryParse(array[num++], out spawnPointPrototype.isActive);
		int.TryParse(array[num++], out spawnPointPrototype.param1);
		string radius = StringPool.InternZero(array[num++]);
		byte.TryParse(array[num++], out spawnPointPrototype.refreshType);
		string condition = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out spawnPointPrototype.shenBingId);
		spawnPointPrototype.condition2 = GameManualData.ParseCondition(array[num++]);
		DataMgr.MakeInt64(modid, ref spawnPointPrototype.id);
		mTemplateList[spawnPointPrototype.id] = spawnPointPrototype;
		spawnPointPrototype.ParseCondition(condition);
		spawnPointPrototype.ParseTemplete(template);
		spawnPointPrototype.ParseRadius(radius);
		switch ((REFRESH_TYPE)spawnPointPrototype.refreshType)
		{
		case REFRESH_TYPE.RRT_RANDOM_UNREFRESH:
		case REFRESH_TYPE.RRT_RANDOM_INTERVAL:
		{
			if (mRandomIdList.Contains(spawnPointPrototype))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("SpawnPointPrototype,{0}id 重复", spawnPointPrototype);
				}
			}
			else
			{
				mRandomIdList.Add(spawnPointPrototype);
			}
			int blockIndexByPos = Tools.GetBlockIndexByPos(new Vector3(spawnPointPrototype.x, spawnPointPrototype.y, spawnPointPrototype.z));
			if (!mTemplateListByEntityBlock.ContainsKey(blockIndexByPos))
			{
				mTemplateListByEntityBlock.Add(blockIndexByPos, new List<SpawnPointPrototype>());
			}
			mTemplateListByEntityBlock[blockIndexByPos].Add(spawnPointPrototype);
			return;
		}
		case REFRESH_TYPE.RRT_RANDOM_FIXED:
			if (mRandomFixedIdList.Contains(spawnPointPrototype))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("SpawnPointPrototype,{0}id 重复", spawnPointPrototype.id);
				}
			}
			else
			{
				mRandomFixedIdList.Add(spawnPointPrototype);
			}
			return;
		}
		if (mRefreshIdList.Contains(spawnPointPrototype))
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("SpawnPointPrototype,{0}id 重复", spawnPointPrototype.id);
			}
		}
		else
		{
			mRefreshIdList.Add(spawnPointPrototype);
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

	public static SpawnPointPrototype GetInfoById(long id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static List<long> GetPointsByRange(long min, long max)
	{
		List<long> list = new List<long>();
		foreach (KeyValuePair<long, SpawnPointPrototype> mTemplate in mTemplateList)
		{
			if (mTemplate.Key >= min && mTemplate.Key <= max)
			{
				list.Add(mTemplate.Key);
			}
		}
		return list;
	}

	public static string GetTableName()
	{
		return string.Format("{0}{1}", "spawnpoint", AppGame.Instance.IsDangMoJiangHu ? "_dangmojianghu" : "");
	}

	private void ParseRadius(string radius)
	{
		string[] array = radius.Split('|');
		if (array.Length == 1)
		{
			int.TryParse(array[0], out radiusMax);
		}
		else if (array.Length == 2)
		{
			int.TryParse(array[0], out radiusMin);
			int.TryParse(array[1], out radiusMax);
		}
	}

	private void ParseTemplete(string template)
	{
		if (Tools.IsStrAvailable(template))
		{
			parseTemplete = new List<int[]>();
			string[] array = template.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				int[] item = Tools.SplitToIntArray(array[i], '&', needCheckEmpty: false);
				parseTemplete.Add(item);
			}
		}
	}

	public bool HasMenPai(int menPaiId)
	{
		if (parseTemplete == null || parseTemplete.Count == 0)
		{
			return false;
		}
		foreach (int[] item in parseTemplete)
		{
			if (item.Length != 0)
			{
				NpcPrototype infoById = NpcPrototype.GetInfoById(item[0]);
				if (infoById != null && infoById.GetSectId() == menPaiId)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void ParseCondition(string condition1)
	{
		if (!Tools.IsStrAvailable(condition1))
		{
			return;
		}
		string[] array = condition1.Split("&");
		if (array.Length < 2)
		{
			return;
		}
		newCondEx = new NewCondEx();
		newCondEx.m_NewConditionTag = int.Parse(array[0]);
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
				newCondDef.ModId = ModId;
				if (!list.Contains((int)newCondDef.m_NewConditionType))
				{
					list.Add((int)newCondDef.m_NewConditionType);
				}
				newCondEx.m_ActiveConditions.Add(newCondDef);
			}
		}
		newCondEx.m_NewCondCheckType = list.Sum();
	}

	public static void ClearModData()
	{
		DataMgr.ForeachClearDictionary(mTemplateList);
	}
}
