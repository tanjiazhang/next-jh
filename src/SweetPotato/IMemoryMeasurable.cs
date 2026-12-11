namespace SweetPotato;

public interface IMemoryMeasurable
{
	long CalculateMemorySize();

	string GetMemoryUsageReport();
}
