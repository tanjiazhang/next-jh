using SweetPotato;

public class ItemTransformModel : UIItemData
{
	public Item m_Item;

	public bool isPlayer;

	public bool isTransform;

	public ItemTransformModel()
	{
		m_Select = false;
	}

	public ItemTransformModel(Item _item, bool isPlayer)
	{
		m_Item = _item;
		this.isPlayer = isPlayer;
	}

	public void Settransform(bool isTransform)
	{
		this.isTransform = isTransform;
	}
}
