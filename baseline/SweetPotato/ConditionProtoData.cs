using System.Runtime.InteropServices;

namespace SweetPotato;

[StructLayout(LayoutKind.Explicit)]
public struct ConditionProtoData
{
	[FieldOffset(0)]
	public TargetNpcDis targetNpcDisData;

	[FieldOffset(0)]
	public FollowData followData;

	[FieldOffset(0)]
	public TalkedIdsData talkIdsData;

	[FieldOffset(0)]
	public NpcIdsData npcIdsData;

	[FieldOffset(0)]
	public NpcIdData npcIdData;

	[FieldOffset(0)]
	public HasItemsData hasItemsData;

	[FieldOffset(0)]
	public WaitTimeData waittime;

	[FieldOffset(0)]
	public QuestIdData questIdData;

	[FieldOffset(0)]
	public ItemIdData itemIdData;
}
