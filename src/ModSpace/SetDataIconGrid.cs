using System.Collections.Generic;

namespace ModSpace;

public class SetDataIconGrid : UIModItemGrid
{
	private object data;

	public void OnInit(UIItemData _data, List<string> paths)
	{
		data = _data;
		Refresh(_data, paths);
	}

	public void Refresh(UIItemData _data, List<string> paths)
	{
		List<UIItemData> list = new List<UIItemData>();
		for (int i = 0; i < paths.Count; i++)
		{
			list.Add(new ModIcon
			{
				path = paths[i],
				property = _data
			});
		}
		base.DataProvider = list;
	}
}
