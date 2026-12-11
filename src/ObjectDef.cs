public class ObjectDef
{
	public enum OBJECT_TYPE
	{
		TYPE_OBJECT = 0,
		TYPE_LOCATABLE = 2,
		TYPE_ITEM = 4,
		TYPE_UNIT = 10,
		TYPE_STATICOBJECT = 18,
		TYPE_DYNAMICOBJECT = 34,
		TYPE_CORPSE = 66,
		TYPE_CONTAINER = 130,
		TYPE_AREATRIGGER = 258,
		TYPE_TELEPORTOBJECT = 514,
		TYPE_SPAWNPOINT = 1026,
		TYPE_PLAYER = 2058,
		TYPE_CREATURE = 4106,
		TYPE_ETHEREAL = 8194,
		TYPE_NPC = 16386,
		TYPE_HERO = 34826,
		TYPE_STATUE = 65538,
		TYPE_PET = 135178,
		TYPE_MINEOBJECT = 262146,
		TYPE_COMMON = 524306,
		TYPE_ITEM_AGENT = 1048578,
		TYPE_TOTEMSTRIGGER = 2097410,
		TYPE_BIAOJU = 4194314
	}

	public enum MountType
	{
		None,
		MountOne,
		MountTwo
	}

	public static uint SFX_TYPE = 1023u;

	public static uint GET_TYPE(ulong guid)
	{
		return (uint)(guid >> 32);
	}

	public static uint GET_LOW_GUID(ulong guid)
	{
		return (uint)guid;
	}

	public static bool IS_KIND_OF(ulong tSrcType, uint tDesType)
	{
		return (GET_TYPE(tSrcType) & tDesType) == tDesType;
	}

	public static bool IS_KIND_OF(uint tSrcType, uint tDesType)
	{
		return (tSrcType & tDesType) == tDesType;
	}

	public static bool IS_TYPE(uint tSrcType, uint tDesType)
	{
		return tSrcType == tDesType;
	}

	public static bool IS_TYPE(OBJECT_TYPE tSrcType, OBJECT_TYPE tDesType)
	{
		return tSrcType == tDesType;
	}

	public static ulong MAKE_GUID(uint type, uint id)
	{
		return ((ulong)type << 32) | id;
	}
}
