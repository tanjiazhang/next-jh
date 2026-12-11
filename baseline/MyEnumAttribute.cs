using System;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class MyEnumAttribute : Attribute
{
	public LocalStringType Name { get; }

	public int Value { get; }

	public MyEnumAttribute(LocalStringType name, int v)
	{
		Name = name;
		Value = v;
	}
}
