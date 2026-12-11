using SweetPotato;
using UnityEngine.UI;

public class ShopItemslot : UIItemSlot
{
	public ShopView m_shopView;

	public Text text1;

	public Text text2;

	public Text text3;

	public Text text4;

	public ShopProto m_ShopItem;

	public Item m_Item;

	public ItemPrototype m_itemPro;

	protected override void OnReset()
	{
		base.OnReset();
		if (!(m_shopView == null))
		{
			m_ShopItem = null;
		}
	}
}
