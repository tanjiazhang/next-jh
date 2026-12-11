using System;
using System.IO;

public class AutomatCommon
{
	public enum EInstr
	{
		OP_FIRST_OP = 0,
		OP_ADD = 0,
		OP_SUB = 1,
		OP_MUL = 2,
		OP_DIV = 3,
		OP_MOD = 4,
		OP_NOT = 5,
		OP_AND = 6,
		OP_OR = 7,
		OP_BITAND = 8,
		OP_BITOR = 9,
		OP_BITXOR = 10,
		OP_UADD = 11,
		OP_USUB = 12,
		OP_LAST_OP = 12,
		CMP_FIRST_CMP = 20,
		CMP_EQ = 20,
		CMP_NEQ = 21,
		CMP_LT = 22,
		CMP_GT = 23,
		CMP_LTE = 24,
		CMP_GTE = 25,
		CMP_LAST_CMP = 25,
		FUNC = 30,
		FAST_FUNC = 31,
		CONSTANT = 40,
		STRING = 50,
		PARAM = 60,
		CONSTINT = 70
	}

	public enum UpdateMode
	{
		STATE_UPDATE,
		STATE_CTOR,
		STATE_DTOR
	}

	private static bool s_bEndianInit;

	private static bool s_bIsBigEndian;

	public static bool IsBigEndian()
	{
		if (s_bEndianInit)
		{
			return s_bIsBigEndian;
		}
		if (BitConverter.GetBytes(1u)[0] == 0)
		{
			s_bIsBigEndian = true;
		}
		s_bEndianInit = true;
		return s_bIsBigEndian;
	}

	public static int Swap(int value, bool doSwap)
	{
		int result = value;
		if (doSwap)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			byte b = bytes[0];
			bytes[0] = bytes[3];
			bytes[3] = b;
			b = bytes[1];
			bytes[1] = bytes[2];
			result = BitConverter.ToInt32(bytes, 0);
		}
		return result;
	}

	public static int RandomInt(int minValue, int maxValue)
	{
		return new Random().Next(minValue, maxValue);
	}

	public static float Swap(float value, bool doSwap)
	{
		float result = value;
		if (doSwap)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			byte b = bytes[0];
			bytes[0] = bytes[3];
			bytes[3] = b;
			b = bytes[1];
			bytes[1] = bytes[2];
			result = BitConverter.ToSingle(bytes, 0);
		}
		return result;
	}

	public static void ReadInt32(MemoryStream memorystream, out int value)
	{
		byte[] array = new byte[4];
		memorystream.Read(array, 0, 4);
		value = BitConverter.ToInt32(array, 0);
	}

	public static void ReadUInt32(MemoryStream memorystream, out uint value)
	{
		byte[] array = new byte[4];
		memorystream.Read(array, 0, 4);
		value = BitConverter.ToUInt32(array, 0);
	}

	public static void ReadString(MemoryStream memorystream, out byte[] value)
	{
		ReadInt32(memorystream, out var value2);
		value = new byte[value2];
		memorystream.Read(value, 0, value2);
	}

	public static void ReadString(MemoryStream memorystream, out byte[] value, int size)
	{
		value = new byte[size];
		memorystream.Read(value, 0, size);
	}
}
