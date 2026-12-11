using System.Collections.Generic;

namespace SweetPotato;

public class RandomEventsProtoType
{
	public int id;

	public int type;

	public int hasNpc;

	public string condition;

	public int targetCount;

	public int limittime;

	public int dialogId;

	public int rewardgroupid;

	public int rewardtype;

	public static Dictionary<int, RandomEventsProtoType> mTemplateList = new Dictionary<int, RandomEventsProtoType>();

	public static string GetTableName()
	{
		return "randomevents_prototype";
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			RandomEventsProtoType randomEventsProtoType = new RandomEventsProtoType();
			int num = 0;
			int.TryParse(array[num++], out randomEventsProtoType.id);
			int.TryParse(array[num++], out randomEventsProtoType.type);
			int.TryParse(array[num++], out randomEventsProtoType.hasNpc);
			randomEventsProtoType.condition = StringPool.InternZero(array[num++]);
			int.TryParse(array[num++], out randomEventsProtoType.targetCount);
			int.TryParse(array[num++], out randomEventsProtoType.limittime);
			int.TryParse(array[num++], out randomEventsProtoType.dialogId);
			int.TryParse(array[num++], out randomEventsProtoType.rewardgroupid);
			int.TryParse(array[num++], out randomEventsProtoType.rewardtype);
			mTemplateList.Add(randomEventsProtoType.id, randomEventsProtoType);
		}
	}

	public static RandomEventsProtoType GetProtoTypeById(int Id)
	{
		RandomEventsProtoType value = null;
		mTemplateList.TryGetValue(Id, out value);
		return value;
	}

	public static List<RandomEventsProtoType> GetProtoTypeByType(int eventType)
	{
		List<RandomEventsProtoType> list = new List<RandomEventsProtoType>();
		foreach (KeyValuePair<int, RandomEventsProtoType> mTemplate in mTemplateList)
		{
			if (mTemplate.Value.type == eventType)
			{
				list.Add(mTemplate.Value);
			}
		}
		return list;
	}
}
