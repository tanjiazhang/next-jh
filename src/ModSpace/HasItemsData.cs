using System.Collections.Generic;

namespace ModSpace;

public class HasItemsData
{
	[MyCustom(LocalStringType.modreflect_haitem_item_name, LocalStringType.None, InputGroupType.None, "", false)]
	public List<ItemIdNumData> items = new List<ItemIdNumData>();
}
