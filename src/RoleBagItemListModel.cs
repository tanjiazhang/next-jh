using SweetPotato;

public class RoleBagItemListModel : UIItemData
{
	public Item m_Item;

	public bool m_PiLiang;

	public bool Selected;

	public RoleBagItemListModel()
	{
		m_Select = false;
	}

	public RoleBagItemListModel(Item _item)
	{
		m_Item = _item;
	}
}
