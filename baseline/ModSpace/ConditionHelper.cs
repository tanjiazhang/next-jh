using System.Collections.Generic;

namespace ModSpace;

public class ConditionHelper
{
	public static Dictionary<conditiontype, string> CheckDir = new Dictionary<conditiontype, string>
	{
		{
			conditiontype.onposition,
			"targetNpcDisData"
		},
		{
			conditiontype.gotoposition,
			"targetNpcDisData"
		},
		{
			conditiontype.follow,
			"followData"
		},
		{
			conditiontype.talkedtonpc,
			"talkIdsData"
		},
		{
			conditiontype.talktonpc,
			"npcIdData"
		},
		{
			conditiontype.hasitem,
			"hasItemsData"
		},
		{
			conditiontype.CheckTimeAchived,
			"waittime"
		},
		{
			conditiontype.CheckPlayerMakeItem,
			"itemIdData"
		},
		{
			conditiontype.finishedquest,
			"questIdData"
		},
		{
			conditiontype.kill,
			"npcIdsData"
		},
		{
			conditiontype.win,
			"npcIdsData"
		}
	};
}
