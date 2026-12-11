using System;
using System.Collections.Generic;
using System.Linq;

namespace ModSpace;

public class SetDataGrid : UIModItemGrid
{
	private object data;

	public void OnInit(UIItemData _data)
	{
		data = _data;
		Refresh();
	}

	public override void Refresh()
	{
		if (data is PropertyDescription)
		{
			PropertyDescription propertyDescription = data as PropertyDescription;
			List<UIItemData> dataProvider = ((IEnumerable<PropertyDescription>)ReflectMethod.GetProperty(propertyDescription.memberInfo.GetValue(propertyDescription.target), propertyDescription)).Select((Func<PropertyDescription, UIItemData>)((PropertyDescription e) => e)).ToList();
			base.DataProvider = dataProvider;
		}
		else
		{
			List<UIItemData> dataProvider2 = ((IEnumerable<PropertyDescription>)ReflectMethod.GetProperty(data)).Select((Func<PropertyDescription, UIItemData>)((PropertyDescription e) => e)).ToList();
			base.DataProvider = dataProvider2;
		}
	}
}
