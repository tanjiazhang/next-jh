namespace ModSpace;

public class BuffInfo
{
	[MyCustom(LocalStringType.modreflect_buff_id_name, LocalStringType.None, InputGroupType.SpellEffectGroup, "", false)]
	public long buffId;

	[MyCustom(LocalStringType.modreflect_buff_delay_name, LocalStringType.None, InputGroupType.None, "", false)]
	public int delayTime;

	public string ToStringDB()
	{
		if (buffId == 0L)
		{
			return "";
		}
		return string.Join("&", buffId, delayTime);
	}

	public void FromStringDB(string target)
	{
		int[] array = Tools.SplitToIntArray(target, '&');
		buffId = array[0];
		if (array.Length > 1)
		{
			delayTime = array[1];
		}
	}
}
