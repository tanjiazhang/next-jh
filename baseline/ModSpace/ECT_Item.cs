namespace ModSpace;

public class ECT_Item
{
	[MyCustom(LocalStringType.modreflect_ectitem_id_name, LocalStringType.None, InputGroupType.ItemGroup, "", false)]
	public long itemid;

	[MyCustom(LocalStringType.modreflect_ectitem_count_name, LocalStringType.None, InputGroupType.None, "", false)]
	public int itemcount;
}
