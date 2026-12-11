using System.IO;

public class Transition
{
	public AutomatState m_target;

	public Instruction m_condition;

	public Transition()
	{
		m_condition = new Instruction();
	}

	public void Load(AutomatData file, MemoryStream memorystream)
	{
		AutomatCommon.ReadInt32(memorystream, out var value);
		m_target = file.m_arrayStates[value];
		m_condition.Load(memorystream);
	}
}
