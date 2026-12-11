namespace SweetPotato;

public static class StringPool
{
	public static readonly string ZeroString = "0";

	public static string InternZero(string value)
	{
		if (!(value == "0"))
		{
			return value;
		}
		return ZeroString;
	}
}
