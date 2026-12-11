namespace SweetPotato;

public class HostilyModify
{
	public long teamid1;

	public long teamid2;

	public bool isAdd;

	public HostilyModify()
	{
	}

	public HostilyModify(long tid1, long tid2, bool isa)
	{
		teamid1 = tid1;
		teamid2 = tid2;
		isAdd = isa;
	}
}
