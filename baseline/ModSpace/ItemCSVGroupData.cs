using System.Collections.Generic;

namespace ModSpace;

internal class ItemCSVGroupData<T, T2> : ItemCSVData<T>
{
	public static Dictionary<long, T2> mTemplateGroupList = new Dictionary<long, T2>();
}
