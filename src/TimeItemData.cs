using SweetPotato;

public class TimeItemData : UIItemData
{
	public TimeType type;

	public int data;

	public string content;

	public TimeItemData(TimeType type, int data)
	{
		this.type = type;
		this.data = data;
		switch (type)
		{
		case TimeType.YEAR:
			content = data.ToString();
			break;
		case TimeType.MONTH:
		case TimeType.DAY:
			content = data.ToString();
			break;
		case TimeType.HOUR:
			content = LocalStringArray.DI_ZHI[data];
			break;
		}
	}
}
