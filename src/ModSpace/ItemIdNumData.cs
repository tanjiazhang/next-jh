namespace ModSpace;

public class ItemIdNumData
{
	[MyCustom(LocalStringType.modreflect_itemidnum_id_name, LocalStringType.None, InputGroupType.ItemGroup, "", false)]
	public long itemId;

	[MyCustom(LocalStringType.modreflect_itemid_count_name, LocalStringType.None, InputGroupType.None, "", false)]
	public int count;

	public string ToStringDB()
	{
		return $"{itemId}|{count}";
	}
}
