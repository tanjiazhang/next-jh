using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class MailRelation
{
	public static Dictionary<int, MailRelation> mTemplateList = new Dictionary<int, MailRelation>();

	public static Dictionary<int, List<MailRelation>> mTemplateListByGroup = new Dictionary<int, List<MailRelation>>();

	public int id;

	public int relationGroup;

	public int type;

	public string param;

	public int popId;

	public int talkId;

	public int intervalTime;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			MailRelation mailRelation = new MailRelation();
			int num = 0;
			int.TryParse(array[num++], out mailRelation.id);
			int.TryParse(array[num++], out mailRelation.relationGroup);
			int.TryParse(array[num++], out mailRelation.type);
			mailRelation.param = StringPool.InternZero(array[num++]);
			int.TryParse(array[num++], out mailRelation.popId);
			int.TryParse(array[num++], out mailRelation.talkId);
			int.TryParse(array[num++], out mailRelation.intervalTime);
			mTemplateList[mailRelation.id] = mailRelation;
			if (!mTemplateListByGroup.ContainsKey(mailRelation.relationGroup))
			{
				mTemplateListByGroup.Add(mailRelation.relationGroup, new List<MailRelation>());
			}
			mTemplateListByGroup[mailRelation.relationGroup].Add(mailRelation);
		}
	}

	public static MailRelation GetInfoById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static MailRelation GetInfoByGroup(int _group)
	{
		if (mTemplateListByGroup.TryGetValue(_group, out var value))
		{
			return value[Random.Range(0, value.Count)];
		}
		return null;
	}

	public int GetPopStrID()
	{
		int[] randomTalkByNpcPopid = RandomTalk.GetRandomTalkByNpcPopid(popId);
		if (randomTalkByNpcPopid == null || randomTalkByNpcPopid.Length == 0)
		{
			return 0;
		}
		return randomTalkByNpcPopid[Random.Range(0, randomTalkByNpcPopid.Length)];
	}

	public int GetTalkStrID()
	{
		int[] randomTalkByNpcPopid = RandomTalk.GetRandomTalkByNpcPopid(talkId);
		if (randomTalkByNpcPopid == null || randomTalkByNpcPopid.Length == 0)
		{
			return 0;
		}
		return randomTalkByNpcPopid[Random.Range(0, randomTalkByNpcPopid.Length)];
	}

	public static string GetTableName()
	{
		return "mail_relation";
	}
}
