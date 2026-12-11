using System;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class MyEnumFlagAttribute : Attribute
{
	public Type enumType { get; }

	public MyEnumFlagAttribute(Type name)
	{
		enumType = name;
	}
}
