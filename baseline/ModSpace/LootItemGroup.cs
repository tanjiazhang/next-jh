using System.Collections.Generic;

namespace ModSpace;

public class LootItemGroup : UIItemData
{
	public List<LootItem> list = new List<LootItem>();

	public long groupId;

	public override long GetId()
	{
		return groupId;
	}

	public override string GetName()
	{
		List<string> list = new List<string>();
		foreach (LootItem item in this.list)
		{
			list.Add($"{item.GetName()}:{item.chance}");
		}
		return string.Join(" ", list.ToArray());
	}
}
