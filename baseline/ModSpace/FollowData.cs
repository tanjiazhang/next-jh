namespace ModSpace;

public class FollowData
{
	[MyCustom(LocalStringType.modreflect_follow_npc_name, LocalStringType.None, InputGroupType.None, "", false)]
	public long NpcId;

	[MyCustom(LocalStringType.modreflect_follow_min_name, LocalStringType.None, InputGroupType.None, "", false)]
	public float DisMin;

	[MyCustom(LocalStringType.modreflect_follow_max_name, LocalStringType.None, InputGroupType.None, "", false)]
	public float DisMax;
}
