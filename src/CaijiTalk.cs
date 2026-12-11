using System.Collections.Generic;

public class CaijiTalk
{
	public static Dictionary<int, CaijiTalk> mTemplateList = new Dictionary<int, CaijiTalk>();

	public int id;

	public int groupid;

	public int npcid;

	public int itemid;

	public int chatlangid;

	public int nameid;

	public int moduleId;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			CaijiTalk caijiTalk = new CaijiTalk();
			int num = 0;
			int.TryParse(array[num++], out caijiTalk.id);
			int.TryParse(array[num++], out caijiTalk.groupid);
			int.TryParse(array[num++], out caijiTalk.npcid);
			int.TryParse(array[num++], out caijiTalk.itemid);
			int.TryParse(array[num++], out caijiTalk.chatlangid);
			int.TryParse(array[num++], out caijiTalk.nameid);
			int.TryParse(array[num++], out caijiTalk.moduleId);
			mTemplateList.Add(caijiTalk.id, caijiTalk);
		}
	}

	public static string GetTableName()
	{
		return "caiji_talk";
	}
}
