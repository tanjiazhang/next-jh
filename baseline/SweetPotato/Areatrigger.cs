using System.Collections.Generic;

namespace SweetPotato;

public class Areatrigger
{
	public enum TriggerType
	{
		TRIGGER_BOX,
		TRIGGER_SPHERE,
		TRIGGER_OBOX
	}

	public static Dictionary<long, Areatrigger> mTemplateList = new Dictionary<long, Areatrigger>();

	public long id;

	public int mapID;

	public float x;

	public float y;

	public float z;

	public float o;

	public long script_in;

	public long script_out;

	public int isactive;

	public float radiusx;

	public float radiusy;

	public float radiusz;

	public int triggertype;

	public int displayerId;

	public int triggerCount;

	public int triggerresulttype;

	public int bSave;

	public string bgm;

	public int byTable;

	public sbyte characterlineFlag;

	public static DataMgr.ConditionCheck IsModReserve = (long id) => id >= 400000;

	public int ModId => DataMgr.GetModId(id);

	public static Areatrigger GetInfoById(long id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static void ClearData()
	{
		List<Areatrigger> list = new List<Areatrigger>();
		foreach (KeyValuePair<long, Areatrigger> mTemplate in mTemplateList)
		{
			if (IsModReserve(mTemplate.Key))
			{
				list.Add(mTemplate.Value);
			}
		}
		mTemplateList.Clear();
		foreach (Areatrigger item in list)
		{
			mTemplateList.Add(item.id, item);
		}
	}

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		Areatrigger areatrigger = new Areatrigger();
		int num = 0;
		long.TryParse(array[num++], out areatrigger.id);
		int.TryParse(array[num++], out areatrigger.mapID);
		float.TryParse(array[num++], out areatrigger.x);
		float.TryParse(array[num++], out areatrigger.y);
		float.TryParse(array[num++], out areatrigger.z);
		float.TryParse(array[num++], out areatrigger.o);
		long.TryParse(array[num++], out areatrigger.script_in);
		long.TryParse(array[num++], out areatrigger.script_out);
		int.TryParse(array[num++], out areatrigger.isactive);
		float.TryParse(array[num++], out areatrigger.radiusx);
		float.TryParse(array[num++], out areatrigger.radiusy);
		float.TryParse(array[num++], out areatrigger.radiusz);
		int.TryParse(array[num++], out areatrigger.triggertype);
		int.TryParse(array[num++], out areatrigger.displayerId);
		int.TryParse(array[num++], out areatrigger.triggerCount);
		int.TryParse(array[num++], out areatrigger.triggerresulttype);
		int.TryParse(array[num++], out areatrigger.bSave);
		areatrigger.bgm = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out areatrigger.byTable);
		string text = StringPool.InternZero(array[num++]);
		areatrigger.characterlineFlag = 0;
		string[] array2 = text.Split("|");
		foreach (string s in array2)
		{
			sbyte result = 0;
			if (sbyte.TryParse(s, out result))
			{
				areatrigger.characterlineFlag |= result;
			}
		}
		if (!AppGame.Instance.stripCharacterLineData || areatrigger.characterlineFlag == 0 || (areatrigger.characterlineFlag & WorldManager.Instance.GetCharacterLine()) != 0)
		{
			DataMgr.ConditionMakeInt64(modId, ref areatrigger.id, IsModReserve);
			DataMgr.ConditionMakeInt64(modId, ref areatrigger.script_in, ClientScriptsDef.IsModReserve);
			DataMgr.ConditionMakeInt64(modId, ref areatrigger.script_out, ClientScriptsDef.IsModReserve);
			mTemplateList[areatrigger.id] = areatrigger;
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static string GetTableName()
	{
		return string.Format("{0}{1}", "areatrigger", AppGame.Instance.IsDangMoJiangHu ? "_dangmojianghu" : "");
	}

	public static void ClearModData()
	{
		DataMgr.ForeachClearDictionary(mTemplateList);
	}
}
