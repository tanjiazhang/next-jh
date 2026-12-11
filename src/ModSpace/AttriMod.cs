namespace ModSpace;

public class AttriMod
{
	[MyCustom(LocalStringType.modreflect_attmod_id_name, LocalStringType.None, InputGroupType.None, "", false)]
	public AttriType attri;

	[MyCustom(LocalStringType.modreflect_attmod_val_name, LocalStringType.None, InputGroupType.None, "", false)]
	public int value;
}
