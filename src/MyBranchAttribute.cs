using System;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
public class MyBranchAttribute : Attribute
{
	public string MethodName { get; }

	public MyBranchAttribute(string methodName)
	{
		MethodName = methodName;
	}
}
