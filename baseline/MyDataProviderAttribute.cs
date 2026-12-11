using System;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class MyDataProviderAttribute : Attribute
{
	public string MethodName { get; }

	public MyDataProviderAttribute(string name)
	{
		MethodName = name;
	}
}
