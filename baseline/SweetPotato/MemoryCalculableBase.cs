using System.Collections.Generic;

namespace SweetPotato;

public abstract class MemoryCalculableBase : IMemoryMeasurable
{
	public virtual long CalculateMemorySize()
	{
		return MemoryMeasurementUtility.Calculate(this).IncludedMemory;
	}

	public virtual string GetMemoryUsageReport()
	{
		return MemoryMeasurementUtility.GenerateReport(MemoryMeasurementUtility.Calculate(this), GetType().Name);
	}

	public virtual MMemoryUsageInfo GetDetailedMemoryResult()
	{
		return MemoryMeasurementUtility.Calculate(this);
	}

	public virtual List<string> GetExcludedFields()
	{
		MMemoryUsageInfo mMemoryUsageInfo = MemoryMeasurementUtility.Calculate(this);
		List<string> list = new List<string>();
		foreach (MFieldDetail fieldDetail in mMemoryUsageInfo.FieldDetails)
		{
			if (!fieldDetail.IsIncluded)
			{
				list.Add(fieldDetail.FieldName);
			}
		}
		return list;
	}
}
