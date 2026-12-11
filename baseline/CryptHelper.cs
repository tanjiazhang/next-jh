using System;
using System.Text;

public class CryptHelper
{
	private const string sKey = "sweetgame";

	private const string sIV = "sweetgame";

	public static string EncryptString(string Value)
	{
		return Value;
	}

	public static string DecryptString(string Value)
	{
		return Value;
	}

	public static string ConvertStringToNumbers(string strValue)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in strValue)
		{
			stringBuilder.Append(Convert.ToString(c, 16));
		}
		return stringBuilder.ToString();
	}

	public static byte[] Obfuscator(byte[] value, byte c)
	{
		for (int i = 0; i < Math.Min(value.Length, 200); i++)
		{
			value[i] ^= c;
		}
		return value;
	}
}
