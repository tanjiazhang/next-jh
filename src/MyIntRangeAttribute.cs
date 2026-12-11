using System;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class MyIntRangeAttribute : Attribute
{
	public int Min { get; }

	public int Max { get; }

	public MyIntRangeAttribute(int min, int max)
	{
		Min = min;
		Max = max;
	}
}
