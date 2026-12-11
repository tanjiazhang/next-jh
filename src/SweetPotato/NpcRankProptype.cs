using System.Collections.Generic;

namespace SweetPotato;

public class NpcRankProptype
{
	public static Dictionary<long, NpcRankProptype> mTemplateList = new Dictionary<long, NpcRankProptype>();

	public int id;

	public long npcId;

	public string addItem;

	public int rank;

	public int mailDesId;

	public int chaKanWeiZhiCostMoney;

	public string rankItem;

	public static NpcRankProptype GetInfoById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			NpcRankProptype npcRankProptype = new NpcRankProptype();
			int num = 0;
			int.TryParse(array[num++], out npcRankProptype.id);
			long.TryParse(array[num++], out npcRankProptype.npcId);
			npcRankProptype.addItem = StringPool.InternZero(array[num++]);
			int.TryParse(array[num++], out npcRankProptype.rank);
			int.TryParse(array[num++], out npcRankProptype.mailDesId);
			int.TryParse(array[num++], out npcRankProptype.chaKanWeiZhiCostMoney);
			npcRankProptype.rankItem = StringPool.InternZero(array[num++]);
			mTemplateList[npcRankProptype.id] = npcRankProptype;
		}
	}

	public static string GetTableName()
	{
		return string.Format("{0}{1}", "npc_rank", AppGame.Instance.IsXiaNeJianHu ? "_xianejianghu" : (AppGame.Instance.IsZhenShiJiangHu ? "_zhenshijianghu" : ""));
	}
}
