using System.Collections.Generic;
using UnityEngine;

public class JailTorture
{
	public static Dictionary<int, JailTorture> mTemplateList = new Dictionary<int, JailTorture>();

	public static Dictionary<int, List<JailTorture>> mGroupList = new Dictionary<int, List<JailTorture>>();

	public int id;

	public int group;

	public int talkid;

	public int value;

	public static string GetTableName()
	{
		return "jailtorture";
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			JailTorture jailTorture = new JailTorture();
			int num = 0;
			jailTorture.id = int.Parse(array[num++]);
			jailTorture.group = int.Parse(array[num++]);
			jailTorture.talkid = int.Parse(array[num++]);
			jailTorture.value = int.Parse(array[num++]);
			mTemplateList.Add(jailTorture.id, jailTorture);
			if (!mGroupList.ContainsKey(jailTorture.group))
			{
				mGroupList.Add(jailTorture.group, new List<JailTorture>());
			}
			mGroupList[jailTorture.group].Add(jailTorture);
		}
	}

	public static JailTorture GetInfoById(int id)
	{
		if (mTemplateList.ContainsKey(id))
		{
			return mTemplateList[id];
		}
		return null;
	}

	public static List<JailTorture> GetInfoListByGroup(int groupId)
	{
		if (mGroupList.ContainsKey(groupId))
		{
			return mGroupList[groupId];
		}
		return null;
	}

	public static JailTorture GetInfoByGroup(int groupId)
	{
		List<JailTorture> infoListByGroup = GetInfoListByGroup(groupId);
		int num = Random.Range(0, infoListByGroup.Count);
		if (num < infoListByGroup.Count)
		{
			return infoListByGroup[num];
		}
		return null;
	}
}
