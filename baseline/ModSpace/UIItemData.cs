namespace ModSpace;

public class UIItemData
{
	public bool m_Select;

	[Name]
	public string m_Name;

	public virtual long GetId()
	{
		return 0L;
	}

	public virtual string GetName()
	{
		return "";
	}

	public virtual void SetName(string name)
	{
		m_Name = name;
	}
}
