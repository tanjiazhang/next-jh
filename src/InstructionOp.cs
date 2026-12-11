public class InstructionOp
{
	public string m_funcName;

	public int m_argcNum;

	public int m_funcId;

	public int m_stride;

	public AutomatToken m_token;

	public void Reset()
	{
		m_funcName = "";
		m_argcNum = 0;
		m_funcId = 0;
		m_stride = 0;
		m_token.Reset();
	}
}
