using System.Collections.Generic;
using SweetPotato;

public class JailInfo
{
	public static Dictionary<long, JailInfo> mTemplateList = new Dictionary<long, JailInfo>();

	public static Dictionary<int, List<JailInfo>> mGroupList = new Dictionary<int, List<JailInfo>>();

	public int id;

	public int group;

	public int script;

	public int move;

	public int length;

	public int npcid;

	public float range;

	public static string GetTableName()
	{
		return "jailinfo";
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			JailInfo jailInfo = new JailInfo();
			int num = 0;
			jailInfo.id = int.Parse(array[num++]);
			jailInfo.group = int.Parse(array[num++]);
			jailInfo.script = int.Parse(array[num++]);
			jailInfo.move = int.Parse(array[num++]);
			jailInfo.length = int.Parse(array[num++]);
			jailInfo.npcid = int.Parse(array[num++]);
			float.TryParse(array[num++], out jailInfo.range);
			mTemplateList.Add(jailInfo.npcid, jailInfo);
			if (!mGroupList.ContainsKey(jailInfo.group))
			{
				mGroupList.Add(jailInfo.group, new List<JailInfo>());
			}
			mGroupList[jailInfo.group].Add(jailInfo);
		}
	}

	public static JailInfo GetInfoById(long id)
	{
		if (mTemplateList.ContainsKey(id))
		{
			return mTemplateList[id];
		}
		return null;
	}

	public static List<JailInfo> GetInfoListByGroup(int groupId)
	{
		if (mGroupList.ContainsKey(groupId))
		{
			return mGroupList[groupId];
		}
		return null;
	}

	public static JailInfo GetInfoByGroup(int groupId)
	{
		List<JailInfo> infoListByGroup = GetInfoListByGroup(groupId);
		for (int i = 0; i < infoListByGroup.Count; i++)
		{
			if ((WorldManager.Instance.GetEntity(infoListByGroup[i].npcid) as NpcEntity).m_JailNpcId == 0L)
			{
				return infoListByGroup[i];
			}
		}
		return null;
	}

	public static int GetEmptyJailCountByGroup(int groupId)
	{
		List<JailInfo> infoListByGroup = GetInfoListByGroup(groupId);
		int num = 0;
		for (int i = 0; i < infoListByGroup.Count; i++)
		{
			if ((WorldManager.Instance.GetEntity(infoListByGroup[i].npcid) as NpcEntity).m_JailNpcId == 0L)
			{
				num++;
			}
		}
		return num;
	}
}
