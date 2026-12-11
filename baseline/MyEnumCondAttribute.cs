using System;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class MyEnumCondAttribute : Attribute
{
	public string MethodName { get; }

	public MyEnumCondAttribute(string name)
	{
		MethodName = name;
	}
}
