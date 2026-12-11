using SweetPotato;

public class InheritModel : UIItemData
{
	public Inherit inherit;

	public Item m_Item;

	public bool fromDB;

	public int count;

	public InheritModel(Inherit inherit, Item item)
	{
		this.inherit = inherit;
		m_Item = item;
	}

	public void SetFromDB(bool fromDB)
	{
		this.fromDB = fromDB;
	}

	public void SetCount(int count)
	{
		this.count = count;
	}
}
