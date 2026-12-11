using System.Collections.Generic;
using System.IO;

public class Instruction
{
	public int m_nInstructionLength;

	public byte[] m_strData;

	public byte[] m_strInstruction;

	public Dictionary<int, InstructionOp> insopMap = new Dictionary<int, InstructionOp>();

	public void Load(MemoryStream memorystream)
	{
		AutomatCommon.ReadInt32(memorystream, out m_nInstructionLength);
		AutomatCommon.ReadString(memorystream, out m_strData, m_nInstructionLength);
		AutomatCommon.ReadString(memorystream, out m_strInstruction);
	}
}
