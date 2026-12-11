using System;
using SweetPotato;

[Serializable]
public struct NeedKillNpcItem
{
	public long npcId;

	public long npcPropId;

	public string npcName;

	public int needKillCount;

	public int killedCount;

	public bool justWin;

	public bool justQieCuo;

	public string GetNpcName()
	{
		if (npcName.Contains("|"))
		{
			string[] array = npcName.Split("|");
			if (long.TryParse(array[0], out var result) && long.TryParse(array[1], out var result2))
			{
				if (result != 1)
				{
					return NpcPrototype.GetNameStr(result2);
				}
				if (WorldManager.Instance.GetEntity(result2, mbFromUI: true) is NpcEntity npcEntity)
				{
					return npcEntity.GetNpcName();
				}
			}
		}
		return npcName;
	}
}
