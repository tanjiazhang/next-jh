using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class NpcPrototype_Editor
{
	public static Dictionary<long, NpcPrototype_Editor> mTemplateList = new Dictionary<long, NpcPrototype_Editor>();

	public long id;

	public string name;

	public int nameId;

	public int titleId;

	public int NpcType;

	public int NpcSubType;

	public int shopID;

	public string popoId;

	public int chatScript;

	public int miscValue;

	public string lootGroupId;

	public int mapId;

	public float x;

	public float y;

	public float z;

	public float o;

	public int isactive;

	public int aiScript;

	public int introduceId;

	public string defaultAnim;

	public string bag;

	public string equip;

	public float scale;

	public string patrolString;

	public int relationfilter;

	public string sectGenreId;

	public int baseId;

	public int npcAttribute;

	public int miscValue2;

	public int miscValue3;

	public string bubblegroupid;

	public string talents;

	public string stunts;

	public string shopInitMoney;

	public string menpaitalents;

	public string characterlineFlag;

	public string menpaiinfo;

	public List<Vector3> patrolList = new List<Vector3>();

	public List<int> lootGroupIds = new List<int>();

	public static NpcPrototype_Editor GetInfoById(int id, bool mbShowLog = true)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		if (mbShowLog && Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("NpcPrototype_Editor==null,id:{0}", id);
		}
		return null;
	}
}
