namespace SweetPotato;

public class TeamMemberModify
{
	public long teamid;

	public long npcid;

	public bool isAdd;

	public TeamMemberModify()
	{
	}

	public TeamMemberModify(long tid, long nid, bool isa)
	{
		teamid = tid;
		npcid = nid;
		isAdd = isa;
	}
}
