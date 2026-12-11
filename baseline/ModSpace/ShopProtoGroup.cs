using System.Collections.Generic;

namespace ModSpace;

public class ShopProtoGroup : UIItemData
{
	public List<ShopProto> list = new List<ShopProto>();

	public long groupId;

	public override long GetId()
	{
		return groupId;
	}

	public override string GetName()
	{
		List<string> list = new List<string>();
		foreach (ShopProto item in this.list)
		{
			list.Add($"{item.GetName()}:{item.itemcount},{item.costMoney}");
		}
		return string.Join(" ", list.ToArray());
	}
}
