using System.Collections.Generic;

public class QuestRewardExt
{
	public static int MAX_QUEST_EXT_REWARD_NUM = 4;

	public static Dictionary<uint, QuestRewardExt> mTemplateList = new Dictionary<uint, QuestRewardExt>();

	public uint Id;

	public uint requireClass;

	public uint questId;

	public uint[] reward_item = new uint[MAX_QUEST_EXT_REWARD_NUM];

	public uint[] reward_itemcount = new uint[MAX_QUEST_EXT_REWARD_NUM];

	public uint importantReward;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			QuestRewardExt questRewardExt = new QuestRewardExt();
			int num = 0;
			uint.TryParse(array[num++], out questRewardExt.Id);
			uint.TryParse(array[num++], out questRewardExt.requireClass);
			uint.TryParse(array[num++], out questRewardExt.questId);
			for (int i = 0; i < MAX_QUEST_EXT_REWARD_NUM; i++)
			{
				uint.TryParse(array[num++], out questRewardExt.reward_item[i]);
			}
			for (int j = 0; j < MAX_QUEST_EXT_REWARD_NUM; j++)
			{
				uint.TryParse(array[num++], out questRewardExt.reward_itemcount[j]);
			}
			uint.TryParse(array[num++], out questRewardExt.importantReward);
			mTemplateList.Add(questRewardExt.Id, questRewardExt);
		}
	}

	public static string GetTableName()
	{
		return "quest_reward_ext";
	}
}
