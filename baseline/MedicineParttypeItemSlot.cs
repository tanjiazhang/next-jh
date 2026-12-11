using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class MedicineParttypeItemSlot : UIItemSlot
{
	public UpMedicineView upMedicineView;

	public MedicineParttypeItemData itemData;

	public new Transform name;

	public Transform icon;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<MedicineParttypeItemData>();
		name.GetComponent<Text>().text = itemData.name;
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		if (!(upMedicineView != null))
		{
			return;
		}
		if (itemData.equipParttypeId == upMedicineView.curCombineEquipParttypeId)
		{
			if (!itemData.mbexpand)
			{
				if (itemData.subTypeIdList.Count > 0)
				{
					upMedicineView.ShowEquipCombineSubtype(itemData.equipParttypeId, mbShow: true);
					upMedicineView.ClickEquipSubtype(itemData.equipParttypeId, itemData.subTypeIdList[0]);
				}
				return;
			}
			SpellTip spellTip = HintUILayer.Instance.GetFormFromStack(FormType.FORM_TYPE_SPELL_TIP) as SpellTip;
			if (spellTip != null && !spellTip.IsClosed())
			{
				SpellTip.Instance.OnClickClose();
			}
			upMedicineView.ShowEquipCombineSubtype(itemData.equipParttypeId, mbShow: false);
		}
		else
		{
			upMedicineView.ShowEquipCombineSubtype(upMedicineView.curCombineEquipParttypeId, mbShow: false);
			if (itemData.subTypeIdList.Count > 0)
			{
				upMedicineView.ShowEquipCombineSubtype(itemData.equipParttypeId, mbShow: true);
				upMedicineView.ClickEquipSubtype(itemData.equipParttypeId, itemData.subTypeIdList[0]);
			}
		}
	}
}
