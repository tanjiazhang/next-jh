namespace SweetPotato;

public class NeutralityModify
{
	public int teamid;

	public bool isAdd;

	public NeutralityModify()
	{
	}

	public NeutralityModify(int tid, bool isa)
	{
		teamid = tid;
		isAdd = isa;
	}
}
