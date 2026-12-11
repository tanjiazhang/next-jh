using System;
using System.Collections.Generic;
using UnityEngine;

namespace ModSpace;

public class Areatrigger : UIItemData
{
	public enum TriggerType
	{
		[MyEnum(LocalStringType.modreflect_tt_box_name, 0)]
		TRIGGER_BOX,
		[MyEnum(LocalStringType.modreflect_tt_sphere_name, 0)]
		TRIGGER_SPHERE,
		[MyEnum(LocalStringType.modreflect_tt_obox_name, 0)]
		TRIGGER_OBOX
	}

	public static Dictionary<long, Areatrigger> mTemplateList = new Dictionary<long, Areatrigger>();

	[MyCustom(LocalStringType.modreflect_at_id_name, LocalStringType.None, InputGroupType.None, "", false)]
	public long id;

	public int mapID = 1;

	[MyCustom(LocalStringType.modreflect_at_pos_name, LocalStringType.None, InputGroupType.None, "", false)]
	public Vector3 Pos = new Vector3(0f, 0f, 0f);

	public float x;

	public float y;

	public float z;

	[MyCustom(LocalStringType.modreflect_at_o_name, LocalStringType.None, InputGroupType.None, "", false)]
	public float o;

	[MyCustom(LocalStringType.modreflect_at_scin_name, LocalStringType.None, InputGroupType.YedGroup, "", false)]
	public long script_in;

	[MyCustom(LocalStringType.modreflect_at_scout_name, LocalStringType.None, InputGroupType.YedGroup, "", false)]
	public long script_out;

	public int isactive = 1;

	[MyCustom(LocalStringType.modreflect_at_r_name, LocalStringType.None, InputGroupType.None, "", false)]
	public Vector3 Radius = new Vector3(1f, 1f, 1f);

	public float radiusx = 1f;

	public float radiusy = 1f;

	public float radiusz = 1f;

	[MyCustom(LocalStringType.modreflect_at_tt_name, LocalStringType.None, InputGroupType.None, "", false)]
	public TriggerType triggertype;

	public int displayerId;

	public int triggerCount = 1;

	public int triggerresulttype;

	public int bSave = 1;

	public string bgm;

	public int byTable;

	public sbyte characterlineFlag;

	public static int ModReserveId = 400000;

	public static bool IsModReserve(long id)
	{
		return id >= 400000;
	}

	public override long GetId()
	{
		return id;
	}

	public override string GetName()
	{
		if (string.IsNullOrEmpty(m_Name))
		{
			m_Name = "AreaTrigger " + id;
		}
		return m_Name;
	}

	public static void CreatePrototype()
	{
		Areatrigger areatrigger = new Areatrigger();
		areatrigger.id = ++ModReserveId;
		mTemplateList.Add(areatrigger.id, areatrigger);
	}

	public static Areatrigger GetInfoById(long id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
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
		areatrigger.Pos = new Vector3(areatrigger.x, areatrigger.y, areatrigger.z);
		float.TryParse(array[num++], out areatrigger.o);
		long.TryParse(array[num++], out areatrigger.script_in);
		long.TryParse(array[num++], out areatrigger.script_out);
		int.TryParse(array[num++], out areatrigger.isactive);
		float.TryParse(array[num++], out areatrigger.radiusx);
		float.TryParse(array[num++], out areatrigger.radiusy);
		float.TryParse(array[num++], out areatrigger.radiusz);
		areatrigger.Radius = new Vector3(areatrigger.radiusx, areatrigger.radiusy, areatrigger.radiusz);
		Enum.TryParse<TriggerType>(array[num++], out areatrigger.triggertype);
		int.TryParse(array[num++], out areatrigger.displayerId);
		int.TryParse(array[num++], out areatrigger.triggerCount);
		int.TryParse(array[num++], out areatrigger.triggerresulttype);
		int.TryParse(array[num++], out areatrigger.bSave);
		areatrigger.bgm = array[num++];
		int.TryParse(array[num++], out areatrigger.byTable);
		string obj = array[num++];
		areatrigger.characterlineFlag = 0;
		string[] array2 = obj.Split("|");
		foreach (string s in array2)
		{
			sbyte result = 0;
			if (sbyte.TryParse(s, out result))
			{
				areatrigger.characterlineFlag |= result;
			}
		}
		if (num < array.Length)
		{
			areatrigger.m_Name = array[num++];
		}
		mTemplateList[areatrigger.id] = areatrigger;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static string GetTableName()
	{
		return "areatrigger";
	}

	public string ToStringDB()
	{
		return string.Join("#", id, mapID, Pos.x, Pos.y, Pos.z, o, script_in, script_out, isactive, Radius.x, Radius.y, Radius.z, (int)triggertype, displayerId, triggerCount, triggerresulttype, bSave, bgm, byTable, "", m_Name);
	}
}
