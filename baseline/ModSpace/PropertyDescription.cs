using System;
using System.Reflection;

namespace ModSpace;

public class PropertyDescription : UIItemData
{
	public PropertyDescription parent;

	public object target;

	public FieldInfo memberInfo;

	public MyCustomAttribute myCustomAttribute;

	public Action<object> _callBack;
}
