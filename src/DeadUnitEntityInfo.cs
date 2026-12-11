using System.Collections.Generic;

public class DeadUnitEntityInfo
{
	public long guid;

	public long protoGuid;

	public int protoBaseId;

	public string randomName;

	public string weapondes;

	public int sectid;

	public int genreid;

	public int introduceid;

	public List<int> m_TalentList = new List<int>();

	public void ClearInfo()
	{
		weapondes = string.Empty;
		sectid = 0;
		genreid = 0;
		introduceid = 0;
		m_TalentList.Clear();
	}
}
