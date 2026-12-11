using System.Collections.Generic;
using SweetPotato;

public class ItemTransformAdapter : UIItemGridOSA<ItemTransformModel, ItemTransformHolder>
{
	public WeaponTransformView view;

	public override void SetItems(List<ItemTransformModel> items)
	{
		base.Data.ResetItems(items);
	}
}
