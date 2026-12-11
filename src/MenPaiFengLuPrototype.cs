using System.Collections.Generic;
using SweetPotato;

public class MenPaiFengLuPrototype
{
	public static Dictionary<int, MenPaiFengLuPrototype> mTemplateList = new Dictionary<int, MenPaiFengLuPrototype>();

	public static Dictionary<int, MenPaiFengLuInfo> menpaiDir = new Dictionary<int, MenPaiFengLuInfo>();

	public int id;

	public int menpai;

	public int shenfen;

	public int level;

	public int pingfen;

	public string rewards;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			MenPaiFengLuPrototype menPaiFengLuPrototype = new MenPaiFengLuPrototype();
			int num = 0;
			int.TryParse(array[num++], out menPaiFengLuPrototype.id);
			int.TryParse(array[num++], out menPaiFengLuPrototype.menpai);
			int.TryParse(array[num++], out menPaiFengLuPrototype.shenfen);
			int.TryParse(array[num++], out menPaiFengLuPrototype.level);
			int.TryParse(array[num++], out menPaiFengLuPrototype.pingfen);
			menPaiFengLuPrototype.rewards = StringPool.InternZero(array[num++]);
			mTemplateList.Add(menPaiFengLuPrototype.id, menPaiFengLuPrototype);
			if (!menpaiDir.ContainsKey(menPaiFengLuPrototype.menpai))
			{
				MenPaiFengLuInfo value = new MenPaiFengLuInfo();
				menpaiDir.Add(menPaiFengLuPrototype.menpai, value);
			}
			if (!menpaiDir[menPaiFengLuPrototype.menpai].shenfenDir.ContainsKey(menPaiFengLuPrototype.shenfen))
			{
				menpaiDir[menPaiFengLuPrototype.menpai].shenfenDir.Add(menPaiFengLuPrototype.shenfen, new List<MenPaiFengLuPrototype>());
			}
			menpaiDir[menPaiFengLuPrototype.menpai].shenfenDir[menPaiFengLuPrototype.shenfen].Add(menPaiFengLuPrototype);
		}
	}

	public static MenPaiFengLuPrototype GetCurFengLuByPlayerLevel()
	{
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		MenPaiEntity menPai = playerEntity.GetMenPai();
		int npcMenPaiMenType = (int)menPai.GetNpcMenPaiMenType(playerEntity.guid);
		menpaiDir[menPai.m_MenPaiId].shenfenDir.TryGetValue(npcMenPaiMenType, out var value);
		if (value != null)
		{
			for (int num = value.Count - 1; num >= 0; num--)
			{
				if (menPai.entrustPingFen >= value[num].pingfen)
				{
					return value[num];
				}
			}
		}
		return null;
	}

	public static MenPaiFengLuPrototype GetInfoByID(int id)
	{
		if (mTemplateList.ContainsKey(id))
		{
			return mTemplateList[id];
		}
		return null;
	}

	public List<MenPaiFengLuRewardsInfo> GetRewards()
	{
		List<MenPaiFengLuRewardsInfo> list = new List<MenPaiFengLuRewardsInfo>();
		if (!Tools.IsStrAvailable(rewards))
		{
			return list;
		}
		string[] array = rewards.Split(";");
		for (int i = 0; i < array.Length; i++)
		{
			int[] array2 = Tools.SplitToIntArray(array[i], '|');
			list.Add(new MenPaiFengLuRewardsInfo(array2[0], array2[1]));
		}
		return list;
	}

	public static string GetTableName()
	{
		return "menpaifenglu";
	}
}
