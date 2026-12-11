namespace ModSpace;

public enum FuncOpt
{
	[MyEnum(LocalStringType.modreflect_func_e_name, 0)]
	Equip,
	[MyEnum(LocalStringType.modreflect_func_g_name, 0)]
	Greater,
	[MyEnum(LocalStringType.modreflect_func_l_name, 0)]
	Less,
	[MyEnum(LocalStringType.modreflect_func_eg_name, 0)]
	EGreater,
	[MyEnum(LocalStringType.modreflect_func_el_name, 0)]
	ELess
}
