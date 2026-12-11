public struct AutomatToken
{
	public enum Token
	{
		OPERATOR,
		COMPARATOR,
		FUNCTION,
		NUMBER,
		STRING,
		PARAM,
		PTR,
		CHANGE_ANSWER,
		INVALID,
		INTEGER
	}

	public Token type;

	private float numValue;

	private string strValue;

	private int integer;

	public static AutomatToken ZeroAutomatToken;

	public float number
	{
		get
		{
			return numValue;
		}
		set
		{
			numValue = value;
		}
	}

	public string str
	{
		get
		{
			return strValue;
		}
		set
		{
			strValue = value;
		}
	}

	public int numberInt => (int)number;

	public int Integer
	{
		get
		{
			return integer;
		}
		set
		{
			integer = value;
		}
	}

	public AutomatToken(Token t = Token.INVALID)
	{
		type = t;
		numValue = 0f;
		strValue = null;
		integer = 0;
	}

	public void Reset()
	{
		type = Token.INVALID;
		numValue = 0f;
		strValue = null;
		integer = 0;
	}

	public bool IsNumber()
	{
		return type == Token.NUMBER;
	}

	public bool IsString()
	{
		return type == Token.STRING;
	}

	public bool IsPTR()
	{
		return type == Token.PTR;
	}

	public bool IsInteger()
	{
		return type == Token.INTEGER;
	}

	public bool IsValid()
	{
		return type != Token.INVALID;
	}
}
