using System;

namespace SweetPotato;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class MemoryIncludeAttribute : Attribute
{
	public bool Include { get; }

	public string Description { get; set; }

	public MemoryIncludeAttribute(bool include = true)
	{
		Include = include;
	}
}
