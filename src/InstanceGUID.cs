using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Explicit, Size = 2)]
public struct InstanceGUID
{
	[FieldOffset(0)]
	public ushort SID;

	[FieldOffset(2)]
	public ushort MAPID;

	[FieldOffset(4)]
	public uint UID;

	[FieldOffset(0)]
	public ulong instanceGUID;
}
