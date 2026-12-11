using System.Collections.Generic;
using SweetPotato;

public class ChuanWen : UIItemData
{
	public enum ChuanWenType
	{
		CWT_JU_QING,
		CWT_XIA_KE,
		CWT_WU_PING,
		CWT_WU_XUE,
		CWT_XIAN_TAN
	}

	public static Dictionary<int, ChuanWen> mTemplateList = new Dictionary<int, ChuanWen>();

	public static int MAX_QUEST_REWARD_NUM = 4;

	public int Id;

	public string title;

	public string content;

	public string contentevent;

	public int roleId;

	public string name;

	public byte type;

	public bool istag;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			ChuanWen chuanWen = new ChuanWen();
			int num = 0;
			int.TryParse(array[num++], out chuanWen.Id);
			chuanWen.title = StringPool.InternZero(array[num++]);
			chuanWen.content = StringPool.InternZero(array[num++]);
			chuanWen.contentevent = StringPool.InternZero(array[num++]);
			int.TryParse(array[num++], out chuanWen.roleId);
			chuanWen.name = StringPool.InternZero(array[num++]);
			byte.TryParse(array[num++], out chuanWen.type);
			mTemplateList.Add(chuanWen.Id, chuanWen);
		}
	}

	public static string GetTableName()
	{
		return "chuan_wen";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var _);
		}
	}

	public static ChuanWen GetChuanWenById(int id)
	{
		ChuanWen value = null;
		if (mTemplateList.TryGetValue(id, out value))
		{
			return value;
		}
		if (id != 0)
		{
			DebugManager.ExDebugLogErrorFormat("配置文件中没有该传闻id：{0}", id);
		}
		return value;
	}
}
