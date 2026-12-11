using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class MedicineSubtypeItemSlot : UIItemSlot
{
	public UpMedicineView upMedicineView;

	public MedicineSubtypeItemData itemData;

	public new Transform name;

	public Transform icon;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<MedicineSubtypeItemData>();
		if (itemData != null)
		{
			name.GetComponent<Text>().text = itemData.name;
		}
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		if (upMedicineView != null)
		{
			upMedicineView.OnUpdateCombine(itemData.equipParttypeId, itemData.equipSubtypeId);
		}
	}
}
