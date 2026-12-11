using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Explicit, Size = 2)]
public struct GhostGUID
{
	public enum GHOST_TYPE
	{
		GHOST_TYPE_MAP,
		GHOST_TYPE_PLAYER,
		GHOST_TYPE_TEAM,
		GHOST_TYPE_GANG
	}

	[FieldOffset(0)]
	public ushort GHOSTTYPE;

	[FieldOffset(2)]
	public ushort GSID;

	[FieldOffset(4)]
	public uint UID;

	[FieldOffset(0)]
	public ulong ghostGUID;
}
