using System.Collections.Generic;

namespace SweetPotato;

public struct MMemoryUsageInfo
{
	public long IncludedMemory { get; set; }

	public long ExcludedMemory { get; set; }

	public int IncludedFieldCount { get; set; }

	public int ExcludedFieldCount { get; set; }

	public List<MFieldDetail> FieldDetails { get; set; }

	public long TotalMemory => IncludedMemory + ExcludedMemory;

	public void Merge(MMemoryUsageInfo usage)
	{
		IncludedMemory += usage.IncludedMemory;
		ExcludedMemory += usage.ExcludedMemory;
		IncludedFieldCount += usage.IncludedFieldCount;
		ExcludedFieldCount += usage.ExcludedFieldCount;
		if (FieldDetails == null)
		{
			FieldDetails = new List<MFieldDetail>();
		}
		if (usage.FieldDetails == null)
		{
			return;
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		for (int i = 0; i < FieldDetails.Count; i++)
		{
			dictionary[FieldDetails[i].FieldName] = i;
		}
		foreach (MFieldDetail fieldDetail in usage.FieldDetails)
		{
			if (dictionary.TryGetValue(fieldDetail.FieldName, out var value))
			{
				MFieldDetail value2 = FieldDetails[value];
				value2.MemorySize += fieldDetail.MemorySize;
				FieldDetails[value] = value2;
			}
			else
			{
				FieldDetails.Add(fieldDetail);
			}
		}
	}
}
