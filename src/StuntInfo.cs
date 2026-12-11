using SweetPotato;

public class StuntInfo : UIItemData
{
	[MemoryInclude(false)]
	public StuntPrototype m_StuntPrototype;

	public StuntInfo(long stuntId)
	{
		m_StuntPrototype = StuntPrototype.mTemplateList[stuntId];
	}
}
