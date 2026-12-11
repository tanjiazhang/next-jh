using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class EquipSubtypeItemSlot : UIItemSlot
{
	public UpEquipView upEquipView;

	public EquipSubtypeItemData itemData;

	public new Transform name;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<EquipSubtypeItemData>();
		if (itemData != null && name != null)
		{
			name.GetComponent<Text>().text = itemData.name;
		}
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		if (upEquipView != null)
		{
			upEquipView.OnUpdateCombine(itemData.equipParttypeId, itemData.equipSubtypeId);
		}
	}
}
