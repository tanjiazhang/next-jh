using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;

namespace ModSpace;

public class ReflectListGridInnerGrid : UIModItemGrid
{
	public ItemDataObject _Data;

	public ReflectListGridInnerSlot _Parent;

	protected override void Awake()
	{
		base.Awake();
	}

	public override void Refresh()
	{
		List<PropertyDescription> property = ReflectMethod.GetProperty(_Data.target, _Data.parent);
		if (_Data.target is ReflectListObjectForm.KeyPairValue)
		{
			_ = _Data.target;
			foreach (PropertyDescription item in property)
			{
				if (Singleton<LocalMgr>.Instance.GetStr((int)item.myCustomAttribute.Name) == "Key")
				{
					item._callBack = delegate(object obj)
					{
						_Parent._Parent.OnChangeKey(obj);
					};
				}
			}
		}
		base.DataProvider = ((IEnumerable<PropertyDescription>)property).Select((Func<PropertyDescription, UIItemData>)((PropertyDescription e) => e)).ToList();
	}
}
