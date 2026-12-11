using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class WineSubtypeItemSlot : UIItemSlot
{
	public UpWineView upWineView;

	public WineSubtypeItemData itemData;

	public new Transform name;

	public Transform icon;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<WineSubtypeItemData>();
		name.GetComponent<Text>().text = itemData.name;
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		if (upWineView != null)
		{
			upWineView.OnUpdateCombine(itemData.equipParttypeId, itemData.equipSubtypeId);
		}
	}
}
