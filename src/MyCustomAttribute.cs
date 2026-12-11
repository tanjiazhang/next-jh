using System;
using ModSpace;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
public class MyCustomAttribute : Attribute
{
	public LocalStringType Name { get; }

	public LocalStringType Description { get; }

	public string ShowCondition { get; }

	public InputGroupType Type { get; }

	public bool IsIcon { get; }

	public MyCustomAttribute(LocalStringType name, LocalStringType description, InputGroupType type = InputGroupType.None, string showCondition = "", bool isIcon = false)
	{
		Name = name;
		Description = description;
		Type = type;
		ShowCondition = showCondition;
		IsIcon = isIcon;
	}
}
