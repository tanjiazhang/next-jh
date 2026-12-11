using System.Collections.Generic;

namespace SweetPotato;

public class NpcAttriDynamicExtralTemplete
{
	public static Dictionary<int, NpcAttriDynamicExtralTemplete> mTemplateList = new Dictionary<int, NpcAttriDynamicExtralTemplete>();

	public int id;

	public int taolutype;

	public int jingjie;

	public KeyValuePair[] extral;

	public static string GetTableName()
	{
		return "npc_attri_dynamic_extral_templete";
	}

	public static NpcAttriDynamicExtralTemplete GetInfo(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("NpcAttriDynamicExtralTemplete中id是null:{0}", id);
		}
		return null;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			NpcAttriDynamicExtralTemplete npcAttriDynamicExtralTemplete = new NpcAttriDynamicExtralTemplete();
			int num = 0;
			int.TryParse(array[num++], out npcAttriDynamicExtralTemplete.id);
			int.TryParse(array[num++], out npcAttriDynamicExtralTemplete.taolutype);
			int.TryParse(array[num++], out npcAttriDynamicExtralTemplete.jingjie);
			npcAttriDynamicExtralTemplete.extral = NpcAttriDynamic.ParseExtral(array[num++]);
			mTemplateList[npcAttriDynamicExtralTemplete.id] = npcAttriDynamicExtralTemplete;
		}
	}

	public static KeyValuePair[] GetExtral(int taolutype, int jingjie)
	{
		foreach (KeyValuePair<int, NpcAttriDynamicExtralTemplete> mTemplate in mTemplateList)
		{
			if (mTemplate.Value.taolutype == taolutype && mTemplate.Value.jingjie == jingjie)
			{
				return mTemplate.Value.extral;
			}
		}
		return null;
	}
}
