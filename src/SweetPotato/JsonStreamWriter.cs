using System.IO;
using System.Text;

namespace SweetPotato;

public class JsonStreamWriter : StreamWriter
{
	private readonly char[] intCharBuffer = new char[12];

	private char[] numberCharBuffer = new char[21];

	public JsonStreamWriter(Stream stream)
		: base(stream)
	{
	}

	public JsonStreamWriter(Stream stream, Encoding encoding)
		: base(stream, encoding)
	{
	}

	private void WriteNoGC(int value)
	{
		int num = numberCharBuffer.Length;
		uint num2 = (uint)((value < 0) ? (-value) : value);
		do
		{
			numberCharBuffer[--num] = (char)(48 + num2 % 10);
			num2 /= 10;
		}
		while (num2 != 0);
		if (value < 0)
		{
			numberCharBuffer[--num] = '-';
		}
		int count = numberCharBuffer.Length - num;
		Write(numberCharBuffer, num, count);
	}

	public void WriteNoGC(long value)
	{
		int num = numberCharBuffer.Length;
		ulong num2 = (ulong)((value < 0) ? (-value) : value);
		do
		{
			numberCharBuffer[--num] = (char)(48 + num2 % 10);
			num2 /= 10;
		}
		while (num2 != 0);
		if (value < 0)
		{
			numberCharBuffer[--num] = '-';
		}
		int count = numberCharBuffer.Length - num;
		Write(numberCharBuffer, num, count);
	}

	public void WriteNoGC(ulong value)
	{
		int num = numberCharBuffer.Length;
		ulong num2 = value;
		do
		{
			numberCharBuffer[--num] = (char)(48 + num2 % 10);
			num2 /= 10;
		}
		while (num2 != 0);
		int count = numberCharBuffer.Length - num;
		Write(numberCharBuffer, num, count);
	}

	private void WriteNoGC(uint value)
	{
		int num = numberCharBuffer.Length;
		uint num2 = value;
		do
		{
			numberCharBuffer[--num] = (char)(48 + num2 % 10);
			num2 /= 10;
		}
		while (num2 != 0);
		int count = numberCharBuffer.Length - num;
		Write(numberCharBuffer, num, count);
	}

	public override void Write(long value)
	{
		WriteNoGC(value);
	}

	public override void Write(ulong value)
	{
		WriteNoGC(value);
	}

	public override void Write(int value)
	{
		WriteNoGC(value);
	}

	public override void Write(uint value)
	{
		WriteNoGC(value);
	}
}
