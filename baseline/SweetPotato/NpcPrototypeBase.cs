using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class NpcPrototypeBase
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

	public static NpcPrototypeBase GetNpcBaseByGuid(long guid)
	{
		if (!(WorldManager.Instance.GetEntity(guid) is NpcEntity { m_NpcPrototypeBase: not null } npcEntity))
		{
			return null;
		}
		return npcEntity.m_NpcPrototypeBase;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			NpcPrototypeBase npcPrototypeBase = new NpcPrototypeBase();
			int num = 0;
			int.TryParse(array[num++], out npcPrototypeBase.id);
			int.TryParse(array[num++], out npcPrototypeBase.type);
			if (npcPrototypeBase.type != 0 && npcPrototypeBase.type != 256 && !Tools.HasAttribute(npcPrototypeBase.type, 8) && !Tools.HasAttribute(npcPrototypeBase.type, 4) && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("NpcPrototypeBase中id:{0}没有性别", npcPrototypeBase.id);
			}
			int.TryParse(array[num++], out npcPrototypeBase.modelid);
			int.TryParse(array[num++], out npcPrototypeBase.fightscript);
			int.TryParse(array[num++], out npcPrototypeBase.headicon);
			npcPrototypeBase.formulaBaseAttri = Tools.SplitToIntArray(array[num++], '|');
			npcPrototypeBase.mijiStr = StringPool.InternZero(array[num++]);
			npcPrototypeBase.head = StringPool.InternZero(array[num++]);
			npcPrototypeBase.hair = StringPool.InternZero(array[num++]);
			npcPrototypeBase.weapon = StringPool.InternZero(array[num++]);
			float.TryParse(array[num++], out npcPrototypeBase.speed);
			num++;
			mTemplateList[npcPrototypeBase.id] = npcPrototypeBase;
		}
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
}
