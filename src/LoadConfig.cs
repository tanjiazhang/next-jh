public class LoadConfig
{
	public bool m_Load;

	public string m_Name;

	public int priority;

	public LoadConfig(bool load, string name, int prio)
	{
		m_Load = load;
		m_Name = name;
		priority = prio;
	}
}
