using System.Collections.Generic;
using SweetPotato;

public class DaZuoInfo
{
	public static Dictionary<long, DaZuoInfo> mTemplateList = new Dictionary<long, DaZuoInfo>();

	public long id;

	public int timetype;

	public int max;

	public string attri;

	public int nil;

	public int yang;

	public int yin;

	public int rou;

	public int gang;

	public int du;

	public static string GetTableName()
	{
		return string.Format("{0}{1}", "dazuoinfo", AppGame.Instance.IsXiaNeJianHu ? "_xianejianghu" : (AppGame.Instance.IsZhenShiJiangHu ? "_zhenshijianghu" : ""));
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			DaZuoInfo daZuoInfo = new DaZuoInfo();
			int num = 0;
			daZuoInfo.id = long.Parse(array[num++]);
			daZuoInfo.timetype = int.Parse(array[num++]);
			daZuoInfo.max = int.Parse(array[num++]);
			daZuoInfo.attri = StringPool.InternZero(array[num++]);
			daZuoInfo.nil = int.Parse(array[num++]);
			daZuoInfo.yang = int.Parse(array[num++]);
			daZuoInfo.yin = int.Parse(array[num++]);
			daZuoInfo.rou = int.Parse(array[num++]);
			daZuoInfo.gang = int.Parse(array[num++]);
			daZuoInfo.du = int.Parse(array[num++]);
			mTemplateList.Add(daZuoInfo.id, daZuoInfo);
		}
	}

	public static DaZuoInfo GetInfoById(long id)
	{
		if (mTemplateList.ContainsKey(id))
		{
			return mTemplateList[id];
		}
		return null;
	}
}
