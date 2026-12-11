using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace ModSpace;

public class ConditionProtoData
{
	[MyCustom(LocalStringType.modreflect_coddata_param1_name, LocalStringType.None, InputGroupType.None, "ConditionShowCheck", false)]
	public TargetNpcDis targetNpcDisData;

	[MyCustom(LocalStringType.modreflect_coddata_param2_name, LocalStringType.None, InputGroupType.None, "ConditionShowCheck", false)]
	public FollowData followData;

	[MyCustom(LocalStringType.modreflect_coddata_param3_name, LocalStringType.None, InputGroupType.None, "ConditionShowCheck", false)]
	public TalkedIdsData talkIdsData;

	[MyCustom(LocalStringType.modreflect_coddata_param4_name, LocalStringType.None, InputGroupType.None, "ConditionShowCheck", false)]
	public NpcIdsData npcIdsData;

	[MyCustom(LocalStringType.modreflect_coddata_param5_name, LocalStringType.None, InputGroupType.None, "ConditionShowCheck", false)]
	public NpcIdData npcIdData;

	[MyCustom(LocalStringType.modreflect_coddata_param6_name, LocalStringType.None, InputGroupType.None, "ConditionShowCheck", false)]
	public HasItemsData hasItemsData;

	[MyCustom(LocalStringType.modreflect_coddata_param7_name, LocalStringType.None, InputGroupType.None, "ConditionShowCheck", false)]
	public WaitTimeData waittime;

	[MyCustom(LocalStringType.modreflect_coddata_param8_name, LocalStringType.None, InputGroupType.None, "ConditionShowCheck", false)]
	public QuestIdData questIdData;

	[MyCustom(LocalStringType.modreflect_coddata_param9_name, LocalStringType.None, InputGroupType.None, "ConditionShowCheck", false)]
	public ItemIdData itemIdData;

	public ConditionPrototype parent;

	public ConditionProtoData(ConditionPrototype parent)
	{
		targetNpcDisData = new TargetNpcDis();
		followData = new FollowData();
		talkIdsData = new TalkedIdsData();
		npcIdsData = new NpcIdsData();
		npcIdData = new NpcIdData();
		hasItemsData = new HasItemsData();
		waittime = new WaitTimeData();
		questIdData = new QuestIdData();
		itemIdData = new ItemIdData();
		this.parent = parent;
	}

	public bool ConditionShowCheck(FieldInfo info)
	{
		return parent.ConditionShowCheck(info);
	}

	public void FormString(string condition)
	{
		if (parent.type == conditiontype.onposition || parent.type == conditiontype.gotoposition)
		{
			string[] array = condition.Split(',');
			if (array.Length >= 3)
			{
				targetNpcDisData.pos = new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
				targetNpcDisData.Dis = 3f;
				if (array.Length >= 4)
				{
					targetNpcDisData.Dis = float.Parse(array[3]);
				}
				if (array.Length == 5)
				{
					targetNpcDisData.NpcId = int.Parse(array[4]);
				}
			}
		}
		else if (parent.type == conditiontype.talkedtonpc)
		{
			string[] array2 = condition.Split('|');
			for (int i = 0; i < array2.Length; i++)
			{
				long talkId = long.Parse(array2[i]);
				TalkDialogListId talkDialogListId = new TalkDialogListId();
				talkDialogListId.talkId = talkId;
				talkIdsData.talkIds = new List<TalkDialogListId>();
				talkIdsData.talkIds.Add(talkDialogListId);
			}
		}
		else if (parent.type == conditiontype.talktonpc)
		{
			long.TryParse(condition, out var result);
			this.npcIdData.npcId = result;
		}
		else if (parent.type == conditiontype.follow)
		{
			string[] array3 = condition.Split(',');
			followData.NpcId = int.Parse(array3[0]);
			followData.DisMin = float.Parse(array3[1]);
			followData.DisMax = float.Parse(array3[2]);
		}
		else if (parent.type == conditiontype.hasitem)
		{
			hasItemsData.items = new List<ItemIdNumData>();
			string[] array2 = condition.Split('&');
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array4 = array2[i].Split('|');
				if (array4.Length == 2)
				{
					long itemId = long.Parse(array4[0]);
					int count = int.Parse(array4[1]);
					ItemIdNumData itemIdNumData = new ItemIdNumData();
					itemIdNumData.itemId = itemId;
					itemIdNumData.count = count;
					hasItemsData.items.Add(itemIdNumData);
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("条件完成需要的物品字符串配置格式错误,ConditionPrototype.Id:{0}", parent.id);
				}
			}
		}
		else if (parent.type == conditiontype.win || parent.type == conditiontype.kill)
		{
			int[] array5 = Tools.SplitToIntArray(condition, '|');
			foreach (int num in array5)
			{
				NpcIdData npcIdData = new NpcIdData();
				npcIdData.npcId = num;
				npcIdsData.npcIds.Add(npcIdData);
			}
		}
		else if (parent.type == conditiontype.finishedquest)
		{
			questIdData = new QuestIdData();
			long.TryParse(condition, out questIdData.questId);
		}
		else if (parent.type == conditiontype.CheckTimeAchived)
		{
			waittime = new WaitTimeData();
			int.TryParse(condition, out waittime.waittime);
		}
		else if (parent.type == conditiontype.CheckPlayerMakeItem)
		{
			itemIdData = new ItemIdData();
			long.TryParse(condition, out itemIdData.itemId);
		}
	}

	public string ConditionToStringDB()
	{
		string result = "";
		if (parent.type == conditiontype.onposition || parent.type == conditiontype.gotoposition)
		{
			result = string.Join(",", targetNpcDisData.pos.x, targetNpcDisData.pos.y, targetNpcDisData.pos.z, targetNpcDisData.Dis);
		}
		else if (parent.type == conditiontype.talkedtonpc)
		{
			List<long> list = new List<long>();
			foreach (TalkDialogListId talkId in talkIdsData.talkIds)
			{
				list.Add(talkId.talkId);
			}
			result = string.Join("|", list);
		}
		else if (parent.type == conditiontype.talktonpc)
		{
			result = npcIdData.npcId.ToString();
		}
		else if (parent.type == conditiontype.follow)
		{
			result = string.Join(",", followData.NpcId, followData.DisMin, followData.DisMax);
		}
		else if (parent.type == conditiontype.hasitem)
		{
			if (hasItemsData.items.Count != 0)
			{
				List<long> list2 = new List<long>();
				List<long> list3 = new List<long>();
				for (int i = 0; i < hasItemsData.items.Count; i++)
				{
					list2.Add(hasItemsData.items[i].itemId);
					list3.Add(hasItemsData.items[i].count);
				}
				result = string.Join("&", list2.Zip(list3, (long a, long b) => $"{a}|{b}"));
			}
			else
			{
				result = "";
			}
		}
		else if (parent.type == conditiontype.win || parent.type == conditiontype.kill)
		{
			if (npcIdsData.npcIds.Count != 0)
			{
				List<long> list4 = new List<long>();
				for (int num = 0; num < npcIdsData.npcIds.Count; num++)
				{
					list4.Add(npcIdsData.npcIds[num].npcId);
				}
				result = string.Join("|", list4);
			}
		}
		else if (parent.type == conditiontype.finishedquest)
		{
			result = questIdData.questId.ToString();
		}
		else if (parent.type == conditiontype.CheckTimeAchived)
		{
			result = waittime.waittime.ToString();
		}
		else if (parent.type == conditiontype.CheckPlayerMakeItem)
		{
			result = itemIdData.itemId.ToString();
		}
		return result;
	}
}
