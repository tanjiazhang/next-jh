namespace ModSpace;

public class ECT_ISBEATSOMENPC
{
	[MyCustom(LocalStringType.modreflect_ectis_id_name, LocalStringType.None, InputGroupType.NpcGroup, "", false)]
	public long npcid;

	[MyCustom(LocalStringType.modreflect_ectis_kill_name, LocalStringType.modreflect_ectis_kill_des, InputGroupType.None, "", false)]
	public bool killed;
}
