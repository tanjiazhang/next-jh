using System.Collections.Generic;

public class RewardTaskPrize
{
	public static Dictionary<uint, uint> mTemplateList = new Dictionary<uint, uint>();

	public uint level;

	public uint itemboxid;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			RewardTaskPrize rewardTaskPrize = new RewardTaskPrize();
			int num = 0;
			uint.TryParse(array[num++], out rewardTaskPrize.level);
			uint.TryParse(array[num++], out rewardTaskPrize.itemboxid);
			mTemplateList.Add(rewardTaskPrize.level, rewardTaskPrize.itemboxid);
		}
	}

	public static string GetTableName()
	{
		return "rewardtaskprize";
	}
}
