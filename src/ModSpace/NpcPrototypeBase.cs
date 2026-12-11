using System.Collections.Generic;
using UnityEngine;

namespace ModSpace;

public class NpcPrototypeBase : UIItemData
{
	public static Dictionary<int, NpcPrototypeBase> mTemplateList = new Dictionary<int, NpcPrototypeBase>();

	public int id;

	public int type;

	public int modelid;

	public int fightscript;

	public int headicon;

	public int[] formulaBaseAttri;

	public string mijiStr;

	private string head;

	private string hair;

	private string weapon;

	public float speed;

	public int isExportMod;

	public override long GetId()
	{
		return id;
	}

	public override string GetName()
	{
		return id.ToString();
	}

	public static string GetTableName()
	{
		return "npc_prototype_base";
	}

	public static NpcPrototypeBase GetNpcPrototypeBase(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length != 0)
		{
			NpcPrototypeBase npcPrototypeBase = new NpcPrototypeBase();
			int num = 0;
			int.TryParse(array[num++], out npcPrototypeBase.id);
			int.TryParse(array[num++], out npcPrototypeBase.type);
			if (npcPrototypeBase.type != 0)
			{
				_ = npcPrototypeBase.type;
				_ = 256;
			}
			int.TryParse(array[num++], out npcPrototypeBase.modelid);
			int.TryParse(array[num++], out npcPrototypeBase.fightscript);
			int.TryParse(array[num++], out npcPrototypeBase.headicon);
			npcPrototypeBase.formulaBaseAttri = Tools.SplitToIntArray(array[num++], '|');
			npcPrototypeBase.mijiStr = array[num++];
			npcPrototypeBase.head = array[num++];
			npcPrototypeBase.hair = array[num++];
			npcPrototypeBase.weapon = array[num++];
			float.TryParse(array[num++], out npcPrototypeBase.speed);
			int.TryParse(array[num++], out npcPrototypeBase.isExportMod);
			if (modId > 0 || npcPrototypeBase.isExportMod == 1)
			{
				mTemplateList[npcPrototypeBase.id] = npcPrototypeBase;
			}
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static int GetHead(int baseId)
	{
		NpcPrototypeBase npcPrototypeBase = GetNpcPrototypeBase(baseId);
		if (npcPrototypeBase == null)
		{
			return 0;
		}
		if (Tools.IsStrAvailable(npcPrototypeBase.head))
		{
			string[] array = npcPrototypeBase.head.Split('|');
			int num = Random.Range(0, array.Length);
			return int.Parse(array[num]);
		}
		return 0;
	}

	public static int GetHair(int baseId)
	{
		NpcPrototypeBase npcPrototypeBase = GetNpcPrototypeBase(baseId);
		if (npcPrototypeBase == null)
		{
			return 0;
		}
		if (Tools.IsStrAvailable(npcPrototypeBase.hair))
		{
			string[] array = npcPrototypeBase.hair.Split('|');
			int num = Random.Range(0, array.Length);
			return int.Parse(array[num]);
		}
		return 0;
	}

	public static int GetWeapon(int baseId)
	{
		NpcPrototypeBase npcPrototypeBase = GetNpcPrototypeBase(baseId);
		if (npcPrototypeBase == null)
		{
			return 0;
		}
		if (Tools.IsStrAvailable(npcPrototypeBase.weapon))
		{
			string[] array = npcPrototypeBase.weapon.Split('|');
			int num = Random.Range(0, array.Length);
			return int.Parse(array[num]);
		}
		return 0;
	}

	public Sprite GetSprite()
	{
		return Resources.Load("Prefab/UISprite/UI_Head/" + headicon) as Sprite;
	}
}
