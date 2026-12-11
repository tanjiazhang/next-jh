using System.Collections.Generic;
using System.IO;

public class AutomatData
{
	private long m_nFileID;

	private byte[] m_strFileName;

	private int m_nNumStates;

	public List<AutomatState> m_arrayStates;

	public long FileID => m_nFileID;

	public AutomatData()
	{
		m_arrayStates = new List<AutomatState>();
	}

	public void Load(MemoryStream memorystream, long fileid)
	{
		m_nFileID = fileid;
		AutomatCommon.ReadInt32(memorystream, out var _);
		AutomatCommon.ReadInt32(memorystream, out var _);
		AutomatCommon.ReadString(memorystream, out m_strFileName);
		AutomatCommon.ReadInt32(memorystream, out m_nNumStates);
		for (int i = 0; i < m_nNumStates; i++)
		{
			AutomatState item = new AutomatState();
			m_arrayStates.Add(item);
		}
		for (int j = 0; j < m_nNumStates; j++)
		{
			m_arrayStates[j].Load(this, memorystream);
		}
	}

	public AutomatState GetEntryState()
	{
		string strA = "Entry";
		for (int i = 0; i < m_nNumStates; i++)
		{
			if (string.Compare(strA, m_arrayStates[i].m_strName, ignoreCase: true) == 0)
			{
				return m_arrayStates[i];
			}
		}
		return null;
	}
}
