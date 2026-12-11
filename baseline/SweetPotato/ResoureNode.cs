using System.Collections.Generic;

namespace SweetPotato;

public class ResoureNode
{
	public static Dictionary<int, ResoureNode> mTemplateList = new Dictionary<int, ResoureNode>();

	public int id;

	public string _path;

	public static ResoureNode GetResoureNodeById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static string GetPathById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value._path;
		}
		return "";
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			ResoureNode resoureNode = new ResoureNode();
			int num = 0;
			int.TryParse(array[num++], out resoureNode.id);
			resoureNode._path = StringPool.InternZero(array[num++]);
			mTemplateList[resoureNode.id] = resoureNode;
		}
	}

	public static string GetTableName()
	{
		return "resourcenode";
	}
}
