using System.Collections.Generic;
using SweetPotato;

public class InheritAdapter : UIItemGridOSA<InheritModel, InheritHolder>
{
	public InheritView view;

	public override void SetItems(List<InheritModel> items)
	{
		base.Data.ResetItems(items);
	}
}
