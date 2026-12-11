namespace ModSpace;

public class ItemType
{
	public int type;

	public int subtype;

	public ItemType(ItemPrototype._CLASS type, ItemPrototype._SUB_CLASS subtype)
	{
		this.type = (int)type;
		this.subtype = (int)subtype;
	}

	public ItemType(int type, int subtype)
	{
		this.type = type;
		this.subtype = subtype;
	}
}
