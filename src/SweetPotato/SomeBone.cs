namespace SweetPotato;

public class SomeBone
{
	public int guid;

	private int goodwill;

	private int goodevil;

	private int hate;

	public SomeBone()
	{
	}

	public SomeBone(int _guid)
	{
		guid = _guid;
	}

	public void ChangeUnitSocialData(SomeDataType type, int data)
	{
		switch (type)
		{
		case SomeDataType.DATA_HAO_GAN:
			goodwill += data;
			break;
		case SomeDataType.DATA_SHAN_E:
			goodevil += data;
			break;
		case SomeDataType.DATA_HATE:
			hate += data;
			break;
		case (SomeDataType)3:
			break;
		}
	}

	public int GetUnitSocialData(SomeDataType type)
	{
		int result = 0;
		switch (type)
		{
		case SomeDataType.DATA_HAO_GAN:
			result = goodwill;
			break;
		case SomeDataType.DATA_SHAN_E:
			result = goodevil;
			break;
		case SomeDataType.DATA_HATE:
			result = hate;
			break;
		}
		return result;
	}
}
