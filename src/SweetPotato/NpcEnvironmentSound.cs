using System.Collections.Generic;

namespace SweetPotato;

public class NpcEnvironmentSound
{
	public static Dictionary<int, NpcEnvironmentSound> mTemplateList = new Dictionary<int, NpcEnvironmentSound>();

	public int id;

	public int dis;

	public string sound;

	public static NpcEnvironmentSound GetInfoById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			NpcEnvironmentSound npcEnvironmentSound = new NpcEnvironmentSound();
			int num = 0;
			int.TryParse(array[num++], out npcEnvironmentSound.id);
			int.TryParse(array[num++], out npcEnvironmentSound.dis);
			npcEnvironmentSound.sound = StringPool.InternZero(array[num++]);
			mTemplateList[npcEnvironmentSound.id] = npcEnvironmentSound;
		}
	}

	public static string GetTableName()
	{
		return "npc_environmentsound";
	}
}
