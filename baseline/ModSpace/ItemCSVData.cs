using System.Collections.Generic;

namespace ModSpace;

internal class ItemCSVData<T> : UIItemData
{
	public static Dictionary<long, T> mTemplateList = new Dictionary<long, T>();
}
