using UnityEngine;

namespace ModSpace;

public class TargetNpcDis
{
	[MyCustom(LocalStringType.modreflect_target_pos_name, LocalStringType.None, InputGroupType.None, "", false)]
	public Vector3 pos;

	[MyCustom(LocalStringType.modreflect_target_npc_name, LocalStringType.None, InputGroupType.None, "", false)]
	public long NpcId;

	[MyCustom(LocalStringType.modreflect_target_dis_name, LocalStringType.None, InputGroupType.None, "", false)]
	public float Dis;
}
