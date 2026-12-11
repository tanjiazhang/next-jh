using System.Collections.Generic;

namespace SweetPotato;

public class JingMai_node_zhoutian : UIItemData
{
	public static Dictionary<int, JingMai_node_zhoutian> mTemplateList = new Dictionary<int, JingMai_node_zhoutian>();

	public int id;

	public string nodeGroupStr;

	public int wordentrygroup;

	public List<int> nodeGroupList = new List<int>();

	public static JingMai_node_zhoutian GetInfoById(int id)
	{
		if (mTemplateList.TryGetValue((short)id, out var value))
		{
			return value;
		}
		return null;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		JingMai_node_zhoutian jingMai_node_zhoutian = new JingMai_node_zhoutian();
		int num = 0;
		int.TryParse(array[num++], out jingMai_node_zhoutian.id);
		jingMai_node_zhoutian.nodeGroupStr = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out jingMai_node_zhoutian.wordentrygroup);
		mTemplateList[jingMai_node_zhoutian.id] = jingMai_node_zhoutian;
		if (Tools.IsStrAvailable(jingMai_node_zhoutian.nodeGroupStr))
		{
			string[] array2 = jingMai_node_zhoutian.nodeGroupStr.Split('&');
			foreach (string s in array2)
			{
				jingMai_node_zhoutian.nodeGroupList.Add(int.Parse(s));
			}
		}
	}

	public static string GetTableName()
	{
		return "jingmai_node_zhoutian";
	}

	public static List<int> GetSameZhouTianList(int zhoutianGroupId)
	{
		List<int> result = new List<int>();
		JingMai_node_zhoutian infoById = GetInfoById(zhoutianGroupId);
		if (infoById != null)
		{
			result = infoById.nodeGroupList;
		}
		return result;
	}

	public static List<JingMai_node_zhoutian> GetAllZhouTianGroup(int nodeGroupId)
	{
		List<JingMai_node_zhoutian> list = new List<JingMai_node_zhoutian>();
		foreach (KeyValuePair<int, JingMai_node_zhoutian> mTemplate in mTemplateList)
		{
			if (mTemplate.Value.nodeGroupList.Contains(nodeGroupId))
			{
				list.Add(mTemplate.Value);
			}
		}
		return list;
	}
}
