using System.Collections.Generic;

public class XuanShangEventGroupPrototype
{
	public int id;

	public int groupId;

	public int fieldEventId;

	public static Dictionary<int, XuanShangEventGroupPrototype> mTemplateList = new Dictionary<int, XuanShangEventGroupPrototype>();

	public static Dictionary<int, List<XuanShangEventGroupPrototype>> mTemplateListByGroupId = new Dictionary<int, List<XuanShangEventGroupPrototype>>();

	public static void CreateFromCsvRow(string[] array)
	{
		if (array != null)
		{
			XuanShangEventGroupPrototype xuanShangEventGroupPrototype = new XuanShangEventGroupPrototype();
			int num = 0;
			int.TryParse(array[num++], out xuanShangEventGroupPrototype.id);
			int.TryParse(array[num++], out xuanShangEventGroupPrototype.groupId);
			int.TryParse(array[num++], out xuanShangEventGroupPrototype.fieldEventId);
			mTemplateList[xuanShangEventGroupPrototype.id] = xuanShangEventGroupPrototype;
			if (!mTemplateListByGroupId.ContainsKey(xuanShangEventGroupPrototype.groupId))
			{
				mTemplateListByGroupId[xuanShangEventGroupPrototype.groupId] = new List<XuanShangEventGroupPrototype>();
			}
			mTemplateListByGroupId[xuanShangEventGroupPrototype.groupId].Add(xuanShangEventGroupPrototype);
		}
	}

	public static string GetTableName()
	{
		return "entrust_xuanshang_eventgroup_prototype";
	}
}
