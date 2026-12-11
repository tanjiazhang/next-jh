using System.Collections.Generic;

namespace SweetPotato;

public class MakerPlayerProtype
{
	public static Dictionary<int, MakerPlayerProtype> mTemplateList = new Dictionary<int, MakerPlayerProtype>();

	public int id;

	public int type;

	public string strName;

	public static MakerPlayerProtype GetProtypeById(int id)
	{
		if (mTemplateList.TryGetValue((byte)id, out var value))
		{
			return value;
		}
		return null;
	}

	public static List<string> GetNameListByType(MakerPlayerType type)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<int, MakerPlayerProtype> mTemplate in mTemplateList)
		{
			if (mTemplate.Value != null && !string.IsNullOrEmpty(mTemplate.Value.strName) && !(mTemplate.Value.strName == "0") && mTemplate.Value.type == (int)type)
			{
				list.Add(mTemplate.Value.strName);
			}
		}
		return list;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		new List<int>();
		if (array.Length != 0)
		{
			MakerPlayerProtype makerPlayerProtype = new MakerPlayerProtype();
			int num = 0;
			int.TryParse(array[num++], out makerPlayerProtype.id);
			int.TryParse(array[num++], out makerPlayerProtype.type);
			makerPlayerProtype.strName = StringPool.InternZero(array[num++]);
			mTemplateList[makerPlayerProtype.id] = makerPlayerProtype;
		}
	}

	public static string GetTableName()
	{
		return "makerplayer_prototype";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				value.strName = array[num++];
			}
		}
	}
}
