using System.Collections.Generic;

namespace SweetPotato;

public class MenPaiZhongMenDaBiPrototype
{
	public static Dictionary<int, MenPaiZhongMenDaBiPrototype> mTemplateList = new Dictionary<int, MenPaiZhongMenDaBiPrototype>();

	public static Dictionary<int, List<MenPaiZhongMenDaBiPrototype>> mTemplateListByMenPaiId = new Dictionary<int, List<MenPaiZhongMenDaBiPrototype>>();

	public int id;

	public int menpaiId;

	public int shenfenLevel;

	public int playerPosSpawnPointId;

	public int targetPosSpawnPointId;

	public string guanzhongSpawnPointIds;

	public string reward1;

	public string reward2;

	public string reward3;

	public int[] targetNpcTemplateIds;

	public string addAttris;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			MenPaiZhongMenDaBiPrototype menPaiZhongMenDaBiPrototype = new MenPaiZhongMenDaBiPrototype();
			int num = 0;
			int.TryParse(array[num++], out menPaiZhongMenDaBiPrototype.id);
			int.TryParse(array[num++], out menPaiZhongMenDaBiPrototype.menpaiId);
			int.TryParse(array[num++], out menPaiZhongMenDaBiPrototype.shenfenLevel);
			int.TryParse(array[num++], out menPaiZhongMenDaBiPrototype.playerPosSpawnPointId);
			int.TryParse(array[num++], out menPaiZhongMenDaBiPrototype.targetPosSpawnPointId);
			menPaiZhongMenDaBiPrototype.guanzhongSpawnPointIds = StringPool.InternZero(array[num++]);
			menPaiZhongMenDaBiPrototype.reward1 = StringPool.InternZero(array[num++]);
			menPaiZhongMenDaBiPrototype.reward2 = StringPool.InternZero(array[num++]);
			menPaiZhongMenDaBiPrototype.reward3 = StringPool.InternZero(array[num++]);
			menPaiZhongMenDaBiPrototype.targetNpcTemplateIds = Tools.SplitToIntArray(array[num++], '|');
			menPaiZhongMenDaBiPrototype.addAttris = StringPool.InternZero(array[num++]);
			mTemplateList[menPaiZhongMenDaBiPrototype.id] = menPaiZhongMenDaBiPrototype;
			if (!mTemplateListByMenPaiId.ContainsKey(menPaiZhongMenDaBiPrototype.menpaiId))
			{
				mTemplateListByMenPaiId[menPaiZhongMenDaBiPrototype.menpaiId] = new List<MenPaiZhongMenDaBiPrototype>();
			}
			mTemplateListByMenPaiId[menPaiZhongMenDaBiPrototype.menpaiId].Add(menPaiZhongMenDaBiPrototype);
		}
	}

	public static string GetTableName()
	{
		return "menpaizhongmendabi";
	}

	public static List<MenPaiZhongMenDaBiPrototype> GetByMenPaiId(int menPaiId)
	{
		List<MenPaiZhongMenDaBiPrototype> value = new List<MenPaiZhongMenDaBiPrototype>();
		mTemplateListByMenPaiId.TryGetValue(menPaiId, out value);
		return value;
	}

	public static bool IsMeiPaiTiaoZhanProto(long id)
	{
		foreach (KeyValuePair<int, MenPaiZhongMenDaBiPrototype> mTemplate in mTemplateList)
		{
			if (mTemplate.Value.targetPosSpawnPointId == id)
			{
				return true;
			}
		}
		return false;
	}

	public static MenPaiZhongMenDaBiPrototype GetById(int id)
	{
		mTemplateList.TryGetValue(id, out var value);
		return value;
	}
}
