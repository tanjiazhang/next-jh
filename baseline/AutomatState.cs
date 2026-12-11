using System.Collections.Generic;
using System.IO;
using System.Text;

public class AutomatState
{
	public long m_nFileID;

	public string m_strName;

	public bool m_bJunctionState;

	public bool m_bDecisionState;

	public int m_nNumInstructions;

	public int m_nNumTransitions;

	public List<Instruction> m_arrayInstructions;

	public List<Transition> m_arrayTransitions;

	public AutomatState()
	{
		m_arrayInstructions = new List<Instruction>();
		m_arrayTransitions = new List<Transition>();
	}

	public void Load(AutomatData file, MemoryStream memorystream)
	{
		m_nFileID = file.FileID;
		AutomatCommon.ReadString(memorystream, out var value);
		AutomatCommon.ReadInt32(memorystream, out var value2);
		m_bJunctionState = value2 == 1;
		m_bDecisionState = value2 == 2;
		AutomatCommon.ReadInt32(memorystream, out m_nNumInstructions);
		for (int i = 0; i < m_nNumInstructions; i++)
		{
			Instruction instruction = new Instruction();
			instruction.Load(memorystream);
			m_arrayInstructions.Add(instruction);
		}
		AutomatCommon.ReadInt32(memorystream, out m_nNumTransitions);
		for (int j = 0; j < m_nNumTransitions; j++)
		{
			Transition transition = new Transition();
			transition.Load(file, memorystream);
			m_arrayTransitions.Add(transition);
		}
		m_strName = Encoding.ASCII.GetString(value).TrimEnd('\0');
	}
}
