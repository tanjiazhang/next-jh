using System;
using System.Globalization;

[Serializable]
public struct Vector4Int : IFormattable
{
	public ushort _xyw;

	public ushort z;

	private const int XBits = 7;

	private const int YBits = 7;

	private const int WBits = 2;

	private const int XShift = 0;

	private const int YShift = 7;

	private const int WShift = 14;

	private const ushort XMask = 127;

	private const ushort YMask = 16256;

	private const ushort WMask = 49152;

	public static Vector4Int EmptyLink = new Vector4Int(100, 100, 65535, 3);

	public byte x
	{
		get
		{
			return (byte)(_xyw & 0x7F);
		}
		set
		{
			ushort num = Math.Min((ushort)value, (ushort)100);
			_xyw = (ushort)((_xyw & -128) | num);
		}
	}

	public byte y
	{
		get
		{
			return (byte)((_xyw >> 7) & 0x7F);
		}
		set
		{
			ushort num = Math.Min((ushort)value, (ushort)100);
			_xyw = (ushort)((_xyw & -16257) | (num << 7));
		}
	}

	public byte w
	{
		get
		{
			return (byte)((_xyw >> 14) & 3);
		}
		set
		{
			ushort num = Math.Min((ushort)value, (ushort)3);
			_xyw = (ushort)((_xyw & -49153) | (num << 14));
		}
	}

	public Vector4Int(int _x, int _y, int _z, int _w)
	{
		z = (ushort)_z;
		_xyw = 0;
		x = (byte)_x;
		y = (byte)_y;
		w = (byte)_w;
	}

	public bool Equals(Vector4Int other)
	{
		if (_xyw == other._xyw)
		{
			return z == other.z;
		}
		return false;
	}

	public static bool operator ==(Vector4Int l, Vector4Int r)
	{
		return l.Equals(r);
	}

	public static bool operator !=(Vector4Int l, Vector4Int r)
	{
		return !l.Equals(r);
	}

	public override bool Equals(object obj)
	{
		if (obj is Vector4Int other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (_xyw << 16) ^ z;
	}

	public override string ToString()
	{
		return $"({x}, {y}, {z}, {w})";
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		if (formatProvider == null)
		{
			formatProvider = CultureInfo.InvariantCulture.NumberFormat;
		}
		return "(" + x.ToString(format, formatProvider) + ", " + y.ToString(format, formatProvider) + ", " + z.ToString(format, formatProvider) + ", " + w.ToString(format, formatProvider) + ")";
	}
}
