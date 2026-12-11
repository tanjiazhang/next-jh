using System.Collections;

public class MPEventArgs
{
	public MPETypes Type;

	public ulong UID;

	private ArrayList m_Params;

	public ArrayList Params
	{
		get
		{
			if (m_Params == null)
			{
				m_Params = new ArrayList();
			}
			return m_Params;
		}
	}

	public MPEventArgs(MPETypes _type)
	{
		Type = _type;
	}

	public MPEventArgs(MPETypes _type, ulong guid)
	{
		Type = _type;
		UID = guid;
	}
}
