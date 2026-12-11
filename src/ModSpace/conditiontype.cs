namespace ModSpace;

public enum conditiontype
{
	[MyEnum(LocalStringType.modreflect_ct_0, 1)]
	talkedtonpc = 1,
	[MyEnum(LocalStringType.modreflect_ct_1, 2)]
	hasitem = 2,
	[MyEnum(LocalStringType.modreflect_ct_2, 4)]
	finishedquest = 4,
	[MyEnum(LocalStringType.modreflect_ct_3, 5)]
	kill = 5,
	onposition = 6,
	follow = 7,
	killedCreature = 11,
	protect = 12,
	[MyEnum(LocalStringType.modreflect_ct_4, 13)]
	talktonpc = 13,
	useitem = 14,
	learnskill = 15,
	[MyEnum(LocalStringType.modreflect_ct_5, 16)]
	win = 16,
	[MyEnum(LocalStringType.modreflect_ct_6, 19)]
	gotoposition = 19,
	qiyuCondition = 20,
	CheckUnitJingJie = 21,
	[MyEnum(LocalStringType.modreflect_ct_7, 22)]
	CheckPlayerMakeItem = 22,
	[MyEnum(LocalStringType.modreflect_ct_8, 23)]
	CheckTimeAchived = 23
}
