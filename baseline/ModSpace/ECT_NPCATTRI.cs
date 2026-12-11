namespace ModSpace;

public class ECT_NPCATTRI
{
	[MyCustom(LocalStringType.modreflect_ectn_id_name, LocalStringType.None, InputGroupType.NpcGroup, "", false)]
	public long npcid;

	[MyCustom(LocalStringType.modreflect_ectn_att_name, LocalStringType.None, InputGroupType.None, "", false)]
	public AttriType attri;

	[MyCustom(LocalStringType.modreflect_ectn_v_name, LocalStringType.None, InputGroupType.None, "", false)]
	public int value;

	[MyCustom(LocalStringType.modreflect_ectn_opt_name, LocalStringType.None, InputGroupType.None, "", false)]
	public FuncOpt opt = FuncOpt.EGreater;

	public static FuncOpt FromStr(string str)
	{
		return str switch
		{
			"==" => FuncOpt.Equip, 
			">" => FuncOpt.Greater, 
			"<" => FuncOpt.Less, 
			">=" => FuncOpt.EGreater, 
			"<=" => FuncOpt.ELess, 
			_ => FuncOpt.EGreater, 
		};
	}

	public static string ToStr(FuncOpt op)
	{
		return op switch
		{
			FuncOpt.Equip => "==", 
			FuncOpt.Greater => ">", 
			FuncOpt.Less => "<", 
			FuncOpt.EGreater => ">=", 
			FuncOpt.ELess => "<=", 
			_ => "", 
		};
	}
}
